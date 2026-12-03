# Test: source03 — yalnız offline derleme için koşullu Root benimseme ve GO

2026-12-03 Asia/Baku. Root iki tam raporu ve exact kaynak02→03 diff7651B/97336dd3 okudu, physical9/archive/freeze ve manifest8 pinlerini, Python AST12806/XML3 ve mevcut controltool literal bağlarını bağımsız doğruladı. İki raporun yalnız compile-candidate hükmü benimsenir; HIGH02-F1 exact2argv+dotnetpin guard kapanışı kabul, HIGH02-F2 **AÇIK/runtime engeli**. Yeni geçmişsiz HIGH03-R1 raporundaki F-1 aynı V eksikliğidir; önceki version F1 ile karıştırılmaz. Bozulan HIGH03 oturumu bu benimsemeye dahil edilmez. Üç girişteki kaynak retleri konfigürasyon/JSON/env/CLI ile açılamaz; bunlar kaldırılmaz. Root ek kaynak bulgusu: TLAdapter.cs45–46 ve Driver.cs246–250, RunTests/StartSession ilk E1 hatasını EndSession E2 hatasıyla örtebilir; Root numaralı kod okumasıyla teyit etti. Bu latent first-error kusuru da runtime öncesi onarım gerektirir; bu derleme GO ile kapatılmaz. Genel kaynak/runtime uygunluğu, V producer veya16stage başarısı yok. Bu dar benimseme yalnız aşağıdaki immutable planla3csprojofflinecompile denenmesine yeter; assembly çalıştırma izni vermez.

Sahibin onayladığı method03+GATE-ADDENDUM-01 aynı yöntem sonraki Root fazları için tekrar insan sözü istemez. Bu sadece mevcut üç projenin derlenmesidir; V telemetri/API/scope eklenmez. Pack/domain/AC45/22+21genuineprofile/originalbudget/8mutant/16stage/identity/cleanup kuralları değişmez. Kaynak3taminceleme ve Root benimseme sonrası bu ayrı açık COMPILE_ONLY_GO verilir. Worker aynı profile ve yalnız listelenen compilercontrol path delta ile SDK sürümünü, sonra3restore+3build'i birerkez dener; ilk hata STOP. Source9 sabit. Newoutputroot `vt-compile03` başlangıçta yok/nonreparse. Henüz gerçek compiler çıkışı yok; çalışma PASS/ACCEPTED/Done verilmez.

Ham11asıl+MANIFEST 173561B/SHA980bd2b1b0840cfa2356b41114b5e0fa227821ffeafa9b51f9a46d9f50ef8e6e. Bu kaydın GO/plan gövdeleri aşağıda tamdır; yalnız bu exact plan, sonraki farklı komuta/fixe/retryye izin vermez.

```json
{
  "utc": "2026-12-03T10:23:28.662400+00:00",
  "issuer": "/root PVG CT",
  "decision": "COMPILE_ONLY_GO",
  "conditional_source_adoption": "exact source03 only for separate three-project offline compilation; not general runtime-ready adoption",
  "source_manifest_sha256": "8e7d6ceee03348757fc2f8f4448123b852e0f28cc383b1554996f96de9ed6344",
  "plan_sha256": "1565253f31c1c068b846562d23bddc188ff527de94cb573b45482f6afe919499",
  "plan": "VT-R5-SOURCE03-COMPILE-PLAN-01.json",
  "review_pins": [
    {
      "file": "VT-R5-WRITTEN-SOURCE-REVIEW-03.md",
      "sha256": "25bb27b390101d51262c89b2d7bfbc7a8feb0f67b67e2c4fd2cc5617fb97702d"
    },
    {
      "file": "VT-R5-WRITTEN-SOURCE-REVIEW-03.proof.json",
      "sha256": "0215cfc07d89567d60ef5389a39ca77b8b918d7c6ad6a4fc18750164d26887e1"
    },
    {
      "file": "VT-R5-WRITTEN-SOURCE-HIGH-03-R1.md",
      "sha256": "b1a443115be8424f0b0784c5d171bf239faf4e84565684b10c0e8246ffaff081"
    },
    {
      "file": "VT-R5-WRITTEN-SOURCE-HIGH-03-R1.proof.json",
      "sha256": "b0d61141eb8afa4d7758aee2886f9447ee549f0c179c61e8c69535c610b490f5"
    }
  ],
  "F2_OPEN": true,
  "runtime_test_measurement_native_Job_IPC_prepared_assembly_execution_GO": false,
  "source_changes_allowed": false,
  "push_PR_mainmerge_GO": false
}
```

