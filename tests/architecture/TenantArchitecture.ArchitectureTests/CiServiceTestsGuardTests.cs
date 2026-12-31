using System.Diagnostics;
using System.Text.RegularExpressions;

namespace TenantArchitecture.ArchitectureTests;

/*
 * THE GUARD — THE SERVICE TESTS RUN IN CI, AND A SKIPPED TEST IS RED (BL-577, 2026-10-09).
 *
 * WHY THIS FILE EXISTS. Until BL-577 CI (phase1-gates.yml) only BUILT the service solutions: about 11 000 Platform,
 * Auth and MDM tests never ran on Linux, and Linux-only behaviour (BL-570: the Auth operator commands' Unix secret
 * channel and lock) was never measured. .github/workflows/service-tests.yml runs them. This guard keeps that file
 * honest; it runs in phase1 (this project), on every push.
 *
 * WHAT IS CHECKED, all on the file's text (no YAML parser in this project; adding a package is a download):
 *   • every service test project of Platform / Auth / MDM is a matrix row — or is named in NotInThisJob with its
 *     reason. A project merged later (MDM Api, Auth ServiceClientRegistry) is red here until it gets its row.
 *     NotInThisJob is EMPTY since BL-590 (Eventing and the acceptance host got rows); the rule does not need it —
 *     it compares the projects on disk with the matrix — and it stays as the place for a future CT decision;
 *   • every matrix row's project exists;
 *   • every job has timeout-minutes; every `dotnet test` has --blame-hang-timeout and writes a TRX; the skipped=0
 *     step runs on that TRX with `if: always()`;
 *   • mongod is pinned (version, a 64-hex SHA-256 checked with sha256sum, ubuntu-22.04) and DITEN_TEST_MONGOD is set;
 *   • WP-CI-SERVICE-TESTS-03: a service test project that is NOT in its service's solution is never compiled by the
 *     phase1 gates (they build the solution) — phase1-gates.yml must build it on its own, and never `dotnet test` it;
 *   • BL-590: the job-local mongod for MDM and Eventing is a one-node replica set (--replSet, the bounded initiator,
 *     directConnection=true); RabbitMQ is pinned by tag AND digest, with a bounded readiness wait; Auth rows carry the
 *     owned-Mongo flag (takes effect with BL-570 FIX3);
 *   • triggers are pull_request + merge_group + push to main + workflow_dispatch (Control Tower decision; merge_group
 *     EES MQ-01), permissions are contents: read, no secret is read, and every action is one of the three allowed,
 *     pinned to a commit SHA.
 * And scripts/check_trx_no_skipped.py is run on fixture TRX files: 0 skipped → 0; a skipped test → 1 and its name;
 * no file → 1; malformed XML → 1; a file without results → 1.
 *
 * FIX1 (WP-CI-SERVICE-TESTS-03): EVERY file under .github/workflows — only the named ones may exist; each has exactly one
 * top-level `permissions: contents: read` and none below it; no pull_request_target / workflow_run / issue_comment; no
 * `secrets` outside comments; every action at its ONE commit in ActionPins (also a `uses:` value on the next line); no
 * continue-on-error, no job-level if:, no step-level if: on the test / gates / mongod install steps; the mongod variables
 * never overridden by an env: key; phase1's build lines (in run_phase1_gates.sh) match the out-of-solution projects both
 * ways; every live-broker test class runs in LiveRabbitMqCollection.
 *
 * FIX2 (CT decision — the regex race ends, no YAML package): the reading is FAIL-CLOSED. Only FULL-LINE comments are
 * dropped (Code); an inline `#` and what follows it is scanned like any text, so a false positive is red, never a pass.
 * Every search ignores case. Keys (permissions, uses, if, run, secrets, the mongod names, exclude, on) are counted
 * ANYWHERE — block or flow form, quoted or not — and any count other than the expected one is red. A run: block may
 * not neutralise a failure (`||`, `; true`, `|| :`, `exit 0`, `set +e`); the test and gates lines are exact; the gates
 * script starts with `set -euo pipefail`; every if: in a file is one of an expected list; no matrix exclude, no
 * --filter; the Release prerequisite steps (mdm-app, platform-bgjobs) are pinned; the skip allow-list caps each code.
 *
 * WP-CI-SERVICE-TESTS-04 (BL-604): EVERY test project under services/ (all services, Building Blocks included; pattern
 * *Tests.csproj, so ArchitectureTests / IntegrationTests count) is a matrix row or named in NotInThisJob with its reason —
 * the "not yet" list (Enterprise Strategy, HCM, MG Integration / Architecture, PPM). A row whose project is in NO
 * solution under services/ is compiled by phase1 (both ways, as before).
 *
 * EES MQ-01 (merge queue): every workflow that reports a required check listens to merge_group (types:
 * [checks_requested], no branch filter) — GitHub reports no check on a merge group otherwise and the queue cannot merge —
 * and each one that compares with a base takes the merge group's parent commit (merge_group.base_sha) on that event.
 *
 * EES CI-ISRAF-01: every workflow has one top-level concurrency block, exact text — a new commit on a pull request cancels
 * that pull request's older run; a push to main, a merge group, a manual run and any re-run are never cancelled and never
 * queued (a re-run of an old commit cannot cancel the newest commit's run).
 * agent-adapters runs on pull requests and on pushes to main only, like phase1-gates.
 *
 * ⚠ IT READS TEXT. A step assembled by a reusable workflow or a composite action evades it — none is allowed here.
 */
public class CiServiceTestsGuardTests
{
    private const string WorkflowPath = ".github/workflows/service-tests.yml";
    private const string ScriptPath = "scripts/check_trx_no_skipped.py";

    /// <summary>
    /// Service test projects NOT (yet) in the job — each a Control Tower decision, with its reason (WP-CI-SERVICE-TESTS-04,
    /// BL-604 measurement: B = red, its owner fixes it (XMC-001); C = the test infrastructure first). Removing a name
    /// without adding its row is red; a row gained removes the name (the two lists may not overlap).
    /// </summary>
    private static readonly Dictionary<string, string> NotInThisJob = new(StringComparer.Ordinal)
    {
        // Main sync (2026-10-11, PR #134 MVP-6): a project that arrived with origin/main and fails closed on a Mongo URI of
        // its own that no CI row provides; wiring it is its owner's change (XMC-001), not a merge resolution. (Platform's
        // CompositionGuard.Tests left this list: WP-PLATFORM-COMPOSITION-GUARD-OWNED-01, row platform-composition-guard;
        // SupplyChain left it: WP-LANE-MAIN-SYNC-05 / MVP-6 plan v9.9, row supplychain-tests. HCM's Application.Tests left
        // it 2026-11-06, owner 'Evet, düzelt': its repository test starts its own mongod, row hcm-app. Management
        // Governance's IntegrationTests left it the same day: DITEN_TEST_MONGOD, row mg-itest.)
        ["services/Diten.ManagementGovernanceService/tests/Diten.ManagementGovernanceService.ArchitectureTests/Diten.ManagementGovernanceService.ArchitectureTests.csproj"] =
            "B + C (MG, measured 2026-11-06 with the sibling builds in place): 2 of 103 red. (1) FrontendLocalTestClosure "
            + "expects the 09-01 provider-unavailable stub, which the 09-02 catalog replaced; (2) DWS isolation: AddDwsApplication "
            + "registers ProcessModeling's MediatR handlers. And C: four test files git-show commits 204ed1aa3 / 2d354a97b, "
            + "which are on no branch of main — CI's checkout cannot have them",
        ["services/Diten.PpmService/tests/Diten.PpmService.Tests/Diten.PpmService.Tests.csproj"] =
            "B (PPM): 5 red in CI (PR #343, 2026-11-02) — GateI tests read files at commits that exist only in local, unpushed "
            + "branches (feature/ppm/mod-0117-fu16-outbound-governance, feature/esbp/mod-0136-budgeting); green only on that machine",
        ["services/Diten.PpmService/tests/Diten.PpmService.IntegrationTests/Diten.PpmService.IntegrationTests.csproj"] =
            "B + C (PPM): 10 red, fixed /opt/homebrew/bin/mongod; and the PPM team's approval"
    };

    /// <summary>WP-CI-SERVICE-TESTS-04: every service and Building Blocks — the whole services/ tree.</summary>
    // Main sync (CI follow-up 3 review): the gateway's tests too (gateway/Diten.ApiGateway.Tests, a matrix row).
    private static readonly string[] ServiceTestRoots = ["services", "gateway"];

    [Fact]
    public void Every_service_test_project_is_a_matrix_row_or_named_with_its_reason()
    {
        var root = RepoRoot();
        var rows = MatrixProjects(Workflow());

        var missing = UnrunProjects(root, rows, NotInThisJob.Keys);
        Assert.True(missing.Length == 0,
            "Service test projects CI never runs — add a matrix row to " + WorkflowPath + ", or name it in NotInThisJob "
            + "with a Control Tower decision: " + string.Join(", ", missing));
        var gone = rows.Where(row => !File.Exists(Path.Combine(root, row))).ToArray();
        Assert.True(gone.Length == 0, "Matrix rows whose project does not exist: " + string.Join(", ", gone));
        Assert.Empty(rows.Intersect(NotInThisJob.Keys));
        Assert.True(rows.Count >= 19, $"only {rows.Count} matrix rows read — the guard is blind");
        var stale = NotInThisJob.Keys.Where(project => !File.Exists(Path.Combine(root, project))).ToArray();
        Assert.True(stale.Length == 0, "NotInThisJob names projects that do not exist: " + string.Join(", ", stale));
        Assert.All(NotInThisJob, entry => Assert.False(string.IsNullOrWhiteSpace(entry.Value), entry.Key));
    }

    // WP-CI-SERVICE-TESTS-03 (CT decision b): phase1 builds each service's solution and runs no service test. A test
    // project outside its solution (e3d3a7331 broke Platform.Eventing.Tests, unseen) must be built by its own phase1 step
    // — build only: its tests need a broker / an owned mongod and run in service-tests.yml.
    // FIX1: the build lines live in scripts/run_phase1_gates.sh (a local gates run = CI) and the rule is two-way — every
    // project outside its solution has exactly its build line, and a build line for a project that is IN its solution
    // (or gone) is red too, so moving a project into the solution means removing its line.
    [Fact]
    public void Every_service_test_project_outside_its_solution_is_built_by_phase1()
    {
        var root = RepoRoot();
        var gates = GatesText();
        // WP-CI-SERVICE-TESTS-04: "outside" = a matrix row's project that NO solution under services/ lists (Building
        // Blocks has none; Email.Tests is in Diten.Platform.sln, Secrets.Tests in none).
        var solutions = Directory.EnumerateFiles(Path.Combine(root, "services"), "*.sln", SearchOption.AllDirectories)
            .Select(File.ReadAllText).ToList();
        Assert.True(solutions.Count >= 3, $"only {solutions.Count} solutions found — the scan is blind");
        var outside = MatrixProjects(Workflow())
            .Where(project => !solutions.Any(solution => solution.Contains(Path.GetFileName(project), StringComparison.Ordinal)))
            .Order(StringComparer.Ordinal)
            .ToList();
        Assert.True(outside.Count >= 11, $"only {outside.Count} out-of-solution rows found — the scan is blind");

        var built = Regex.Matches(gates, @"(?m)^dotnet build ((?:services|gateway)/[^ ]+Tests\.csproj) -c Debug\s*$")
            .Select(match => match.Groups[1].Value).ToHashSet(StringComparer.Ordinal);
        var unbuilt = outside.Except(built).ToArray();
        var surplus = built.Except(outside).ToArray();
        Assert.True(unbuilt.Length == 0,
            "Service test projects outside their solution that phase1 never compiles — add a build line to "
            + "scripts/run_phase1_gates.sh: " + string.Join(", ", unbuilt));
        Assert.True(surplus.Length == 0,
            "Build lines in scripts/run_phase1_gates.sh for test projects that are in their solution (or gone) — remove: "
            + string.Join(", ", surplus));
        Assert.All(outside, project => Assert.DoesNotContain("dotnet test " + project, gates, StringComparison.Ordinal));
        var phase1 = WorkflowText("phase1-gates.yml");
        Assert.Contains("run: ./scripts/run_phase1_gates.sh", phase1, StringComparison.Ordinal);
    }

