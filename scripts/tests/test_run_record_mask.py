"""scripts/run_record.py — the mask: the home folder and the machine name leave every file the runner records, before
the file is hashed.

    python3 -m unittest scripts.tests.test_run_record_mask

Every value here is FAKE (a made-up home folder, user name and machine name); no real value of the machine that runs the
test is written into a test, a file or an assertion. The run tests build a throw-away git repository in a temporary
directory, copy the runner into it and run it in-process with the home folder and the machine name patched to the fake
values. A case is never removed or weakened to make the set pass.
"""
from __future__ import annotations

import hashlib
import json
import os
import shutil
import socket
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path
from unittest import mock

SCRIPTS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(SCRIPTS))

import run_record as rr  # noqa: E402

NAME = "zqfakeuser"                                  # a fake user name
HOME = f"/Users/{NAME}"                              # a fake home folder
HOST_FULL = "ZQ-Fake-Host.example.invalid"           # a fake machine name, full
HOST_SHORT = "ZQ-Fake-Host"                          # … and short
EV, MAKINE = rr.HOME_MARK, rr.HOST_MARK


def masker(home=HOME, hosts=(HOST_FULL,)):
    return rr.Masker([home], rr.host_names(list(hosts)))


class HomeFolderSpellings(unittest.TestCase):
    """Each spelling of the home folder, with the same user name, becomes <ev> — the whole folder, prefix included."""

    def assertMasked(self, text, want, places=None):
        got, n = masker().text(text)
        self.assertEqual(got, want)
        self.assertNotIn(NAME.lower(), got.lower())
        if places is not None:
            self.assertEqual(n, places)

    def test_form_macos_users(self):
        self.assertMasked(f"at {HOME}/src/x.cs:line 4", f"at {EV}/src/x.cs:line 4", 1)

    def test_form_macos_users_lower_case(self):                 # .trx storage="/users/<n>/…"
        self.assertMasked(f'storage="/users/{NAME.upper()}/src/a.dll"', f'storage="{EV}/src/a.dll"', 1)

    def test_form_linux_home(self):
        self.assertMasked(f"/home/{NAME}/work/a.log", f"{EV}/work/a.log", 1)

    def test_form_windows_backslash(self):
        self.assertMasked(f"C:\\Users\\{NAME}\\source\\a.cs", f"{EV}\\source\\a.cs", 1)

    def test_form_windows_forward_slash(self):
        self.assertMasked(f"C:/Users/{NAME}/source/a.cs", f"{EV}/source/a.cs", 1)

    def test_form_windows_case_ignored(self):
        self.assertMasked(f"d:\\USERS\\{NAME.upper()}\\a", f"{EV}\\a", 1)

    def test_form_windows_extended_length(self):
        self.assertMasked(f"\\\\?\\C:\\Users\\{NAME}\\a.trx", f"{EV}\\a.trx", 1)

    def test_form_git_bash(self):
        self.assertMasked(f"/c/Users/{NAME}/repo", f"{EV}/repo", 1)

    def test_form_cygwin(self):
        self.assertMasked(f"/cygdrive/c/Users/{NAME}/repo", f"{EV}/repo", 1)

    def test_form_wsl(self):
        self.assertMasked(f"/mnt/c/Users/{NAME}/repo", f"{EV}/repo", 1)

    def test_form_file_url(self):
        self.assertMasked(f"file:///Users/{NAME}/a.html and file:///C:/Users/{NAME}/b.html",
                          f"{EV}/a.html and {EV}/b.html", 2)

    def test_form_file_url_localhost(self):
        self.assertMasked(f"file://localhost/Users/{NAME}/a and file://localhost/C:/Users/{NAME}/b", f"{EV}/a and {EV}/b", 2)

    def test_form_json_escaped(self):
        raw = json.dumps({"p": f"C:\\Users\\{NAME}\\a.cs", "q": f"\\\\?\\C:\\Users\\{NAME}\\b"})
        got, n = masker().text(raw)
        self.assertEqual(json.loads(got), {"p": f"{EV}\\a.cs", "q": f"{EV}\\b"})
        self.assertEqual(n, 2)

    def test_form_url_encoded(self):
        self.assertMasked(f"?path=%2FUsers%2F{NAME}%2Fa&w=C%3A%5CUsers%5C{NAME}%5Cb", f"?path={EV}%2Fa&w={EV}%5Cb", 2)

    def test_form_url_encoded_user_name(self):                 # a user name with a space, URL-encoded
        m = rr.Masker(["/Users/zq fake"], [])
        self.assertEqual(m.text("/Users/zq%20fake/a and /Users/zq fake/b")[0], f"{EV}/a and {EV}/b")

    def test_form_home_folder_outside_users(self):             # an unusual home folder: its literal path
        m = rr.Masker([f"/srv/zq-homes/{NAME}"], [])
        self.assertEqual(m.text(f"x /srv/zq-homes/{NAME}/a")[0], f"x {EV}/a")

    def test_form_resolved_home_too(self):                     # Path.home() and its resolved form are both values
        m = rr.Masker([HOME, f"/System/Volumes/Data{HOME}"], [])
        self.assertNotIn(NAME, m.text(f"/System/Volumes/Data{HOME}/a {HOME}/b")[0])

    def test_end_of_sentence(self):
        self.assertMasked(f"see {HOME}.", f"see {EV}.", 1)


