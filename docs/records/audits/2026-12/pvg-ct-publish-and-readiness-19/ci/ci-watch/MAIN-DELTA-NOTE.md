# Fixed main delta authority check

Observed 2026-12-23T09:08:26.360202+00:00 UTC (2026-12-23 13:08:26 Asia/Baku). GitHub compare: 9b106218ba07e772fb16e1fa325435f31a4da1ab...86cec005202583977e711a194f2238f40d7190b7.

The comparison was ahead by 2 commits, behind by 0; merge base was exactly 9b106218ba07e772fb16e1fa325435f31a4da1ab. Both commits were returned on one page: implementation 1df2b398185690e51ebda68dbcfbed6c0b98519c (run_record: mask home folder and machine name while writing), followed by merge 86cec005202583977e711a194f2238f40d7190b7 (PR 570).

The two returned changed paths were scripts/run_record.py (modified, +240/-19) and scripts/tests/test_run_record_mask.py (added, +323). No requested authority source changed in this fixed delta: AGENTS.md, Control Tower card/SOP, .antigravity rules or named pack_approval/ct_queue/prompt_gate/acceptance_record/verify_module_id scripts, execution approval registry, and PVG domain config/packs/queue sources for 231/232 were absent from the changed paths. This is a filename-level finding; unrelated implementation content was not reviewed. No new authority policy affecting the author pack checks was observed in this delta.

The GitHub compare file list has a 300-file cap and is returned on the first page; only 2 files were returned, so that cap was not reached. Commit pagination used per_page=100, with a maximum of 20 pages; all 2 total_commits were returned on page 1. Relevant patch excerpts would be capped at 16000 characters and missing patches would be recorded, but no returned file matched the requested authority sources, so no patch interpretation was needed. The scope is this fixed pair of SHAs, rather than a fresh live-main observation or an exhaustive audit of repository behavior.

Existing pinned-S/local-origin-main evidence remains historical and readiness-only. This comparison does not establish current normal-dispatch PASS, product acceptance, or merge authorization. No source edit, fetch, local ref change, merge, PR write, CI rerun or cancellation occurred. Prior evidence was preserved.

Evidence: MAIN-DELTA.json. Helper: main_delta_read.py (GET compare only).
