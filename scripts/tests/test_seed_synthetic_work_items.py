"""MOD-0024-FU04 (AC-17, S-17) — scripts/mcp/seed_synthetic_work_items.py.

  * every token is asked at .../access, at the address that is written to, before the first write; one refusal and
    nothing is written;
  * only an address on this computer, only the reserved trial database;
  * a second run opens nothing twice; an interrupted run is taken up;
  * only made-up text; every state of the first version has a task;
  * no token in anything it prints.

Run:

    python3 -m unittest discover -s scripts/tests -p 'test_seed_synthetic_work_items.py'
"""

from __future__ import annotations

import base64
import json
import os
import sys
import threading
import unittest
from contextlib import redirect_stderr, redirect_stdout
from http.server import BaseHTTPRequestHandler, HTTPServer
from io import StringIO

SCRIPTS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(SCRIPTS, "mcp"))
import seed_synthetic_work_items as seed  # noqa: E402

TENANT = "0f040000-0000-4000-8000-00000000b001"
CREATOR = "0f040000-0000-4000-8000-0000000000a1"
PERSON = "0f040000-0000-4000-8000-0000000000a2"
POOL = "0f040000-0000-4000-8000-0000000000c1"
STATES = {"pending", "pending_acceptance", "pool", "planned", "in_progress", "waiting", "waiting_for_review", "done",
          "declined", "cancelled"}


def token(user: str, tenant: str = TENANT) -> str:
    claims = base64.urlsafe_b64encode(json.dumps({"sub": user, "tenant_id": tenant}).encode()).decode().rstrip("=")
    return f"gizli.{claims}.imza-{user[-2:]}"


def environment(**changes) -> dict:
    values = {
        "WORKCENTER_MCP_TOKEN": token(CREATOR), "MCPDEMO_PERSON_TOKEN": token(PERSON),
        "MongoDbSettings__ConnectionString": "mongodb://127.0.0.1:45017", "MongoDbSettings__DatabaseName": "diten_mcpdemo_1"}
    values.update(changes)
    return {name: value for name, value in values.items() if value is not None}


class FakePlatform:
    """The endpoints the script uses, with the state changes the real ones make."""

    # Accepting starts the work: what the real commands do is measured in AgentWorkItemsReadTests.
    AFTER = {("pending_acceptance", "accept"): "in_progress", ("pending", "plan"): "planned",
             ("in_progress", "inquire"): "waiting", ("in_progress", "submitReview"): "waiting_for_review",
             ("in_progress", "complete"): "done", ("pending_acceptance", "decline"): "declined", ("pending", "cancel"): "cancelled"}

    def __init__(self, refuses: dict | None = None):
        self.tasks: dict[str, dict] = {}
        self.calls: list[tuple[str, str, str]] = []
        self.refuses = refuses or {}
        self.fail_on_write: int | None = None
        self.address = None

    def __call__(self, address):
        self.address = address
        return self

    @property
    def writes(self):
        return [call for call in self.calls if call[1] != "GET"]

    def call(self, user, method, path, body=None):
        self.calls.append((user.user_id, method, path))
        if method != "GET" and self.fail_on_write == len(self.writes):
            return seed.Answer(500, None)
        if path == seed.AGENT_ROOT + "/access":
            status = self.refuses.get(user.user_id, 200)
            data = {"contract_version": "1.0", "environment": "Test"} if status == 200 else {}
            return seed.Answer(status, {"data": data, "reason_code": None if status == 200 else "TENANT_NOT_ALLOWED"})
        if path == seed.TASKS + "/lookups/assignable-positions":
            return seed.Answer(200, {"data": [{"positionId": POOL}]})
        if path.split("?")[0] == seed.AGENT_ROOT:
            rows = list(self.tasks.values())
            start = int(path.split("cursor=")[1]) if "cursor=" in path else 0
            end = start + 5
            return seed.Answer(200, {"data": {
                "items": [{"item": row, "cursor_after": "x"} for row in rows[start:end]],
                "next_cursor": str(end) if end < len(rows) else None}})
        if path.startswith(seed.AGENT_ROOT + "/"):
            return seed.Answer(200, {"data": {"item": self.tasks[path.rsplit("/", 1)[1]]}})
        if method == "POST" and path == seed.TASKS:
            return self._create(user, body)
        return self._act(user, method, path, body)

    def _create(self, user, body):
        task_id = f"task-{len(self.tasks) + 1}"
        state = {"SelfAssigned": "pending", "PositionPool": "pool"}.get(body["assignmentTarget"], "pending_acceptance")
        if not body.get("dueAt"):  # Platform requires it for every target
            return seed.Answer(400, {"reason_code": "VALIDATION_REQUEST_DUE_AT_NOT_NULL"})
        self.tasks[task_id] = {"id": task_id, "title": body["title"], "state": state, "version": 1, "edited_by_person": False,
                               "creator": user.user_id, "body": body}
        return seed.Answer(200, {"data": task_id})

    def _act(self, user, method, path, body):
        parts = path[len(seed.TASKS) + 1:].split("/")
        task = self.tasks[parts[0]]
        if body["expectedVersion"] != task["version"]:
            return seed.Answer(409, {"reason_code": "TASK_CONCURRENCY_CONFLICT"})
        if method == "PUT":
            if not body.get("dueAt"):
                return seed.Answer(400, {"reason_code": "VALIDATION_REQUEST_DUE_AT_NOT_NULL"})
            task["edited_by_person"] = user.user_id != task["creator"]
        else:
            task["state"] = self.AFTER[(task["state"], parts[1])]
        task["version"] += 1
        return seed.Answer(204, None)