class MachineName(unittest.TestCase):
    def test_machine_name_full_and_short(self):
        got, n = masker().text(f'computerName="{HOST_SHORT.upper()}" at {HOST_FULL}:5000 on {HOST_SHORT.lower()}')
        self.assertEqual(got, f'computerName="{MAKINE}" at {MAKINE}:5000 on {MAKINE}')
        self.assertEqual(n, 3)

    def test_machine_name_inside_a_longer_word_is_left(self):
        self.assertEqual(masker().text(f"x-{HOST_SHORT}-y")[1], 0)

    def test_localhost_address_and_too_short_names_are_not_values(self):
        # 'ab.lan' stays a value as a whole; only its 2-letter short name 'ab' is left out
        self.assertEqual(rr.host_names(["localhost", "127.0.0.1", "::1", "1.0.0.127.in-addr.arpa", "pc", "ab.lan"]), ["ab.lan"])
        self.assertEqual(rr.host_names([HOST_FULL]), sorted({HOST_FULL, HOST_SHORT}))

    def test_machine_name_that_is_an_address_is_masked_whole(self):
        # a machine whose host name is its IP (measured on the real run, 2026-12-22): the address, never its first label
        self.assertEqual(rr.host_names(["192.0.2.15", "2001:db8::15"]), ["192.0.2.15", "2001:db8::15"])
        m = rr.Masker([HOME], rr.host_names(["192.0.2.15"]))
        self.assertEqual(m.text("at 192.0.2.15:5000, not 192.0.2.150 nor 192 nor 10.192.0.2.15.1"),
                         (f"at {MAKINE}:5000, not 192.0.2.150 nor 192 nor 10.192.0.2.15.1", 1))

    def test_macos_own_names_are_values(self):
        # the macOS computer name may hold spaces and a typographic apostrophe; its JSON-escaped spelling goes too
        fake_mac = ["ZQ-Fake-Mac", "ZQ-Fake-Mac.local", "ZQ Fake\u2019s Mac".encode().decode("unicode_escape")]
        with mock.patch.dict(os.environ, {"HOME": HOME}), \
                mock.patch.object(socket, "gethostname", return_value="192.0.2.15"), \
                mock.patch.object(socket, "getfqdn", return_value="192.0.2.15"), \
                mock.patch.object(rr.platform, "node", return_value="192.0.2.15"), \
                mock.patch.object(rr, "mac_host_names", return_value=fake_mac):
            m = rr.machine_masker()
        text = 'trx computerName="ZQ-FAKE-MAC" url http://zq-fake-mac.local:5000 name ' + fake_mac[2] + " json " + json.dumps(fake_mac[2])
        got, n = m.text(text)
        self.assertEqual(got, f'trx computerName="{MAKINE}" url http://{MAKINE}:5000 name {MAKINE} json "{MAKINE}"')
        self.assertEqual(n, 4)

    def test_macos_names_are_read_only_on_macos(self):
        with mock.patch.object(rr.sys, "platform", "linux"), mock.patch.object(rr.subprocess, "run") as run:
            self.assertEqual(rr.mac_host_names(), [])
            run.assert_not_called()
        done = subprocess.CompletedProcess([], 0, stdout="ZQ-Fake-Mac\n".encode())
        with mock.patch.object(rr.sys, "platform", "darwin"), mock.patch.object(rr.subprocess, "run", return_value=done):
            self.assertEqual(rr.mac_host_names(), ["ZQ-Fake-Mac", "ZQ-Fake-Mac.local", "ZQ-Fake-Mac", "ZQ-Fake-Mac"])

    def test_values_come_from_the_machine(self):
        with mock.patch.dict(os.environ, {"HOME": HOME}), \
                mock.patch.object(socket, "gethostname", return_value=HOST_SHORT), \
                mock.patch.object(socket, "getfqdn", return_value=HOST_FULL), \
                mock.patch.object(rr.platform, "node", return_value=HOST_SHORT), \
                mock.patch.object(rr, "mac_host_names", return_value=[]):
            got = rr.machine_masker().text(f"{HOME}/a {HOST_FULL} C:\\Users\\{NAME}")[0]
        self.assertEqual(got, f"{EV}/a {MAKINE} {EV}")


