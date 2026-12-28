using System.Text;
using System.Text.RegularExpressions;

namespace TenantArchitecture.ArchitectureTests;

/*
 * THE GUARD — A MONGO TEST DOES NOT BUILD ITSELF A DATABASE (2026-08-26).
 *
 * WHY THIS FILE EXISTS. Measured, not guessed: a Mongo-backed test in this repo opens a database whose NAME
 * carries a fresh GUID, so every test class gets a database of its own, and several of them then call
 * `MongoDbIndexConfigurations.EnsureIndexesAsync` on it — which builds the WHOLE platform schema inside that
 * throwaway database. Platform's configuration alone touches 76 distinct collections and declares 218 index
 * models; each collection and each index is files on disk. One full run walks past macOS's 10,240
 * open-files-per-process limit and `mongod` kills itself with fassert.
 *
 * AND THE FAILURE IS SELF-FEEDING. When mongod dies mid-run, `DisposeAsync` never executes, so the throwaway
 * databases are never dropped. The next run starts on top of the wreckage of the last one.
 *
 * WHAT THIS GUARD IS NOT. It does not fix a single test — Part B does that, with the GSKU owners, and the
 * shared harnesses are not to be touched before then. This file only makes the shape impossible to ADD to,
 * and makes the size of the existing debt impossible to lose track of.
 *
 * ⚠ THIS GUARD MUST NOT NEED MONGO. It reads source text. It is green on a machine where mongod is dead —
 * which is the only state in which anyone will think to read it.
 *
 * ⚠ KNOWN WEAKNESS, STATED RATHER THAN HIDDEN. This matches SOURCE TEXT, not a parsed syntax tree. So:
 *   • renaming the variable (`var scratch = "x" + Guid.NewGuid()`) evades PER_RUN_DB;
 *   • a violation assembled across two statements evades it;
 *   • the EnsureIndexes check is a bare token match — any mention outside a call trips it.
 * Comments ARE stripped before matching (see `WithoutComments`), so prose about this rule cannot create a
 * false positive, and a violation cannot hide behind `//`. String literals are deliberately KEPT, because
 * the offending name usually lives inside one: `$"diten_brd_gsku_{Guid.NewGuid():N}"`.
 * The honest upgrade is a Roslyn pass that resolves the argument of `GetDatabase(...)` — logged as backlog,
 * not done here, because the two-token shape is what is actually spreading.
 */
public class MongoTestDatabaseGuardTests
{
    /*
     * ── VIOLATION 1: A DATABASE PER RUN ───────────────────────────────────────────────────────────────────
     * A database name assembled from `Guid.NewGuid()`. Anchored on the IDENTIFIER so that `TenantId =
     * Guid.NewGuid()` — which is the CORRECT way to isolate, and the shape the rule asks for — is not caught.
     */
    private static readonly Regex PerRunDatabaseName = new(
        @"\b(?:databaseName|dbName|DatabaseName|_databaseName|_dbName)\b[^;]{0,400}?Guid\.NewGuid",
        RegexOptions.Compiled | RegexOptions.Singleline);

    /* The inline form, where the name is never bound to a variable at all. */
    private static readonly Regex PerRunDatabaseInline = new(
        @"GetDatabase\s*\([^;]{0,400}?Guid\.NewGuid",
        RegexOptions.Compiled | RegexOptions.Singleline);

    /*
     * ── VIOLATION 2: THE TEST BUILDS THE PLATFORM SCHEMA ───────────────────────────────────────────────────
     * `EnsureIndexesAsync` is production bootstrap. Called from a test, against a database that exists for the
     * duration of one class, it is the file-descriptor cost multiplied by the number of test classes.
     */
    private static readonly Regex TestSideIndexBuild = new(
        @"\bEnsureIndexesAsync\b", RegexOptions.Compiled);

