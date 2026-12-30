# Local development environment

Measured notes for running the stack locally. Written because each of these has already cost someone a debugging
session that ended in "the feature is broken" when the feature was fine and the environment was not.

There was no dev-setup document in this repository before 2026-08-11; this is a starting point, not a complete
one. Add what you hit.

## Service-to-service trust (MDM → Auth → Platform)

Submitting a Global Product for approval needs a signing key pair, a service client and three settings files that
are **not** in the repository. One command creates them (git-ignored, owner-only); until it has been run a submit
answers 503 and writes nothing. See [service-trust-chain-runbook.md](service-trust-chain-runbook.md).

```bash
scripts/dev/setup-service-trust.sh --tenant-id <tenant id> --approver-user-id <approver user id>
```

## Mail — Mailpit

Dev SMTP is Mailpit on `localhost:1025`, with its web UI on `http://localhost:8025`. `appsettings.Development.json`
points `Smtp` there.

```bash
brew services start mailpit
```

**Start it so it accepts the dev credentials.** `appsettings.Development.json` sends a dummy username/password,
and Mailpit announces no AUTH by default — MailKit then throws `NotSupportedException` before anything is sent:

```
smtp.provider.send.failure    ExceptionType="NotSupportedException"
notification.dispatch_failed  ReasonCode="PROVIDER_REJECTED_RETRY_PENDING" Status=400
```

That is an environment mismatch, not a product defect. Run Mailpit with:

```bash
mailpit --smtp-auth-accept-any --smtp-auth-allow-insecure
```

(If Mailpit runs as a brew service, put those flags in its service definition, or run it in the foreground while
testing notifications.)

Measured consequence when this is wrong: the notification is refused at the transport, and any scheduled job that
treats "attempted" as "delivered" loses the work. BL-065 hardened the due-soon sweep against exactly this — the
claim is now released and retried — but the emails still will not arrive until Mailpit accepts the credentials.

## Eventing — RabbitMQ

Cross-service work (provisioning, the tenant bridge, outbound emails) needs the broker, and
`appsettings.Development.json` already selects it (`Eventing:Transport = RabbitMQ`, `localhost:5672`).

```bash
brew services start rabbitmq
```

Without it, events queue and nothing downstream happens — silently, from the UI's point of view.

## Background jobs are OFF by default

Two flags guard every recurring job, but only one of them is really holding it in Development:
`BackgroundJobs:RegisterStandardJobs` ships **true** in both `appsettings.json` and
`appsettings.Development.json`, so the per-job entry in `BackgroundJobs:EnabledJobs` is the switch that matters.
Production has a larger gate — `BackgroundJobs:Enabled` is **false** in the base file, so the scheduler itself does
not run there.

So "the reminder never arrived" / "recurrence does nothing" is a configuration question before it is a defect:

```jsonc
"EnabledJobs": {
  "Diten.Platform.MOD-0024.TaskDueSoonSweepJob": true,     // BL-065 due-soon reminders
  "Diten.Platform.MOD-0024.TaskRecurrenceSweepJob": true   // recurring task generation
}
```

The time-entry jobs (MOD-0280-FU01) are ON in `appsettings.Development.json`; production turns each one on in its own
configuration — the base `appsettings.json` keeps them off:

| Job id (`EnabledJobs` key) | Cadence | What stops without it |
|---|---|---|
| `Diten.Platform.MOD-0280.TimerMidnightCloseJob` | every 15 min | the "your timer ran until midnight" e-mail (the close itself also happens on the next read) |
| `Diten.Platform.MOD-0280.TimesheetDecisionSweepJob` | every 15 min | approvals are applied only when someone opens the week or the approvals page |
| `Diten.Platform.MOD-0280.TimesheetReminderJob` | hourly | the Monday reminder — the Settings page warns when the tenant switch is on and this job is off |

Trigger a run without waiting for the hour: the Hangfire dashboard at `/hangfire` → Recurring Jobs → **Trigger
now**.

## Notification language

A dispatch is sent in the TENANT's configured language, not the reader's and not the browser's: the chain is
`Tenant.Settings.Language` → `Tenant.DefaultLanguage` → `"en"`. `TenantManagement:DefaultLanguage` is `"en"` in
`appsettings.Development.json`, so a locally provisioned tenant gets English mail even while the UI is Turkish.
That surprised a live verification round; see BL-068 for the product question behind it.