class UserNameAloneIsNotMasked(unittest.TestCase):
    def test_user_name_alone_is_left(self):
        text = f'{NAME} ran; mail {NAME}@example.invalid; runUser="DOMAIN\\{NAME}"; branch {NAME}/fix'
        self.assertEqual(masker().text(text), (text, 0))

    def test_another_users_folder_is_left(self):
        text = f"/Users/{NAME}x/a /Users/{NAME}-2/b /Users/{NAME}.old/c /home/zz{NAME}/d"
        self.assertEqual(masker().text(text), (text, 0))


class Files(unittest.TestCase):
    def setUp(self):
        self.dir = Path(tempfile.mkdtemp(prefix="rr-mask-"))
        self.addCleanup(shutil.rmtree, self.dir)

    def put(self, name, data: bytes) -> Path:
        p = self.dir / name
        p.write_bytes(data)
        return p

    def test_utf16_trx_keeps_its_encoding_and_mark(self):
        for bom, codec in ((b"\xff\xfe", "utf-16-le"), (b"\xfe\xff", "utf-16-be"), (b"", "utf-16-le")):
            with self.subTest(codec=codec, mark=bool(bom)):
                body = f'<TestRun runUser="x" computerName="{HOST_SHORT}">\r\n<Deployment runDeploymentRoot="{HOME}/T" />\r\n'
                p = self.put("a.trx", bom + body.encode(codec))
                self.assertEqual(rr.mask_file(p, masker()), (2, False))
                data = p.read_bytes()
                self.assertTrue(data.startswith(bom))
                text = data[len(bom):].decode(codec)
                self.assertEqual(text, f'<TestRun runUser="x" computerName="{MAKINE}">\r\n<Deployment runDeploymentRoot="{EV}/T" />\r\n')

    def test_utf8_with_mark_and_line_count(self):
        body = "\n".join([f"line {i} {HOME}/a" for i in range(5)] + ["", "end"]) + "\r\n"
        p = self.put("a.log", b"\xef\xbb\xbf" + body.encode("utf-8"))
        self.assertEqual(rr.mask_file(p, masker())[0], 5)
        data = p.read_bytes()
        self.assertTrue(data.startswith(b"\xef\xbb\xbf"))
        self.assertEqual(data.count(b"\n"), body.count("\n"))
        self.assertEqual(data.count(b"\r"), body.count("\r"))
        self.assertNotIn(NAME.encode(), data)

    def test_file_without_a_value_is_byte_for_byte_the_same(self):
        p = self.put("a.json", b'{"ok": true}\n')
        self.assertEqual(rr.mask_file(p, masker()), (0, False))
        self.assertEqual(p.read_bytes(), b'{"ok": true}\n')

    def test_binary_file_is_reported_and_left_unchanged(self):
        for label, data in (("UTF-8 bytes", b"\x89PNG\r\n\x1a\n\x00\x00" + f"{HOME}/x".encode() + b"\x00\xff"),
                            ("UTF-16 bytes", b"\x00\x01\xff" + f"C:\\Users\\{NAME}".encode("utf-16-le") + b"\x00\xfe\xff\x00"),
                            ("machine name", b"\x00\x00\xfe" + HOST_SHORT.encode() + b"\x00\x00")):
            with self.subTest(label):
                p = self.put("a.bin", data)
                self.assertEqual(rr.mask_file(p, masker()), (0, True))
                self.assertEqual(p.read_bytes(), data)
        p = self.put("b.bin", b"\x00\x01\x02\xff\xfe plain bytes \x00")
        self.assertEqual(rr.mask_file(p, masker()), (0, False))


