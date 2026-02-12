"""Valida regras de entrada do modulo Datacall implementadas em FormConfig.cs.

Este teste reproduz as regras de validacao para permitir verificacao automatica
em ambientes sem compilador .NET/WinForms.
"""


def try_parse_network_id(input_text: str):
    value = (input_text or "").strip()
    if not value:
        return False, None

    if value.lower().startswith("0x"):
        value = value[2:]

    try:
        parsed_hex = int(value, 16)
        if 0 <= parsed_hex <= 0xFFFF:
            return True, parsed_hex
    except ValueError:
        pass

    try:
        parsed_dec = int(value, 10)
        if 0 <= parsed_dec <= 0xFFFF:
            return True, parsed_dec
    except ValueError:
        pass

    return False, None


def validate_node_identifier(node_identifier: str):
    if not node_identifier or not node_identifier.strip():
        return False

    if len(node_identifier) > 20:
        return False

    return all(32 <= ord(ch) <= 126 for ch in node_identifier)


def run_tests():
    net_cases = {
        "1A2B": True,
        "0x00AF": True,
        "65535": True,
        "70000": False,
        "": False,
        "ZZZZ": False,
    }

    ni_cases = {
        "NODE_OK": True,
        "Name-123": True,
        "": False,
        "   ": False,
        "áéí": False,
        "X" * 21: False,
    }

    failures = []

    for value, expected in net_cases.items():
        actual, _ = try_parse_network_id(value)
        if actual != expected:
            failures.append(f"Network ID case failed: '{value}' expected {expected}, got {actual}")

    for value, expected in ni_cases.items():
        actual = validate_node_identifier(value)
        if actual != expected:
            failures.append(f"Node Identifier case failed: '{value}' expected {expected}, got {actual}")

    if failures:
        for failure in failures:
            print(failure)
        raise SystemExit(1)

    print("All Datacall validation tests passed.")


if __name__ == "__main__":
    run_tests()