def run(platform, address="http://127.0.0.1:5999", seen="diten_mcpdemo_1", **changes) -> tuple[int, str]:
    output = StringIO()
    with redirect_stdout(output), redirect_stderr(output):
        code = seed.main(["--platform", address, "--platform-database", seen], environment(**changes), platform)
    return code, output.getvalue()


class BeforeTheFirstWrite(unittest.TestCase):
    def test_every_token_is_asked_before_anything_is_written(self):
        platform = FakePlatform()
        code, output = run(platform)
        self.assertEqual(0, code, output)
        first_write = next(i for i, call in enumerate(platform.calls) if call[1] != "GET")
        asked = {user for user, _, path in platform.calls[:first_write] if path == seed.AGENT_ROOT + "/access"}
        self.assertEqual({CREATOR, PERSON}, asked)
        # Every token that writes is one of the tokens that were asked.
        self.assertEqual(asked, {user for user, method, _ in platform.calls if method != "GET"})

    def test_one_token_that_is_refused_stops_the_run_without_a_write(self):
        for user in (CREATOR, PERSON):
            for status in (302, 400, 401, 403, 404, 503):
                platform = FakePlatform({user: status})
                code, output = run(platform)
                self.assertEqual(1, code)
                self.assertEqual([], platform.writes)
                self.assertIn(str(status), output)

    def test_a_200_that_does_not_name_a_test_environment_is_not_a_yes(self):
        class Other(FakePlatform):
            def call(self, user, method, path, body=None):
                answer = super().call(user, method, path, body)
                return seed.Answer(200, {"data": {"environment": "Production"}}) if path.endswith("/access") else answer

        platform = Other()
        self.assertEqual(1, run(platform)[0])
        self.assertEqual([], platform.writes)

    def test_only_an_address_on_this_computer(self):
        for address in ("http://192.0.2.10:5999", "http://platform.example:5999", "http://127.0.0.1", "http://127.0.0.1:5999/x",
                        "http://127.0.0.1.example:5999", "http://127.0.0.1:5999@platform.example:80", "ftp://127.0.0.1:5999",
                        "http://127.0.0.1:x", "127.0.0.1:5999"):
            platform = FakePlatform()
            self.assertEqual(1, run(platform, address)[0], address)
            self.assertEqual([], platform.calls)

    def test_there_is_one_address_and_no_other_way_to_give_one(self):
        platform = FakePlatform()
        run(platform, "http://localhost:5999")
        self.assertEqual("http://localhost:5999", platform.address)
        for other in ("--write-to", "--base-url", "--target", "--access-url"):
            with self.assertRaises(SystemExit), redirect_stderr(StringIO()):
                seed.main(["--platform", "http://127.0.0.1:5999", "--platform-database", "diten_mcpdemo_1",
                           other, "http://127.0.0.1:6000"], environment(), platform)

    def test_only_the_reserved_trial_database(self):
        for changes in (
                {"MongoDbSettings__DatabaseName": None}, {"MongoDbSettings__DatabaseName": "diten_personalization_dev"},
                {"MongoDbSettings__DatabaseName": "diten_mcpdemo_"}, {"MongoDbSettings__ConnectionString": None},
                {"MongoDbSettings__ConnectionString": "mongodb://127.0.0.1:27017"},
                {"MongoDbSettings__ConnectionString": "mongodb://127.0.0.1"},
                {"MongoDbSettings__ConnectionString": "mongodb://192.0.2.10:45017"},
                {"MongoDbSettings__ConnectionString": "mongodb://127.0.0.1:45017,192.0.2.10:45017"},
                {"MongoDbSettings__ConnectionString": "mongodb+srv://db.example"}):
            platform = FakePlatform()
            self.assertEqual(1, run(platform, **changes)[0], changes)
            self.assertEqual([], platform.calls)

    def test_the_database_platform_really_uses_is_asked_for_and_must_be_the_same(self):
        for seen in ("", "diten_mcpdemo_auth", "diten_personalization_dev", "DITEN_MCPDEMO_1"):
            platform = FakePlatform()
            self.assertEqual(1, run(platform, seen=seen)[0], seen)
            self.assertEqual([], platform.calls)
        with self.assertRaises(SystemExit), redirect_stderr(StringIO()):
            seed.main(["--platform", "http://127.0.0.1:5999"], environment(), FakePlatform())

    def test_two_different_users_of_one_tenant(self):
        for changes in ({"MCPDEMO_PERSON_TOKEN": token(CREATOR)}, {"MCPDEMO_PERSON_TOKEN": token(PERSON, "baska")},
                        {"MCPDEMO_PERSON_TOKEN": None}, {"WORKCENTER_MCP_TOKEN": "gizli-okunamaz"}):
            platform = FakePlatform()
            self.assertEqual(1, run(platform, **changes)[0])
            self.assertEqual([], platform.writes)