def _git(root, *args):
    env = dict({k: v for k, v in os.environ.items() if not k.startswith("GIT_")}, GIT_CONFIG_NOSYSTEM="1",
               GIT_CONFIG_GLOBAL=os.devnull, GIT_AUTHOR_NAME="Mask Fixture", GIT_AUTHOR_EMAIL="fixture@example.invalid",
               GIT_COMMITTER_NAME="Mask Fixture", GIT_COMMITTER_EMAIL="fixture@example.invalid")
    done = subprocess.run(["git", *args], cwd=root, env=env, capture_output=True, text=True)
    if done.returncode != 0:
        raise RuntimeError(f"git {args[0]}: {done.stderr.strip()}")


# the command of the run: it writes the fake values in several spellings and files, as a test run would
COMMAND = r"""
import json, sys
home, name, host, out = sys.argv[1:5]
print("home", home, "host", host)
print("win C:\\Users\\" + name + "\\src", file=sys.stderr)
open(out + "/results.trx", "wb").write(b"\xff\xfe" + ('<TestRun computerName="' + host + '" storage="' + home.lower() + '/a.dll" />\r\n').encode("utf-16-le"))
open(out + "/summary.json", "w").write(json.dumps({"root": "C:\\Users\\" + name + "\\repo", "url": "file://" + home + "/r.html"}) + "\n")
open(out + "/plain.txt", "w").write("nothing private\n")
if len(sys.argv) > 5:
    open(out + "/coverage.bin", "wb").write(b"\x00\x01\xff" + home.encode() + b"\x00")
"""


