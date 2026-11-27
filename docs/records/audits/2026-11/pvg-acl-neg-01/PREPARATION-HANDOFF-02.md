# WP-0230-DL12-ACL-NEG-01 SOURCE02 preparation handoff

Lane PVG-ACL-NEG-01; separate testing worker /root/pvg_acl_neg_measurement_01. Requested inherited/high; actual model/effort unknown. Preparation only; MEASUREMENT GO remains absent. No SDK, tests, classifier, native observer acquisition or scratch/Git mutation occurred.

This revision makes only the two adopted P1 corrections in orchestration review01 SHA f972fd7b70c6e597f7e9f6334a620fc6eb87a50afc8f81fc0186e27bf2daaf59 and the compatible runtime-manifest/static-receipt/freeze changes. Root's disposition was read in full with no objection. No new probe, package, framework, P/Invoke, privilege, fixture or scope is introduced.

A: capture catches BaseException around stream opening, child start and wait. On the first exception it writes create-new first-capture-error.json before cooperative cleanup, stream closure or hashing. Original error/PID/argv/start facts remain independent. Cleanup and stream-close errors are separate. capture-state.json persists error/cleanup/actual exit/PID/live-or-unknown status before any file_row evaluation. Each stream metadata failure is separately recorded and causes STOP; it cannot overwrite the early first-error receipt. Live/unknown child streams receive no final hash claim. BaseException interruption follows the same bounded cooperative observer cleanup path. Inability to write evidence remains an explicit preservation error/STOP, not an absence or RED claim.

B: Stop-Owned gets and retains the same Process object's SafeHandle before creation/image checks. Missing/invalid/closed handle fails without Kill. Existing CIM ownership checks remain; StartTime/MainModule verification and Kill/Wait/Dispose remain on that same pinned Process object. There is no new native probe, by-name/tree kill or external API.

The only changed SOURCE01 live files are run_matrix.py and observe-case.ps1. SOURCE01-TO-SOURCE02.diff gives the complete exact diff, including the compatible reader change from PREPARED-SOURCE-MANIFEST-01.json to PREPARED-SOURCE-MANIFEST-02.json. SOURCE02-CHANGED-SOURCES-01.json binds before/after hashes. All other original25 live artifacts, including HANDOFF01/Manifest01/raw receipts, remain exact; the two original code versions are preserved in Root's immutable snapshot/ZIP. SOURCE01 is historical and is not the current live-source manifest. ZIP571ea12c23466bf72a721c32ff4c1fdb4dac2ac6a6f61d29bebb0c916d2b0bf5 and all25 snapshot members were byte rechecked without execution.

Parser f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634 is unchanged. IMMUTABLE-F-PARSER-READ03 remains its historical F byte-read evidence; it was not rerun. New Python/PowerShell STATIC-PARSE04 receipts bind the current source hashes and syntax-only results. Inspection/freeze source is included below and in the full manifest; no hidden dynamic code was used.

All eight cases, original matrix4d781503699cf5a1c67e33dc44bcaa353d6253da9fa711ebf2332571e061229e, coverage contract, G/F inputs, exact argv/env/cwd/TRX, source mutation/restore conditions, assertion/PE/PDB bindings, fixture0 versus actual fixture expectations, Mongo0, first-unexpected STOP and independent cleanup remain unchanged. SOURCE01 HANDOFF explains that unchanged contract and its bounded-read/polling limitations. Normal common456/exact35 GREEN remains F evidence; SOURCE02 creates no run result.

Current launch arguments remain unchanged except --prepared-manifest-sha256 must use the actual SHA of PREPARED-SOURCE-MANIFEST-02.json. Root supplies and measures its separate future MEASUREMENT GO path/hash outside this package. Runtime source/hash audit and independent finding closure remain pending. ParentE4/live, final Unix CI, F integration and later producer closure remain pending; R4 BLOCKED is unchanged. No VERIFIED/ACCEPTED/INTEGRATED/Done claim.

| Current source | SHA256 |
|---|---|
| freeze-preparation-02.py | 8ac67067f86b664de2c4a71cce50ad46f3048d2bd0817605761517b48ae531f3 |
| freeze-preparation.py | 93ffdb1cf3c5d90bb91158a087ded879e053e94cfac01baf6318590a948c2041 |
| inspect-powershell-source-02.ps1 | 27a5e7ffaab65de401e194129efed10b5fc041ae8adf0ca27b62e1d7761e817c |
| inspect-powershell-source.ps1 | b27ad7051aca71e296d8b92973d4973901875eb76f67b5d1cf1f46b8e1bdebf2 |
| inspect-prepared-source.py | f93078e311b566637ccc73988e30b227123cbea85856bd4a2ed8c3dbe95f9576 |
| observe-case.ps1 | 8e4ad1c462db9b67d37ea5baf324dc33aa64b60475b90719837b6f84e9b17d91 |
| portable_metadata.py | f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634 |
| prepare-read-01.py | 5d5bd17e6a1dba261bc0774ad754fd814105116140d2f5d4013f53e46a25d486 |
| read-execution-inputs.py | fd2ff0ac036738a06facd5b45efaeab2c54fe69aa32fb834987c36ddcd931a1e |
| read-linked-evidence.py | 0be57765806f658bf6d1c0fa2f6aefa920b1f8a6eac69997eeacbf4acdf90efe |
| run_matrix.py | bfcb031eaf55017868ea189fcb0403b777e785eda623234eea6b8b64d613acb3 |