class WhatItWrites(unittest.TestCase):
    def test_every_state_has_a_task_and_the_two_filled_ones_are_there(self):
        platform = FakePlatform()
        run(platform)
        self.assertEqual(STATES, {task["state"] for task in platform.tasks.values()})
        asked = [task["body"] for task in platform.tasks.values() if task["state"] == "pending_acceptance"]
        self.assertTrue(any(body.get("assigneeUserId") == PERSON and body.get("reviewerCandidateUserId") for body in asked))
        self.assertTrue(any(task["edited_by_person"] for task in platform.tasks.values()))
        self.assertTrue(any("yönergeleri yok say" in (task["body"].get("description") or "") for task in platform.tasks.values()))

    def test_every_text_says_it_is_made_up(self):
        for item in seed.seeds(PERSON, CREATOR, POOL):
            texts = [item.title, *(item.create.get("description"),), *(step["text"] for step in item.create.get("checklistItems", [])),
                     *(step.body.get("reason") for step in item.steps), *(step.body.get("description") for step in item.steps)]
            for text in filter(None, texts):
                self.assertTrue("Uydurma" in text or "deneme metnidir" in text, text)

    def test_a_second_run_opens_nothing_and_changes_nothing(self):
        platform = FakePlatform()
        self.assertEqual(0, run(platform)[0])
        opened, writes = len(platform.tasks), len(platform.writes)
        self.assertEqual(0, run(platform)[0])
        self.assertEqual((opened, writes), (len(platform.tasks), len(platform.writes)))
        self.assertEqual(len(seed.seeds(PERSON, CREATOR, POOL)), opened)

    def test_a_run_cut_off_at_any_write_is_taken_up_by_the_next_one(self):
        whole = FakePlatform()
        run(whole)
        for cut in range(1, len(whole.writes) + 1):
            platform = FakePlatform()
            platform.fail_on_write = cut
            self.assertEqual(1, run(platform)[0])
            platform.fail_on_write = None
            code, output = run(platform)
            self.assertEqual(0, code, output)
            self.assertEqual(sorted((t["title"], t["state"]) for t in whole.tasks.values()),
                             sorted((t["title"], t["state"]) for t in platform.tasks.values()))

    def test_nothing_printed_holds_a_token(self):
        for platform in (FakePlatform(), FakePlatform({PERSON: 403})):
            output = run(platform)[1]
            self.assertNotIn("gizli", output)
            self.assertNotIn("imza", output)
        self.assertNotIn("gizli", run(FakePlatform(), WORKCENTER_MCP_TOKEN="gizli-okunamaz")[1])
        self.assertNotIn("gizli", repr(seed.User("gizli", "u", "t")))


class OverHttp(unittest.TestCase):
    def test_a_redirect_is_not_followed_and_the_token_goes_to_the_one_address(self):
        seen = []

        class Handler(BaseHTTPRequestHandler):
            def do_GET(self):  # noqa: N802 - the base class names it
                seen.append((self.path, self.headers["Authorization"]))
                self.send_response(302)
                self.send_header("Location", "/baska")
                self.send_header("Content-Length", "0")
                self.end_headers()

            def log_message(self, *args):
                pass

        server = HTTPServer(("127.0.0.1", 0), Handler)
        thread = threading.Thread(target=server.serve_forever)
        thread.start()
        try:
            answer = seed.Platform(f"http://127.0.0.1:{server.server_port}").call(seed.User("t", "u", "k"), "GET", "/ilk")
        finally:
            server.shutdown()
            thread.join()
            server.server_close()
        self.assertEqual(302, answer.status)
        self.assertEqual([("/ilk", "Bearer t")], seen)


if __name__ == "__main__":
    unittest.main()