## Module self-registration credential (MDM → Platform)

At startup MDM pushes its module manifests (`product-item-sku-master`, `legal-entity`) to Platform over a
**dedicated per-service credential** — headers `X-Module-Registration-Credential-Id` / `-Credential`, validated by
`ModuleRegistrationCredentialAuthenticator`. This is NOT the legacy `X-Internal-Api-Key`: MDM's
`PlatformRegistration:InternalApiKey` is only the audit/event key and is never a registration fallback. DevEnablement
still uses the old key; MDM does not.

Four values must be set, all in `appsettings.Development.json`, and the identifier + secret must match byte-for-byte
across the two services:

| Service | Key | Dev value |
| --- | --- | --- |
| MDM | `PlatformRegistration:ModuleRegistrationCredentialIdentifier` | `ditenmdmservice` |
| MDM | `PlatformRegistration:ModuleRegistrationCredentialSecret` | the shared local-dev key (same string as `InternalApiKey`) |
| Platform | `ModuleRegistrationCredentials:Mdm:Identifier` | `ditenmdmservice` (ordinal-equal to MDM's) |
| Platform | `ModuleRegistrationCredentials:Mdm:ActiveSecret` | the same shared local-dev key |

The identifier is a free-form, non-secret label; the code fixes no particular value, only that both sides carry the
same string. The secret value stays in the untracked `appsettings.Development.json` on both sides and is never
written into a tracked file — reuse the local-dev key already present there. If any of the three MDM/Platform fields is blank, MDM logs
`Module self-registration skipped: dedicated Platform registration credential is not configured.` (or Platform 401s a
blank/mismatched identifier) and neither MDM module reaches the catalog. Base `appsettings.json` keeps the keys as an
empty skeleton — the real values live only in the untracked `appsettings.Development.json`.

**Rotating the secret without downtime:** set Platform's `ModuleRegistrationCredentials:Mdm:PreviousSecret` to the
outgoing secret and `PreviousValidUntilUtc` to a future instant — the authenticator accepts the `ActiveSecret` OR a
`PreviousSecret` still inside that window — then roll MDM's `ModuleRegistrationCredentialSecret` (and Platform's
`ActiveSecret`) to the new value before the window closes. `IsRevoked: true` hard-disables the credential immediately.

## Employee field protection keys (HCM)

HCM stores the date of birth, the personal e-mail and the phone of an employee encrypted, and it has **no** built-in development
key: on a computer without the keys below it does not start. The log then names the missing setting, never a value.

Make two different keys of 32 random bytes and keep them. Records written with a key are unreadable without it, and the service
also refuses other bytes under a version name it has already seen in that database.

```bash
openssl rand -base64 32   # once for the encryption key, once more for the digest key
```

Give them to the process as environment variables. Never write them into a tracked file.

| Variable | Content |
| --- | --- |
| `Hcm__EmployeeProtection__EncryptionKeys__k1` | the first key |
| `Hcm__EmployeeProtection__DigestKeys__k1` | the second key; the same bytes in both places are refused |
| `Hcm__EmployeeProtection__CurrentEncryptionKeyVersion` | `k1` |
| `Hcm__EmployeeProtection__CurrentDigestKeyVersion` | `k1` |

A version name is lower-case letters and digits only.

HCM writes a record together with its history and its audit row, so the MongoDB it uses has to be a **replica set**; one member is
enough. On a server that is not one the service does not start and says so.

**Artificial employees.** The screens cannot create an employee yet. `Diten.HcmService.LocalSeed` writes a few. It takes the same
key variables and only a database on this computer whose name starts with `hcm_tmp_`; it refuses everything else.

```bash
export Mongo__ConnectionString=<local address>  Mongo__DatabaseName=hcm_tmp_<name>
dotnet run --project services/Diten.HcmService/tests/Diten.HcmService.LocalSeed -- seed <tenant id>
dotnet run --project services/Diten.HcmService/tests/Diten.HcmService.LocalSeed -- count-legacy
```

Start HCM with the same two `Mongo__` variables to see the records.
