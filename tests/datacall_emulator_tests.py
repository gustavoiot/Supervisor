import threading
import time
import unittest
from collections import defaultdict, deque


class CancellationToken:
    def __init__(self):
        self._evt = threading.Event()

    def cancel(self):
        self._evt.set()

    @property
    def is_canceled(self):
        return self._evt.is_set()

    def wait(self, timeout_s):
        return self._evt.wait(timeout_s)


class DataCallEmulator:
    """Emula DataCall em modo API (frame 0x08/0x88) com comportamentos adversos."""

    def __init__(self, scenario=None):
        self.scenario = scenario or {}
        self.values = {
            "SH": bytes.fromhex("0013A200"),
            "SL": bytes.fromhex("40B9ABCD"),
            "AP": b"\x02",
            "ID": bytes.fromhex("1234"),
            "NI": b"NODE-A",
            "WR": b"",
        }
        self.call_count = defaultdict(int)

    @staticmethod
    def _checksum(payload: bytes) -> int:
        return (0xFF - (sum(payload) & 0xFF)) & 0xFF

    @staticmethod
    def _parse_api_frame(frame: bytes):
        if len(frame) < 8 or frame[0] != 0x7E:
            raise ValueError("frame invalido")
        length = (frame[1] << 8) | frame[2]
        payload = frame[3 : 3 + length]
        checksum = frame[3 + length]
        if ((sum(payload) + checksum) & 0xFF) != 0xFF:
            raise ValueError("checksum invalido")
        if payload[0] != 0x08:
            raise ValueError("tipo nao suportado")
        frame_id = payload[1]
        cmd = payload[2:4].decode("ascii")
        params = payload[4:]
        return frame_id, cmd, params

    @classmethod
    def _build_at_response(cls, frame_id: int, cmd: str, status: int, data: bytes):
        payload = bytes([0x88, frame_id]) + cmd.encode("ascii") + bytes([status]) + (data or b"")
        return bytes([0x7E, 0x00, len(payload)]) + payload + bytes([cls._checksum(payload)])

    def _behavior_for(self, cmd):
        n = self.call_count[cmd]
        self.call_count[cmd] += 1
        table = self.scenario.get(cmd)
        if isinstance(table, list):
            if n < len(table):
                return table[n]
            return table[-1]
        return table

    def _apply_write(self, cmd, params):
        if cmd == "ID" and params:
            self.values["ID"] = bytes(params[:2]).ljust(2, b"\x00")[:2]
        elif cmd == "NI" and params:
            self.values["NI"] = bytes(params)

    def handle_frame(self, request_frame: bytes):
        frame_id, cmd, params = self._parse_api_frame(request_frame)
        behavior = self._behavior_for(cmd)

        # defaults
        if behavior is None:
            behavior = {"type": "success"}

        btype = behavior.get("type", "success")
        delay_ms = behavior.get("delay_ms", 0)
        if delay_ms:
            time.sleep(delay_ms / 1000.0)

        if btype == "timeout":
            return []

        if btype == "comm_error":
            status = behavior.get("status", 0x01)
            return [self._build_at_response(frame_id, cmd, status, b"")]

        if btype == "partial":
            self._apply_write(cmd, params)
            data = self.values.get(cmd, b"") if not params else b""
            full = self._build_at_response(frame_id, cmd, 0x00, data)
            split_at = behavior.get("split_at", max(1, len(full) // 2))
            return [full[:split_at], full[split_at:]]

        if btype == "garbage_then_success":
            self._apply_write(cmd, params)
            data = self.values.get(cmd, b"") if not params else b""
            good = self._build_at_response(frame_id, cmd, 0x00, data)
            # frame com checksum quebrado + frame valido
            bad = bytearray(good)
            bad[-1] = (bad[-1] + 1) & 0xFF
            return [bytes(bad), good]

        # success
        self._apply_write(cmd, params)
        data = self.values.get(cmd, b"") if not params else b""
        return [self._build_at_response(frame_id, cmd, 0x00, data)]


class MockSerialTransport:
    def __init__(self, emulator: DataCallEmulator):
        self.emulator = emulator
        self.incoming = deque()

    def write(self, frame: bytes):
        chunks = self.emulator.handle_frame(frame)
        for c in chunks:
            for b in c:
                self.incoming.append(b)

    def read_byte(self, timeout_ms: int, token: CancellationToken):
        deadline = time.time() + timeout_ms / 1000.0
        while time.time() < deadline:
            if token.is_canceled:
                raise TimeoutError("cancelado")
            if self.incoming:
                return self.incoming.popleft()
            time.sleep(0.001)
        raise TimeoutError("timeout")

    def discard_in_buffer(self):
        self.incoming.clear()


class SupervisorApiClient:
    def __init__(self, transport: MockSerialTransport):
        self.transport = transport
        self.frame_id = 1

    @staticmethod
    def _checksum(payload: bytes) -> int:
        return (0xFF - (sum(payload) & 0xFF)) & 0xFF

    @classmethod
    def _build_request(cls, cmd: str, frame_id: int, params: bytes = b""):
        payload = bytes([0x08, frame_id]) + cmd.encode("ascii") + (params or b"")
        return bytes([0x7E, 0x00, len(payload)]) + payload + bytes([cls._checksum(payload)])

    def _read_frame(self, timeout_ms: int, token: CancellationToken):
        deadline = time.time() + timeout_ms / 1000.0
        while time.time() < deadline:
            if token.is_canceled:
                raise TimeoutError("cancelado")
            try:
                start = self.transport.read_byte(5, token)
            except TimeoutError:
                continue
            if start != 0x7E:
                continue

            try:
                msb = self.transport.read_byte(20, token)
                lsb = self.transport.read_byte(20, token)
            except TimeoutError:
                return None

            length = (msb << 8) | lsb
            payload = bytearray()
            for _ in range(length):
                try:
                    payload.append(self.transport.read_byte(20, token))
                except TimeoutError:
                    return None

            try:
                checksum = self.transport.read_byte(20, token)
            except TimeoutError:
                return None

            if ((sum(payload) + checksum) & 0xFF) != 0xFF:
                continue
            return bytes(payload)
        return None

    def send_at(self, cmd: str, params: bytes = b"", timeout_ms: int = 300, retries: int = 2, token=None):
        token = token or CancellationToken()
        last = "N/A"
        discarded = False

        for _ in range(retries):
            if token.is_canceled:
                raise TimeoutError("cancelado")

            if not discarded:
                self.transport.discard_in_buffer()
                discarded = True

            fid = self.frame_id
            self.frame_id = (self.frame_id + 1) & 0xFF or 1
            self.transport.write(self._build_request(cmd, fid, params))

            payload = self._read_frame(timeout_ms, token)
            if payload is None or len(payload) < 5 or payload[0] != 0x88:
                last = "N/A"
                continue

            if payload[1] != fid or payload[2:4].decode("ascii") != cmd:
                last = "N/A"
                continue

            status = payload[4]
            if status != 0:
                last = f"Erro status 0x{status:02X}"
                continue

            data = bytes(payload[5:])
            if cmd == "AP":
                return str(data[0]) if data else ""
            if cmd == "NI":
                return data.decode("ascii", errors="ignore").rstrip("\x00")
            return data.hex().upper()

        return last

    def set_network_id(self, nid: int, token=None):
        token = token or CancellationToken()
        nid_bytes = bytes([(nid >> 8) & 0xFF, nid & 0xFF])
        resp_set = self.send_at("ID", nid_bytes, timeout_ms=700, retries=3, token=token)
        if resp_set in ("N/A", "") or resp_set.startswith("Erro"):
            readback = self.send_at("ID", b"", timeout_ms=700, retries=3, token=token)
            if readback != f"{nid:04X}":
                raise RuntimeError(f"Falha ID: {resp_set}, leitura: {readback}")

        wr = self.send_at("WR", b"", timeout_ms=700, retries=3, token=token)
        if wr.startswith("Erro") or wr == "N/A":
            raise RuntimeError(f"Falha WR: {wr}")

        return self.send_at("ID", b"", timeout_ms=700, retries=3, token=token)


class DataCallEmulatorFlowTests(unittest.TestCase):
    def test_connection_and_parameter_reads(self):
        client = SupervisorApiClient(MockSerialTransport(DataCallEmulator()))
        self.assertEqual(client.send_at("SH"), "0013A200")
        self.assertEqual(client.send_at("SL"), "40B9ABCD")
        self.assertEqual(client.send_at("AP"), "2")
        self.assertEqual(client.send_at("ID"), "1234")
        self.assertEqual(client.send_at("NI"), "NODE-A")

    def test_network_id_write_and_wr_success(self):
        client = SupervisorApiClient(MockSerialTransport(DataCallEmulator()))
        result = client.set_network_id(0xBEEF)
        self.assertEqual(result, "BEEF")

    def test_network_id_with_first_set_timeout_but_readback_confirms(self):
        emulator = DataCallEmulator({"ID": [{"type": "timeout"}, {"type": "success"}, {"type": "success"}]})
        client = SupervisorApiClient(MockSerialTransport(emulator))
        result = client.set_network_id(0xCAFE)
        self.assertEqual(result, "CAFE")

    def test_partial_and_corrupted_frames_are_handled(self):
        emulator = DataCallEmulator({
            "SH": {"type": "partial", "split_at": 5},
            "SL": {"type": "garbage_then_success"},
        })
        client = SupervisorApiClient(MockSerialTransport(emulator))
        self.assertEqual(client.send_at("SH", timeout_ms=500, retries=2), "0013A200")
        self.assertEqual(client.send_at("SL", timeout_ms=500, retries=2), "40B9ABCD")

    def test_wr_failure_raises(self):
        emulator = DataCallEmulator({"WR": {"type": "comm_error", "status": 0x04}})
        client = SupervisorApiClient(MockSerialTransport(emulator))
        with self.assertRaisesRegex(RuntimeError, "Falha WR"):
            client.set_network_id(0x1111)

    def test_cancellation_interrupts_long_operation(self):
        emulator = DataCallEmulator({"SH": {"type": "success", "delay_ms": 400}})
        client = SupervisorApiClient(MockSerialTransport(emulator))
        token = CancellationToken()

        def cancel_soon():
            time.sleep(0.05)
            token.cancel()

        threading.Thread(target=cancel_soon, daemon=True).start()
        with self.assertRaises(TimeoutError):
            client.send_at("SH", timeout_ms=800, retries=1, token=token)


if __name__ == "__main__":
    unittest.main(verbosity=2)