    /*
     * ── THE EXCEPTION LISTS ────────────────────────────────────────────────────────────────────────────────
     *
     * Every file named here had the shape BEFORE this guard existed. They are listed so the guard can be true
     * today. Each line is a debt with an owner, not a blessing.
     *
     * ⚠ HISTORY. In the first round (owner + CONTROL TOWER, 2026-08-26) the two shared harnesses were deliberately
     * left alone: `BusinessReferenceDataTestHarness` (7 test classes) and `Persistence/MongoIntegrationHarness.cs`
     * (7 more). Part B is done (BL-482 second half, 2026-10-01): the BRD harness now sits on
     * MongoIntegrationHarness — five BRD classes on the shared database with a fresh tenant, four on a fixed-name
     * scope database (their assertions are over the whole collection), none on a database per run.
     *
     * TO REMOVE A LINE: make that test share a database and isolate by TenantId, then delete its entry.
     * Never add a line to make a red test green — that is the failure this file was written to stop.
     */
    private static readonly string[] KnownPerRunDatabase =
    {
        "services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/EmployeeDraftSessionRepositoryMongoTests.cs",
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/GlobalProductApiMongoTests.cs",
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/GskuRegisterMongoTests.cs",
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LskuDraftFoundationMongoTests.cs",
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LskuRegisterMongoTests.cs",
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ProductItemSkuMasterMongoTests.cs",

        // BL-482 (BRD half, 2026-10-01): the BRD harness NO LONGER names a database per run — it opens fixed-name
        // scoped databases through MongoIntegrationHarness (measured: every BRD unique index is tenant-keyed; what
        // needs a database of its own is the whole-collection assertions, and a fixed name gives that). What is
        // left here is the old residue sweeper and its tests: the sweeper still knows how to mint a Guid-named
        // database, but only its own tests call it, and they run on a private mongod (DisposableStandaloneMongo),
        // not the shared one this guard protects. Retiring the pair removes both lines.
        "services/Diten.Platform/tests/Diten.Platform.Application.Tests/BusinessReferenceData/BusinessReferenceDataMongoResidueSweeper.cs",
        "services/Diten.Platform/tests/Diten.Platform.Application.Tests/BusinessReferenceData/BusinessReferenceDataMongoResidueSweeperTests.cs",
        // (BL-393's two entries — PpmAuditRetentionPolicySeedMongoTests, DisposableStandaloneMongo — removed at the main
        // sync, 2026-10-11: main's 571b469ac stopped both naming a database per run, so their licence was stale.)
        // Same category, product-five takeover (2026-10-01): both name a database per run ONLY inside a mongod the
        // fixture itself starts on a free loopback port and stops on dispose (AuditIntentTemporalMongoFixture /
        // AuditOutboxTemporalReplicaSetFixture: OwnedMongoProcess, own --dbpath under the temp directory).
        // The Platform file needs a private server because its subject is the server's own shape — a standalone
        // that must refuse transactions, a replica set that must accept them — which the shared instance cannot be
        // both of. The MDM file's subject is NOT the server (it starts the API host without startup maintenance); it
        // borrows the same owned standalone, so its per-run names live and die inside that process and never reach
        // the shared mongod. CONTROL TOWER accepted both entries on those terms (2026-10-01): the rule this list
        // guards is "no database per run on the SHARED instance", and neither file puts one there.
        // ⚠ One caveat, recorded rather than hidden: the Platform fixture uses DITEN_FU02_REPLICA_MONGO instead of
        // its own replica set when that variable is set. Pointing it at the shared mongod would put the per-run
        // databases there; nothing in this repository sets it.
        // In the same round three MDM files LEFT this list (fixed names now): AuditIntentDeliveryMongoTests,
        // LegalEntityMongoRoundTripTests, ProductAbbreviationRegisterMongoTests.
        "services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ApiStartupExecutionModeTests.cs",
        "services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/AuditOutboxTemporalStorageMigrationMongoTests.cs",
        // Same category, MOD-0021-FU03 DL-2 (2026-12-14, #540): CentralAuditTestMongo names a database per run ONLY
        // inside a single-member replica set the fixture itself starts (mongod binary from DITEN_TEST_MONGOD or the
        // usual install paths) on a free loopback port >= 27022 with its own --dbpath under the temp directory, and
        // stops by its own process on dispose. Its subject is the server's shape too: the library's V2 / refusal /
        // enlistment rules are measured on real transactions, which need a replica set the shared instance is not.
        // Its connection string is built only from that port; there is NO fallback variable or shared address
        // (measured: docs/records/audits/2026-12/mod-0021-fu03-dl2/kabul-01/kanit-540-02 — shared 27017 test
        // databases before = after = 0). It came under this guard when the project moved under .../tests/ (cross-DB
        // gate). CONTROL TOWER accepted the entry on the same terms (2026-12-14): no database per run on the SHARED
        // instance.
        "services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditTestMongo.cs"
    };

