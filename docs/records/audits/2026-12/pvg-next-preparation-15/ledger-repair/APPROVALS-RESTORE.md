# Approvals CR restoration candidate

Scope extended explicitly by Root to the same metadata reconciliation; no repository/index/ref/config mutations. H2 source and candidate freeze snapshots are identical and clean: `1127ffc348273436095c7e73b6e6a38de5c0408c`. B remains `9b106218ba07e772fb16e1fa325435f31a4da1ab`.

Candidate `approvals.tsv`: SHA256 `8716dc734826faec606047abb5a2b6ed191ea11f44704445ce9cbea6efec9d90`; 116896 bytes; 174 rows including header; 7 CRLF; raw Git blob `6ccf43422df4f71c27fa0fb723087c6e3dafa66f`. Restored CR at rows 153, 158, 159, 160, 161, 163, 172. Main prefix plus exactly 1 existing BC suffix row.

All three ledgers were read as exact Git blobs first. Reviews and append-only-exceptions have exact raw main prefix at H2. Approvals alone fails raw prefix; all three pass LF-normalized logical prefix. Detailed bytes and CR counts are in proof.json.

Unmodified existing production merge_append_only.py CLI used exact MB / BC / B inputs; candidate is main bytes plus existing branch suffix. Candidate normalized bytes, row order and multiset equal H2 exactly. Every changed row restores only its existing main CR; no row text, identity, value, approval/revoke/verdict/persona/signature, order or count changes. No new record/exception is created. Candidate metadata and exact changes follow in proof.json.

Default clean filtering would remove the restored CR; command-local core.autocrlf=false preserves raw blob. Root may use `git -c core.autocrlf=false add -- execution/approvals/approvals.tsv` and must independently verify staged bytes. Permanent config/attributes changes and hook bypass are unnecessary.

First stripping command is unmeasured: BC already has LF while MB/main retain CRLF. No exclusive attribution to this merge/driver. Actual H0 gate exit 1 and both findings are preserved in ../history-before.json. This task did not rerun history. Final H3 exact normal metadata gate, CI and security remain Root responsibilities; no green gate is inferred.

Review intended inherited Codex; actual model/effort unknown/unmeasured. No new tool/checker/product implementation or test/build/install run.
