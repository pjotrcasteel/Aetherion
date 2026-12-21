"""Require a post-close native export witness and exact complete pulled payload."""
import hashlib
import json
import pathlib
import re
import sys
import unittest


def complete_export(payload, witness, source):
    """False while the provider file is absent/empty/incomplete, or bytes do not match."""
    matches = re.findall(r"^SAVED\|(\d+)\|([0-9a-f]{64})$", witness, re.MULTILINE)
    if len(matches) != 1:
        return False
    length, digest = matches[0]
    if not payload or len(payload) != int(length) or hashlib.sha256(payload).hexdigest() != digest:
        return False
    try:
        # The independent exact C# replay is still mandatory after readiness.
        def reject_non_json_constant(value):
            raise ValueError(value)
        report = json.loads(payload,parse_constant=reject_non_json_constant)
    except (UnicodeError, ValueError):
        return False
    return (isinstance(report,dict) and report.get("schema")=="native-v1"
            and report.get("platform")=="android" and report.get("source_sha")==source
            and report.get("error","missing") is None
            and isinstance(report.get("native_frames"),list) and bool(report["native_frames"]))


class ReadinessTests(unittest.TestCase):
    def test_waits_until_complete(self):
        src="a"*40
        valid=json.dumps({"schema":"native-v1","platform":"android","source_sha":src,
                          "error":None,"native_frames":[{"frame":1}]}).encode()
        def witness(blob):
            return f"SAVED|{len(blob)}|{hashlib.sha256(blob).hexdigest()}\n"
        for partial in (b"", valid[:10], valid[:-1]):
            self.assertFalse(complete_export(partial,witness(valid),src))
        malformed=b'{"schema":"native-v1"'
        self.assertFalse(complete_export(malformed,witness(malformed),src))
        non_json=valid.replace(b'"frame": 1',b'"frame": NaN')
        self.assertFalse(complete_export(non_json,witness(non_json),src))
        self.assertFalse(complete_export(valid,"",src))
        self.assertFalse(complete_export(valid,witness(valid),"b"*40))
        self.assertFalse(complete_export(valid+b" ",witness(valid),src))
        self.assertTrue(complete_export(valid,witness(valid),src))


if __name__=="__main__":
    if sys.argv[1:]==["--test"]:
        unittest.main(argv=[sys.argv[0]])
    else:
        candidate,witness,source=sys.argv[1:4]
        sys.exit(0 if complete_export(pathlib.Path(candidate).read_bytes(),
                                      pathlib.Path(witness).read_text(),source) else 1)
