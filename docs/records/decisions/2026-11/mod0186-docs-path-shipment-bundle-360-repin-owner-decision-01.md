---
decision_id: MOD0186-DOCS-PATH-SHIPMENT-BUNDLE-360-REPIN-01
status: approved
decided_at_local: 2026-12-03
decided_by: Beste (bestepullukcu-alt, K2; MVP-6 / MOD-0186 owner), in the MVP-1 / MVP-5 Control Tower conversation
decision_source: owner answer "Evet" to WP-0186-DL6 §2 item 2, recorded as LL-2 in docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-07.md (CT writes the owner record and the authority row in a separate commit right after the DL-6 commit). The 3.6.0 contract ships with MOD-0186 DL-6 (b1f16257f).
payload_sha256: d1b4811b976450692b91c294079ddc5489ca777e5b45fb31dacd1b850e944996
approvedBy_value: current-role-user-message-2026-12-03
supersedes_binding: docs/records/decisions/2026-11/mod0183-docs-path-shipment-bundle-351-repin-owner-decision-01.json (that record is unchanged; the authority now binds this one)
---

# Docs-path authority — shipment-bundle 3.6.0 re-pin (owner decision, human record)

The machine-readable record is `mod0186-docs-path-shipment-bundle-360-repin-owner-decision-01.json` (same folder).
`docs/reference/architecture/docs-path-authority.json` binds it by path and SHA-256 `9eb5ea76c3033d7fae43c654cd378d339df9877efe110ee42a11a1fbaf5cbdb4`.

## What is approved

1. The canonical target `docs/analysis/contracts/shipment-bundle.openapi.yaml` re-pinned from
   `8f7564b30af0fdc05bd3b8cae1b66306c6bf1ec682955801c32766a86083e241` (3.5.1) to
   `6024d3f0738a4d55830ced9e97e7b4db41e4c6576ece3da6163e38ade615d7bb` — contract version **3.6.0** (MOD-0186 r12 §36.2, O-R11-1 option C;
   `SHIPMENT-BUNDLE-3.6.0.patch` applied by `b1f16257f`).
2. Nothing else: the carrier target (`carrier-semantics-v1.1.0.md`, `87557ef9…1fee`) and every sealed input are byte-identical, so the
   payload (`canonicalTargets` raw text + "\n" + `sealedInputs` raw text) is SHA-256
   `d1b4811b976450692b91c294079ddc5489ca777e5b45fb31dacd1b850e944996`. The method was re-checked on the 3.5.1 authority: it returns the
   3.5.1 record's `bb025a8a…35e3`.
3. The new annex `returns-semantics-v3.1.0.md` is not a canonical target (the authority targets only the YAML and the carrier annex).

## Limits

- If the YAML target, any seal or the payload changes, this approval does not carry over to the new hash.
- No policy, schema, reader or test change; no other target or seal. Measure in an LF checkout (DocsPathGuard hashes raw bytes).
- The draft `mod0186-docs-path-shipment-bundle-360-repin-owner-decision-01-DRAFT.md` is removed in the same commit.