    // BL-590: the rule does not lean on the exclusion list. A tree with one more service test project than the matrix
    // names — the real matrix, an empty list — is red with exactly that project named. (A temporary tree: nothing is
    // added to, or removed from, the repository.)
    [Fact]
    public void A_new_service_test_project_without_a_matrix_row_is_named_even_with_an_empty_exclusion_list()
    {
        var root = Path.Combine(Path.GetTempPath(), "bl590-guard-" + Guid.NewGuid().ToString("N"));
        var rows = MatrixProjects(Workflow());
        const string ghost = "services/Diten.Platform/tests/Diten.Platform.Ghost.Tests/Diten.Platform.Ghost.Tests.csproj";
        try
        {
            foreach (var project in rows.Append(ghost))
            {
                var path = Path.Combine(root, project);
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                File.WriteAllText(path, "<Project />");
            }

            Assert.Equal(new[] { ghost }, UnrunProjects(root, rows, []));
            Assert.Empty(UnrunProjects(root, rows.Append(ghost).ToHashSet(StringComparer.Ordinal), []));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    // Main sync FIX1 (CT decision D, revised by BL-650): no row starts a job-local mongod INLINE in the workflow and
    // no step hands the tests a Mongo address — the three text checks below still bind service-tests.yml itself. A row
    // MAY start a job-local mongod, but only from a named script under scripts/test-env/ (planning-tests does, via
    // mod0188-ci-mongo.sh; supplychain-tests via supplychain-ci-mongo.sh), carrying its rationale beside the invocation — and the guard
    // pins that every such script the workflow runs exists in the tree, so a row cannot point tests at a server through
    // a script that is not here. Every service test still owns its mongod (DITEN_TEST_MONGOD): Platform's
    // PlatformTestMongo, MDM's MdmTestMongo (which ignores MDM_TEST_MONGO by design), Auth's owned replica set; a
    // returning address variable would point a test at a server it did not start (the shape BL-595 removed), so any of
    // them is red here, PLATFORM_COMPOSITION_GUARD_MONGO_URI included (WP-PLATFORM-COMPOSITION-GUARD-OWNED-01 FIX1).
    [Fact]
    public void A_job_local_mongod_starts_only_from_a_named_test_env_script_never_inline()
    {
        var code = Code(Workflow());
        foreach (var variable in new[] { "MONGO_TEST_URI", "MDM_TEST_MONGO", "Eventing__MongoDb__ConnectionString",
                     "MongoDbSettings__ConnectionString", "DITEN_PLATFORM_TEST_MONGO_URI", "PLATFORM_COMPOSITION_GUARD_MONGO_URI" })
            Assert.True(!Regex.IsMatch(code, $@"(?i)\b{variable}\b"), $"the workflow names {variable}: a test would be pointed at a server it did not start");
        Assert.True(!Regex.IsMatch(code, @"(?i)--replSet|--dbpath|mongo_rs_initiate"), "the workflow starts a job-local mongod inline; start it from a named scripts/test-env/ script instead");
        Assert.True(!Regex.IsMatch(code, @"(?i)\bmongodb://"), "the workflow carries a Mongo address");

        // BL-650: follow decision D into the script layer instead of stopping at the workflow text — every script the
        // workflow runs from scripts/test-env/ must exist in the tree.
        var root = RepoRoot();
        var referenced = Regex.Matches(code, @"scripts/test-env/[A-Za-z0-9._-]+\.sh")
            .Select(m => m.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
        foreach (var script in referenced)
            Assert.True(File.Exists(Path.Combine(root, script)), $"the workflow runs {script}, which is not in the tree");
    }

    // BL-590: RabbitMQ pinned by tag and digest, a bounded readiness wait with a named failure, no credential written.
    [Fact]
    public void RabbitMq_is_pinned_and_waited_for_and_writes_no_credential()
    {
        var workflow = Workflow();
        Assert.Matches(@"(?m)^  RABBITMQ_IMAGE: rabbitmq:\d+\.\d+\.\d+@sha256:[0-9a-f]{64}$", workflow);
        var step = Step(workflow, "Start RabbitMQ (Eventing)");
        Assert.Contains("if: matrix.suite == 'platform-eventing'", step, StringComparison.Ordinal);
        Assert.Contains("docker run -d --name rabbitmq --network host \"$RABBITMQ_IMAGE\"", step, StringComparison.Ordinal);
        Assert.Matches(@"for attempt in \$\(seq 1 \d+\)", step);
        // The 120 s budget is a real deadline (bash SECONDS), checked in the loop — an attempt count alone ran ~240 s.
        Assert.Contains("deadline=$((SECONDS + 120))", step, StringComparison.Ordinal);
        Assert.Contains("if [ \"$SECONDS\" -ge \"$deadline\" ]; then last=1; fi", step, StringComparison.Ordinal);
        Assert.Contains("RABBITMQ_NOT_READY", step, StringComparison.Ordinal);
        Assert.Contains("Eventing__RabbitMq__IntegrationTestsEnabled=true", step, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"(?i)(Username|Password|RABBITMQ_DEFAULT_)", step);
        // WP-CI-SERVICE-TESTS-05 (BL-646 item D): a CLI run as root before the server is up creates the Erlang cookie
        // as root and the broker dies with eacces (PR #144). Every CLI call runs as the cookie's owner, the TCP connect
        // comes before the first one, and no cookie value is written.
        var execs = Regex.Matches(step, @"docker exec\b[^\n]*");
        Assert.NotEmpty(execs);
        Assert.All(execs, e => Assert.StartsWith("docker exec -u rabbitmq rabbitmq ", e.Value, StringComparison.Ordinal));
        Assert.True(step.IndexOf("/dev/tcp/", StringComparison.Ordinal) is var tcp && tcp >= 0 && tcp < execs[0].Index,
            "the TCP connect must short-circuit before the first CLI call");
        Assert.DoesNotMatch(@"(?i)ERLANG_COOKIE", step);
    }

    // BL-590 item 4: Auth rows carry the owned-Mongo flag (BL-570 FIX3 makes it bite; today it is harmless).
    // Owner decision 2026-11-02: branch protection requires one name, so one job turns both suite jobs into it. Exact,
    // because one word ("skipped" accepted, a missing need, no if: always()) would let a red or unrun suite pass.
    [Fact]
    public void One_result_job_is_green_only_when_both_suite_jobs_succeeded()
    {
        var jobs = Jobs(Code(Workflow()));
        Assert.Equal(["service-tests", "service-tests-macos", ResultJob], jobs.Select(job => job.Name));
        Assert.Equal(
            "  service-tests-result:\n"
            + "    name: service-tests result\n"
            + "    if: always()\n"
            + "    needs: [service-tests, service-tests-macos]\n"
            + "    runs-on: ubuntu-22.04\n"
            + "    timeout-minutes: 5\n"
            + "    steps:\n"
            + "      - name: Every suite passed\n"
            + "        env:\n"
            + "          LINUX: ${{ needs.service-tests.result }}\n"
            + "          MACOS: ${{ needs.service-tests-macos.result }}\n"
            + "        run: |\n"
            + "          echo \"linux: $LINUX, macos: $MACOS\"\n"
            + "          case \"$LINUX/$MACOS\" in\n"
            + "            success/success) echo \"Bütün test takımları geçti.\" ;;\n"
            + "            *) echo \"En az bir test takımı geçmedi: success dışındaki her sonuç kırmızıdır.\"; exit 1 ;;\n"
            + "          esac\n",
            jobs.Single(job => job.Name == ResultJob).Body);
    }

    [Fact]
    public void Auth_rows_require_an_owned_mongo()
    {
        // CT-CI-MACOS-01: in EVERY job (both run an auth- row), not only the first one Step() would find.
        foreach (var (_, body) in SuiteJobs(Code(Workflow())))
        {
            var step = Step(body, "Owned Mongo is required (Auth)");
            Assert.Contains("if: startsWith(matrix.suite, 'auth-')", step, StringComparison.Ordinal);
            Assert.Contains("echo \"DITEN_REQUIRE_OWNED_MONGO=1\" >> \"$GITHUB_ENV\"", step, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Every_job_has_a_timeout_and_every_test_run_a_hang_timeout_and_a_result_file()
    {
        var workflow = Workflow();
        var jobs = Jobs(workflow);
        Assert.NotEmpty(jobs);
        foreach (var (name, body) in jobs)
            Assert.True(Regex.IsMatch(body, @"^    timeout-minutes: *[1-9]\d*\s*$", RegexOptions.Multiline),
                $"job '{name}' has no timeout-minutes — a hung job holds a runner for six hours");

        // A command continued with "\" is one command; a comment that mentions dotnet test is not one.
        var testRuns = Regex.Matches(workflow.Replace("\\\n", " "), @"(?m)^ *dotnet test\b.*$")
            .Select(match => match.Value).ToArray();
        Assert.NotEmpty(testRuns);
        Assert.All(testRuns, run =>
        {
            Assert.Matches(@"--blame-hang-timeout \d+m", run);
            Assert.Contains("--logger \"trx;", run, StringComparison.Ordinal);
        });
        // FIX1: the check runs with the job's suite, so only that suite's allow-list codes can pass.
        // Hardening: the whole step, exact — ` | cat` (no pipefail in the default bash -e) would turn its red green.
        // CT-CI-MACOS-01: in EVERY suite job, exact.
        foreach (var (_, body) in SuiteJobs(workflow))
            Assert.Equal(
                "- name: Skipped = 0\n        if: always()\n"
                + "        run: python3 scripts/check_trx_no_skipped.py --suite \"$SUITE\" \"$RUNNER_TEMP/test-results/$SUITE.trx\"\n",
                Step(Code(body), "Skipped = 0"));
        // …and phase1 runs the allow-list's own tests (scripts/tests) on every push.
        Assert.Matches(@"(?m)^python3 -m unittest discover -s scripts/tests -p 'test_\*\.py'$", GatesText());
    }

    [Fact]
    public void Mongod_is_pinned_by_version_and_digest_and_the_tests_are_told_where_it_is()
    {
        var workflow = Workflow();
        Assert.Matches(@"(?m)^  MONGODB_VERSION: ""7\.0\.\d+""$", workflow);
        Assert.Matches(@"(?m)^  MONGODB_SHA256: [0-9a-f]{64}$", workflow);
        Assert.Contains("| sha256sum --check --strict", workflow, StringComparison.Ordinal);
        Assert.Matches(@"(?m)^    runs-on: ubuntu-22\.04$", workflow);
        Assert.Matches(@"echo ""DITEN_TEST_MONGOD=\$bin/mongod"" >> ""\$GITHUB_ENV""", workflow);
    }

    [Fact]
    public void Triggers_permissions_and_actions_are_the_decided_ones()
    {
        var workflow = Workflow();
        Assert.Equal(["pull_request", "merge_group", "push", "workflow_dispatch"], Triggers(Code(workflow)));
        Assert.Matches(@"(?m)^on:\n  pull_request:\n  merge_group:\n    types: \[checks_requested\]\n  push:\n    branches: \[main\]\n  workflow_dispatch:\n", Code(workflow));
        AssertReadOnlyAndPinned(workflow);
    }

    // WP-CI-SERVICE-TESTS-03 (CT decision): phase1-gates.yml keeps its own triggers, but the same rule — a read-only
    // token, no secret, every action one of the allowed ones pinned to a commit SHA, not a tag.
    [Fact]
    public void Phase1_has_a_read_only_token_and_every_action_pinned_to_a_commit()
    {
        AssertReadOnlyAndPinned(WorkflowText("phase1-gates.yml"));
    }

    /// <summary>
    /// A secret or token reference, any case: `secrets` as a context (`${{ secrets.X }}`, `secrets['X']`, `secrets: inherit`,
    /// `toJSON(secrets)`) — not a path segment or a suite name (`Security.Secrets.Tests`, `bb-secrets`; WP-CI-SERVICE-TESTS-04
    /// rows), so a word preceded by a letter, `.`, `/` or `-` is not one; `github.token`, `github_token`, `github['token']`,
    /// and any `toJSON(` (it can dump a whole context).
    /// </summary>
    private const string SecretReference = @"(?i)(?<![\w./-])secrets\b|\bgithub[._]token\b|\bgithub\s*\[|\btoJSON\s*\(";

    [Theory]
    [InlineData("TOKEN: \"#${{ secrets.X }}\"", true)]
    [InlineData("TOKEN: ${{ SECRETS.X }}", true)]
    [InlineData("TOKEN: ${{secrets.X}}", true)]
    [InlineData("secrets: inherit", true)]
    [InlineData("X: ${{ toJSON(secrets) }}", true)]
    [InlineData("T: ${{ Secrets['X'] }}", true)]
    [InlineData("T: ${{ github['token'] }}", true)]
    [InlineData("T: ${{ github.token }}", true)]
    [InlineData("- suite: bb-secrets", false)]
    [InlineData("project: services/Diten.Building.Blocks/Diten.BuildingBlocks.Security.Secrets.Tests/x.csproj", false)]
    public void A_secret_reference_is_recognised_and_a_project_name_is_not(string line, bool reference)
    {
        Assert.Equal(reference, Regex.IsMatch(line, SecretReference));
    }

    private static void AssertReadOnlyAndPinned(string workflow, string? name = null)
    {
        var code = WithoutTokenGrant(Code(workflow), name);
        AssertOneReadOnlyToken(code, name);
        Assert.DoesNotMatch(SecretReference, code);

        var uses = Uses(workflow);
        Assert.NotEmpty(uses);
        Assert.All(uses, action =>
        {
            var at = action.IndexOf('@');
            Assert.True(at > 0 && ActionPins.TryGetValue(action[..at], out var pin) && action[(at + 1)..] == pin,
                $"'{action}' is not an allowed action at its one recorded commit");
        });
    }

    // ------------------------------------------------------------------------------------- every workflow (FIX1)

    /// <summary>
    /// FIX1 (CT decision): the ONE commit each allowed action runs at — both workflows, the same entry. A tag, a typo, a
    /// commit from a fork network or 40 zeros is red; upgrading an action is a deliberate edit of this table (with the
    /// tag ↔ SHA measured by `git ls-remote`). Dependabot is not used (owner's decision): pins are raised by hand.
    /// </summary>
    private static readonly Dictionary<string, string> ActionPins = new(StringComparer.Ordinal)
    {
        ["actions/checkout"] = "11d5960a326750d5838078e36cf38b85af677262",       // v4.4.0
        ["actions/setup-dotnet"] = "67a3573c9a986a3f9c594539f4ab511d57bb3ce9",   // v4.3.1
        // MOD-0010-FU01 DL-2 (AC-12): signs the release package — measured `git ls-remote …/actions/attest-build-provenance`.
        ["actions/attest-build-provenance"] = "4d101475d8b20a2381f78447822ac1eab6504dd8", // v4.2.2
        ["actions/upload-artifact"] = "ea165f8d65b6e75b540449e92b4886f43607fa02", // v4.6.2
        // JS-CI-01 (owner 2026-11-05): web-js-tests.yml's Node — measured `git ls-remote …/actions/setup-node refs/tags/v4.4.0`.
        ["actions/setup-node"] = "49933ea5288caeca8642d1e84afbd3f7d6820020"       // v4.4.0
    };

    /// <summary>The workflow files the repository is allowed to hold — a new one is added here on purpose, with review.</summary>
    // İ5-A (owner-approved 2026-10-14): agent-adapters.yml checks the generated tool adapters against .antigravity/.
    // S-91 (owner-approved 2026-10-29): approvals-append-only.yml runs the approval history check on pull requests.
    // MOD-0286 DL-3 (owner 'ci-kur'): ui-compliance.yml checks the changed pages against the UI compliance checklist.
    // JS-CI-01 (owner 'Evet, başla' 2026-11-05): web-js-tests.yml runs the front end's Vitest tests (not required at first).
    // EES 2.13 (owner 'Evet, başla' 2026-11-09): ci-selection-shadow.yml records which service-test suites a changed-paths rule would select (shadow mode, not required).
    // EES 2.7 (owner 'Evet, hazırla' 2026-11-11): added-lines-scan.yml warns about secrets, home paths and e-mails on lines a PR adds (warning only, never fails).
    // MOD-0010-FU01 DL-1 (AC-68): release-tool-tests.yml runs the live release tool's tests on Windows PowerShell 5.1.
    // MOD-0010-FU01 DL-2 (AC-12): release-package.yml builds, packages and signs a green main commit; it releases nothing.
    private static readonly string[] NamedWorkflows =
        ["added-lines-scan.yml", "agent-adapters.yml", "approvals-append-only.yml", "ci-selection-shadow.yml", "phase1-gates.yml",
         "release-package.yml", "release-tool-tests.yml", "service-tests.yml", "ui-compliance.yml", "web-js-tests.yml"];

    [Fact]
    public void Only_the_named_workflow_files_exist()
    {
        var present = Directory.EnumerateFiles(Path.Combine(RepoRoot(), ".github", "workflows"))
            .Where(path => path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase))
            .Select(Path.GetFileName)
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.True(present.SequenceEqual(NamedWorkflows.Order(StringComparer.Ordinal)),
            "Workflow files outside the guard's named list (add it to NamedWorkflows, with its rules): "
            + string.Join(", ", present.Except(NamedWorkflows)) + " / missing: " + string.Join(", ", NamedWorkflows.Except(present!)));
    }

    // One top-level read-only token per file and none below it: a job or step `permissions:` (write-all, contents:
    // write) would otherwise widen the token past the rule.
    [Fact]
    public void Every_workflow_has_one_read_only_token_and_no_job_or_step_permissions()
    {
        foreach (var name in NamedWorkflows)
        {
            var code = Code(WorkflowText(name));
            Assert.True(KeyCount(code, "permissions") == 1, $"{name}: {KeyCount(code, "permissions")} permissions keys (block or flow, any case)");
            AssertOneReadOnlyToken(code, name);
        }
    }

    // Triggers that run with the base repository's token on code from a fork or a comment are not used.
    [Fact]
    public void No_workflow_uses_a_privileged_trigger_or_reads_a_secret()
    {
        foreach (var name in NamedWorkflows)
        {
            var code = Code(WorkflowText(name));
            Assert.True(!Regex.IsMatch(code, @"(?i)\b(pull_request_target|workflow_run|issue_comment)\b"), $"{name}: privileged trigger");
            Assert.True(!Regex.IsMatch(WithoutTokenGrant(code, name), SecretReference), $"{name}: reads a secret");
            Assert.True(KeyCount(code, "on") == 1, $"{name}: {KeyCount(code, "on")} on: keys");
        }
    }

    [Fact]
    public void Phase1_triggers_are_push_pull_request_and_merge_group()
    {
        Assert.Equal(["push", "pull_request", "merge_group"], Triggers(Code(WorkflowText("phase1-gates.yml"))));
    }

    /// <summary>
    /// EES CI-ISRAF-01: the one concurrency block every workflow carries. On a pull request the group is the workflow and
    /// the pull request number, and an older run is cancelled; on any other event the group ends in the run id, so it is
    /// unique — never cancelled, and never left pending behind another run (a shared group would replace a pending run).
    /// A re-run (github.run_attempt is the string '1' only on the first attempt) also ends in the run id: re-running an
    /// older commit's run must not join the pull request's group, or it would cancel the newest commit's run — while that
    /// run is still pending, before its jobs exist, which leaves the head commit with no required check at all (Codex
    /// round 1). Only first attempts, one per new commit, cancel each other.
    /// </summary>
    private const string ConcurrencyBlock =
        "concurrency:\n"
        + "  group: ${{ github.workflow }}-${{ github.event_name }}-${{ github.event.pull_request.number }}-${{ github.event_name != 'pull_request' && github.run_id }}-${{ github.run_attempt != '1' && github.run_id }}\n"
        + "  cancel-in-progress: ${{ github.event_name == 'pull_request' }}\n";

    // A job-level concurrency:, a group without the run id or `cancel-in-progress: true` would cancel (or hold back) the
    // main and merge-queue runs that branch protection and the merge queue wait for; a group without the run_attempt part
    // lets a re-run of an old commit cancel the newest one — so the text is exact, once, top level.
    [Fact]
    public void Every_workflow_cancels_only_a_superseded_pull_request_run()
    {
        foreach (var name in NamedWorkflows)
        {
            var code = Code(WorkflowText(name));
            foreach (var key in new[] { "concurrency", "group", "cancel-in-progress" })
                Assert.True(KeyCount(code, key) == 1, $"{name}: {KeyCount(code, key)} '{key}' keys, expected 1");
            Assert.True(Regex.Matches(code, "(?m)^" + Regex.Escape(ConcurrencyBlock) + "(?![ \\t])").Count == 1,
                $"{name}: the top-level concurrency block is not exactly:\n{ConcurrencyBlock}");
        }
    }

    // EES CI-ISRAF-01: agent-adapters checked every pushed branch AND its pull request — the same two jobs twice (14 days to
    // 2026-11-12: 49 branch-push runs). Like phase1-gates (owner decision 2026-11-02): pull requests and main only.
    [Fact]
    public void Agent_adapters_runs_on_pull_requests_and_pushes_to_main_only()
    {
        var code = Code(WorkflowText("agent-adapters.yml"));
        Assert.Equal(["push", "pull_request"], Triggers(code));
        Assert.True(KeyCount(code, "branches") == 1, $"agent-adapters.yml: {KeyCount(code, "branches")} branches keys, expected 1");
        // The whole push block: branches [main] and the paths list, nothing else (no tags:, no branches-ignore:).
        Assert.Single(Regex.Matches(code, @"(?m)^on:\n  push:\n    branches: \[main\]\n    paths:\n(?:      - ""[^""\n]+""\n)+  pull_request:\n"));
    }

    /// <summary>
    /// EES MQ-01 (merge queue): the workflows whose checks branch protection requires (web-js-tests: may require) and their
    /// exact triggers. A required check whose workflow does not listen to merge_group is never reported on the merge
    /// group, and the queue waits until its timeout removes the pull request (GitHub, "Managing a merge queue").
    /// </summary>
    private static readonly Dictionary<string, string[]> MergeQueueWorkflows = new(StringComparer.Ordinal)
    {
        ["phase1-gates.yml"] = ["push", "pull_request", "merge_group"],
        ["service-tests.yml"] = ["pull_request", "merge_group", "push", "workflow_dispatch"],
        ["ui-compliance.yml"] = ["pull_request", "merge_group"],
        ["web-js-tests.yml"] = ["pull_request", "merge_group", "push"],
        ["approvals-append-only.yml"] = ["pull_request", "merge_group", "push"]
    };

    [Fact]
    public void Every_required_check_runs_on_the_merge_queue_and_compares_with_the_group_parent()
    {
        foreach (var (name, triggers) in MergeQueueWorkflows)
        {
            var code = Code(WorkflowText(name));
            Assert.Equal(triggers, Triggers(code));
            // One merge_group key whose block is exactly its one activity type: a branches / paths filter could leave a
            // group without the run, and its required check would never report.
            Assert.True(KeyCount(code, "merge_group") == 1, $"{name}: {KeyCount(code, "merge_group")} merge_group keys, expected 1");
            Assert.Single(Regex.Matches(code, @"(?m)^  merge_group:\n    types: \[checks_requested\]\n(?!    )"));
        }

        // The base of a merge_group run is the group's parent commit — the pull_request payload is empty there.
        Assert.Contains("      - name: Run Phase 1 Gates\n        env:\n          MERGE_GROUP_BASE_SHA: ${{ github.event.merge_group.base_sha }}\n"
                        + "        run: ./scripts/run_phase1_gates.sh\n", Code(WorkflowText("phase1-gates.yml")), StringComparison.Ordinal);
        var gates = GatesText();
        // Blind pre-check 5: on merge_group the parent is the base whatever GITHUB_BASE_REF holds (no `-z` condition).
        Assert.Single(Regex.Matches(gates, @"(?m)^if \[ ""\$\{GITHUB_EVENT_NAME:-\}"" = ""merge_group"" \]; then$"));
        Assert.Single(Regex.Matches(gates, @"(?m)^  GITHUB_BASE_REF=""\$merge_group_base""$"));
        // Blind review B3: no other assignment of GITHUB_BASE_REF anywhere in the script (an empty one would make the
        // base steps skip green on a merge_group run).
        Assert.Single(Regex.Matches(gates, @"(?m)^\s*(?:export\s+)?GITHUB_BASE_REF="));
        Assert.True(gates.IndexOf("GITHUB_BASE_REF=\"$merge_group_base\"", StringComparison.Ordinal)
                    < gates.IndexOf("\ncheck_audit_ledger_growth\n", StringComparison.Ordinal), "the merge_group base is set after the first base step");

        var ui = Code(WorkflowText("ui-compliance.yml"));
        Assert.Contains("          GROUP_BASE_SHA: ${{ github.event.merge_group.base_sha }}\n", ui, StringComparison.Ordinal);
        Assert.Contains("          if [ \"$GITHUB_EVENT_NAME\" = \"merge_group\" ]; then base=\"$GROUP_BASE_SHA\"; fi\n"
                        + "          if python3 scripts/uic_changed_pages.py --base \"$base\" > uic-selector-stdout.txt; then code=0; else code=$?; fi\n",
            ui, StringComparison.Ordinal);

        var approvals = Code(WorkflowText("approvals-append-only.yml"));
        Assert.Contains("          GROUP_BASE_SHA: ${{ github.event.merge_group.base_sha }}\n", approvals, StringComparison.Ordinal);
        Assert.Contains(
            "          if [ \"$GITHUB_EVENT_NAME\" = \"pull_request\" ]; then\n"
            + "            python3 scripts/pack_approval.py history --ref HEAD --base \"$BASE_SHA\"\n"
            + "          elif [ \"$GITHUB_EVENT_NAME\" = \"merge_group\" ]; then\n"
            + "            python3 scripts/pack_approval.py history --ref HEAD --base \"$GROUP_BASE_SHA\"\n"
            + "          elif [ \"$GITHUB_EVENT_NAME\" = \"push\" ]; then\n"
            + "            python3 scripts/pack_approval.py ci-main \"$BEFORE_SHA\" HEAD\n"
            + "          else\n"
            + "            echo \"beklenmeyen olay: $GITHUB_EVENT_NAME\"\n"
            + "            exit 1\n"
            + "          fi\n", approvals, StringComparison.Ordinal);
    }

    // MOD-0010-FU01 DL-1 (AC-68): the release tool's own workflow — its exact triggers and its one exact test step, on
    // Windows, through Windows PowerShell 5.1 (the server's version; the runner's default shell is another one).
    [Fact]
    public void The_release_tool_tests_run_whole_on_windows_powershell()
    {
        var code = Code(WorkflowText("release-tool-tests.yml"));
        Assert.Equal(["pull_request", "merge_group", "push"], Triggers(code));
        Assert.Equal(1, KeyCount(code, "runs-on"));
        Assert.Single(Regex.Matches(code, @"(?m)^    runs-on: windows-2022$"));
        // The owner's condition of 2026-12-29: the note check warns only, for now. Making it stop is an edit of this line.
        Assert.Equal(
            "- name: Release note check (warning only)\n"
            + "        run: powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/release/Test-ReleaseNotes.ps1 -WarnOnly\n",
            Step(code, "Release note check (warning only)"));
        Assert.Equal(
            "- name: Release tool tests (Windows PowerShell 5.1)\n"
            + "        run: powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/release/tests/Run-Tests.ps1\n",
            Step(code, "Release tool tests (Windows PowerShell 5.1)"));
        // The real mongod and Mongo tools: version and digest pinned, both variables set by this one step, never overridden.
        Assert.Matches(@"(?m)^  MONGODB_VERSION: ""7\.0\.\d+""\n  MONGODB_SHA256: [0-9a-f]{64}\n  MONGO_TOOLS_VERSION: ""100\.\d+\.\d+""\n  MONGO_TOOLS_SHA256: [0-9a-f]{64}$", code);
        foreach (var variable in new[] { "DITEN_TEST_MONGOD", "DITEN_TEST_MONGO_TOOLS", "GITHUB_ACTIONS" }) Assert.Equal(0, KeyCount(code, variable));
        Assert.Equal(
            "- name: Install mongod and the Mongo tools (pinned versions and digests)\n"
            + "        run: |\n"
            + "          $ErrorActionPreference = 'Stop'\n"
            + "          foreach ($item in @(@(\"windows/mongodb-windows-x86_64-$env:MONGODB_VERSION.zip\", $env:MONGODB_SHA256), @(\"tools/db/mongodb-database-tools-windows-x86_64-$env:MONGO_TOOLS_VERSION.zip\", $env:MONGO_TOOLS_SHA256))) {\n"
            + "            $zip = Join-Path $env:RUNNER_TEMP (Split-Path $item[0] -Leaf)\n"
            + "            Invoke-WebRequest -Uri \"https://fastdl.mongodb.org/$($item[0])\" -OutFile $zip -MaximumRetryCount 3 -RetryIntervalSec 5\n"
            + "            if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $item[1]) { throw \"digest mismatch: $($item[0])\" }\n"
            + "            Expand-Archive -LiteralPath $zip -DestinationPath \"$env:RUNNER_TEMP/mongo\"\n"
            + "          }\n"
            + "          \"DITEN_TEST_MONGOD=$((Get-ChildItem \"$env:RUNNER_TEMP/mongo\" -Recurse -Filter mongod.exe).FullName)\" >> $env:GITHUB_ENV\n"
            + "          \"DITEN_TEST_MONGO_TOOLS=$((Get-ChildItem \"$env:RUNNER_TEMP/mongo\" -Recurse -Filter mongodump.exe).DirectoryName)\" >> $env:GITHUB_ENV\n",
            Step(code, "Install mongod and the Mongo tools (pinned versions and digests)").TrimEnd('\n') + "\n");
        // On GitHub a skipped test is a red run.
        Assert.Contains("if ($env:GITHUB_ACTIONS -and $skipped.Count -gt 0) {", Text(Path.Combine("scripts", "release", "tests", "Run-Tests.ps1")), StringComparison.Ordinal);
    }

    // MOD-0010-FU01 DL-2 (AC-12): the signing workflow has no pull_request trigger (a fork's code never gets its token), one
    // job, and the token only in the step that asks for the check results — before anything is built.
    [Fact]
    public void The_release_package_workflow_signs_only_what_it_selected_on_main()
    {
        var code = Code(WorkflowText("release-package.yml"));
        Assert.Equal(["workflow_dispatch", "schedule"], Triggers(code));
        Assert.Equal(1, KeyCount(code, "runs-on"));
        Assert.Equal(
            "- name: Check out the newest green commit\n        env:\n          GH_TOKEN: ${{ github.token }}\n"
            + "        run: powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/release/Select-ReleaseCommit.ps1\n",
            Step(code, "Check out the newest green commit").TrimEnd('\n') + "\n");
        Assert.True(code.IndexOf("Select-ReleaseCommit.ps1", StringComparison.Ordinal) < code.IndexOf("New-ReleasePackage.ps1", StringComparison.Ordinal));
        Assert.Contains("          subject-path: ${{ runner.temp }}/yayin/yayin-paketi.zip\n", Step(code, "Sign") + "\n", StringComparison.Ordinal);
    }

    // MOD-0010-FU01 DL-1 (AC-68): what decides a live release changes only with a code-owner review — by the same owners
    // as the workflows themselves.
    [Theory]
    [InlineData("/scripts/release/")]
    [InlineData("/execution/release/yayin-notlari/")]
    [InlineData("/tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs")]
    public void The_release_tool_its_notes_and_this_guard_need_a_code_owner_review(string path)
    {
        var rows = Text(Path.Combine(".github", "CODEOWNERS")).Split('\n').Where(line => !line.StartsWith('#'))
            .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Where(row => row.Length > 0).ToArray();
        var workflows = Assert.Single(rows, row => row[0] == "/.github/workflows/");
        var owned = Assert.Single(rows, row => row[0] == path);
        Assert.Equal(workflows[1..], owned[1..]);
        // The last matching row wins: a later, wider row would take the review away.
        Assert.DoesNotContain(rows.Skip(Array.IndexOf(rows, owned) + 1), row => row[0].TrimEnd('*').Length < path.Length && path.StartsWith(row[0].TrimEnd('*'), StringComparison.Ordinal));
    }

    [Fact]
    public void Every_action_in_every_workflow_is_at_its_one_recorded_commit()
    {
        foreach (var name in NamedWorkflows) AssertReadOnlyAndPinned(WorkflowText(name), name);
        Assert.Equal(ActionPins.Keys.Order(StringComparer.Ordinal),
            NamedWorkflows.SelectMany(name => Uses(WorkflowText(name))).Select(action => action[..action.IndexOf('@')])
                .Distinct().Order(StringComparer.Ordinal));
    }

    // A red test step must stay red: no continue-on-error anywhere, no job-level `if:`, and EVERY `if:` in a file is one of
    // its expected conditions, in order (FIX2) — the test / gates / mongod-install steps have none. No run: block may
    // neutralise a failure; the test and gates commands are exact; the gates script fails fast; no matrix exclude and no
    // --filter (a row or a test cannot be dropped quietly).
    private static readonly Dictionary<string, string[]> ExpectedIfs = new(StringComparer.Ordinal)
    {
        ["agent-adapters.yml"] = [],
        ["approvals-append-only.yml"] = [],
        // EES 2.13: none — the selection and its upload run unconditionally.
        ["ci-selection-shadow.yml"] = [],
        // EES 2.7: none — the scan runs unconditionally and always exits 0.
        ["added-lines-scan.yml"] = [],
        // MOD-0010-FU01: none — the tests run unconditionally.
        ["release-package.yml"] = [],
        ["release-tool-tests.yml"] = [],
        ["phase1-gates.yml"] = [],
        ["ui-compliance.yml"] = ["always()"],
        // JS-CI-01: the report upload only — the test step has none.
        ["web-js-tests.yml"] = ["always()"],
        ["service-tests.yml"] =
        [
            "matrix.suite == 'mdm-app'",
            "matrix.suite == 'platform-bgjobs'",
            "matrix.suite == 'platform-eventing' || matrix.suite == 'planning-tests'",
            // WP-LANE-MAIN-SYNC-02 M1 (owner decision 2026-10-14): Prism for the Inventory row.
            "matrix.suite == 'inventory-tests'",
            "startsWith(matrix.suite, 'auth-')",
            "matrix.suite == 'planning-tests'",
            // MVP-6 plan v9.9: the SupplyChain row's owned replica set, started and stopped like Planning's.
            "matrix.suite == 'supplychain-tests'",
            "always()",
            "always() && matrix.suite == 'planning-tests'",
            "always() && matrix.suite == 'supplychain-tests'",
            "always()",
            // CT-CI-MACOS-01: the macOS job (the Auth acceptance host) — its owned-Mongo flag, its skip check, its upload.
            "startsWith(matrix.suite, 'auth-')",
            "always()",
            "always()",
            // Owner decision 2026-11-02: the result job (job level, the only one).
            "always()"
        ]
    };

    /// <summary>Hardening: the $GITHUB_ENV writes each file makes (measured; a new one is a deliberate edit here).</summary>
    private static readonly Dictionary<string, int> ExpectedGithubEnvWrites = new(StringComparer.Ordinal)
    {
        ["agent-adapters.yml"] = 0,
        ["approvals-append-only.yml"] = 0,
        ["ci-selection-shadow.yml"] = 0,
        ["added-lines-scan.yml"] = 0,
        ["phase1-gates.yml"] = 0,
        ["release-package.yml"] = 0,
        // The install step's two lines, pinned whole by The_release_tool_tests_run_whole_on_windows_powershell.
        ["release-tool-tests.yml"] = 2,
        ["ui-compliance.yml"] = 0,
        ["web-js-tests.yml"] = 0,
        // WP-CI-SERVICE-TESTS-05: 6 → 7 — the install step's DITEN_FU02_MONGOD_PATH line (BL-646 item 1), pinned below by
        // The_audit_outbox_mongod_variable_is_set_by_the_install_step_only.
        // CT-CI-MACOS-01: 7 → 10 — the macOS job's install step (DITEN_TEST_MONGOD, DITEN_ITEST_MONGOD_BIN_DIR) and its
        // owned-Mongo flag, pinned below by The_mongod_variables_are_set_by_the_install_step_and_never_overridden and
        // The_acceptance_host_runs_whole_on_macos_with_its_pinned_mongod_and_dotnet_path.
        ["service-tests.yml"] = 13
    };

    [Fact]
    public void Nothing_can_turn_a_red_test_or_build_green()
    {
        foreach (var name in NamedWorkflows)
        {
            var code = Code(WorkflowText(name));
            Assert.True(!Regex.IsMatch(code, @"(?i)\bcontinue-on-error\b"), $"{name}: continue-on-error");
            // The one exception: the result job runs always(), or a red suite would skip it and a skipped check counts
            // as passed. Its exact text is pinned by One_result_job_is_green_only_when_both_suite_jobs_succeeded.
            var jobLevel = name == "service-tests.yml"
                ? string.Concat(Jobs(code).Where(job => job.Name != ResultJob).Select(job => job.Body))
                : code;
            Assert.True(!Regex.IsMatch(jobLevel, @"(?im)^    [""']?if[""']?[ \t]*:"), $"{name}: a job-level if:");
            Assert.Equal(ExpectedIfs[name], KeyValues(code, "if"));
            Assert.True(KeyCount(code, "exclude") == 0, $"{name}: a matrix exclude:");
            Assert.True(!Regex.IsMatch(code, @"(?i)--filter\b"), $"{name}: dotnet test --filter");

            var runs = RunBlocks(code);
            Assert.True(runs.Count == KeyCount(code, "run"), $"{name}: {KeyCount(code, "run")} run: keys but {runs.Count} blocks read");
            // Hardening: the ban applies to the WHOLE text (a `run: | # x`, `|2`, `&a |`, `!!str |` or a plain multi-line
            // scalar no longer escapes a run-value reader), except the if: lines — the one legitimate `||` is in an if:.
            var lines = code.Split('\n').Where(line => !Regex.IsMatch(line, @"(?i)^\s*(?:-\s*)?[""']?if[""']?[ \t]*:")).ToArray();
            foreach (var line in lines)
            {
                var neutraliser = Regex.Match(line, @"(?i)\|\||;\s*true\b|\bexit\s+0\b|\bset\s+\+|\btrap\b");
                Assert.True(!neutraliser.Success, $"{name}: a line can turn a failure green ('{neutraliser.Value}'): {line}");
            }
            // Hardening: no shell override (`defaults.run.shell: true {0}` ends every run: with 0), no PATH injection.
            Assert.True(KeyCount(code, "shell") == 0 && KeyCount(code, "defaults") == 0, $"{name}: shell: / defaults:");
            Assert.True(!Regex.IsMatch(code, @"(?i)GITHUB_PATH"), $"{name}: writes GITHUB_PATH");
            Assert.True(Regex.Matches(code, @"(?i)GITHUB_ENV").Count == ExpectedGithubEnvWrites[name],
                $"{name}: {Regex.Matches(code, @"(?i)GITHUB_ENV").Count} GITHUB_ENV writes, expected {ExpectedGithubEnvWrites[name]}");
            // Hardening (cheap, fail-closed): no YAML node properties (&anchor, *alias, !tag), no `? key`, no hex escapes.
            var property = Regex.Match(code, @"(?m)(?:^[ \t]*-|:)[ \t]+[&*!]|^[ \t]*\?[ \t]|\\[xuU][0-9A-Fa-f]");
            Assert.True(!property.Success, $"{name}: a YAML anchor / alias / tag / complex key / escape ('{property.Value}')");
        }

        foreach (var (file, step) in new[]
                 {
                     ("service-tests.yml", "Test"), ("service-tests.yml", "Install mongod (pinned version and digest)"),
                     ("service-tests.yml", "Install mongod (pinned version and digest, macOS)"),
                     ("service-tests.yml", "Prepare the dotnet install directory (macOS)"),
                     ("service-tests.yml", "The acceptance host's dotnet (macOS)"),
                     ("service-tests.yml", "The acceptance host resolves the pinned mongod (macOS)"),
                     ("phase1-gates.yml", "Run Phase 1 Gates")
                 })
            Assert.True(!Regex.IsMatch(Step(WorkflowText(file), step), @"(?im)^[ \t]+[""']?if[""']?[ \t]*:"), $"{file} '{step}' has an if:");

        // CT-CI-MACOS-01: each job has one exact Test step; Linux also prints the verified broker receipt.
        var serviceJobs = SuiteJobs(Code(WorkflowText("service-tests.yml")));
        Assert.Equal(2, serviceJobs.Count);
        foreach (var (name, body) in serviceJobs)
        {
            Assert.Single(Regex.Matches(body, @"(?m)^      - name: Test$"));
            var expectedTestStep =
                "- name: Test\n        run: |\n"
                + "          dotnet test \"$PROJECT\" -c Debug --blame-hang --blame-hang-timeout 20m \\\n"
                + "            --logger \"trx;LogFileName=$SUITE.trx\" --results-directory \"$RUNNER_TEMP/test-results\"\n";
            if (name == "service-tests")
                expectedTestStep +=
                    "          if [ \"$SUITE\" = \"planning-tests\" ]; then\n"
                    + "            cat \"$RUNNER_TEMP/test-results/mod0188-rabbitmq-delivery-proof.json\"\n"
                    + "          fi\n";
            Assert.Equal(expectedTestStep, Step(body, "Test"));
        }
        Assert.Single(Regex.Matches(Code(WorkflowText("phase1-gates.yml")), @"(?m)^        run: \./scripts/run_phase1_gates\.sh$"));
        Assert.Matches(@"(?m)^on:\n  push:\n    branches: \[main\]\n  pull_request:\n  merge_group:\n    types: \[checks_requested\]\n", Code(WorkflowText("phase1-gates.yml")));
        // Hardening: the job-level SUITE / PROJECT the test and skip steps read are exactly the matrix values — in each job
        // (CT-CI-MACOS-01: the macOS job adds only DOTNET_INSTALL_DIR after them).
        Assert.Single(Regex.Matches(Code(WorkflowText("service-tests.yml")),
            @"(?m)^    env:\n      SUITE: \$\{\{ matrix\.suite \}\}\n      PROJECT: \$\{\{ matrix\.project \}\}\n    steps:\n"));
        Assert.Single(Regex.Matches(Code(WorkflowText("service-tests.yml")),
            @"(?m)^    env:\n      SUITE: \$\{\{ matrix\.suite \}\}\n      PROJECT: \$\{\{ matrix\.project \}\}\n      DOTNET_INSTALL_DIR: /usr/local/share/dotnet\n    steps:\n"));
        Assert.Equal(4, Regex.Matches(Code(WorkflowText("service-tests.yml")), @"(?<![\w.$-])[""']?(?:SUITE|PROJECT)[""']?[ \t]*:").Count);

        var gates = GatesText();
        Assert.Equal("#!/usr/bin/env bash", gates.Split('\n')[0]);
        Assert.Equal("set -euo pipefail",
            gates.Split('\n').Skip(1).First(line => line.Trim().Length > 0 && !line.TrimStart().StartsWith('#')));
        // Hardening: the two legitimate `|| true` (the audit-ledger greps that may match nothing — measured lines 74 and
        // 86) and nothing else; no exit 0, no trap, no `set +` of any form, no --filter.
        Assert.Equal(2, Regex.Matches(gates, @"\|\|").Count);
        Assert.Equal(2, Regex.Matches(gates, @"\| grep -E '\^(?:-|\\\+)- '[^\n]*\|\| true\)").Count);
        Assert.DoesNotMatch(@"(?i)\bexit\s+0\b|\btrap\b|\bset\s+\+|--filter\b", gates);
        foreach (var project in new[]
                 {
                     "tests/tenancy/TenantArchitecture.TenancyTests/TenantArchitecture.TenancyTests.csproj",
                     "tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj",
                     "frontend/Diten.Web.Tests/Diten.Web.Tests.csproj"
                 })
            Assert.Single(Regex.Matches(gates, $@"(?m)^dotnet test {Regex.Escape(project)} -c Debug$"));
    }

    // The Release assemblies a row's tests load from bin/Release (FIX1 mdm-app; FIX2 platform-bgjobs: its child-host test
    // starts Platform.API's Release DLL — measured red on a clean tree without this step). Pinned, with their condition.
    [Fact]
    public void The_release_prerequisite_steps_are_pinned_to_their_rows()
    {
        var workflow = Code(WorkflowText("service-tests.yml"));
        Assert.Equal(
            "- name: Build the Release assemblies the MDM cross-service tests load (MDM)\n"
            + "        if: matrix.suite == 'mdm-app'\n        run: |\n"
            + "          dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj -c Release\n"
            + "          dotnet build services/Diten.MdmService/src/Diten.MdmService.Api/Diten.MdmService.Api.csproj -c Release\n",
            Step(workflow, "Build the Release assemblies the MDM cross-service tests load (MDM)"));
        Assert.Equal(
            "- name: Build the Release Platform API the child-host test starts (Platform BackgroundJobs)\n"
            + "        if: matrix.suite == 'platform-bgjobs'\n"
            + "        run: dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj -c Release\n",
            Step(workflow, "Build the Release Platform API the child-host test starts (Platform BackgroundJobs)"));
    }

    // The tests find mongod through these two variables, set by the (unconditional) install step only — no env: key may
    // override them (an empty DITEN_TEST_MONGOD would turn owned-mongod tests into "not found").
    [Fact]
    public void The_mongod_variables_are_set_by_the_install_step_and_never_overridden()
    {
        var workflow = WorkflowText("service-tests.yml");
        var install = Step(workflow, "Install mongod (pinned version and digest)");
        Assert.Contains("echo \"DITEN_TEST_MONGOD=$bin/mongod\" >> \"$GITHUB_ENV\"", install, StringComparison.Ordinal);
        Assert.Contains("echo \"DITEN_ITEST_MONGOD_BIN_DIR=$bin\" >> \"$GITHUB_ENV\"", install, StringComparison.Ordinal);
        var code = Code(workflow);
        foreach (var variable in new[] { "DITEN_TEST_MONGOD", "DITEN_ITEST_MONGOD_BIN_DIR" })
            Assert.True(KeyCount(code, variable) == 0, $"an env: key (block or flow, any case) overrides {variable}");
        // FIX2: the only assignments — export, $GITHUB_ENV, anything with "=" — are the install steps' two lines each
        // (CT-CI-MACOS-01: the Linux job's and the macOS job's).
        var macInstall = Step(workflow, "Install mongod (pinned version and digest, macOS)");
        Assert.Contains("echo \"DITEN_TEST_MONGOD=$bin/mongod\" >> \"$GITHUB_ENV\"", macInstall, StringComparison.Ordinal);
        Assert.Contains("echo \"DITEN_ITEST_MONGOD_BIN_DIR=$bin\" >> \"$GITHUB_ENV\"", macInstall, StringComparison.Ordinal);
        var assignments = Regex.Matches(code, @"(?i)DITEN_I?TEST_MONGOD(?:_BIN_DIR)?[ \t]*(?:=|<<)").ToArray();
        Assert.True(assignments.Length == 4, $"{assignments.Length} assignments of a mongod variable, expected 2 per install step (2 steps)");
        var ranges = new[] { "Install mongod (pinned version and digest)", "Install mongod (pinned version and digest, macOS)" }
            .Select(name => (At: code.IndexOf("- name: " + name + "\n", StringComparison.Ordinal), Length: Step(code, name).Length)).ToArray();
        Assert.All(assignments, assignment =>
            Assert.True(ranges.Count(r => assignment.Index > r.At && assignment.Index < r.At + r.Length) == 1,
                "a mongod variable is assigned outside the install steps"));
        Assert.All(ranges, r => Assert.Equal(2, assignments.Count(a => a.Index > r.At && a.Index < r.At + r.Length)));
    }

    // WP-CI-SERVICE-TESTS-05 (BL-646 item 1): Platform's audit-outbox temporal fixture finds its mongod through
    // DITEN_FU02_MONGOD_PATH. It is set ONCE, by the (unconditional) install step, to the same pinned binary — never by an
    // env: key and never anywhere else (an empty or other value would turn 325 tests into "mongod required").
    [Fact]
    public void The_audit_outbox_mongod_variable_is_set_by_the_install_step_only()
    {
        var workflow = WorkflowText("service-tests.yml");
        var code = Code(workflow);
        var install = Step(code, "Install mongod (pinned version and digest)");
        Assert.Contains("echo \"DITEN_FU02_MONGOD_PATH=$bin/mongod\" >> \"$GITHUB_ENV\"", install, StringComparison.Ordinal);
        Assert.True(KeyCount(code, "DITEN_FU02_MONGOD_PATH") == 0, "an env: key (block or flow, any case) overrides DITEN_FU02_MONGOD_PATH");
        var assignments = Regex.Matches(code, @"(?i)DITEN_FU02_MONGOD_PATH[ \t]*(?:=|<<)").ToArray();
        Assert.True(assignments.Length == 1, $"{assignments.Length} assignments of DITEN_FU02_MONGOD_PATH, expected the install step's 1");
        var installAt = code.IndexOf("- name: Install mongod (pinned version and digest)\n", StringComparison.Ordinal);
        Assert.True(assignments[0].Index > installAt && assignments[0].Index < installAt + install.Length,
            "DITEN_FU02_MONGOD_PATH is assigned outside the install step");
        // The fixture reads exactly this name (non-vacuity: a renamed variable in the test would leave this line dead).
        var fixture = File.ReadAllText(Path.Combine(RepoRoot(),
            "services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/AuditOutboxTemporalStorageMigrationMongoTests.cs"));
        Assert.Contains("MongodPathVariable = \"DITEN_FU02_MONGOD_PATH\"", fixture, StringComparison.Ordinal);
    }

    // FIX1: every test class that opens a LIVE broker joins LiveRabbitMqCollection (one at a time) — a third one running
    // in parallel would bring back the cross-test delivery race. FIX2: any declaration form (modifiers, nesting,
    // record), any opener (CreateUsingRabbitMq, UsingRabbitMq, ConnectionFactory), and each call checked against the
    // OUTERMOST class whose braces contain it — a later or nested class cannot hide behind an earlier correct one.
    [Fact]
    public void Every_class_that_opens_a_live_broker_runs_in_the_live_rabbitmq_collection()
    {
        var root = RepoRoot();
        var callers = Directory.EnumerateFiles(Path.Combine(root, "services"), "*.cs", SearchOption.AllDirectories)
            .Where(path => path.Replace('\\', '/').Contains("/tests/", StringComparison.Ordinal)
                           && !path.Contains("/bin/", StringComparison.Ordinal) && !path.Contains("/obj/", StringComparison.Ordinal))
            .Select(path => (Path: path, Text: File.ReadAllText(path)))
            .Where(file => Regex.IsMatch(file.Text, LiveBrokerOpener))
            .ToList();
        Assert.True(callers.Count >= 2, $"only {callers.Count} live-broker test files found — the scan is blind");
        foreach (var (path, text) in callers)
        {
            var relative = Path.GetRelativePath(root, path).Replace('\\', '/');
            if (LiveBrokerNamedExceptions.ContainsKey(relative))
            {
                continue;
            }

            foreach (var problem in LiveBrokerCallsOutsideTheCollection(text))
                Assert.Fail($"{relative}: {problem}");
        }

        // The list only shrinks: a named file that is fixed (no problem left) or gone is red until its row leaves.
        foreach (var named in LiveBrokerNamedExceptions.Keys)
        {
            var full = Path.Combine(root, named);
            Assert.True(File.Exists(full) && LiveBrokerCallsOutsideTheCollection(File.ReadAllText(full)).Count > 0,
                $"{named} no longer needs its live-broker exception: remove the row.");
        }
    }

    // WP-LANE-MAIN-SYNC-02 M1 (owner decision 2026-10-14, BL-637) — named, expiring exception: Manufacturing's broker test
    // came with main-sync 2026-10-14 in its own BomOutboxCollection; joining LiveRabbitMqCollection is its owner's change
    // (XMC-001). It skips without MANUFACTURING_TEST_RABBITMQ, which no CI row sets.
    private static readonly IReadOnlyDictionary<string, (string Owner, string Reason, string Backlog)> LiveBrokerNamedExceptions =
        new Dictionary<string, (string, string, string)>(StringComparer.Ordinal)
        {
            ["services/Diten.ManufacturingService/tests/Diten.ManufacturingService.Tests/Api/BomEventBrokerDeliveryTests.cs"] =
                ("Üretim (MVP-3) geliştiricisi", "main-sync 2026-10-14", "BL-637")
        };

    // The rule on synthetic sources: what FIX1's reader missed is red now.
    [Theory]
    [InlineData("[Collection(LiveRabbitMqCollection.Name)]\npublic class A { void M() { Bus.Factory.CreateUsingRabbitMq(c => {}); } }\n", 0)]
    [InlineData("public abstract partial class A { void M() { Bus.Factory.CreateUsingRabbitMq(c => {}); } }\n", 1)]
    [InlineData("    internal static class A { void M() { x.UsingRabbitMq((c, f) => {}); } }\n", 1)]
    [InlineData("public sealed record A { void M() { new ConnectionFactory(); } }\n", 1)]
    [InlineData("[Collection(LiveRabbitMqCollection.Name)]\npublic class A { void M() { } }\npublic class B { void M() { Bus.Factory.CreateUsingRabbitMq(c => {}); } }\n", 1)]
    [InlineData("[Collection(LiveRabbitMqCollection.Name)]\npublic class A { private sealed class Inner { void M() { new ConnectionFactory(); } } }\n", 0)]
    [InlineData("public class A { [Collection(LiveRabbitMqCollection.Name)]\n private class Inner { void M() { new ConnectionFactory(); } } }\n", 1)]
    [InlineData("// [Collection(LiveRabbitMqCollection.Name)]\npublic class A { void M() { Bus.Factory.CreateUsingRabbitMq(c => {}); } }\n", 1)]
    public void A_live_broker_call_is_checked_against_its_outermost_class(string source, int problems)
    {
        Assert.Equal(problems, LiveBrokerCallsOutsideTheCollection(source).Count);
    }

    private const string LiveBrokerOpener = @"\b(?:CreateUsingRabbitMq|UsingRabbitMq|ConnectionFactory)\b";

    private static List<string> LiveBrokerCallsOutsideTheCollection(string text)
    {
        // Hardening: a `// [Collection(...)]` comment is not the attribute — full-line // comments are removed first.
        text = Regex.Replace(text, @"(?m)^[ \t]*//.*$", "");
        var classes = Regex.Matches(text,
                @"(?m)^[ \t]*(?:(?:public|internal|private|protected|sealed|abstract|partial|static|file|unsafe|new)\s+)*(?:class|record(?:\s+class)?|struct)\s+\w+")
            .Select(declaration =>
            {
                var open = text.IndexOf('{', declaration.Index + declaration.Length);
                var depth = 0;
                var close = text.Length;
                for (var i = open; open >= 0 && i < text.Length; i++)
                {
                    if (text[i] == '{') depth++;
                    else if (text[i] == '}' && --depth == 0) { close = i; break; }
                }
                return (Declaration: declaration, Start: declaration.Index, End: close);
            })
            .ToList();
        var problems = new List<string>();
        foreach (Match call in Regex.Matches(text, LiveBrokerOpener))
        {
            var outermost = classes.Where(c => c.Start < call.Index && call.Index < c.End).OrderBy(c => c.Start).FirstOrDefault();
            if (outermost.Declaration is null)
            {
                problems.Add($"{call.Value} outside any class");
                continue;
            }

            var before = text[..outermost.Start].TrimEnd();
            if (!before.EndsWith("[Collection(LiveRabbitMqCollection.Name)]", StringComparison.Ordinal))
                problems.Add($"{outermost.Declaration.Value.Trim()} opens a live broker ({call.Value}) outside LiveRabbitMqCollection");
        }

        return problems;
    }

    private static string WorkflowText(string name) => Text(Path.Combine(".github", "workflows", name));

    private static string GatesText() => Text(Path.Combine("scripts", "run_phase1_gates.sh"));

    /// <summary>
    /// Hardening (CT, last round): a repository text file with CRLF normalised — and then NO other YAML line break left
    /// (lone CR, NEL U+0085, LS U+2028, PS U+2029): YAML would break the line there, this reader (and Code) would not, so
    /// `# x&lt;CR&gt;  actions: write` would read as one comment line.
    /// </summary>
    private static string Text(string relative)
    {
        var text = File.ReadAllText(Path.Combine(RepoRoot(), relative)).Replace("\r\n", "\n");
        var odd = Regex.Match(text, "[\r\u0085\u2028\u2029]");
        Assert.True(!odd.Success, $"{relative}: a line break other than LF (U+{(odd.Success ? (int)odd.Value[0] : 0):X4}) at {odd.Index}");
        return text;
    }

    /// <summary>
    /// FIX2 (CT decision): the text without its FULL-LINE comments. An inline `#` is NOT cut — YAML lets `#` stand inside a
    /// value (`TOKEN: "#${{ secrets.X }}"`), and a reader that cuts there is blind; scanning the comment text too can only
    /// make the guard red (a false positive), never green.
    /// </summary>
    private static string Code(string text)
        => string.Join("\n", text.Split('\n').Where(line => !Regex.IsMatch(line, @"^\s*#")));

    /// <summary>A YAML key anywhere — block or flow (`{ a: b }`), quoted or not, any case; not part of a longer word.</summary>
    private static Regex Key(string name)
        => new($@"(?<![\w.$-])[""']?{Regex.Escape(name)}[""']?[ \t]*:(?!:)", RegexOptions.IgnoreCase);

    private static int KeyCount(string code, string name) => Key(name).Matches(code).Count;

    /// <summary>The rest of the line after each occurrence of the key, trimmed (a flow value keeps its tail: never equal).</summary>
    private static string[] KeyValues(string code, string name)
        => Key(name).Matches(code).Select(match => code[(match.Index + match.Length)..].Split('\n')[0].Trim()).ToArray();

    /// <summary>The single top-level token: `permissions:` at column 0 whose block is exactly `  contents: read`, blank lines
    /// included in the block (a key after a blank line still belongs to it).</summary>
    private static void AssertOneReadOnlyToken(string code, string? name = null)
    {
        Assert.True(!Regex.IsMatch(code, @"(?i)\b(?:write-all|read-all)\b"), "write-all / read-all");
        var lines = code.Split('\n');
        var at = Array.FindIndex(lines, line => Regex.IsMatch(line, @"^permissions:[ \t]*$"));
        Assert.True(at >= 0, "no top-level `permissions:` block");
        var block = lines.Skip(at + 1).TakeWhile(line => line.Length == 0 || char.IsWhiteSpace(line[0]))
            .Where(line => line.Trim().Length > 0).ToArray();
        Assert.Equal(name is not null && TokenGrants.TryGetValue(name, out var grant)
            ? ["  contents: read", .. grant.Permissions] : ["  contents: read"], block);
    }

    /// <summary>
    /// S-91 (owner-approved 2026-10-29, item 20 of the speed review): the ONE workflow that may read the job's own
    /// GitHub token, read-only, to ask GitHub who merged an approval-exception row (pack_approval.py `history`).
    /// Exactly its extra permission lines and exactly one token line, both written here; no other secret, no write.
    /// MOD-0010-FU01 DL-2 (AC-12, owner decision 2026-12-29): release-package.yml reads the check results of a commit, and
    /// signs its package (id-token and attestations: write — these cannot change the repository). No other file has them.
    /// </summary>
    private static readonly Dictionary<string, (string[] Permissions, string TokenLine)> TokenGrants = new(StringComparer.Ordinal)
    {
        ["approvals-append-only.yml"] = (["  pull-requests: read"], "          GH_TOKEN: ${{ github.token }}"),
        ["release-package.yml"] = (["  checks: read", "  id-token: write", "  attestations: write"], "          GH_TOKEN: ${{ github.token }}")
    };

    /// <summary>The code with its granted token line removed — the line must be there exactly once, verbatim.</summary>
    private static string WithoutTokenGrant(string code, string? name)
    {
        if (name is null || !TokenGrants.TryGetValue(name, out var grant)) return code;
        var lines = code.Split('\n');
        Assert.True(lines.Count(line => line == grant.TokenLine) == 1, $"{name}: the granted token line must appear exactly once, verbatim");
        return string.Join('\n', lines.Where(line => line != grant.TokenLine));
    }

    /// <summary>The trigger names under the top-level `on:` (to the next column-0 key; full-line comments already gone).</summary>
    private static string[] Triggers(string code)
    {
        var lines = code.Split('\n');
        var at = Array.FindIndex(lines, line => Regex.IsMatch(line, @"^on:[ \t]*$"));
        Assert.True(at >= 0, "no top-level block `on:`");
        return lines.Skip(at + 1).TakeWhile(line => line.Length == 0 || char.IsWhiteSpace(line[0]))
            .Select(line => Regex.Match(line, @"^  [""']?([A-Za-z_]+)[""']?[ \t]*:", RegexOptions.IgnoreCase))
            .Where(match => match.Success).Select(match => match.Groups[1].Value).ToArray();
    }

    /// <summary>Each `run:` value: the rest of its line, or — after a block indicator — the lines indented below the key.</summary>
    private static List<string> RunBlocks(string code)
    {
        var lines = code.Split('\n');
        var blocks = new List<string>();
        for (var i = 0; i < lines.Length; i++)
        {
            foreach (Match key in Key("run").Matches(lines[i]))
            {
                var value = lines[i][(key.Index + key.Length)..].Trim();
                if (!Regex.IsMatch(value, @"^[>|][-+]?$"))
                {
                    blocks.Add(value);
                    continue;
                }

                var indent = lines[i].Length - lines[i].TrimStart().Length;
                blocks.Add(string.Join("\n", lines.Skip(i + 1)
                    .TakeWhile(line => line.Trim().Length == 0 || line.Length - line.TrimStart().Length > indent)));
            }
        }

        return blocks;
    }

    /// <summary>
    /// Every action a workflow names — `uses:` anywhere (block or flow, quoted, any case), its value on the same line or,
    /// after a block indicator, on the next. Every `uses` key must yield a value, so a form this reader misses is red.
    /// </summary>
    private static string[] Uses(string workflow)
    {
        var code = Code(workflow);
        var values = new List<string>();
        foreach (Match key in Key("uses").Matches(code))
        {
            var rest = code[(key.Index + key.Length)..];
            var value = Regex.Match(rest, @"^[ \t]*(?:[>|][-+]?[ \t]*\n[ \t]*)?[""']?([^\s#,}""']+)");
            if (value.Success) values.Add(value.Groups[1].Value);
        }

        var keys = KeyCount(code, "uses");
        Assert.True(keys == values.Count, $"{keys} uses: keys but {values.Count} values read");
        return values.ToArray();
    }

    // ------------------------------------------------------------------------------------- the skipped=0 script

    [Fact]
    public void The_skip_check_passes_a_result_file_where_every_test_ran()
    {
        var (code, output) = RunScript(Trx(("Diten.A.Passes", "Passed"), ("Diten.A.Fails", "Failed")));
        Assert.True(code == 0, output);
    }

    [Fact]
    public void The_skip_check_fails_on_one_skipped_test_and_names_it()
    {
        var (code, output) = RunScript(Trx(("Diten.A.Passes", "Passed"), ("Diten.A.WasSkipped", "NotExecuted")));
        Assert.True(code == 1, output);
        Assert.Contains("Diten.A.WasSkipped", output, StringComparison.Ordinal);
        Assert.Contains("*** FAILED ***", output, StringComparison.Ordinal);
    }

    [Fact]
    public void The_skip_check_fails_when_the_result_file_is_missing()
    {
        var (code, output) = RunScriptOn(Path.Combine(Path.GetTempPath(), "bl577-" + Guid.NewGuid().ToString("N") + ".trx"));
        Assert.True(code == 1, output);
        Assert.Contains("NOTHING WAS CHECKED", output, StringComparison.Ordinal);
    }

    [Fact]
    public void The_skip_check_fails_on_a_malformed_result_file()
    {
        var (code, output) = RunScript("<TestRun><Results><UnitTestResult outcome=\"Passed\"");
        Assert.True(code == 1, output);
    }

    [Fact]
    public void The_skip_check_fails_on_a_result_file_without_results()
    {
        var (code, output) = RunScript(Trx());
        Assert.True(code == 1, output);
    }

    // WP-CI-SERVICE-TESTS-05: a backlog item is ONE reason code ("BL-534: …" is BL-534): an allow-list line names exactly that
    // item. A neighbouring item, a bare "BL" or the same code in another suite is still red.
    [Theory]
    [InlineData("BL-534: 2026-10-04 measurement; owner decision pending", "platform-app", 0)]
    [InlineData("BL-535: another backlog item", "platform-app", 1)]
    [InlineData("BL: no item number", "platform-app", 1)]
    [InlineData("BL-534: 2026-10-04 measurement; owner decision pending", "mdm-api", 1)]
    public void A_backlog_item_code_allows_only_its_own_line(string reason, string suite, int expected)
    {
        var allowlist = Path.Combine(Path.GetTempPath(), "bl646-" + Guid.NewGuid().ToString("N") + ".tsv");
        var trx = Path.Combine(Path.GetTempPath(), "bl646-" + Guid.NewGuid().ToString("N") + ".trx");
        File.WriteAllText(allowlist, "platform-app\tBL-534\t2\ttest line\n");
        File.WriteAllText(trx, SkippedTrx(("Diten.A.Passes", null), ("Diten.A.Skipped", reason)));
        try
        {
            var (code, output) = RunScriptOn(trx, suite, allowlist);
            Assert.True(code == expected, output);
            if (expected == 0)
            {
                Assert.Contains("allowed skips for suite platform-app: 1 (BL-534 x1)", output, StringComparison.Ordinal);
            }
        }
        finally
        {
            File.Delete(allowlist);
            File.Delete(trx);
        }
    }

    // A TRX with one result per entry: Passed when the reason is null, otherwise NotExecuted with that skip reason.
    private static string SkippedTrx(params (string Name, string? SkipReason)[] results) =>
        "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n"
        + "<TestRun xmlns=\"http://microsoft.com/schemas/VisualStudio/TeamTest/2010\"><Results>"
        + string.Concat(results.Select(result => result.SkipReason is null
            ? $"<UnitTestResult testName=\"{result.Name}\" outcome=\"Passed\" />"
            : $"<UnitTestResult testName=\"{result.Name}\" outcome=\"NotExecuted\"><Output><ErrorInfo><Message>{result.SkipReason}</Message></ErrorInfo></Output></UnitTestResult>"))
        + "</Results><ResultSummary outcome=\"Completed\"><Counters "
        + $"total=\"{results.Length}\" executed=\"{results.Count(r => r.SkipReason is null)}\" "
        + $"notExecuted=\"{results.Count(r => r.SkipReason is not null)}\" /></ResultSummary></TestRun>";

    private static string Trx(params (string Name, string Outcome)[] results) =>
        "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n"
        + "<TestRun xmlns=\"http://microsoft.com/schemas/VisualStudio/TeamTest/2010\"><Results>"
        + string.Concat(results.Select(result => $"<UnitTestResult testName=\"{result.Name}\" outcome=\"{result.Outcome}\" />"))
        + "</Results><ResultSummary outcome=\"Completed\"><Counters "
        + $"total=\"{results.Length}\" executed=\"{results.Count(r => r.Outcome != "NotExecuted")}\" "
        + $"notExecuted=\"{results.Count(r => r.Outcome == "NotExecuted")}\" /></ResultSummary></TestRun>";

    private static (int Code, string Output) RunScript(string trx)
    {
        var path = Path.Combine(Path.GetTempPath(), "bl577-" + Guid.NewGuid().ToString("N") + ".trx");
        File.WriteAllText(path, trx);
        try
        {
            return RunScriptOn(path);
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static (int Code, string Output) RunScriptOn(string trxPath, string? suite = null, string? allowlist = null)
    {
        var start = new ProcessStartInfo("python3")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.ArgumentList.Add(Path.Combine(RepoRoot(), ScriptPath));
        if (suite is not null)
        {
            start.ArgumentList.Add("--suite");
            start.ArgumentList.Add(suite);
        }

        if (allowlist is not null)
        {
            start.ArgumentList.Add("--allowlist");
            start.ArgumentList.Add(allowlist);
        }

        start.ArgumentList.Add(trxPath);
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        Assert.True(process.WaitForExit(60_000), "the skip check did not finish in 60 s");
        return (process.ExitCode, output);
    }

    // Main sync (CI follow-up 3 review): a suite name is the row's identity — its TRX file, its artifact, its allow-list
    // key and every `matrix.suite ==` condition. Two rows with one name would overwrite each other's results.
    // CT-CI-MACOS-01 (PR #148): the Auth acceptance host's supervisor tests use macOS-only process interfaces
    // (posix_spawnattr_t as a pointer — glibc's is a struct, the Linux run aborted; libproc / kinfo_proc; the host's peer
    // verification, Program.cs G6(b)). Its row runs in a macOS job — macos-15 (macos-14 retires 2026-11-02), the same
    // pinned mongod version from the macOS arm64 tarball and its own digest, the tests' fixed
    // /usr/local/share/dotnet/dotnet installed there and checked fail-closed before any test, the same test / skip /
    // upload steps — and in no other job.
    // CT-CI-MACOS-02 (first macOS run, job 117179592751: 19 of 71 red, "mongo-start-failed"): the tests start the host with
    // a minimal environment, so its mongod resolver (DITEN_ITEST_MONGOD_BIN_DIR, PATH, /opt/homebrew/bin, /usr/local/bin,
    // /usr/bin) must find the pinned binary on its own: one exact step links it at /usr/local/bin/mongod (never over an
    // existing file or link) and proves, in the resolver's order, that the first mongod is that binary (real path, sha256).
    [Fact]
    public void The_acceptance_host_runs_whole_on_macos_with_its_pinned_mongod_and_dotnet_path()
    {
        const string project = "services/Diten.AuthService/tests/Diten.AuthService.AccountKindAcceptanceHost.Tests/Diten.AuthService.AccountKindAcceptanceHost.Tests.csproj";
        var code = Code(Workflow());
        var jobs = Jobs(code).ToDictionary(job => job.Name, job => job.Body, StringComparer.Ordinal);
        Assert.Equal(["service-tests", "service-tests-macos", ResultJob], jobs.Keys.Order(StringComparer.Ordinal).ToArray());
        var mac = jobs["service-tests-macos"];
        Assert.Equal([project], MatrixProjects(mac).ToArray());
        Assert.DoesNotContain(project, MatrixProjects(jobs["service-tests"]));
        Assert.Single(Regex.Matches(mac, @"(?m)^    runs-on: macos-15$"));
        Assert.Single(Regex.Matches(code, @"(?m)^    runs-on: macos-15$"));
        Assert.Single(Regex.Matches(jobs["service-tests"], @"(?m)^    runs-on: ubuntu-22\.04$"));
        Assert.Equal(3, KeyCount(code, "runs-on"));   // two suite jobs + the result job

        var version = Regex.Match(code, @"(?m)^  MONGODB_VERSION: ""(7\.0\.\d+)""$").Groups[1].Value;
        Assert.NotEmpty(version);
        Assert.Single(Regex.Matches(code, $@"(?m)^  MONGODB_MACOS_TARBALL: mongodb-macos-arm64-{Regex.Escape(version)}\.tgz$"));
        Assert.Single(Regex.Matches(code, @"(?m)^  MONGODB_MACOS_SHA256: [0-9a-f]{64}$"));
        // The pins are what the install step really reads: each is ONE key (the workflow env's) — no job or step env:
        // key, block or flow, any case, overrides it — and the macOS names appear nowhere but on that key's line and in
        // the exact install step below (no shell, export, read or $GITHUB_ENV line names them).
        foreach (var pin in new[] { "MONGODB_VERSION", "MONGODB_MACOS_TARBALL", "MONGODB_MACOS_SHA256" })
            Assert.True(KeyCount(code, pin) == 1, $"{KeyCount(code, pin)} {pin} keys (block or flow, any case), expected the workflow env's 1");
        var installAt = code.IndexOf("- name: Install mongod (pinned version and digest, macOS)\n", StringComparison.Ordinal);
        var installEnd = installAt + Step(code, "Install mongod (pinned version and digest, macOS)").Length;
        var uses = Regex.Matches(code, @"(?i)MONGODB_MACOS_(?:TARBALL|SHA256)").ToArray();
        Assert.All(uses, use =>
            Assert.True(
                Regex.IsMatch(code[(code.LastIndexOf('\n', use.Index) + 1)..], @"^  MONGODB_MACOS_(?:TARBALL|SHA256): ")
                || (use.Index > installAt && use.Index < installEnd),
                $"a macOS mongod pin is named outside its workflow env line and the install step (at {use.Index})"));
        Assert.Equal(2, uses.Count(use => use.Index < installAt || use.Index >= installEnd));

        Assert.Equal(
            "- name: Prepare the dotnet install directory (macOS)\n        run: |\n          set -euo pipefail\n"
            + "          test ! -L \"$DOTNET_INSTALL_DIR\"\n"
            + "          if [ -e \"$DOTNET_INSTALL_DIR\" ]; then\n"
            + "            entries=\"$(ls -A \"$DOTNET_INSTALL_DIR\")\"\n"
            + "            test -z \"$entries\"\n"
            + "          fi\n"
            + "          sudo -n mkdir -p \"$DOTNET_INSTALL_DIR\"\n"
            + "          sudo -n chown \"$(id -u):$(id -g)\" \"$DOTNET_INSTALL_DIR\"\n"
            + "          test -w \"$DOTNET_INSTALL_DIR\"\n",
            Step(mac, "Prepare the dotnet install directory (macOS)"));
        Assert.Equal(1, KeyCount(code, "DOTNET_INSTALL_DIR"));
        Assert.Equal(
            "- name: The acceptance host's dotnet (macOS)\n        run: |\n          set -euo pipefail\n"
            + "          test -x /usr/local/share/dotnet/dotnet\n"
            + "          /usr/local/share/dotnet/dotnet --list-runtimes | grep -F \"Microsoft.NETCore.App 8.\" | grep -F \"[/usr/local/share/dotnet/shared/Microsoft.NETCore.App]\"\n",
            Step(mac, "The acceptance host's dotnet (macOS)"));
        Assert.Equal(
            "- name: Install mongod (pinned version and digest, macOS)\n        run: |\n          set -euo pipefail\n"
            + "          curl -fsSL --retry 3 -o \"$RUNNER_TEMP/$MONGODB_MACOS_TARBALL\" \"https://fastdl.mongodb.org/osx/$MONGODB_MACOS_TARBALL\"\n"
            + "          actual=\"$(shasum -a 256 \"$RUNNER_TEMP/$MONGODB_MACOS_TARBALL\" | cut -d ' ' -f 1)\"\n"
            + "          test \"$actual\" = \"$MONGODB_MACOS_SHA256\"\n"
            + "          tar -xzf \"$RUNNER_TEMP/$MONGODB_MACOS_TARBALL\" -C \"$RUNNER_TEMP\"\n"
            + "          bin=\"$RUNNER_TEMP/mongodb-macos-aarch64-$MONGODB_VERSION/bin\"\n"
            + "          \"$bin/mongod\" --version | grep -F \"db version v$MONGODB_VERSION\"\n"
            + "          echo \"DITEN_TEST_MONGOD=$bin/mongod\" >> \"$GITHUB_ENV\"\n"
            + "          echo \"DITEN_ITEST_MONGOD_BIN_DIR=$bin\" >> \"$GITHUB_ENV\"\n",
            Step(mac, "Install mongod (pinned version and digest, macOS)"));
        Assert.Equal(
            "- name: The acceptance host resolves the pinned mongod (macOS)\n        run: |\n          set -euo pipefail\n"
            + "          test -x \"$DITEN_TEST_MONGOD\"\n"
            + "          test ! -e /usr/local/bin/mongod\n"
            + "          test ! -L /usr/local/bin/mongod\n"
            + "          sudo -n mkdir -p /usr/local/bin\n"
            + "          sudo -n ln -s \"$DITEN_TEST_MONGOD\" /usr/local/bin/mongod\n"
            + "          first=\"\"\n"
            + "          IFS=: read -r -a entries <<< \"$PATH\"\n"
            + "          for dir in \"${entries[@]}\" /opt/homebrew/bin /usr/local/bin /usr/bin; do\n"
            + "            if [ -z \"$first\" ] && [ -n \"$dir\" ] && [ -f \"$dir/mongod\" ]; then first=\"$dir/mongod\"; fi\n"
            + "          done\n"
            + "          test -n \"$first\"\n"
            + "          selected=\"$(realpath \"$first\")\"\n"
            + "          pinned=\"$(realpath \"$DITEN_TEST_MONGOD\")\"\n"
            + "          test \"$selected\" = \"$pinned\"\n"
            + "          selected_sha=\"$(shasum -a 256 < \"$first\")\"\n"
            + "          pinned_sha=\"$(shasum -a 256 < \"$DITEN_TEST_MONGOD\")\"\n"
            + "          test \"$selected_sha\" = \"$pinned_sha\"\n"
            + "          \"$first\" --version | grep -F \"db version v$MONGODB_VERSION\"\n"
            + "          echo \"the acceptance host resolves mongod at $first -> $selected\"\n",
            Step(mac, "The acceptance host resolves the pinned mongod (macOS)"));
        // The link path is named only by that step (3 times): no other step may create, replace or remove it.
        Assert.Equal(3, Regex.Matches(code, "/usr/local/bin/mongod").Count);

        // Order: the directory, then setup-dotnet, then its binary, then mongod, then the host's view of it, then the flag,
        // then the tests.
        var order = new[] { "Prepare the dotnet install directory (macOS)", "Setup .NET", "The acceptance host's dotnet (macOS)",
                "Install mongod (pinned version and digest, macOS)", "The acceptance host resolves the pinned mongod (macOS)",
                "Owned Mongo is required (Auth)", "Test", "Skipped = 0", "Upload test results" }
            .Select(name => mac.IndexOf("- name: " + name + "\n", StringComparison.Ordinal)).ToArray();
        Assert.All(order, at => Assert.True(at >= 0));
        Assert.Equal(order.Order().ToArray(), order);

        // Non-vacuity: the two tests still start this fixed path — if they stop, the preflight checks a binary nobody runs.
        foreach (var file in new[]
                 {
                     "services/Diten.AuthService/tests/Diten.AuthService.AccountKindAcceptanceHost.Tests/SevenStateAcceptanceTests.cs",
                     "services/Diten.AuthService/tests/Diten.AuthService.AccountKindAcceptanceHost.Tests/ExceptionTextLeakTests.cs"
                 })
            Assert.Contains("var dotnetPath = \"/usr/local/share/dotnet/dotnet\";", File.ReadAllText(Path.Combine(RepoRoot(), file)),
                StringComparison.Ordinal);
    }

    [Fact]
    public void Every_matrix_suite_name_is_unique()
    {
        var suites = Regex.Matches(Code(Workflow()), @"(?m)^ +- suite: *(\S+)\s*$").Select(match => match.Groups[1].Value).ToArray();
        Assert.True(suites.Length >= 19, $"only {suites.Length} suites read — the guard is blind");
        var repeated = suites.GroupBy(name => name, StringComparer.Ordinal).Where(group => group.Count() > 1).Select(group => group.Key).ToArray();
        Assert.True(repeated.Length == 0, "matrix suite names used more than once: " + string.Join(", ", repeated));
        Assert.Equal(suites.Length, MatrixProjects(Workflow()).Count);
    }

    // Main sync (CI follow-up 3 review): the BL-609 page-help ceiling check is CALLED, with the base it was given — a
    // removed call or a dropped `--base` would leave a green step that compared nothing.
    [Fact]
    public void The_page_help_ceiling_check_is_called_with_the_base()
    {
        var gates = GatesText();
        Assert.Single(Regex.Matches(gates, @"(?m)^check_page_help_ledger_ceiling\(\) \{$"));
        Assert.Single(Regex.Matches(gates, @"(?m)^check_page_help_ledger_ceiling$"));
        Assert.Single(Regex.Matches(gates, @"(?m)^    python3 scripts/check_page_help_ledger_ceiling\.py --base ""\$base""$"));
        Assert.Single(Regex.Matches(gates, @"(?m)^    python3 scripts/check_page_help_ledger_ceiling\.py$"));
        Assert.True(gates.IndexOf("\ncheck_page_help_ledger_ceiling\n", StringComparison.Ordinal)
                    > gates.IndexOf("check_page_help_ledger_ceiling() {", StringComparison.Ordinal),
            "the ceiling check is called before it is defined");
        Assert.Matches(@"(?m)^python3 -m unittest discover -s scripts/tests -p 'test_\*\.py'$", gates);
        Assert.True(File.Exists(Path.Combine(RepoRoot(), "scripts", "tests", "test_check_page_help_ledger_ceiling.py")));
    }

    // EES MQ-01, Codex round 1 (ENGEL): the three base steps (audit ledger growth, page-help ceiling, acceptance criteria
    // tags) share ONE base, fetched once with bounded retries and resolved to a verified commit SHA; a base that cannot
    // be fetched stops the run red (exit 1) instead of letting two steps say SKIPPED while a later one passes. The shape
    // is locked here; that the base REACHES the steps is measured by running the whole script with stubs
    // (scripts/tests/test_phase1_base_fetch.py, OneVerifiedBaseReachesEveryStepTests + SabotageTests).
    [Fact]
    public void The_three_base_steps_share_one_verified_base_and_a_failed_fetch_is_red()
    {
        var gates = GatesText();
        var code = string.Join('\n', gates.Split('\n').Where(line => !line.TrimStart().StartsWith('#')));

        // One fetch call outside the helper itself, inside one bounded retry loop, resolved with rev-parse --verify; its
        // stderr is kept for the FAILED message (blind pre-check 4).
        Assert.Single(Regex.Matches(code, @"\bfetch_base_tip\b(?!\(\))"));
        Assert.Single(Regex.Matches(code,
            @"(?m)^    if base_fetch_err=""\$\(fetch_base_tip ""\$GITHUB_BASE_REF"" 2>&1 >/dev/null\)"" && base_fetched=""\$\(git rev-parse --verify --quiet 'FETCH_HEAD\^\{commit\}'\)""; then$"));
        Assert.Single(Regex.Matches(code, @"(?m)^  for base_try in 1 2 3; do$"));
        Assert.Single(Regex.Matches(code, @"(?m)^      sleep 5$"));
        Assert.Single(Regex.Matches(code, @"(?m)^if \[ -n ""\$\{GITHUB_BASE_REF:-\}"" \]; then$"));

        // Each red path is "*** FAILED ***" + exit 1 as the block's last line — the wording is free, the structure is not
        // (blind pre-check 6): no else / elif, no return, no exit 0 inside.
        void RedBlock(string ifLine, string indent)
        {
            Assert.Single(Regex.Matches(code, "(?m)^" + Regex.Escape(ifLine) + "$"));
            var at = code.IndexOf(ifLine + "\n", StringComparison.Ordinal);
            var close = code.IndexOf("\n" + indent + "fi\n", at, StringComparison.Ordinal);
            Assert.True(at >= 0 && close > at, $"no block for '{ifLine}'");
            var block = code[at..close];
            Assert.Contains("*** FAILED ***", block, StringComparison.Ordinal);
            Assert.EndsWith("\n" + indent + "  exit 1", block, StringComparison.Ordinal);
            Assert.True(!Regex.IsMatch(block, @"\b(?:else|elif|return)\b|\bexit\s+0\b"), $"'{ifLine}' has another way out: {block}");
        }

        // A result that is not a commit SHA, or (merge_group) not the group's parent, is red — never a skip.
        RedBlock("  if ! [[ \"$base_fetched\" =~ ^[0-9a-f]{40}$ ]]; then", "  ");
        Assert.Contains("    printf '%s\\n' \"$base_fetch_err\" | sed 's/^/[phase1]   last try, git: /'\n    exit 1\n  fi\n", code,
            StringComparison.Ordinal);
        RedBlock("  if [ \"${GITHUB_EVENT_NAME:-}\" = \"merge_group\" ] && [ \"$base_fetched\" != \"${MERGE_GROUP_BASE_SHA:-}\" ]; then", "  ");
        // Blind pre-check 3: in GitHub Actions a set override (which would replace the verified base) is red, before the fetch.
        Assert.Contains("if [ \"${GITHUB_ACTIONS:-}\" = \"true\" ]; then\n"
                        + "  for base_override in AUDIT_LEDGER_BASE PAGE_HELP_LEDGER_BASE AC_TAG_BASE; do\n"
                        + "    if [ -n \"${!base_override:-}\" ]; then\n", code, StringComparison.Ordinal);
        RedBlock("    if [ -n \"${!base_override:-}\" ]; then", "    ");
        Assert.True(code.IndexOf("for base_override in", StringComparison.Ordinal)
                    < code.IndexOf("for base_try in", StringComparison.Ordinal), "the override check runs after the fetch");
        // Blind pre-check 2: with the verified base the audit step's "cannot compare" paths are red, without it they skip.
        Assert.Contains("  local unable=\"SKIPPED\" unable_status=0\n  if [ -n \"$PHASE1_BASE_SHA\" ]; then\n"
                        + "    unable=\"FAILED\"\n    unable_status=1\n  fi\n", code, StringComparison.Ordinal);
        Assert.Equal(3, Regex.Matches(code, @"(?m)^ +return ""\$unable_status""$").Count);
        Assert.Equal(3, Regex.Matches(code, @"audit ledger growth: \*\*\* \$unable \*\*\*").Count);
        Assert.Equal(2, Regex.Matches(code, @"\bunable_status=").Count);

        // The base is set once, read-only, from the verified value. Nothing unsets, re-declares, exports away or evaluates
        // the base, GITHUB_BASE_REF or an override (blind pre-check 6: aimed at those names, not at the whole script).
        Assert.Single(Regex.Matches(code, @"(?m)^.*\bPHASE1_BASE_SHA="));
        Assert.Single(Regex.Matches(code, @"(?m)^readonly PHASE1_BASE_SHA=""\$phase1_base""$"));
        Assert.Equal(2, Regex.Matches(code, @"(?m)^.*\bphase1_base=").Count);
        Assert.Single(Regex.Matches(code, @"(?m)^phase1_base=""""$"));
        Assert.Single(Regex.Matches(code, @"(?m)^  phase1_base=""\$base_fetched""$"));
        Assert.DoesNotMatch(@"(?m)(?:^|[;&|(]\s*)\s*(?:unset|eval|declare|typeset|source|export\s+-n)\b[^\n]*"
                            + @"\b(?:PHASE1_BASE_SHA|phase1_base|GITHUB_BASE_REF|AUDIT_LEDGER_BASE|PAGE_HELP_LEDGER_BASE|AC_TAG_BASE)\b", code);
        Assert.DoesNotMatch(@"(?m)^\s*(?:export\s+|local\s+|readonly\s+)?(?:AUDIT_LEDGER_BASE|PAGE_HELP_LEDGER_BASE|AC_TAG_BASE)=", code);

        // Each step reads that one variable (its local override first) and fetches nothing itself.
        foreach (var (step, overrideName) in new[]
                 {
                     ("check_audit_ledger_growth", "AUDIT_LEDGER_BASE"), ("check_page_help_ledger_ceiling", "PAGE_HELP_LEDGER_BASE"),
                     ("check_ac_tags", "AC_TAG_BASE")
                 })
        {
            var start = code.IndexOf("\n" + step + "() {\n", StringComparison.Ordinal);
            Assert.True(start >= 0, $"{step}() is gone");
            var end = code.IndexOf("\n}\n", start, StringComparison.Ordinal);
            var body = code[start..end];
            Assert.Single(Regex.Matches(body, $@"(?m)^  local base=""\$\{{{overrideName}:-\$PHASE1_BASE_SHA\}}""$"));
            Assert.Single(Regex.Matches(body, @"\bbase="));
            Assert.True(!Regex.IsMatch(body, @"GITHUB_BASE_REF|FETCH_HEAD|\bfetch\b"), $"{step} reads or fetches a base of its own");
            // Called once (as a main-flow line), after the base is fixed.
            Assert.Single(Regex.Matches(code, $@"(?m)^{step}$"));
            Assert.True(code.IndexOf("\n" + step + "\n", StringComparison.Ordinal)
                        > code.IndexOf("readonly PHASE1_BASE_SHA=", StringComparison.Ordinal), $"{step} runs before the base is fixed");
        }

        // Order: the merge_group parent → the one fetch → the read-only base → the first step's definition.
        var order = new[]
        {
            "  GITHUB_BASE_REF=\"$merge_group_base\"\n", "    if base_fetch_err=\"$(fetch_base_tip \"$GITHUB_BASE_REF\"", "readonly PHASE1_BASE_SHA=",
            "\ncheck_audit_ledger_growth() {\n"
        }.Select(anchor => code.IndexOf(anchor, StringComparison.Ordinal)).ToArray();
        Assert.True(order.All(at => at >= 0) && order.Zip(order.Skip(1)).All(pair => pair.First < pair.Second),
            "the base block is out of order: " + string.Join(", ", order));

        // Non-vacuity: the behaviour tests that run the whole script are there (phase1 runs scripts/tests — asserted above).
        var behaviour = File.ReadAllText(Path.Combine(RepoRoot(), "scripts", "tests", "test_phase1_base_fetch.py"));
        Assert.Contains("class OneVerifiedBaseReachesEveryStepTests(unittest.TestCase):", behaviour, StringComparison.Ordinal);
        Assert.Contains("class SabotageTests(unittest.TestCase):", behaviour, StringComparison.Ordinal);
    }

    // ------------------------------------------------------------------------------------------------- reading

    private static string Workflow() => Text(WorkflowPath);

    /// <summary>Service test projects on disk under <paramref name="root"/> that no matrix row runs and no entry excuses.</summary>
    private static string[] UnrunProjects(string root, IReadOnlySet<string> rows, IEnumerable<string> excused) =>
        ServiceTestRoots
            .Where(dir => Directory.Exists(Path.Combine(root, dir)))
            .SelectMany(dir => Directory.EnumerateFiles(Path.Combine(root, dir), "*Tests.csproj", SearchOption.AllDirectories))
            .Select(path => Path.GetRelativePath(root, path).Replace('\\', '/'))
            .Where(path => !path.Contains("/bin/", StringComparison.Ordinal) && !path.Contains("/obj/", StringComparison.Ordinal))
            .Except(rows)
            .Except(excused)
            .Order(StringComparer.Ordinal)
            .ToArray();

    /// <summary>One step of the workflow, from its "- name:" line to the next step (or the end).</summary>
    private static string Step(string workflow, string name)
    {
        var start = workflow.IndexOf("- name: " + name + "\n", StringComparison.Ordinal);
        Assert.True(start >= 0, $"no step named '{name}'");
        var next = workflow.IndexOf("\n      - name: ", start + 1, StringComparison.Ordinal);
        return next < 0 ? workflow[start..] : workflow[start..next];
    }

    private static HashSet<string> MatrixProjects(string workflow) =>
        Regex.Matches(workflow, @"(?m)^ +project: *(\S+)\s*$").Select(match => match.Groups[1].Value)
            .ToHashSet(StringComparer.Ordinal);

    /// <summary>The one job that runs no suite: it turns the suite jobs' results into one required check.</summary>
    private const string ResultJob = "service-tests-result";

    /// <summary>The jobs that run a suite — every job except <see cref="ResultJob"/>.</summary>
    private static List<(string Name, string Body)> SuiteJobs(string workflow) =>
        Jobs(workflow).Where(job => job.Name != ResultJob).ToList();

    /// <summary>Each job under `jobs:` (two-space key) with its body, up to the next job or the end.</summary>
    private static List<(string Name, string Body)> Jobs(string workflow)
    {
        var jobsAt = Regex.Match(workflow, @"(?m)^jobs:\n");
        Assert.True(jobsAt.Success, "no jobs: block");
        var section = workflow[(jobsAt.Index + jobsAt.Length)..];
        var keys = Regex.Matches(section, @"(?m)^  ([A-Za-z0-9_-]+):\s*$").ToArray();
        return keys.Select((key, index) => (key.Groups[1].Value,
            section[key.Index..(index + 1 < keys.Length ? keys[index + 1].Index : section.Length)])).ToList();
    }

    /// <summary>The repository root — the same walk-up-to-AGENTS.md as DocsPathGuardTests.RepoRoot().</summary>
    private static string RepoRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (File.Exists(Path.Combine(current.FullName, "AGENTS.md"))) return current.FullName;
            current = current.Parent;
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
