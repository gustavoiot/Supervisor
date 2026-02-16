using System.Globalization;

namespace Supervisor.Core.Services;

public static class XBeeFrameBuilder
{
    public static byte[] BuildReadNetworkIdFrame(byte frameId = 0x52)
    {
        var payload = new byte[] { 0x08, frameId, 0x49, 0x44 };
        return BuildApiFrame(payload);
    }

    public static byte[] BuildSetNetworkIdFrame(ushort networkId, byte frameId = 0x52)
    {
        var payload = new byte[]
        {
            0x08, frameId, 0x49, 0x44,
            (byte)((networkId >> 8) & 0xFF),
            (byte)(networkId & 0xFF)
        };
        return BuildApiFrame(payload);
    }

    public static byte[] BuildReadNetworkIdResponse(ushort networkId, byte frameId = 0x52)
    {
        var payload = new byte[]
        {
            0x88, frameId, 0x49, 0x44, 0x00,
            (byte)((networkId >> 8) & 0xFF),
            (byte)(networkId & 0xFF)
        };
        return BuildApiFrame(payload);
    }

    public static byte[] BuildWriteNetworkIdResponse(byte frameId = 0x52)
    {
        // AT Command response for ID write (status OK).
        var payload = new byte[] { 0x88, frameId, 0x49, 0x44, 0x00 };
        return BuildApiFrame(payload);
    }

    public static string ToHex(byte[] frame)
    {
        return Convert.ToHexString(frame);
    }

    public static bool TryParseNetworkId(string raw, out ushort networkId)
    {
        networkId = 0;
        if (string.IsNullOrWhiteSpace(raw))
        {
            return false;
        }

        var normalized = raw.Trim().Replace("0x", string.Empty, StringComparison.OrdinalIgnoreCase);
        return ushort.TryParse(normalized, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out networkId);
    }

    private static byte[] BuildApiFrame(byte[] payload)
    {
        var frame = new byte[payload.Length + 4];
        frame[0] = 0x7E;
        frame[1] = (byte)((payload.Length >> 8) & 0xFF);
        frame[2] = (byte)(payload.Length & 0xFF);
        Buffer.BlockCopy(payload, 0, frame, 3, payload.Length);

        var sum = 0;
        for (var i = 0; i < payload.Length; i++)
        {
            sum += payload[i];
        }

        frame[^1] = (byte)(0xFF - (sum & 0xFF));
        return frame;
    }
}