    private static readonly string[] KnownTestSideIndexBuild =
    {

        /*
         * ⚠ NOT A DEBT — THIS ONE IS THE TEST OF THE PRODUCTION PATH ITSELF. PlatformSchemaContractMongoTests
         * calls MongoDbIndexConfigurations.EnsureIndexesAsync deliberately, to prove two things nothing else
         * can: that the production path still builds the WHOLE manifest, and that both startup DATA jobs
         * still run after being split out of it. It pays the full 82-collection cost exactly once, in a
         * fixed-name database it drops itself. Removing this entry does not fix anything; it makes the guard
         * red.
         */
        "services/Diten.Platform/tests/Diten.Platform.Application.Tests/Schema/PlatformSchemaContractMongoTests.cs"
    };

    [Fact]
    public void NoTestCreatesItsOwnDatabasePerRun()
    {
        /*
         * MUTATION GUARD: write `var databaseName = "x_" + Guid.NewGuid();` in any test file not on the list
         * — a new module's Mongo test, a copy-paste of an existing one — and this goes red with that file's
         * path in the message.
         */
        var offenders = TestSources()
            .Where(f => PerRunDatabaseName.IsMatch(f.Body) || PerRunDatabaseInline.IsMatch(f.Body))
            .Select(f => f.RelativePath)
            .Where(p => !KnownPerRunDatabase.Contains(p))
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "a Mongo test named its database with a fresh Guid — share one database and isolate by TenantId, "
            + "or add the file to KnownPerRunDatabase with a reason:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void PerRunDatabaseExceptionListStaysHonest()
    {
        // A stale exception is a hole: the file was fixed, the licence stayed, and the next violation slips in free.
        var stale = KnownPerRunDatabase
            .Where(p =>
            {
                var full = Path.Combine(RepoRoot(), p.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(full)) return true;
                var body = WithoutComments(File.ReadAllText(full));
                return !PerRunDatabaseName.IsMatch(body) && !PerRunDatabaseInline.IsMatch(body);
            })
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();

        Assert.True(stale.Length == 0,
            "these files no longer name a database per run (or no longer exist) — remove them from "
            + "KnownPerRunDatabase:\n" + string.Join("\n", stale));
    }

    [Fact]
    public void NoTestBuildsThePlatformSchema()
    {
        var offenders = TestSources()
            .Where(f => TestSideIndexBuild.IsMatch(f.Body))
            .Select(f => f.RelativePath)
            .Where(p => !KnownTestSideIndexBuild.Contains(p))
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "a test called EnsureIndexesAsync — that builds the entire platform schema (76 collections, 218 "
            + "index models) into a throwaway database. Let the shared test database carry the indexes once, "
            + "or add the file to KnownTestSideIndexBuild with a reason:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void SchemaBuildExceptionListStaysHonest()
    {
        var stale = KnownTestSideIndexBuild
            .Where(p =>
            {
                var full = Path.Combine(RepoRoot(), p.Replace('/', Path.DirectorySeparatorChar));
                if (!File.Exists(full)) return true;
                return !TestSideIndexBuild.IsMatch(WithoutComments(File.ReadAllText(full)));
            })
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();

        Assert.True(stale.Length == 0,
            "these files no longer build the platform schema (or no longer exist) — remove them from "
            + "KnownTestSideIndexBuild:\n" + string.Join("\n", stale));
    }

    /*
     * BL-482 (second half). A Mongo command reply read as `object` works on a standalone mongod and throws on a
     * replica set: the reply carries $clusterTime / operationTime (BSON Timestamps) and ObjectSerializer cannot
     * materialise one. In the BRD harness that throw came AFTER the per-run database existed, xUnit skipped the
     * dispose, and every test left a database behind — about fifty red tests that changed from run to run.
     *
     * MUTATION GUARD: write `await database.RunCommandAsync<object>("{ ping: 1 }");` in any test file → this names it.
     */
    private static readonly Regex CommandReplyAsObject = new(
        @"RunCommand(?:Async)?\s*<\s*(?:(?:System\s*\.\s*)?[Oo]bject\??|dynamic)\s*>",
        RegexOptions.Compiled);

    [Fact]
    public void NoTestReadsAMongoCommandReplyAsObject()
    {
        var offenders = TestSources()
            .Where(f => CommandReplyAsObject.IsMatch(f.Body))
            .Select(f => f.RelativePath)
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "these test files read a Mongo command reply as `object`/`dynamic`; on a replica set the reply carries BSON "
            + "Timestamps and the read throws. Use RunCommandAsync<BsonDocument>:\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void TheScanActuallySeesTheTestTree()
    {
        /*
         * ⚠ REPORTED, NOT PINNED — but with a floor. A guard whose scan silently collapses to zero files is
         * green forever and believed. The dialog-one-implementation guard was green for a whole session while
         * seeing a fifth of its surface; this floor is the lesson from it. The number moves as tests are
         * added, and that is fine. What must not happen is the scan finding nothing.
         */
        var files = TestSources().ToArray();
        Assert.True(files.Length > 200,
            $"the test-tree scan collapsed — it found {files.Length} C# files under */tests/*. "
            + "Verify the walker before trusting any result above.");
    }

    // ── scanning ───────────────────────────────────────────────────────────────────────────────────────────

    private sealed record SourceFile(string RelativePath, string Body);

    /// <summary>Every C# file in a test project, comments already stripped.</summary>
    private static IEnumerable<SourceFile> TestSources()
    {
        var root = RepoRoot();
        return Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Select(p => p.Replace('\\', '/'))
            .Where(p => !p.Contains("/obj/") && !p.Contains("/bin/") && !p.Contains("/node_modules/"))
            .Where(p => p.Contains("/tests/") || p.Contains(".Tests/"))
            // This guard is itself a test file that names both patterns; it must not report itself.
            .Where(p => !p.EndsWith("/MongoTestDatabaseGuardTests.cs", StringComparison.Ordinal))
            .Select(p => new SourceFile(
                Path.GetRelativePath(root, p).Replace('\\', '/'),
                WithoutComments(File.ReadAllText(p))))
            .ToArray();
    }

    /*
     * Removes `//` and comment blocks while KEEPING string literals, because the offending database name
     * normally lives inside one — `$"diten_brd_gsku_{Guid.NewGuid():N}"`. The scanner tracks string and char
     * literals only so that a `//` inside `"mongodb://localhost"` is not mistaken for a comment.
     * Approximate by design: raw string literals (`"""`) are treated as ordinary strings.
     */
    private static string WithoutComments(string source)
    {
        var output = new StringBuilder(source.Length);
        for (var i = 0; i < source.Length; i++)
        {
            var c = source[i];
            var next = i + 1 < source.Length ? source[i + 1] : '\0';

            if (c == '/' && next == '/')
            {
                while (i < source.Length && source[i] != '\n') i++;
                if (i < source.Length) output.Append('\n');
                continue;
            }

            if (c == '/' && next == '*')
            {
                i += 2;
                while (i + 1 < source.Length && !(source[i] == '*' && source[i + 1] == '/')) i++;
                i++;
                output.Append(' ');
                continue;
            }

            if (c == '@' && next == '"')
            {
                output.Append(c).Append(next);
                i += 2;
                while (i < source.Length)
                {
                    if (source[i] == '"')
                    {
                        if (i + 1 < source.Length && source[i + 1] == '"') { output.Append("\"\""); i += 2; continue; }
                        output.Append('"');
                        break;
                    }
                    output.Append(source[i]);
                    i++;
                }
                continue;
            }

            if (c == '"' || c == '\'')
            {
                var quote = c;
                output.Append(c);
                i++;
                while (i < source.Length && source[i] != quote)
                {
                    if (source[i] == '\\' && i + 1 < source.Length) { output.Append(source[i]).Append(source[i + 1]); i += 2; continue; }
                    if (source[i] == '\n') break; // unterminated: bail rather than swallow the rest of the file
                    output.Append(source[i]);
                    i++;
                }
                if (i < source.Length) output.Append(source[i]);
                continue;
            }

            output.Append(c);
        }

        return output.ToString();
    }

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
