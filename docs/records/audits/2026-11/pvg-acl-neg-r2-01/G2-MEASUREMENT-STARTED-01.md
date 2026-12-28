---
status: in-progress
work_package: WP-0230-DL12-ACL-NEG-01-R2
phase: measurement-only
---

# R2 G2 — tek ölçüm başladı

30 Kasım2026. Ayrı işçi /root/pvg_acl_neg_r1_preparation_recovery_01 normal host bağlamında 14:13:53.580299UTC (18:13:53 Baku) tek runner PID32380 başlattı. Root E makbuzunun bütün gerçek argv/cwd/PID/profil/GO/manifest alanlarını okudu. MEASUREMENT GO c2b9782635b35381b383d2af410365f1adb25b56814c0578dc157af7ce01a3fb, karar commit8c2f80b6007464aac05e110cc254e10e49743abd ve source01manifestbcf2 değişmez. Parent ortamı korundu; shell=false/hiddenchild. Bu kayıt başlangıç olgusudur, aşama veya tamamlanmış çift başarısı değildir. Final capture, ilk hata ve ayrı cleanup varsa aynen korunacak; E2/Root sonuç değerlendirmesi ayrıca yapılacaktır. Yalnız R2 IN_PROGRESS record güncellenir. İlk beklenmedik hatada STOP, retry/fix/sonraki vaka yok.

Özgün started.json 3751B/SHA30f1794e4009a5c2ae067cf1b36bc1af01ba028319604f0e7cb7bdb485a05483 aşağıda aynen aktarılmıştır; kullanılan model/efor unknown, istenen gpt-6.2-astra/high. Secret VALUE'lar yoktur.

```json
{
  "start_utc": "2026-11-30T14:13:53.580299+00:00",
  "pid": 32380,
  "cwd": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-01/ERP-vNext-git",
  "argv": [
    "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
    "-X",
    "utf8",
    "-B",
    "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/run_matrix.py",
    "--measurement-go",
    "C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git/docs/records/audits/2026-11/pvg-acl-neg-r2-01/MEASUREMENT-GO-01.md",
    "--measurement-go-sha256",
    "c2b9782635b35381b383d2af410365f1adb25b56814c0578dc157af7ce01a3fb",
    "--prepared-manifest-sha256",
    "bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e"
  ],
  "inherited_env_unchanged": true,
  "profiles": {
    "USERPROFILE": "C:\\Users\\epenc",
    "HOME": null,
    "LOCALAPPDATA": "C:\\Users\\epenc\\AppData\\Local",
    "APPDATA": "C:\\Users\\epenc\\AppData\\Roaming",
    "SystemRoot": "C:\\WINDOWS"
  },
  "inherited_git_names": [
    "GIT_CONFIG_COUNT",
    "GIT_CONFIG_KEY_0",
    "GIT_CONFIG_KEY_1",
    "GIT_CONFIG_KEY_2",
    "GIT_CONFIG_KEY_3",
    "GIT_CONFIG_KEY_4",
    "GIT_CONFIG_KEY_5",
    "GIT_CONFIG_KEY_6",
    "GIT_CONFIG_KEY_7",
    "GIT_CONFIG_KEY_8",
    "GIT_CONFIG_KEY_9",
    "GIT_CONFIG_VALUE_0",
    "GIT_CONFIG_VALUE_1",
    "GIT_CONFIG_VALUE_2",
    "GIT_CONFIG_VALUE_3",
    "GIT_CONFIG_VALUE_4",
    "GIT_CONFIG_VALUE_5",
    "GIT_CONFIG_VALUE_6",
    "GIT_CONFIG_VALUE_7",
    "GIT_CONFIG_VALUE_8",
    "GIT_CONFIG_VALUE_9",
    "GIT_PAGER"
  ],
  "GIT_KEY_values_compared_no_VALUE_output": true,
  "measurement_GO": {
    "path": "C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git/docs/records/audits/2026-11/pvg-acl-neg-r2-01/MEASUREMENT-GO-01.md",
    "bytes": 6407,
    "sha256": "c2b9782635b35381b383d2af410365f1adb25b56814c0578dc157af7ce01a3fb",
    "seven_fields": {
      "status": "decided",
      "work_packages": "WP-0230-DL12-ACL-NEG-01-R2",
      "phase": "measurement-only",
      "decision": "MEASUREMENT_GO",
      "prompt_sha256": "cb07e6e0f4c6c2acb517abf56fc6ec82e017312cd77f95e4f67432e09c996767",
      "matrix_sha256": "ff549d1dab16e696ce69624a21c50d82b57c20ac0743bf2736e9a6d67aedd4bf",
      "prepared_manifest_sha256": "bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e"
    }
  },
  "prepared_source_manifest_sha256": "bcf2a7c78fd0e43a543b40ddc1f3493d2726344da15f15b514d4159dbf45f32e",
  "frozen_six_file_hashes": [
    {
      "relative_path": "run_matrix.py",
      "bytes": 47988,
      "sha256": "6069cfee900680f4e1709187de5a83eb74a0743b7b21cf7810b0899b0ef19157"
    },
    {
      "relative_path": "observe-case.ps1",
      "bytes": 51486,
      "sha256": "c3e54204d7cf1ee43985725286f5ce1fd8e689d35e7b151961d4d5bc7e2c1509"
    },
    {
      "relative_path": "portable_metadata.py",
      "bytes": 13339,
      "sha256": "f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634"
    },
    {
      "relative_path": "INPUT-READ-MANIFEST-01.json",
      "bytes": 73350,
      "sha256": "c7698113f9d17e7f4b0ee607d9d484e9fd2b01365032c419df2103c540aed7e1"
    },
    {
      "relative_path": "LINKED-EVIDENCE-READ-01.json",
      "bytes": 188068,
      "sha256": "85dcfdb0059ec9ec48ac6df461e7a9508e6088585aa4ab6ea381a809f04a3079"
    },
    {
      "relative_path": "R2-PREPARATION-INPUTS-01.json",
      "bytes": 32078,
      "sha256": "ef39daa2288d6003a62c6242fce92cd2b0e63fa40ac8e59c2e87a29b15feec2b"
    }
  ],
  "ordinary_file_preflight_sha256": "eeffaa3ef8eda9c94bdda2a7ae818c66e0c594e3a00e104444104f8e88fcca83",
  "no_runtime_or_case_outputs_at_start": true,
  "requested_model_effort": "gpt-6.2-astra/high",
  "actual_model_effort": "unknown"
}
```