```json
{
  "phase": "OFFLINE COMPILE ONLY / no prepared assembly execution",
  "work_package": "WP-0230-DL12-ACL-NEG-01-R5",
  "source_manifest_sha256": "8e7d6ceee03348757fc2f8f4448123b852e0f28cc383b1554996f96de9ed6344",
  "source_freeze": {
    "utc": "2026-12-03T10:05:28.472646+00:00",
    "source_author": "/root/pvg_r5_source_author_01",
    "phase": "source-only",
    "output": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03",
    "files": [
      {
        "path": "Driver.csproj",
        "bytes": 454,
        "sha256": "8a17e147912c9e277fd6511dffebc98841153ac87924ced35a44d16c6cb0fa04"
      },
      {
        "path": "Driver.cs",
        "bytes": 29929,
        "sha256": "23bd69a305290520631a9a097bac695b95e29d3ab2eb54898ecdcd18c23549dd"
      },
      {
        "path": "TLAdapter.csproj",
        "bytes": 926,
        "sha256": "c2b435a7b93a00ed13c827f09c2cc1b5bfc82609cab91616fc50517d96d529d9"
      },
      {
        "path": "TLAdapter.cs",
        "bytes": 7288,
        "sha256": "d89ad13dc05082d3b1a9b0f1335866b1392e6b7f591a691eeee3d354df0f303b"
      },
      {
        "path": "JobInterop.csproj",
        "bytes": 394,
        "sha256": "ab77a2002142ad6ad41fa309c0a4f805449bcd45f069e7987a1a6d087d08682d"
      },
      {
        "path": "JobInterop.cs",
        "bytes": 10301,
        "sha256": "00f3f1aafe42e66be95d09c48a8037e6fc41916aea6c21cb407bc1680bd7110b"
      },
      {
        "path": "observe-case.ps1",
        "bytes": 95963,
        "sha256": "15ace86f3a7a99015da78ea45165171fb4a28dc7b026d1aae3c6afde75f8f080"
      },
      {
        "path": "run-matrix.py",
        "bytes": 82034,
        "sha256": "24f711869dac5c50d5e9303d1d0cc9cbff2abd7caabd0450608eb576c287a84d"
      },
      {
        "path": "source-manifest.json",
        "bytes": 270514,
        "sha256": "8e7d6ceee03348757fc2f8f4448123b852e0f28cc383b1554996f96de9ed6344"
      }
    ],
    "manifest_self_hash_only_in_external_Root_freeze": true,
    "source_archive": {
      "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\VT-R5-WRITTEN-SOURCE-03.zip",
      "bytes": 112835,
      "sha256": "13d36a2083464d1da9ad2ef3c5213952ec879503b7759f0550119aa039c61c94"
    },
    "no_compiler_SDK_native_subject_or_prepared_program_run": true,
    "review_or_adoption_not_yet_done": true,
    "source_iteration": "03",
    "source02_manifest_sha256": "f1fc74f530f6cf4c4e663267ec04354a1454dcef3a9bbad68a836d190588247a",
    "five_nonrepair_files_unchanged": true
  },
  "source_root_readonly": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03",
  "owned_new_output_root": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03",
  "cwd": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03",
  "directories": [
    "tmp",
    "cli-home",
    "packages",
    "http-cache",
    "scratch",
    "obj/Driver",
    "obj/TLAdapter",
    "obj/JobInterop",
    "bin/Driver",
    "bin/TLAdapter",
    "bin/JobInterop"
  ],
  "configuration_files": {
    "NuGet.Config": {
      "utf8": "<configuration><packageSources><clear /></packageSources><fallbackPackageFolders><clear /></fallbackPackageFolders><packageSourceMapping><clear /></packageSourceMapping></configuration>\n",
      "sha256": "677ca1a50f3931258d859c1056ef23b4b75cc36d55934e63e5d248fe9004a4b1"
    },
    "global.json": {
      "utf8": "{\n  \"sdk\": {\n    \"version\": \"8.0.428\",\n    \"rollForward\": \"disable\",\n    \"allowPrerelease\": false\n  }\n}\n",
      "sha256": "5e034b2ed8e5eadc854e06f191f77a859fcc724cc50b9b5f364fc01352dd6419"
    }
  },
  "environment_policy": "inherit genuine process environment, then apply ONLY listed compiler-control delta; no global mutation or CLR/GIT sanitizer; never print environment values",
  "compiler_control_env_delta": {
    "TEMP": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\tmp",
    "TMP": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\tmp",
    "DOTNET_CLI_HOME": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\cli-home",
    "NUGET_PACKAGES": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
    "NUGET_HTTP_CACHE_PATH": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\http-cache",
    "NUGET_SCRATCH": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\scratch",
    "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
    "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
    "DOTNET_NOLOGO": "1",
    "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true"
  },
  "tools_file_preflight": "VT-R5-COMPILE-FILE-PREFLIGHT-01.json",
  "required_current_startup_build_override_checks": "all listed nonempty values must still be absent; unexpected modifier/source change/reparse/global import stops before SDK launch",
  "pinned_tool_files": [
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
      "bytes": 157480,
      "sha256": "d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
      "bytes": 841512,
      "sha256": "7a842f692cef72d058a8f0adb2c5e114fab9b82550fbbb421d476c20d23cc465"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Roslyn\\bincore\\csc.dll",
      "bytes": 141096,
      "sha256": "deb0288d0aadc70bb43bda943401e7a8e4cd284e2645f90141a91378f9dc493b"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Sdks\\Microsoft.NET.Sdk\\Sdk\\Sdk.props",
      "bytes": 2483,
      "sha256": "42878b86cad87994fc6341bc1dd37a2dbef2942a719f7d7573d5a5cfb792ea36"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Sdks\\Microsoft.NET.Sdk\\Sdk\\Sdk.targets",
      "bytes": 4698,
      "sha256": "308cd0c7350110cb84bf1bf3a4d62b62721ef52243446dfdfe84c5f10deb53bb"
    }
  ],
  "SDK_reference_pins": [
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
      "bytes": 157480,
      "sha256": "d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Microsoft.TestPlatform.VsTestConsole.TranslationLayer.dll",
      "bytes": 268072,
      "sha256": "d758dee18209f7c1fbd5b3b34108431956e9e2aecef68ff552c3c96b0f5798c0"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Microsoft.VisualStudio.TestPlatform.ObjectModel.dll",
      "bytes": 706344,
      "sha256": "0c9f928ac7b907d7f993cf3a91bd848f880dfeae95742e590f1ddc55ec3e2be2"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\Microsoft.TestPlatform.CrossPlatEngine.dll",
      "bytes": 698152,
      "sha256": "9ba56af181e71b88aa7ad8a4d8adf37d4080fd37793445052160e756c4a9c941"
    },
    {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\vstest.console.dll",
      "bytes": 669520,
      "sha256": "ed5326a21a80efa547f22563306b6e3f72d053861e50b90e286aa1159cd50845"
    }
  ],
  "commands": [
    {
      "id": "sdk-version",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "--version"
      ],
      "expected_exit": 0,
      "expected_stdout_stripped": "8.0.428"
    },
    {
      "id": "Driver-restore",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\Driver.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\Driver/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\Driver/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\Driver/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\Driver\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Restore"
      ],
      "expected_exit": 0
    },
    {
      "id": "Driver-build",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\Driver.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\Driver/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\Driver/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\Driver/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\Driver\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Build"
      ],
      "expected_exit": 0
    },
    {
      "id": "TLAdapter-restore",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\TLAdapter.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\TLAdapter/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\TLAdapter/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\TLAdapter/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\TLAdapter\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Restore"
      ],
      "expected_exit": 0
    },
    {
      "id": "TLAdapter-build",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\TLAdapter.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\TLAdapter/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\TLAdapter/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\TLAdapter/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\TLAdapter\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Build"
      ],
      "expected_exit": 0
    },
    {
      "id": "JobInterop-restore",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\JobInterop.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\JobInterop/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\JobInterop/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\JobInterop/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\JobInterop\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Restore"
      ],
      "expected_exit": 0
    },
    {
      "id": "JobInterop-build",
      "argv": [
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
        "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\sdk\\8.0.428\\MSBuild.dll",
        "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-launcher-source-preparation-03\\JobInterop.csproj",
        "/nologo",
        "/nodeReuse:false",
        "/maxcpucount:1",
        "/p:BaseIntermediateOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\JobInterop/",
        "/p:MSBuildProjectExtensionsPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\obj\\JobInterop/",
        "/p:BaseOutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\JobInterop/",
        "/p:OutputPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\bin\\JobInterop\\Debug\\net8.0/",
        "/p:ImportDirectoryBuildProps=false",
        "/p:ImportDirectoryBuildTargets=false",
        "/p:ImportDirectoryPackagesProps=false",
        "/p:MSBuildEnableWorkloadResolver=false",
        "/p:RestoreConfigFile=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\NuGet.Config",
        "/p:RestoreSources=",
        "/p:RestoreFallbackFolders=",
        "/p:RestorePackagesPath=C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\vt-compile03\\packages",
        "/p:RestoreNoCache=true",
        "/p:RestoreDisableParallel=true",
        "/p:NuGetAudit=false",
        "/p:UseSharedCompilation=false",
        "/p:BuildProjectReferences=false",
        "/p:Configuration=Debug",
        "/target:Build"
      ],
      "expected_exit": 0
    }
  ],
  "wall_budget_seconds": 300,
  "outer_budget_seconds": 420,
  "execution_policy": "sequential once only; every command bounded by remaining300s; first nonzero/version mismatch/unexpected change STOP, raw preserved, no retry/install/sourcefix; no own DLL/EXE load/run, no V/H/test/observer/runner/classifier/native/Job/IPC/probe/port",
  "compiler_lifetime": "nodeReuse=false, UseSharedCompilation=false, maxcpucount1. On timeout stop, preserve direct owned tool exit/timeout; no foreign/by-tree/PID census cleanup and no absence PASS. No successful completion claim with unresolved compiler children.",
  "outputs": "raw stdout/stderr per command, exact argv/cwd/timestamps/actualexit/timeouts, produced file inventory and artifactSHA, source9 before/after/hash unchanged, compile verdict limitations. No new helper/code/parser program; host orchestration in tool cell permitted.",
  "report_files": [
    "COMPILE-RESULT-03.md",
    "COMPILE-RESULT-03.proof.json"
  ],
  "F2": "OPEN; runtime/test/measurement source locks remain unmodified. Compiler success never closes actualVproof."
}
```