class Run(unittest.TestCase):
    """The real runner, in-process, in a throw-away repository: the mask comes before the hash."""

    def setUp(self):
        tmp = Path(tempfile.mkdtemp(prefix="rr-mask-run-"))
        self.addCleanup(shutil.rmtree, tmp)
        self.root = tmp / "repo"
        (self.root / "scripts").mkdir(parents=True)
        shutil.copy2(SCRIPTS / "run_record.py", self.root / "scripts" / "run_record.py")
        (self.root / "README.md").write_text("fixture\n", encoding="utf-8")
        _git(self.root, "init", "-q", "-b", "fixture")
        _git(self.root, "add", "--", "README.md", "scripts/run_record.py")
        _git(self.root, "commit", "-q", "-m", "fixture")
        env = {k: v for k, v in os.environ.items() if not k.startswith("GIT_")}
        env.update(HOME=HOME, GIT_CONFIG_NOSYSTEM="1", GIT_CONFIG_GLOBAL=os.devnull)
        for patch in (mock.patch.object(rr, "ROOT", self.root), mock.patch.dict(os.environ, env, clear=True),
                      mock.patch.object(socket, "gethostname", return_value=HOST_SHORT),
                      mock.patch.object(socket, "getfqdn", return_value=HOST_FULL),
                      mock.patch.object(rr.platform, "node", return_value=HOST_SHORT),
                      mock.patch.object(rr, "mac_host_names", return_value=[])):
            patch.start()
            self.addCleanup(patch.stop)

    def run_it(self, out, *extra):
        return rr.run(out, [sys.executable, "-c", COMMAND, HOME, NAME, HOST_FULL, str(self.root / out), *extra])

    def test_run_masks_every_recorded_file_and_hashes_the_masked_bytes(self):
        out = "docs/records/audits/2026-12/mask-run"
        code, lines = self.run_it(out)
        self.assertEqual(code, 0, lines)
        record = json.loads((self.root / out / rr.RECORD_NAME).read_text(encoding="utf-8"))
        names = sorted(a["path"].rsplit("/", 1)[1] for a in record["artifacts"])
        self.assertEqual(names, ["plain.txt", "results.trx", "stderr.txt", "stdout.txt", "summary.json"])
        for a in record["artifacts"]:
            data = (self.root / a["path"]).read_bytes()
            self.assertEqual(a["sha256"], hashlib.sha256(data).hexdigest(), a["path"])      # the hash of the masked file
            self.assertEqual(a["bytes"], len(data), a["path"])
        for p in sorted((self.root / out).iterdir()):
            data = p.read_bytes()
            # the record's argv keeps the user name alone (argv[4], by design); every other file loses it entirely
            values = (HOME, HOME.lower(), HOST_SHORT, HOST_SHORT.lower()) + (() if p.name == rr.RECORD_NAME else (NAME,))
            for codec in ("utf-8", "utf-16-le"):
                for value in values:
                    self.assertNotIn(value.encode(codec), data, f"{p.name}: {codec}")
        self.assertIn(EV, (self.root / out / "stdout.txt").read_text(encoding="utf-8"))
        self.assertIn(MAKINE, (self.root / out / "results.trx").read_bytes()[2:].decode("utf-16-le"))
        self.assertEqual(record["argv"][3:6], [EV, NAME, MAKINE])          # the argv too; the user name alone stays
        self.assertIn(" · maske: 9 yer, 5 dosyada (<ev>, <makine>)", lines[0])
        self.assertTrue(lines[0].startswith(f"KOŞU KAYDI {out}/{rr.RECORD_NAME} · commit "))
        self.assertIn("komutun çıkışı 0 · 5 artefakt", lines[0])

    def test_run_with_a_binary_file_holding_the_home_folder_says_so(self):
        out = "docs/records/audits/2026-12/mask-run-binary"
        code, lines = self.run_it(out, "binary")
        self.assertEqual(code, 3, lines)
        self.assertTrue((self.root / out / rr.RECORD_NAME).exists())
        self.assertIn("ikili dosya uyarısı: 1", lines[0])
        self.assertIn(f"İKİLİ DOSYA {out}/coverage.bin: ev klasörü ya da makine adı baytları var", "\n".join(lines))
        record = json.loads((self.root / out / rr.RECORD_NAME).read_text(encoding="utf-8"))
        binary = next(a for a in record["artifacts"] if a["path"].endswith("coverage.bin"))
        self.assertEqual(binary["sha256"], hashlib.sha256((self.root / out / "coverage.bin").read_bytes()).hexdigest())

    def test_run_without_a_readable_home_is_refused_before_the_command(self):
        with mock.patch.object(rr, "machine_masker", side_effect=rr.Refused("maske kurulamadı")):
            with self.assertRaises(rr.Refused):
                self.run_it("docs/records/audits/2026-12/mask-run-none")
        self.assertFalse((self.root / "docs/records/audits/2026-12/mask-run-none").exists())

    def test_no_switch_turns_the_mask_off(self):
        src = (SCRIPTS / "run_record.py").read_text(encoding="utf-8")
        self.assertIn("masker = machine_masker()", src)
        self.assertNotIn("add_argument(\"--no-mask", src)
        self.assertNotRegex(src, r"os\.environ(?:\.get)?\(?\[?[\"'][A-Z_]*MASK")


if __name__ == "__main__":
    unittest.main()
