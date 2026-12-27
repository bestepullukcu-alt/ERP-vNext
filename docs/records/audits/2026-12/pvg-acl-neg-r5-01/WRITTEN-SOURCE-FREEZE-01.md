# Test: R5 yazılmış tam kaynak — dış Root freeze01

2026-12-03 Asia/Baku. Ayrı yazar ilk9dosya teslimini bitirdi. Bu yalnız exact bayt sabitlemesidir; kaynak doğruluğu/kabul/build/runtime başarısı değildir. Bağımsız inceleme isteği aynı yerel committe, teslimden önce kaydedilir. Tam kaynaklar source_archive içinde korunur; normal input paketi değiştirilmeden review_archive içine alınmıştır.

```json
{
  "utc": "2026-12-03T08:44:36.753540+00:00",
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
      "bytes": 27831,
      "sha256": "9fe095d0e5374b89091d9a862f28dfffdfdb7d53f9deeb8991b1e1d46e5d1d44"
    },
    {
      "path": "TLAdapter.csproj",
      "bytes": 926,
      "sha256": "c2b435a7b93a00ed13c827f09c2cc1b5bfc82609cab91616fc50517d96d529d9"
    },
    {
      "path": "TLAdapter.cs",
      "bytes": 6861,
      "sha256": "db8051803ac5f004b8f7bbc6980b31dc60b14d8e2d23164b31687bf08b88d941"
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
      "bytes": 89679,
      "sha256": "21dfa22fbffde940e208358a05017a309414fee9e76d32bd98be3556ae6169cd"
    },
    {
      "path": "run-matrix.py",
      "bytes": 64022,
      "sha256": "7b550880ace2190f6ffa20626a25f6ccb1b99608bf0ca954a9cdc49071d64c32"
    },
    {
      "path": "source-manifest.json",
      "bytes": 121209,
      "sha256": "173c512311faf65983ce95e0d75869151273abe8e4a5b46c1e60d3806ff4a10a"
    }
  ],
  "manifest_self_hash_only_in_external_Root_freeze": true,
  "source_archive": {
    "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\VT-R5-WRITTEN-SOURCE-01.zip",
    "bytes": 83712,
    "sha256": "ae01a595ebd1980d0e849dda9660611d1aa3d34d725bf6f50ffd1425ff54b64a"
  },
  "no_compiler_SDK_native_subject_or_prepared_program_run": true,
  "review_or_adoption_not_yet_done": true
}
```

```json
{
  "source_freeze_sha256": "89542e48c35b79288c904b137d7343856840928ca6c8a0f162b54e9837a1875d",
  "source_archive": {
    "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\VT-R5-WRITTEN-SOURCE-01.zip",
    "bytes": 83712,
    "sha256": "ae01a595ebd1980d0e849dda9660611d1aa3d34d725bf6f50ffd1425ff54b64a"
  },
  "review_archive": {
    "path": "C:\\Users\\epenc\\.codex\\visualizations\\2026\\11\\20\\01a1f7d8-bf54-7703-ae91-a8ba29312b0d\\verification-raw\\pvg-pr460-main-merge-01\\GOVERNANCE-REVALIDATION-EXECUTION-01\\VT-R5-WRITTEN-SOURCE-REVIEW-01.zip",
    "bytes": 5816459,
    "sha256": "967a46c4a6fb6f5afdf08c4bfe7290ade4efa614ce9b3bb624f59f74d545b469",
    "members": 8
  },
  "all_nine_files_stable_on_final_reread": true,
  "archive_CRC_and_all_MANIFEST_rows_checked": true,
  "canonical_normal_input_unchanged": true,
  "packaging": "Root mechanical external-source freeze + unmodified normal production input ZIP; not review_zip.py module-pack export",
  "no_verdict": true
}
```
