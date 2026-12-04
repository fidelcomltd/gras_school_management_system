# Project State

Last reconciled: 2026-09-21 by orchestrator (TASK-0088–0091 closed; TASK-0086 and TASK-0087 closed; contract `bb29ee1e…`) · no size cap, see
`## How to read and append to this file` at the bottom.

**This is the ledger. Read it whole — it is meant to be cheap enough to. Then read ONLY what your
card's `Reads:` line names out of `## Index`.**

## Product

**GRAS School Management System** — Golden Royal Ark School (nursery + primary, Nigerian
three-term session). Back office for config, pupils, admission, marks, results and pins, plus one
public page where a parent redeems a reg number + access pin to read a published result.
**Parents have no accounts.**

Authoritative spec: `product-specification/` rev 3.1, entry `index.md` (the school's `.docx` is
rev 1 and is **not** authoritative). Out-of-scope list: `00-document-overview.md` 3.2.

## Index

The router. Every file an agent might need, what it costs, who reads it, and the test for whether
to open it. **If the test does not apply to your card, do not open the file.**

### Rules — binding, one home each

| File | ~KB | Reader | Open it when |
|---|---:|---|---|
| `CLAUDE.md` | 5 | everyone | auto-injected; never open it deliberately |
| `.agent/rules/contract.md` | 5 | orchestrator, contract-guardian; a dev ONLY if `Contract impact` is not `none` | your card moves the contract, or you are running a drift check |
| `.agent/rules/gates.md` | 7 | whoever is about to run or report a gate | before running any gate, or reporting one. **Subagents: read section 1 and stop — you do not run the full gate** |
| `.agent/rules/wire.md` | 1 | both dev agents | always; it is one screen |
| `.agent/rules/auth.md` | 3 | whoever touches auth | your card touches sign-in, sessions, cookies, CSRF, refresh, logout, password or CORS |
| `.agent/rules/governance.md` | 5 | **orchestrator only** | writing or closing a card, reconciling this file, reporting to the human. Never load it into a dev dispatch |

### Specs — the two halves, never both

| File | ~KB | Reader | Open it when |
|---|---:|---|---|
| `.agent/spec/backend.md` (§6) | 3 | `backend-dev` | always, if you are backend-dev |
| `.agent/spec/frontend.md` (§7) | 3 | `frontend-dev` | always, if you are frontend-dev |
| `backend/AGENTS.md` | 10 | `backend-dev` | the concrete recipes behind §6. Section 4 is the endpoint recipe — read that section, not the file |
| `frontend/CONVENTIONS.md` | 17 | `frontend-dev` | the concrete conventions behind §7. Section 4 is the feature-folder layout. Read the section your card names |
| `frontend/HANDOFF.md` | 8 | `frontend-dev` | deliberate omissions and their reasons; only if your card questions why something is absent |
| `backend/docs/ASSUMPTIONS.md` | 25 | `backend-dev` | An INDEX since TASK-0057 (one to three lines per entry). Five sections: 1 decisions taken on recommendation, 2 decisions taken unasked, 3 open/needs-a-human, 4 defects found by the first real integration run, 5 verified facts. `grep -n "^### "` for the numbered item your card names |
| `backend/docs/assumptions/2026-Q3.md` | 95 | `backend-dev` | **NEVER whole.** Full text of the long `ASSUMPTIONS.md` entries under their numbers; open only the one an index line points to |
| `frontend/src/api/README.md` | 2 | `frontend-dev` | how the generated seam is shaped |

### Archives — full text behind this file's index lines

| File | ~KB | Open it when |
|---|---:|---|
| `.agent/decisions/2026-Q3.md` | 280 | **NEVER whole.** Your card names a decision; `grep` its TASK id |
| `.agent/decisions/2026-Q3-contract-deltas.md` | 45 | you need an approved contract delta verbatim — auth cookie attributes, CSRF construction and error codes live here |
| `.agent/drift/2026-Q3.md` | 68 | **NEVER whole.** A drift line below is about to be your problem; `grep` its date and subject |
| `.agent/contract-history.md` | 17 | reconciling hash history, or a promote looks out of sequence. The CURRENT hash is in `## Contract` below — that is all a normal dispatch needs |
| `.agent/ROADMAP.md` | 14 | sequencing the next card |
| `.agent/AUDIT.md` | 16 | auditing process compliance |
| `.agent/handoff/2026-09-27-hardening-cards.md` | 17 | the fresh-session prompt for the hardening cards (TASK-0060, 0068, 0058, 0046, 0056, 0057): each explained, order, process, gotchas |
| `.agent/memory/MEMORY.md` | 2 | shared Claude auto-memory index, auto-loaded once `README.md` setup is done; otherwise read it before a gate, a deploy, or a "tool is missing" conclusion |

### Contract

`contracts/openapi.json` is 420 KB. **Never load it.** `jq` the slice your card names:

```
jq '.paths."/api/v1/pupils"' contracts/openapi.json
jq '.components.schemas.PupilDto' contracts/openapi.json
jq '.paths | keys | length' contracts/openapi.json
```

## Layout

```
backend:   ./backend — solution SchoolManagement.slnx. Api / Application / Domain /
           Infrastructure under src/; Unit, Integration and Architecture tests under tests/.
           First real domain is Domain/Auth/ (TASK-0003); /api/v1/reference/* and /health/*
           remain scaffolding.
frontend:  ./frontend — Vite 8 / React 19 / TypeScript 6, package gra-school-portal, npm
           (lockfile committed). Design tokens, Base UI, axios transport in src/lib/http/,
           TanStack Query, Zustand, MSW, react-hook-form + zod, Playwright. Top-level:
           src/api/ app/ components/ config/ features/ lib/ stores/ test/.
           features/<feature>/ is the documented home for screens; features/auth/ is its
           first tenant (TASK-0021). screens/ DELETED 2026-09-06. shared/ EXISTS since 2026-09-14
           (`shared/forms/field-message.ts`, 13 cross-feature importers) — created by the commit
           promoting the first genuinely shared helper, never in advance (CONVENTIONS.md:126-130).
contract generator: Microsoft.Extensions.ApiDescription.Server/10.0.10 via
           backend/scripts/generate-openapi.ps1 -Promote — the ONLY sanctioned way
           contracts/openapi.json and CONTRACT.lock change.
client generator:   openapi-typescript@7.13.0 (types only, pinned exact, devDependency).
           generate-api-schema.mjs writes src/api/schema.d.ts (npm run generate:api);
           check-api-schema-drift.mjs is the drift check-2 gate. src/api/client.ts is the
           hand-written typed request helper over src/lib/http/.
repo:      git, branch main, origin https://github.com/maxcotech/school-management-proj.git
```

## Toolchain present on each dev machine

**Two Windows dev machines, both in use (human, 2026-09-25): keep the repo working on both.** Anything
machine-local (below, plus `~/.gras/`, user-secrets, `appsettings.Development.json`, `frontend/.env`,
`.claude/settings.local.json`) is set up per machine and never committed. Identify the machine with `hostname`.

| | Original machine | Second machine (`PC`, user `HomePC`, from 2026-09-25) |
|---|---|---|
| dotnet SDK | 10.0.100 | 10.0.112 (+10.0.401; `backend/global.json` selects 10.0.112) |
| node | 22.21.0 only | nvm-windows with 18/20/22/24/26: **`frontend/.nvmrc` pins 22.21.0** — without it the nvm proxy floats `frontend/` to 26, where `localStorage` is undefined and all 442 vitest tests fail |
| yarn / pnpm | 1.22.22 / ABSENT | ABSENT / present (neither used; npm only) |
| git | 2.51.1 | 2.55.0 |
| dockerd bind (WSL) | `tcp://0.0.0.0:2375` | `tcp://127.0.0.1:2375` (systemd `override.conf`) |
| answers from Windows | `localhost` only, NOT `127.0.0.1` | `127.0.0.1` only; `localhost` → `::1` hangs past the 750 ms probe |
| `$env:DOCKER_HOST` (user) | `tcp://127.0.0.1:2375` (broken there) | `tcp://127.0.0.1:2375` |
| `~/.gras/pg-test.txt` | present | ABSENT (hosted runs need it copied over first) |

Both answers are handled by `DatabaseAvailability`'s fallbacks (`$DOCKER_HOST` → `localhost` → `127.0.0.1`), so
neither machine needs `DOCKER_HOST` right. Common to both: pwsh ABSENT · psql ABSENT · gitleaks 8.30.1 · docker
**ABSENT ON THE WINDOWS HOST, LIVE IN WSL2** (Engine 29.8.1, Ubuntu). No Docker Desktop, no
`\.\pipe\docker_engine`, no `dotnet` inside WSL. (Corrected 2026-09-16: the old flat "docker ABSENT" was read as
"no container runtime anywhere", which is why the container path went unexercised for three weeks.)
**CORRECTED 2026-09-17: local `ci.ps1` runs were NOT container-backed. `~/.gras/pg-test.txt` (hosted Neon)
exists and the script prefers it over the container, so gates silently ran on Neon.** Human directive:
local container first, hosted ONLY on human confirmation per run (`rules/gates.md` §7; enforced by TASK-0078).
Testcontainers against the WSL daemon has been available since TASK-0065
(2026-09-16): 322 tests in ~4 min, and **proven green with the network physically disconnected** —
the WSL bridge survives the adapter going down. `POSTGRES_TEST_CONNECTION` still wins when set, and
CI still uses a service-container Postgres.

**PINNED — changing one side alone re-breaks CI (0024, 0026):** `global.json`
`rollForward: latestPatch` · gitleaks **8.30.1** in `backend-ci.yml` must equal local · Node
`22.21.0` · **`AnalysisLevel 10.0-All` plus `Microsoft.CodeAnalysis.NetAnalyzers` 10.0.100, forced
over the SDK copy by `backend/Directory.Build.targets`** · `TestingPlatformDotnetTestSupport=false`.
CI prints `dotnet --version`. Re-run the `/analyzer:` check in that targets file after any bump.

## Contract

**Current: `f9c8fadddc49c7b38aa4e6bd5346a78fb2b8f30fef209a9fba73c204da013d15`** · **170 paths** ·
**320 schemas** · api version `v1` · moved 2026-12-03: descriptions and examples only (state/LGA kept as typed, contact
phones may be foreign, temporary password example six digits).
Previous: `1b0bd2394bcb…` / 170 / 320, pupil import `mode` on 2026-11-23; `ffb0628e40b2…` / 170 / 319, contact phone nullable on 2026-11-23; `d2a04b957661…` / 170 / 319, date-of-birth descriptions drop the 2-20 age range on 2026-11-23; `c61c6dc3ffe8…` / 170 / 319, review fixes on 2026-09-30; `3812445d8c76…` / 170 / 319, `POST /sessions`'s description on 2026-09-30; `aad084f48991…` / 170 / 319, barred-person photographs on 2026-09-30; `996ac9bd64bb…` / 168 / 318, the assignment lifecycle description on 2026-09-28; `4ba23b8d6771…` / 168 / 318, the audit filter description on 2026-09-28; `296fc679b781…` / 168 / 318, copy-to-session on 2026-09-28; `2c1bb74e0aa9…` / 167 / 315, the assignments read surface on 2026-09-27; `33bceffe9bb0…` / 167 / 315, the pin, audit and settings-history reports on 2026-09-27; `bd8232a4ee86…` / 161 / 315, the register reports on 2026-09-27; `4504f7c67a20…` / 151 / 315, reports batch 3 on 2026-09-27; `8e0160ecb447…` / 145 / 315, reports batch 2 on 2026-09-27; `5d3d15064299…` / 137 / 315, the reports framework on 2026-09-27; `a83767532a21…` / 131 / 309, staff result printing on 2026-09-27; `72c1541cdf32…` / 130 / 309, the fee notice on 2026-09-27; `1ef0118011d4…` / 128 / 297, end-of-session promotion on 2026-09-27; `96dd3176edf2…` / 125 / 283, the register extras on 2026-09-27; `123603a11608…` / 124 / 283, the safeguarding sheet on 2026-09-27; `469259f9a155…` / 122 / 281, UI PR 3 on 2026-09-27; `8d449014bc4e…` / 121 / 279, UI PR 2 on 2026-09-27; `5cbf08b52147…` / 121 / 279, the app shell on 2026-09-26; `c5dbaee99c82…` / 121 / 279, pupil photographs and document scans on 2026-09-26; `f7743971ec50…` / 118 / 277, the same-day status undo on 2026-09-25; `757869b5f159…` / 117 / 276, status changes and transfers on 2026-09-25; `2eecd88bcdce…` / 114 / 267, the incomplete-records report (§6.5.12) on 2026-09-23; `467ac28eb684…` / 113 / 264, bulk pupil import (§6.5.13) on 2026-09-23; `2fc484bf7672…` / 110 / 256, the admission health override (§6.5.16) on 2026-09-23; `9c7d96f34365…` / 110 / 256, admissions sections C-F/H on 2026-09-23; `1e89286e9a96…` / 103 paths / 233 schemas, weekly reports on 2026-09-23; before that `0a74f0192c73…` (annual computation), `bb29ee1ebe04…` (pin printing), `5d01b0800150…` (pin batches), `b4bf1cf369f2…` (withdraw/reopen), `d1816d8c15b8…` (publication), `905632799f5c…` (TASK-0005b), `e7113c87a76b…` (TASK-0090), `584a4a3c9d5c…` (TASK-0088), `42d8e3b52ba4…` (TASK-0086), `9c2f8d55fe3a…` (TASK-0083), `8e3087d93f02…` (TASK-0072), `0ebca075110e…` (TASK-0071),
`84b46211e9fc…` (TASK-0077), `c5c4d6c6b8d4…` (TASK-0076), `57ea95b44bd4…` (TASK-0070), `152dc1c27db7…` (TASK-0069).

**Review-fix text verified mechanically** (`jq`, descriptions/examples stripped: `cmp` identical): examples and the signature description only. Client regenerated, No drift.

**Suggested times school opened verified mechanically** (`jq`, descriptions/examples stripped: `cmp` identical): `POST /sessions` description only. Client regenerated, No drift.

**Barred-person photographs additive verified mechanically** (`jq`, `MSYS_NO_PATHCONV=1`, `tr -d '\r'`, description/example/examples stripped, the additions deleted from the new side: `cmp` identical; tags unchanged; non-null probe on the new path): +2 paths (`POST /pupils/{pupilId}/barred-persons/photos`, `GET .../photos/{photoId}`), +1 schema (`BarredPersonPhotoDto`); `BarredPersonDto` gains response-required nullable `photoId` (in no request body), `BarredPersonInput` gains OPTIONAL `photoId`; the signature upload changed in description only. Client regenerated, No drift.

**Assignment lifecycle (TASK-0046 C) verified mechanically** (same recipe: `cmp` identical once descriptions are stripped; tags unchanged): `POST /admins/{id}/assignments` description only, naming the new 409s `role_assignment.role_archived` and `role_assignment.session_closed` (409 was already declared). Client regenerated, No drift.

**Audit filter description verified mechanically** (`jq`, descriptions/examples and `.tags` stripped: `cmp` identical; tags unchanged): `GET /audit-events` description only, and `/reports/audit`'s `action` parameter, now saying `action` and `entityType` match the whole code or the start of any part, ignoring case. Client regenerated, No drift.

**Copy-to-session (TASK-0046 B) additive verified mechanically** (same `jq` recipe; the new path and schemas deleted from the new side, `cmp` identical; non-null probe on each; tags unchanged): +1 path (`POST /assignments/copy-to-session`), +3 schemas (`CopyAssignmentsToSessionCommand`, `AssignmentCopyResultDto`, `AssignmentCopyRowDto`), 0 existing paths or schemas changed. Client regenerated, No drift.

**Assignments read surface (TASK-0046 A) additive verified mechanically** (same `jq` recipe: description/example/examples and `.tags` stripped, the new properties and their `required` entries deleted from the new side, `cmp` identical; non-null probe on each): 0 paths or schemas added; `RoleAssignmentDto` gains response-required `roleName`, nullable `sessionName`, `armNames`; `AdminAccountSummaryDto` gains response-required `rolesHeld`, `scopeSummary`; neither schema is in any request body (checked). Client regenerated, `check:api-drift` No drift.

**Reports framework additive verified mechanically** (same `jq` recipe, non-null probe on each new path and schema): +6 paths (`/reports/{broadsheet,merit-list,result-entry-progress}` and each `/export`), +6 schemas (`ReportDto`, `ReportColumnDto`, `ReportRowDto`, `ReportAlign`, `ReportOrientation`, `ReportRowKind`), tag `Reports` added, 0 existing paths or schemas changed.

**Reports batch 2 additive verified mechanically** (same `jq` recipe, non-null probe on each new path): +8 paths (`/reports/{grade-distribution,subject-performance,development-summary,fee-notice-audit}` and each `/export`), 0 schemas, tags unchanged, 0 existing paths or schemas changed.

**Reports batch 3 additive verified mechanically** (same `jq` recipe, non-null probe on each new path): +6 paths (`/reports/{annual-cumulative,promotion-list,pupil-record}` and each `/export`), 0 schemas, tags unchanged, 0 existing paths or schemas changed.

**Register reports additive verified mechanically** (same `jq` recipe, non-null probe on each new path): +10 paths (`/reports/{nominal-roll,enrolment-summary,guardian-contacts,outstanding-documents,admissions-pipeline}` and each `/export`), 0 schemas, tags unchanged, 0 existing paths or schemas changed.

**Final reports additive verified mechanically** (same `jq` recipe, non-null probe on each new path): +6 paths (`/reports/{pin-usage,audit,settings-history}` and each `/export`), 0 schemas, tags unchanged, 0 existing paths or schemas changed.

**Result printing additive verified mechanically** (same `jq` recipe, non-null probe): +1 path (`/arms/{armId}/result-sheets/pdf`), 0 schemas added or removed, tag `Result sheets` added, 0 existing paths or schemas changed.

**Fee notice additive verified mechanically** (same `jq` recipe): +2 paths (`/fee-notices`, `/arms/{armId}/outstanding-fees`), +12 schemas (`FeeNoticeGridDto`, `FeeGrid*`, `FeeLabelKind`, `OutstandingFee*`, `SaveFeeNoticeGridCommand`, `SaveOutstandingFeesCommand`), 0 removed, 0 existing paths, schemas or tags changed.

**Promotion additive verified mechanically** (same `jq` recipe): +3 paths (`/sessions/{sessionId}/promotion/preview`, `/sessions/{sessionId}/promotion`, `/promotion-batches/{batchId}/reverse`), +14 schemas (all `Promotion*` plus `CommitPromotionCommand`, `ReversePromotionCommand`), 0 removed; the only moved scalars are the sorted `tags` array shifting to admit the new `Promotion` tag (0 tags lost, 0 non-tag paths changed).

**Register extras additive verified mechanically** (same `jq` recipe plus a parameter check): +1 path (`/pupils/{pupilId}/admission-slip`), 0 schemas added or removed; `PupilDto` gains OPTIONAL `chasedPercent`; `/pupils/duplicates` gains one OPTIONAL query parameter `contactPhone`, every existing parameter and the rest of the operation unchanged (checked by `jq`).

**Safeguarding sheet additive verified mechanically** (same `jq` recipe): +2 paths (`/reports/safeguarding`, `/reports/safeguarding/pdf`), +2 schemas (`SafeguardingSheetDto`, `SafeguardingSheetRowDto`), 0 removed, 0 existing paths or schemas changed.

**Geography additive verified mechanically** (same `jq` recipe): +1 path (`/geography/states`), +2 schemas (`NigerianGeographyDto`, `NigerianStateDto`), 0 removed, 0 existing paths or schemas changed.

**Scan file name additive verified mechanically** (same `jq` recipe, non-null probe): 0 paths or schemas added or removed; `PupilDocumentFileDto` gains response-required nullable `fileName` (in no request body: checked); the upload route changed in description only.

**App shell additive verified mechanically** (same `jq` recipe, non-null probe): 0 paths or schemas added or removed; `AuthSessionResponse` gains response-required `roleNames` (in no request body: checked); no other schema or path changed.

**Photographs and document scans additive verified mechanically** (`jq`, `MSYS_NO_PATHCONV=1`, `tr -d '\r'`, description/example/examples stripped, non-null probe on `/pupils/{id}` and `PupilDto`): +3 paths (`/pupils/{pupilId}/photo`, `/photo/thumbnail`, `/documents/{documentType}/file`), +2 schemas (`PupilPhotoDto`, `PupilDocumentFileDto`), 0 removed, 0 existing paths changed. Two existing schemas gain one property each, response-only (in no request body: checked): `PupilDto.photoUpdatedAtUtc` OPTIONAL (not in `required`), `PupilDocumentDto.file` response-required nullable (the `returnReason` precedent).

**Status undo additive verified mechanically** (same `jq` recipe, non-null probe): +1 path (`/pupils/{id}/status/undo`), +1 schema (`UndoPupilStatusChangeCommand`), 0 removed, 0 existing paths or schemas changed.

**Status changes and transfers additive verified mechanically** (`jq`, `MSYS_NO_PATHCONV=1`, `tr -d '\r'`, description/example/examples stripped, non-null probe on `/pupils/{id}`, `PupilDto` and the new `/transfer`): +3 paths (`/pupils/{id}/status`, `/transfer`, `/enrolments`), +9 schemas (`ChangePupilStatusCommand`, `TransferPupilCommand`, `PupilMovement*`, `PupilEnrolment*`, `PupilStatusChangeDto`), 0 removed, 0 existing paths or schemas changed. `CONTRACT.lock`'s informational `dotnet.sdk` line now reads 10.0.401 (the SDK that ran the script from the repo root on `PC`); nothing checks it.

**Incomplete-records report additive verified mechanically** (same `jq` recipe, non-null probe): +1 path (`/reports/incomplete-records`), +3 schemas (`IncompleteRecord*Dto`), 0 removed, 0 existing paths or schemas changed.

**Bulk import additive verified mechanically** (`jq` with `MSYS_NO_PATHCONV=1`, `tr -d '\r'`, description/example/examples stripped, non-null probe on `/pupils/{id}` and `PupilDto`): +3 paths (`/pupils/import/template`, `/validate`, `/commit`), +8 schemas (`PupilImport*Dto`, `PupilImportRowOutcome`), 0 removed, 0 existing paths or schemas changed.

**Health override additive verified mechanically** (`jq` with `MSYS_NO_PATHCONV=1`, description/example stripped, probe non-null): 0 paths/schemas added or removed; the one changed schema is `ApproveAdmissionCommand`, gaining OPTIONAL nullable `healthOverrideReason` (not in `required`); the approve path differs in description text only.

**Admissions C-F/H additive verified mechanically** (`jq` against HEAD): +7 paths, +23 schemas; no existing path or schema changed beyond description text. **Corrected 2026-09-23: the weekly-reports check below was vacuous as first run** (Git Bash's MSYS path conversion rewrote `--arg p "/api/..."` into a Windows path, so every lookup was null on both sides); re-run with `MSYS_NO_PATHCONV=1` and a sanity probe against `739e48b`, it holds: nothing changed beyond description text.

**Weekly reports additive verified mechanically** (`jq` against HEAD): +8 paths, +21 schemas, zero existing paths or schemas changed.

**Annual computation additive verified mechanically** (`jq`): +1 path, +1 schema, nothing else changed.

**Pin printing additive verified mechanically** (`jq`): +2 paths, no schema change.

**Pins additive verified mechanically** (`jq`): +6 paths, +8 schemas, nothing else changed.

**Withdraw/reopen additive verified mechanically** (`jq`): +2 paths, +2 schemas, nothing else changed.

**Publication additive verified mechanically** (`jq`): +1 path, +1 schema, nothing else changed.

**TASK-0005b additive verified mechanically** (`jq`): 3 paths + 3 schemas added, nothing removed, no path changed; `SettingsIdentityGroupDto`
gains response-only `logo`/`signature` (in no request body: checked).

**TASK-0090 additive verified MECHANICALLY by the orchestrator** (`jq`, description/example stripped): 2 paths and 3 schemas added, nothing removed,
zero existing paths changed. ONE existing schema changed: `ResultSetSummaryDto` gains response-required nullable `returnReason`; it appears in no
request body (checked), so additive, as `SectionDto.ratesTraits` was.

**TASK-0088 additive verified MECHANICALLY by the orchestrator** (previous document copied aside, `jq` diff, description/example stripped):
0 paths / 0 schemas removed; 2 paths added (`/arms/{armId}/readiness`, `/result-sets/{resultSetId}/submit`), 11 schemas added; ZERO existing paths
or schemas changed. The submit 422 references `ResultSetNotReadyProblemDetails` (the first typed problem extension) with `content` present.

**TASK-0086 additive verified MECHANICALLY by the orchestrator** (previous document copied aside, `jq` diff): 0 paths / 0 schemas removed;
5 paths added (`/arms/{armId}/attendance`, `/class-teacher-remarks`, `/head-teacher-remarks`, `/remark-templates`, `/remark-templates/{id}`),
13 schemas added; the one changed path (`/terms/{id}`) is byte-identical once `description` is stripped (new 409 in text only); zero existing
schemas changed with description/example stripped.

**TASK-0083's promotion (previous hash):** additive verified mechanically (the previous document was copied aside and diffed
with `jq`). 0 paths removed, 0 schemas removed. Added: 2 paths (`GET`/`PUT /api/v1/arms/{armId}/trait-ratings` and
`/development-ratings`) and 11 schemas. The 3 changed paths (`PUT /settings/rating-scales`, `/development-domains`, `/traits`)
are byte-identical once `description` is stripped: the new R2 409s are documented in text only. Changed schemas:
`SectionDto` gains a response-required `ratesTraits`; `CreateSectionCommand`/`UpdateSectionCommand` gain it OPTIONAL,
with `required` unchanged; `SectionListResponse` changes only in its `example`. No existing property changed.
(TASK-0072's promotion paragraph, which this replaces: `decisions/2026-Q3.md`, TASK-0072 closure.)

**Updated by the closing card at promotion.** Promotion run by the ORCHESTRATOR
(`generate-openapi.ps1 -Promote`); `CONTRACT.lock` written in the same run. **Additive verified
MECHANICALLY, not read off the card:** every existing schema's `required` array, every shared
property's shape and every property name diffed against the previous document, plus every existing
path compared whole — **2 paths added, 9 schemas added, zero removals, zero new required properties on
an existing schema, zero changed paths.** The ledger gate caught this block being stale on the first
try, which is what TASK-0075 built it for.

**Updated by the closing card this time, at promotion, not afterwards** — the failure mode the three
corrections below describe. Promotion run by the ORCHESTRATOR (`generate-openapi.ps1 -Promote`);
`CONTRACT.lock` written in the same run. **Additive verified MECHANICALLY, not read off the card:**
every existing schema's `required` array, every shared property's type, and every property name
diffed against the previous document — 8 paths added, 21 schemas added, **zero removals, zero new
required properties on an existing schema, zero type changes**. This is the check TASK-0069 failed.

**Corrected 2026-09-16 — AGAIN, and this is the THIRD time this block has gone stale the same way.**
It still named TASK-0063's `b293db2b…` / 51 / 93 after TASK-0069 moved the contract on 2026-09-16;
closing 0069 updated the archive and not this block, exactly as closing 0062 did before it (see the
2026-09-15 correction this replaces). Verified mechanically against the working tree — `sha256sum
contracts/openapi.json` and `jq '.paths|keys|length'` — not read off a card. **`CONTRACT.lock`
matched the live document throughout; it was only this prose that drifted, so the lock is the
trustworthy source and this block is not. A closing card MUST update this block.**

**Corrected 2026-09-15:** this block still named TASK-0055's `7a3c84e6…` / 47 paths / 86 schemas
even though TASK-0062 moved the hash to `de4397b4164d…` on 2026-09-14. Closing TASK-0062 updated
the archive and not this block. Verified against the working tree, not prose.

- `CONTRACT.lock` matches this hash — written by `-Promote` in the same run, and re-verified by
  `ci.ps1`'s contract-drift and ledger gates (both PASS) on 2026-09-18.
- Frontend client is **CURRENT against this hash** (2026-09-26, `pupil-photos-documents`: `generate:api` then `check:api-drift` No drift). Before that (2026-09-23, `admissions-incomplete-report`); `No drift`; `npm run verify` 70 files / 442 tests / build clean. Orchestrator re-ran `check:api-drift` (No drift) and verify (see TASK-0089). The orchestrator re-ran
  `check:api-drift` (No drift, exit 0) and `npm run verify` (55 files / 381 tests / build clean, exit 0). Types only, zero wrapper code.
- **`apiPut` exists, so the whole contract surface is reachable** — `UpdateAssessment`, `UpdateGrading`,
  `ResetGrading`, `SaveScoreSheet` and now `UpdateResultRules` are all callable, though none is called
  from application code yet.
- The additive classification was verified MECHANICALLY (every existing schema's `required` array
  and every property type diffed against HEAD), not read off the card — see `decisions/2026-Q3.md`.
- `/health/*` is excluded from the document (`ASSUMPTIONS.md` section 2.9); `/reference/*` is
  scaffolding.
- Path counts go stale in prose. The live answer is `jq '.paths | keys | length'`.
- Superseded hashes, and how each shape got its present form: `.agent/contract-history.md`.

## In flight

Open cards only. Closed: TASK-0001–0004, 0006–0029, 0031–0035, 0037–0045, 0047, 0048, 0049,
0050, 0051, 0052, 0053, 0054, 0055, 0059, 0061, 0062, 0063, 0064, 0065, 0066, 0067, 0069, 0070, 0073, 0074, 0075, 0076, 0077, 0078, 0079, 0080, 0071, 0081, 0072, 0082, 0083, 0085, 0084, 0086, 0087, 0088, 0089, 0090, 0091, 0005a, 0005c. Closure notes: `decisions/2026-Q3.md`.

**Corrected 2026-09-14:** this list previously read `0037–0044`, which silently claimed 0041, 0042
and 0043 as closed while the table below correctly showed them in `review`. Their card headers
also read `Status: done`. Neither was true — `decisions/2026-Q3.md` holds an implemented-to-review
entry for each and **no closure entry**, and TASK-0041's final Log line records nothing committed.
Card headers and this list now both say `review`. TASK-0045 was missing from this table entirely.

**Closed 2026-09-14 (same day):** all four — 0041, 0042, 0043 and 0045 — reviewed against
their acceptance criteria and closed on one orchestrator gate run. **TASK-0045 turned out to be
already implemented in full**, not queued: the reconciliation compared card headers against the
archive and never against the working tree, so an under-claiming header was invisible to it.
`decisions/2026-Q3.md`.

| Task | Title | Owner | Status |
|---|---|---|---|
| TASK-0060 | Enforce the session boundary in scope decisions | orchestrator | **DONE 2026-09-27** (`fix/session-boundary`, on local staging); see `## Decisions` |
| TASK-0058 | Stop an audit-write failure turning a 403 into a 500 | orchestrator | **DONE 2026-09-27** (`fix/audit-fail-open`, on local staging); see `## Decisions` |
| TASK-0056 | Emit a machine-readable gate summary file | orchestrator | **DONE 2026-09-28** (on local staging); see `## Decisions` |
| TASK-0057 | Index-and-archive `backend/docs/ASSUMPTIONS.md` | orchestrator | **DONE 2026-09-28** (on local staging); see `## Decisions` |
| TASK-0036 | End-of-session promotion | orchestrator | **DONE 2026-09-27** (`feat/promotion`, on staging) — row corrected 2026-09-27; see `## Decisions` |
| TASK-0046 | Assignments: read surface (A), copy-to-session (B), lifecycle (C) | orchestrator | **DONE 2026-09-28** (A, B, C on local staging); see `## Decisions` |
| TASK-0068 | Stop `GET /pupils` dropping a pupil at a page seam | orchestrator | **DONE 2026-09-27** (`fix/pupil-page-seam`, on local staging); see `## Decisions` |
| TASK-0074 | Regenerate the typed client against `152dc1c2…` | frontend-dev | **DONE 2026-09-16** — drift gate re-run by the orchestrator: `No drift`, exit 0; typecheck and lint clean. 4 ops / 10 schemas consumed, no removals, pin and lockfile untouched. **Left one gap, deliberately and correctly: no `apiPut`, so two of the new ops are typed but uncallable** |
| TASK-0005b | Logo and signature uploads (Cloudinary) | orchestrator | **A–C done 2026-09-22**; stage D (Cloudinary adapter) left, needs the human's keys for the smoke test |

Full sequence and cards not yet written: `.agent/ROADMAP.md`.

## Decisions

- 2026-11-23 **Lead's pupil and admissions fixes**, `fix/remove-pupil-age-limits` (worktree `C:\Dev\school-management-age`): no age range on date of birth (only "in the past"); Subjects list sends the active term so its class count is real; admission slip prints the pupil photo (or a "No photo" box); level reorder writes back levels that keep their place (EF missed the raw negation, leaving them negative) and the list shows reorder errors, moves past inactive levels, hides arrows without `level.update`; alternative emergency contact may be saved with a name alone (`pupil_contact.phone` nullable, migration `MakeAlternateEmergencyContactPhoneOptional`), WhatsApp labelled optional; pupil import gains `mode`: `Register` (Pupils, "Import existing pupils") keeps a well-formed, unique `Registration Number` from the file and raises that year's counter past it, else issues from the Admission Date's year, preview shows every row's number; `Applications` (Admissions, "Import applications") creates pending admissions at a class level, no number, arm or enrolment. Scoped gates green: 1576 and 1566, 0 skipped. `/code-review` (high) fixes: kept numbers upper-cased, compared in the portal's normalised form (file, register, aliases), counter raised whatever the separator, serial longer than the width refused, a number taken after validation is 409 `import.registration_number_taken` naming the row; applications template drops Arm Label (refused if filled) and lists every active level; level list loads 100 per page and disables reorder while partial. Gate 1587/1587, 0 skipped. Not merged.
- 2026-11-23 **Deployed commit on `/health/live`**, `feat/health-deployed-commit`: the live probe reports `commit` from Render's `RENDER_GIT_COMMIT` (plain hex SHA only, else `unknown`; `/health/ready` unchanged), so a staging deploy is confirmed by comparing it with `origin/staging`. Not in the contract (health is excluded from OpenAPI). Docs: `backend/docs/DEPLOYMENT.md`.
- 2026-12-03 **Import leniency for Google Forms sheets**, `feat/import-leniency` (lead's request): import dates read MM/DD/YYYY on clear evidence (per column, at least 2 month-first-only dates outnumbering day-first-only 3:1; a column with none follows the other; no month-first evidence keeps DD/MM as before; anything closer is unsettled and refuses dates that read both ways; a date only the other order fits is refused); state of origin and LGA are free text everywhere (required, column length, canonical spelling when on the list; spec 6.5.4 closed list suspended "for now"); parent, guardian and emergency contact phones and WhatsApp accept foreign numbers with a country code (`ContactPhoneNumber`; Nigerian numbers stored as before; pickup, hospital, admin, school phones still Nigerian); generated temporary admin passwords are 6 digits (chosen passwords still 12+; accepted risk: ~20 bits with no expiry, behind lockout). Contract descriptions only. Gate 1499 unit + 97 integration, 0 skipped. `/code-review` (high) fixes: thin evidence no longer flips a column, admission dates follow date of birth, any Unicode space dropped from phones, stale docs; skipped: refusing a listed LGA of another listed state (lead asked for no correctness checks).
- 2026-12-04 **Blood group and genotype optional in practice**, `feat/optional-blood-genotype` (lead's request; both were already nullable): no longer in the chased set, so they never show as missing or lower the completeness %; the import reads common spellings (O positive, O+ve, 0+, Group A+, S-A) and leaves anything else blank instead of flagging the row (an unreadable value is dropped silently, accepted); the health form gains a "Not known" option that clears either. No contract change.
- 2026-11-16 **Public website `website/` (goldenroyalark.com)**, `feat/school-website`: Next.js 16 + Tailwind v4 build of the canvas design (Home, About, Contact at 390/768/1440; section heights match the artboards); every contact detail and the result-portal URL from `NEXT_PUBLIC_*` env (`website/.env.example`); contact form → `/api/contact` → Resend email (honeypot, fill-time, per-IP limit); sitemap, robots (AI crawlers allowed, previews noindex), `llms.txt`, JSON-LD, branded OG JPEGs; own Netlify site with base `website` (`website/netlify.toml`); photos re-sampled from `assets/` with EXIF stripped. Playwright 17/17, 0 skipped. Rules for agents: `website/AGENTS.md`. **Open with the lead:** TikTok/Facebook URLs, staging portal URL, high-res crest, Resend domain verification.
- 2026-09-30 **Lead's admissions corrections**, `fix/lead-corrections-0930`: emergency slots copy from father, mother or guardian; admin temporary passwords are 12 digits; every date field is a DD/MM/YYYY `DateInput` (text + borrowed browser calendar, ISO in and out, works under `register`); "next resumption date" relabelled "next term begins (printed on its results)"; admission slip carries logo, motto, contacts, head teacher name and signature; an uploaded signature keeps only its pen strokes (local paper estimate, Otsu, coverage alpha, un-blended ink; transparent PNG trimmed, ≤1200 px; blank is 422 `school_image.no_signature_found`); optional barred-person photograph (own table, attached on save, same pupil only, served no-store only while a current barred person carries it, every view audited); school crest in header, sign-in and favicon. Scoped gate 1550/1550, 0 skipped. Then (lead said yes): "next term begins" follows the next term's start in the new-session form (hand-typed dates kept; third term manual); the attendance tab explains that times absent waits for times school opened; and a new session stores each term's weekdays (Mon–Fri, inclusive) as its times school opened, for the school to correct (an uncorrected count follows later date edits; one the school set never moves). `/code-review` findings fixed: date fields never drop a change or lose a badly typed date (schemas refuse it); barred photo read errors show, photo-only rows reach the server's name check; signature over 1 MB re-encoded client side; signature cleaner ignores the desk round a photographed sheet (off-paper blocks, blobs touching them dropped), trims on real ink only, histogram median; shared photo decode and scaling helpers; photo audit entity types consistent, save logs photo counts; one photo query per save. **Recorded:** 12-digit temporary password kept (lead asked for digits; Argon2id m=19 MiB t=2, forced change at first sign-in). → this line
- 2026-09-30 **Times read in WAT, never "(Lagos)"**, `fix/printed-time-wording`: every PDF stamp, the portal, the admin reports and the app's date-times share one form (rule: memory `printed-times-say-west-african-time`); `Application.Common.SchoolTime` is now the only home of UTC+1 (`WeeklyProjection.LagosOffset/LagosToday` and four private copies removed); PdfPig (Apache-2.0, unit tests only) proves the result sheet stamp prints on one line. No contract change.
- 2026-09-28 **`ASSUMPTIONS.md` indexed (TASK-0057)**, `docs/assumptions-index`: §2.14–2.28, §3.8, §3.9 moved verbatim to `backend/docs/assumptions/2026-Q3.md`; each leaves its heading and one to three "what is now true" lines. Headings one-to-one; 112 KB → 25 KB, archive ≥ bytes shed. **Decided unasked, needs review:** 25 KB, over the 20 KB target, to keep useful entries. → `decisions/2026-Q3.md`
- 2026-09-28 **Gate summary files (TASK-0056)**, `tooling/gate-summary-file`: `ci.ps1` and `npm run verify` write `artifacts/gate-summary.txt` on every exit path (PASS/FAIL first, each gate, SKIPPED-NOT-RUN, totals, coverage, failing lines in full; FAIL-in-progress from the start). **Quote that file, never the log** (`gates.md` §5). Proven on failing runs by self-tests in CI and a planted compile error. → `decisions/2026-Q3.md`
- 2026-09-28 **Assignment lifecycle (TASK-0046 C); TASK-0046 closed**, `feat/assignments-lifecycle`: assigning an archived role or into a Closed session is a 409 (after the privilege checks); deleting an arm takes it off every assignment in its session and revokes one it would empty (arm kept for history), audited. Form-teacher reassignment stays revoke-then-create. Red first: 201, 201, arm still listed. **Recorded:** a concurrent create can still name a deleted arm. → `decisions/2026-Q3.md`
- 2026-09-28 **UI fixes from the lead (deployed-app feedback)**, `fix/ui-feedback-and-prominence`: server errors scroll into view and pin inside forms/dialogs (24 inline copies unified); admin list is a table with roles, scope, status, last login; "Map subjects to classes" is Subjects' primary button; audit filters apply live and match the whole code or the start of any part, ignoring case. App-wide rules saved to shared memory. Contract description-only `4ba23b8d`. → `decisions/2026-Q3.md`
- 2026-09-28 **Non-scopable operations follow the active session (TASK-0046 B, ruled (a))**, `fix/non-scopable-active-session`: `GetGrantsAsync` returns the grants that count now (active session + sessionless; all before any session is active), `GetAllGrantsAsync` every session's for target-session checks only; settings, accounts, roles, subjects, templates and `/auth/me` follow the active session by default. Red first: last session's school-wide grant got 200. **Run copy-to-session before a new First Term opens**, or unreassigned staff lose non-scopable access. Full gate 2113/2113. → `decisions/2026-Q3.md`
- 2026-09-28 **Copy assignments to a new session (TASK-0046 B, first half)**, `feat/assignments-copy-to-session`: `POST /assignments/copy-to-session` with a dry run; classes map by level and label to the target's active classes, anything unmapped, own, deactivated, archived, out of the caller's scope or already covered is skipped with a reason; admin list "Copy assignments…" previews then copies. Contract additive `296fc679`. **Recorded:** concurrent copies can double-write (no unique index; create shares it). → `decisions/2026-Q3.md`
- 2026-09-28 **Deployment done (lead, 2026-09-28):** staging and production have run on the VPS since 2026-09-26, both confirmed working; a push to `origin/staging` now reaches a live environment. The deployment items below are for the lead to close against what was deployed.
- 2026-09-28 **Assignments read surface (TASK-0046 A)**, `feat/assignments-read-surface`: TASK-0046 carded (A read surface, B copy-to-session, C lifecycle). Assignments carry role, session and class names; `GET /admins` rows carry `rolesHeld` and `scopeSummary` (6.1.8; Closed sessions skipped, classes in class order); create returns a real `createdAtUtc`; the Roles section needs no other lists. Contract additive `2c1bb74e`. **Ruled (a) 2026-09-28:** non-scopable operations follow the active session, with B. → `decisions/2026-Q3.md`
- 2026-09-27 **Rejection audit fails open (TASK-0058)**, `fix/audit-fail-open`, ruling 2026-09-19: both rejection sinks write through `RejectedAuditWrite`; a failed separate-connection write logs EventId 3100 with every column and the 403 stands (red first: 500 on a route-level and a handler-level refusal). Building the event still throws; the write ignores request cancellation. All 26 call sites covered. **Recorded, not changed:** an outage still delays each 403 by the writer's retry policy. → `decisions/2026-Q3.md`
- 2026-09-27 **Register page seam fixed (TASK-0068)**, `fix/pupil-page-seam`, ruling (b): `GET /pupils` pages with ONE SQL keyset, `(level, armKey, lower(surname), id) > cursor` via Npgsql row-value comparison (which composes with subqueries where `string.Compare` did not), so ORDER BY and cursor share one collation and the leavers block is LIMITed. Red first under a glibc-like collation: O'Brien on no page. Review also removed the same mismatch for arm labels. Contract unchanged. → `decisions/2026-Q3.md`
- 2026-09-27 **Session boundary enforced (TASK-0060)**, `fix/session-boundary`: a grant counts only in its target's session (`PrivilegeGrant.AppliesToSession`; sessionless Super Admin everywhere). Arm-list grants could not leak; school-wide ones did (red first: 200 on an arm route, a pupil read and a report). **Decided: `PupilAccessGuard` stays and takes the session** (lists and reports have no declarative target); pupils with no arm, the register and filterless reports use the active session; promotion accepts either session. Contract unchanged. **Decided unasked, needs review:** non-scopable checks (settings, accounts, roles, rule 3, form teacher) still accept any session's grant, proposed with copy-to-session in TASK-0046. → `decisions/2026-Q3.md`
- 2026-09-27 **Head teacher dashboard**, `feat/dashboard`, frontend only: the home page shows school-wide `report.view` holders tiles read from existing reports, each linking to it: results this term by state and classes still entering marks, pupils on roll (boys, girls, places left or over capacity), admissions waiting and the oldest, records to chase, and (with `pupil.safeguarding.view`) pupils with illness noted on several days: the spec 20 marker the 2026-09-23 weekly line listed as not built. The term is the active one, or between terms the latest that has begun. `useTermChoice` gained `isError`. Review fixes: no endless spinners with no session or term or a failed session list, admissions link to its report, school-wide holders only, over-capacity wording, "and N more" on illness, tiles mounted only when shown. **Decided unasked, needs review:** a class-scoped `report.view` holder gets no dashboard (its figures are school-wide); the setup checklist of spec 6.2.2 is still not on the home page.
- 2026-09-27 **Final three reports; all 22 of spec 15 section 10 now exist**, `feat/reports-final`: pin distribution and usage (`pin.usage.view`; per arm: active pupils, results opened, pins used, exhausted, revoked, last use; batch totals in the notes for school-wide holders), audit report (`audit.view`; the filtered log newest first, before/after for score changes, capped at 2000; exporting also needs `audit.export`, spec 6.1.12), settings change history (`audit.view`; every config version newest first with actor, reason and a plain-language diff against the version before, list items matched by grade letter/name/code when unique, version counters ignored). Reports can declare an extra export privilege. Lagos-day date filters (years 2000-2999) sent as UTC. Review fixes: audit outcomes are Success/Rejected, the audit-export bypass, duplicate trait names and shape changes no longer crash the diff, all nine settings groups, one streamed audit query, actor named in the filters, batch totals withheld from arm-restricted holders. **Decided unasked, needs review:** pins are attributed to a class by the pupils they opened (pins are unbound); the audit report stops at 2000 events (the audit log export has no cap).
- 2026-09-27 **Register reports** (spec 15 section 10 and 10.2), `feat/reports-register`: nominal roll (by class; age as at today via `Pupil.CalculateAgeYears`; admission date; primary guardian and phone), enrolment summary (boys, girls, total, capacity, space left; level subtotals and a total), guardian contact list (`contact.view`, the spec's `guardian.view`; pupil, guardian, relationship, phone, alternate phone, nothing more), outstanding admission documents (the record's own completeness check, active pupils, oldest record first), admissions pipeline (pending records by level in progression order, days waiting, step held at = first blocking step, what blocks approval). Status on the register is the status IN that session (on the roll at its end = Active), so a past session keeps its graduates. Frontend: report filters became a list of controls per report. Review fixes: in-session status, `Other` document type not a filter, canonical age rule, capacity always set, pending pupils in one query, level order, 404 on an unmatched filter, one pupil-name rule, per-arm lookups. **Decided unasked, needs review:** primary guardian = the responsible adult marked primary, else father, mother, guardian; alternate phone = the next parent or guardian's phone; nominal roll and enrolment summary default to Active; pending admissions show only to school-wide `report.view` (no class yet); phones print in the stored +234 form.
- 2026-09-27 **Reports batch 3** (spec 15 section 10), `feat/reports-results-3`: annual cumulative (arm or level of a session: term averages, cumulative, grade, annual position, promotion status as committed or "(proposed)"), promotion list (every annual row plus every committed decision, even without one; core subjects against the pass mark, proposed and final outcome, target class, override reason; `outcome` filters final-or-proposed), pupil cumulative record (every session term by term with publication status, closed by the annual row; opened from a new Cumulative record button on the pupil page). The proposal is derived exactly as `PromotionPlanner` does (terminal level: Graduated), and once promotion runs the decision's own proposal is used. Review fixes: Graduated proposals, decided pupils without annual rows, strict outcome names, planner's typed JSON read, pass-mark default 40, one pupil-decisions query, one arm projection, frontend no-terms message, pupil record independent of classes. **Decided unasked, needs review:** core subjects and pass mark are the result rules as configured now, not as at promotion (said on the report).
- 2026-09-27 **Reports batch 2** (spec 15 section 10), `feat/reports-results-2`: grade distribution (arm or level; every band incl. zero counts, per subject then the term grade; a `#` bar, 5% each), subject performance (a level's arms side by side per subject, then the level; absent = no exam mark, still counted), development domain summary (nursery; active domains and indicators only; pupils per rating point, not-rated out of the class roster; one scale labels the columns, mixed scales get point numbers and a per-domain legend), fee notice audit (per level: amount lines for the term, total, pupils with a typed outstanding figure incl. 0, and its sum). Shared builder helpers for subject order and the "not yet published" note (now on every results report). Review fixes: archived domains excluded, mixed-scale labelling, roster base, unpublished notes, typed 0 counted, 404 for an unknown level, summary rows as subtotals, one subject-order helper, tests for nursery, fees and validation. **Decided unasked, needs review:** the fee audit shows the notice as configured now, not the frozen copy each published sheet printed (said on the report); an arm-restricted holder sees only their arms' outstanding figures.
- 2026-09-27 **Admin role assignment UI** (spec 6.1.5, 6.1.14), `feat/admin-role-assignment`, frontend only: the TASK-0030 endpoints had no screen, so a new admin could sign in but hold nothing (lead noticed; stale "out of scope" notes fixed). Admin page Roles section: active assignments by role, session and classes (names from every page of the roles, sessions and arms lists), revoke with a confirm naming role and session (`role.assign`); Assign role dialog: scope first (whole school with `role.assign`, chosen classes with `role.scope.assign`), role (never Super Admin; for chosen classes only roles made entirely of scopable privileges), session, classes. Nothing offered on your own account (rule 1). Shared `useAllPages` hook; `useArms` takes `enabled`. Review fixes: loading and error states, all pages, scopable filter, revoke label, no wasted arms fetches, keys in `types.ts`. **Decided unasked, needs review:** revoked assignments are counted, not listed; a viewer without `role.view` sees the role name as hidden. TASK-0046 (names-included read surface, copy-to-session, cascades, role archive) still queued.
- 2026-09-27 **backend-ci on origin/staging fixed**, `fix/session-route-test`: `SessionEndpointsTests.NoRoute_CreatesASessionWithoutTerms` had failed every staging run since the promotion merge (it allowed exactly one POST route under `/sessions`; promotion added `/sessions/{sessionId}/promotion`, which creates no session). The guard now names both routes (compared after the version segment), and a new architecture test (`OnlyCreateSessionHandlerCreatesASession`) enforces the actual rule. Lesson: scoped local gates skip other areas' tests, so a cross-cutting guard can break unseen until CI.
- 2026-09-27 **Reports framework + first three reports** (spec 15 section 10), `feat/reports-results`: every report is one `ReportDto` table (columns with optional group, rows Data/Heading/Subtotal/Total, notes, row count) built once by an `IReportBuilder` (found by its filters type, scanned) for `GET /reports/{name}` and `GET /reports/{name}/export?format=csv|pdf`; CSV is UTF-8 with BOM and formula-neutralised; PDF is QuestPDF A4 (landscape, grouped headers, two-up via MultiColumn, denser type past 20/40 columns); routes check sign-in only, the handler checks the report privilege and its arm scope (export also needs `report.export`, arms intersected), and every export audits `report.export` with the filters and row count. Reports: arm broadsheet (any state, "not yet published" note), merit list (arm or level, `top`), result entry progress (readiness evaluator per arm). Frontend: `/reports` hub (also links the four existing reports) and one `/reports/:key` screen with filters and CSV/PDF export; the class picker takes arms of any status there. Review fixes: past sessions reachable, stale merit scope, class-load error state, top capped, unpublished note on the merit list, two-up page flow, dense-table widths, read-only arms, subject names by id. **Decided unasked, needs review:** reports read computed results in every state (with a note), since the head teacher approves from the broadsheet; arm-restricted holders get level reports narrowed to their arms (positions stay level-wide); the export builds its file inside the command transaction, as pin printing and the safeguarding PDF already do.
- 2026-09-27 **Staff result printing done** (`result.print`, arm-scoped), `feat/result-print`: `GET /arms/{armId}/result-sheets/pdf?termId=&pupilId=` prints a Published arm-term as ONE PDF (pupils with lines, by name) or one pupil; staff sheets always show the outstanding-fee line (`forParent: false`); 409 `result_set.not_published`, 404 `result_sheet.not_found`/`result_sheet.none`, 404 `term.not_found` for a term outside the arm's session. `IResultSheetReader.ReadSetAsync` reads a whole set in a fixed number of queries, bound to the set (a pupil who moved arm mid-term prints from the arm that published them; the portal's `ReadAsync` now shares it); tokens in one read (`FindTokensAsync`); `RenderMany` gives each sheet its own QuestPDF section so "Page n of N" counts per sheet (the footer DOES carry page numbers) and embeds a shared logo/signature once; no `IResultPdfCache`. Frontend: "Print result sheets" on the progress screen, per-pupil Print column on the readiness grid (pupils with marks), one request state for both. Review fixes: mid-term move, N+1 reads, per-sheet image copies, rate limit, split hook state, stale error, wrong-session term. **Decided unasked, needs review:** printing is NOT audited (reprints what is published); the route takes the sensitive rate limit (10 a minute), so per-pupil printing of a whole class should use the class button; a pupil with no marks gets no Print button.
- 2026-09-27 **Pin display fix**, `fix/pin-display`: slips print five to an A4 page as landscape cards (school left, pin right; every variable text clamped so a 160-char name cannot overflow the fixed card); the prefix shows as `K7Q2 ••••••` with a line saying the full pin exists only on its slip (table, dialogs as "pin starting K7Q2", distribution list). **Ruling 2026-09-27:** prefix-only stays (spec 6.8), made visibly deliberate rather than looking truncated.
- 2026-09-27 **Fee notice done** (6.2.13), `feat/fee-notices`: section lines + per-level amounts per printing term (`/fee-notices`, versioned whole-grid save), per-arm outstanding figures (`/arms/{armId}/outstanding-fees`, locked once published), frozen into the publish snapshot, printed on both PDFs and the portal page (outstanding line hidden there unless switched on). **Rulings 2026-09-27:** `fee.manage` (SA, ADM, Bursar); term = the one whose sheets print it; lock on publish; School setup > Fee notices; staff result printing next. **Decided unasked:** seeded lines offered unsaved until first save; amounts always per level; no outstanding column on the result entry screen; the portal switch applies from the next publication (snapshot rule); fee audit report waits for the reports module.
- 2026-09-27 **End-of-session promotion done** (TASK-0036, spec 6.3.7, 6.3.9), branch `feat/promotion` (stacked on `feat/pupil-register-extras`): `GET /sessions/{sessionId}/promotion/preview` (rows with annual average, core results, proposal and a round-robin default arm by descending average; destination arms with capacity and current counts; non-active pupils listed apart; every unmet precondition as a blocker, including the 2026-09-18 "result rules incomplete" refusal), `POST /sessions/{sessionId}/promotion` (whole school, every active pupil exactly once, ONE transaction: old enrolment closed on the source's end date, new one opened on the target's start date, graduates change status with no enrolment; over capacity warns, never blocks), `POST /promotion-batches/{batchId}/reverse` (`promotion.reverse` plus a reason; refused with the spec message once a mark or a pin use exists in the new session, or when any pupil has moved since; the batch row is kept, marked reversed). Tables `promotion_batch` (at most one committed per source session, filtered unique index) and `promotion_decision` (enrolments referenced by id, no foreign key, so reversal can delete them). Screen `/sessions/:id/promotion` from the session detail's promotion panel, greyed until Third Term closes. Review: reversal also requires a Super Admin server-side; commit and reversal lock the session row, so a concurrent second commit gets the "already run" 409; graduation and its reversal write pupil status-change rows; an enrolment starting after the session end closes on its own start date; loads batched (a few queries per commit, not per pupil); the example transformer now applies a type's own example to a nullable object property, so route order no longer matters. **Decided unasked, needs review:** (1) promotion runs for the whole school in one commit; the screen filters by class, but there is no per-level run, since spec 6.3.9 allows only one live batch per session; (2) changing ANY system proposal needs `promotion.decide` (its register text: "override the system-proposed promotion status"); a blank proposal (no annual result) is the administrator's to fill with `promotion.run`; (3) proposals come from the annual result as computed (the outcome the annual sheet shows), so a change of rules needs the annual results recomputed; (4) the default target session is the next one by start date; (5) a terminal-level pupil may graduate or repeat, never be promoted on trial.
- 2026-09-27 **Register extras done** (spec 6.5.11, 6.5.15), branch `feat/pupil-register-extras` (stacked on `feat/safeguarding-sheet`): `GET /pupils/{pupilId}/admission-slip` (QuestPDF, half an A4 with the lower half blank, number printed large, "printed at … by …"; `pupil.view`; 409 before approval), offered on both approval confirmations and the admitted pupil's record; the pupil list shows each row's thumbnail and chased-set percentage (`PupilDto.chasedPercent`, list only, one page of records at a time); `/pupils/duplicates` takes an optional `contactPhone` (either form) matching surname plus any contact phone or WhatsApp number; the list and duplicate checks now use the Lagos date. Per spec 6.5.11 the phone match needs the "I have checked, this is a different pupil" tick before the flow continues past step 3 or approval opens (runs for `pupil.create` holders, over the saved phones and WhatsApp numbers; a new match clears the tick). Review: the slip prints the arm admitted into (first enrolment), falls back when an admission record is missing, clamps long text; names are escaped for ILIKE; the list column reads three tables per page, no re-read; every pupil handler now uses the Lagos date. **Decided unasked, needs review:** the slip is not audited (a print of what the office already sees, not a disclosure).
- 2026-09-27 **Class safeguarding sheet (spec 15 section 10.2) done**, branch `feat/safeguarding-sheet` (stacked on `ui/breadcrumbs`): `GET /reports/safeguarding?armId=` (screen) and `/reports/safeguarding/pdf` (QuestPDF A4 landscape, photos, CONFIDENTIAL header, generated-at footer); `pupil.safeguarding.view` over the arm, checked in the handler; the arm's active pupils in its session by surname; allergies/conditions/medication read "None", "Not asked" or the detail, never blank; barred persons as a marker only ("Yes: see office"), never names; every generation audited as `pupil.safeguarding.sheet` (format and count only), so both are commands (only commands commit); screen at `/reports/safeguarding` (nav: Safeguarding sheet) generates on request only; contract `123603a1…`. Review: each Show sheet is a fresh audited generation (a mutation, never a cache) with its time shown; thumbnails fetched six at a time and travel in the sheet under its own privilege (a failed or corrupt one prints "No photo"); one arm's roll and a slim health/pickup/barred loader; `no-store`; 403 tests. **Decided unasked, needs review:** (1) a screen view as well as the PDF, both audited; (2) the screen fetches only on Show sheet, never on class change; (3) phones print in local 0… form, as staff dial them; (4) a Yes with no detail prints "Yes (no detail recorded)".
- 2026-09-27 **Breadcrumbs and back button (UI PR 4 of 4) done**, branch `ui/breadcrumbs` (stacked on `ui/geography-selects`), frontend only: `PageTrail` (a round back button to the trail's parent, never browser history, then Home › parent › current with `aria-current`) at the top of the ten nested pages: admin, admission flow, arm, pin batch, pupil import, pupil record, session, subject mapping, weekly completion, change password; the four old plain "←" links are gone. Review: a parent the caller cannot open (its menu privilege is missing) is plain text and never the back target; loading and error states keep the trail (`WithTrail`, `TrailedError`, empty for a lapsed session); menu labels come from nav-config; the back button is the shared outline icon Button. Pages that are themselves menu items (marks, class records, incomplete records) keep the sidebar as their way back.
- 2026-09-27 **State and LGA pickers (UI PR 3 of 4) done**, branch `ui/geography-selects` (stacked on `ui/feedback-uploads`): `GET /geography/states` (any signed-in account; `NigerianGeography`, the list the server validates against; `Cache-Control: private, max-age=86400`); `SearchableSelect` (Base UI Combobox: type to narrow, list values only); the shared pupil form (create, edit, admission step 2) picks the state, then an LGA of that state; a state change clears an LGA the new state lacks; contract `469259f9…`. Review: any state change clears the LGA (Irepodun, Surulere, Obi, Ifelodun and Bassa each name different LGAs in two states); Enter/Tab choose the first match; a load failure shows a retry; cached an hour, not a day (the LGA list is unverified); endpoint modules sorted by name so a new module never reshuffles the contract.
- 2026-09-27 **Feedback and uploads (UI PR 2 of 4) done**, branch `ui/feedback-uploads`: `Spinner`; `LoadingState` is a centred spinner and replaced 13 inline loading texts; `LoadMoreButton` (8 lists); `EmptyState` (icon, title, hint) on 26 empty lists; `FileButton` (styled button over a hidden, labelled input) replaces every native file input: photo gets a camera/pencil button on the photo, scans a primary Attach scan button, logo/signature and import proper buttons; a scan keeps its original file name for display only (`pupil_document.file_name`, 120 chars, base name, control characters stripped; never audited, never the download name; additive migration `AddPupilDocumentFileName`); contract `8d449014…`.
- 2026-09-26 **App shell (UI PR 1 of 4) done**, branch `ui/shell`, stacked on `pupil-photos-documents` (human rulings same day: header search covers pupils and pages; the role comes from new `roleNames`; four PRs, shell then feedback/uploads, geography selects, breadcrumbs): header with app-wide search (Base UI Autocomplete; pupils by name or reg number when `pupil.view`, plus the caller's own menu pages; Ctrl+K), the account menu (initials, name, role, change password, sign out: moved out of the sidebar footer) and the theme toggle; sidebar collapses to icons (labels kept as accessible names; remembered per browser, `gra.sidebar`); slim theme-coloured scrollbars app-wide; `AuthSessionResponse.roleNames` (["Super Admin"] or the active assignments' role names, display only; read defensively because production's API predates it); contract `5cbf08b5…`.
- 2026-09-26 **Pupil photographs and document scans (spec 6.5.4, 6.5.8, 9.6) done**, branch `pupil-photos-documents` (human rulings same day: attaching a scan ticks an unticked row; scans are removable, audited, the tick stays; the browser downscales scans to 2000 px and photos to 800 px; replaced or removed bytes stay in Cloudinary, never deleted): `POST`/`DELETE`/`GET /pupils/{id}/photo` + `GET /photo/thumbnail` (3 MB with the spec's message; JPEG/PNG by magic bytes; 400x400 centre crop JPEG q80 + 96 px, EXIF applied then stripped, original discarded; audited `pupil.photo.update`/`pupil.photo.remove`; served through `pupil.view`), `POST`/`DELETE`/`GET /pupils/{id}/documents/{type}/file` (PDF/JPEG/PNG to 5 MB; images re-encoded, PDFs stored as `raw` Cloudinary resources; a row with a scan cannot be unticked); every decode refuses more than 25 megapixels from the header (decompression-bomb guard, logo/signature too); photograph joins the chased set and the report; additive migration `AddPupilPhotoAndDocumentFiles`; contract `c5dbaee9…`. **Not smoke-tested against real Cloudinary**: `cloudinary-smoke-test` now round-trips a PDF too, and needs a run with real keys.
- 2026-09-26 **Staging moved to Render's FREE plan** (human: no payment card; branch `deploy/staging-free`): `plan: free`; no Shell there, so `backend/docker-entrypoint.sh` runs `bootstrap-admin` at boot when `GRAS_BOOTSTRAP_ADMIN_EMAIL`/`_NAME` are set (refuses once an account exists; temp password once in the Render log; delete the vars after first sign-in). Measured at 512 MB / 0.1 CPU: boots in 112-199 s, under 150 MB, so a cold visit after 15 idle minutes waits 2-3 min.
- 2026-09-26 **Staging deploy tooling done** (branch `deploy/staging-render`): `render.yaml` Blueprint (Docker, `staging` branch, Frankfurt, `staging-api.`, secrets `sync: false`); the image now builds and runs the EF migration bundle on every boot (no deploy script on Render); `deploy/open-staging-db.sh` creates `gras_staging` only if missing, caps the role at 12 connections, TLS + listen address, a marked `hostssl` block and ufw rules replaced per run, refuses while ufw is inactive, checks the TLS cert before restarting the shared cluster (42/42 checks in an Ubuntu 24.04 container). `/code-review`: Render's outbound ranges are SHARED by every Render service in a region, so the address filter is not the boundary; the password plus `Channel Binding=Require` over TLS is. Health check is `/health/live` (Render restarts after 60 s of failures, and migrate-on-boot would loop on `/ready`); pool 5, role cap 12 for the deploy overlap. The staging image had **never been buildable**: floating `sdk:10.0` is the 4xx band that `global.json` (1xx, latestPatch) refuses (MCR stopped 1xx images at 10.0.103, now pinned), and `.editorconfig` was never copied, so CA1034 failed the build. Proven locally: image boots, 41/41 migrations over TLS with channel binding, health 200, second boot a no-op, 1.3 GB -> 534 MB (linux-x64 publish). Human 2026-09-26: `app.` is live on Netlify; `deploy-production` has 0 runs, so check whether Netlify auto-builds `main` ahead of the API. Still human: Render service, DNS for `staging-api.`/`staging.`, second Netlify site, push `main` to `staging`.
- 2026-09-25 **Status changes and transfers (spec 6.5.14, 6.5.16, 6.5.17) done**, branch `pupil-status-transfers`: `POST /pupils/{id}/status` (active to transferred/withdrawn closes the open enrolment on the effective date; active to graduated closes it at the session end; transferred/withdrawn/graduated to active reactivates into an arm of the active session with a new enrolment, number and history kept; a declined application cannot be reactivated; pending goes through the admissions queue), `POST /pupils/{id}/transfer` (same-session arm move; old enrolment closes the day before, per 6.4.4 step 3; `Enrolment.Transfer` corrected), `GET /pupils/{id}/enrolments`. Both POSTs take `dryRun` and return the consequences; privileges checked in the handler (`PupilRecordAccess`). Every non-Published result set of each affected arm is flagged; Awaiting Approval and Returned for Correction drop to Draft (Awaiting Approval carries "Cohort changed by pupil transfer on dd/MM/yyyy" in `returnReason`); Approved only gains the flag. **Human rulings 2026-09-25:** no future effective dates; a Published set of EITHER arm for the term the date falls in (or later) blocks a transfer; manual graduation allowed at any time. Status changes never block on or touch published sets. Reasons live on new table `pupil_status_changes` (migration `AddPupilStatusChanges`, additive), never in audit metadata. Capacity check shared with approval (`ArmCapacityGuard`). "Left during the term" no longer lists a pupil reinstated into the same arm. Frontend: "Class and status" tab on the pupil page with Move and Change status dialogs (dry run, then commit). Contract `757869b5…` +3 paths +9 schemas. Not built: bulk `POST /arms/{id}/transfer-in` (spec 06), the transfer log on the arm detail view. Next: files and photographs (6.5.8).
- 2026-09-25 **Second dev machine (`PC`) brought up; repo kept working on both** (branch `chore/second-dev-machine`): `frontend/.nvmrc` 22.21.0 (nvm floated it to 26, failing all 442 tests), a `127.0.0.1:2375` fallback in `DatabaseAvailability` (loopback behaviour is reversed between the machines), and the dev template's `$comment_ef` moved out of `Serilog:MinimumLevel:Override` (a verbatim copy failed startup). Full local gate 1990/1990, 0 skipped, local container; `verify` + e2e 9/9. Per-machine table: `## Toolchain`.
- 2026-09-25 **Status undo and dated graduation** (branch `status-undo`, human rulings same day): a manual graduation now takes an effective date and closes the enrolment on it (was the session end, which made a mistake irreversible until the session ended); `POST /pupils/{id}/status/undo` undoes the pupil's latest change when it is a leave recorded today (Lagos date), reopening the enrolment it closed (`Enrolment.Reopen`, the one exception to "effective_to set once"), re-flagging that arm's non-Published sets, and appending the undo as its own status-change row. A mistaken reactivation is not undoable this way. Frontend: "Undo this change" on the Class and status tab, graduation asks for a date. Contract `f7743971…` +1 path +1 schema. Review fixes: a leave's status-change row now records the arm it left and undo reopens only that enrolment (older rows without one are refused, not guessed); undo checks scope on that arm (an arm-scoped holder can undo their own withdrawal), requires the arm still Active and runs the capacity guard; one shared record+audit helper in `PupilMovementEngine`.
- 2026-09-25 **Frontend: change-password flow, Inter, dashboard sidebar** (branch `frontend-password-and-font`, human direction): `ProtectedLayout` holds a `mustChangePassword` account on a set-new-password form (the server 403s everything else) and `/account/password` offers a voluntary change, both on `POST /auth/password` (response replaces `me`); Inter via `@fontsource-variable/inter` (self-hosted, OFL) for body AND headings (the serif display face read as archaic); `AuthenticatedShell` is now a grouped sidebar (Pupils, Results, School setup, Administration; drawer below `lg`) with `lucide-react` icons (ISC, tree-shaken; first broad icon need), and gains the Admissions entry the old nav lacked. No contract change.
- 2026-09-25 **First production deploy DONE, by hand, to the Namecheap VPS** (Ubuntu 24.04, `provision-vps.sh`, then `gras-deploy` with a release built on the maintainer's PC; all 43 migrations applied, `/health/ready` green). It found five defects, all fixed on `main` via PR #10 (`d56d269`) plus `ci/gitleaks-placeholder-allowlist`: nginx 1.24 rejects `http2 on;` (now `listen ... http2`); the EF bundle must use Infrastructure as startup project (Design is PrivateAssets there) with a placeholder `SCHOOLMANAGEMENT_DESIGNTIME_CONNECTION`; `backup-db.sh` failed the first deploy on an empty database; the single-file bundle had nowhere to unpack (`gras` has no home, now `DOTNET_BUNDLE_EXTRACT_BASE_DIR`); the runbook's `bootstrap-admin` lacked the service environment (now `systemd-run`). The placeholder `Password=unused` then failed backend-ci's secret scan (history pass), fixed by a literal-anchored allowlist entry. **Lesson: run `gitleaks` on EVERY branch before handing it back, including deploy/docs-only ones; a scoped local gate never ran on that branch.** Still to do by the human: GitHub `production` environment + 4 secrets (in progress 2026-09-25), first `deploy-production` run, offsite backups, Netlify frontend on `app.`, staging on Render. `task-0084` (`3cfc232`, the TASK-0084 test split) was never merged: `main` still carries the flaky admin-suspension test; it merges cleanly.
- 2026-09-23 **Incomplete-records report (spec 6.5.12) done**, branch `admissions-incomplete-report` (stacked on `admissions-import`): `GET /reports/incomplete-records[?armId=]` lists every ACTIVE pupil enrolled in the active session with a gap, by arm then surname, each with `required` items still missing (possible after an import or a health override: no emergency contact, declaration unrecorded, health unanswered, barred question unasked) and `chased` items, plus `counts` per gap with short labels. Same rules as the per-pupil completeness: `AdmissionCompleteness.Evaluate` is now one pure function over pre-loaded records, fed by `IPupilRecordRepository.LoadForPupilsAsync` (fixed number of queries). `report.view` checked in the HANDLER (a route check with no arm refuses arm-restricted grants); arm-restricted callers see only their arms, `armId` outside them is 403. Codes only, never health or barred content, so no safeguarding privilege. Frontend `/reports/incomplete-records` (nav "Incomplete records"): arm filter, gap chips that filter and count, table linking to each pupil, CSV for `report.export` (`shared/format/csv.ts` promoted, second user). Photograph is not chased yet (no photo field until the files slice). Contract `2eecd88b…` +1 path +3 schemas. Next: status changes and transfers (6.5.14).
- 2026-09-23 **Human rulings on bulk import:** the emergency primary contact stays OPTIONAL on import (a responsible adult with a phone is required); a row with several parents and a blank Primary Contact stays REJECTED; import needs an active session, not an active term; the incomplete-records report comes before status changes and transfers.
- 2026-09-23 **Bulk pupil import (spec 6.5.13) done**, branch `admissions-import` (stacked on `admissions-flow`): `GET /pupils/import/template` (XLSX via ClosedXML 0.105.0, MIT, behind `IPupilImportWorkbook`: header row, accepted values incl. the active session's arms, LGAs), `POST /pupils/import/validate` (writes nothing; every row accepted/rejected with column + reason; in-file duplicates rejected; register matches on surname + first name + DOB warned; capacity warnings) and `POST /pupils/import/commit` (the SAME file re-sent and re-validated statelessly, `fileSha256` must match, `skipRows`/`createRows` decide every match, `overrideCapacity` needs `arm.capacity.override`; all or nothing, one transaction). Rows build the same domain entities admission does; imported pupils go Active with numbers from `RegistrationNumberIssuer`, now the ONE issuance path shared with approval (one counter increment per row in file order, a number already held burns one serial, 3 draws then fail); each opens an enrolment; declaration unsigned; blank health = no health row (unanswered). Only Active arms of Active levels are importable. One bulk audit event (batch id, counts, per-year number ranges, file hash; no names). Idempotency fingerprint now includes multipart form fields. 1000 rows: validate ~1 s, commit ~6 s locally. Frontend `/pupils/import` (template, check, rejections table, skip/create, capacity override, CSV report, >500-row warning). Emergency primary contact NOT required on import (a responsible adult is), ruled by the human (next line). Contract `467ac28e…` +3 paths +8 schemas. Not built: the >1000-row background job, pickup/barred import (not importable by spec). Next: the incomplete-records report (done, above).
- 2026-09-23 **Admissions slice 2 (stepped flow, spec 6.5.11 + 6.5.16 override) done**, branch `admissions-flow` (stacked on `admissions-register`): `/admissions/:id?step=n` resumes at the first blocking step; steps 2-8 reuse the record panels, step 8 PATCHes section I only (nulls = unchanged), step 9 shows completeness + summary + the approve form; the queue gains New admission and Continue; approval confirmation shows the number large with Copy. New privilege `pupil.admission.override` (register 96; Super Admin + Head Teacher; migration adds it to Head Teacher additively in SQL, never overwriting an edited role); `healthOverrideReason` waives ONLY `health.unanswered`; the approval is audited as its own event, but the REASON is stored on `admission_records.health_override_reason` (migration `AddAdmissionHealthOverrideReason`), never in audit metadata, since it may describe the child's health; no read surface exposes it yet. Not built: admission slip print, the queue's per-row full missing list and last step reached, a leave-with-unsaved-changes guard. Next: bulk import (done, see above).
- 2026-09-23 **Human rulings for admissions slice 2+:** order is stepped flow, then bulk import, then status/transfers, then files/photo; parent-declined health questions are overridable at approval by a new `pupil.admission.override` privilege (Super Admin + Head Teacher by default) with a reason (>=10 chars), audited; **the `PrivilegeDecision` root fix is approved** (a SchoolWide grant satisfies `Unresolvable`; arm-restricted grants still refuse; full gate); bulk import is synchronous up to 1000 rows with a warning above 500, the 3000-row background job deferred.
- 2026-09-23 **Admissions slice 1 (spec 6.5.5-6.5.8, 6.5.12) done**, branch `admissions-register` (stacked on `weekly-reports-implementation`): `pupil_contact` (five roles, +234 phones, one primary adult), `authorised_pickup_person`, `barred_person_answer` + `barred_person`, `pupil_health` (nullable yes/no = never asked), `pupil_document` checklist (no file upload yet); 7 endpoints + `GET /admissions/{id}/completeness`; approval now 422 `admission.incomplete` naming each missing step. Health and barred reads are commands so their audit row commits; names and medical detail never enter audit metadata. **Privilege checks for pupil sub-records live in the handler (`PupilRecordAccess`)** because a route-level pupil scope cannot resolve a pupil with no open enrolment and refused even school-wide grants; `GET /pupils/{id}/weekly` moved to the same check. Frontend: pupil detail tabs Contacts / Collection / Health / Documents + completeness card with Go-to-step. Contract `9c7d96f3…` +7 paths +23 schemas. Next slice: stepped admission flow screen, document and photo files, bulk import, transfers/status.
- 2026-09-23 **Weekly reports (§6.10, appendix G) done end to end**, branch `weekly-reports-implementation`: `weekly_report` + five `weekly_report_day` rows + `arm_weekly_setting` (migration `AddWeeklyReports`, additive); weeks derived from term dates, never stored, a stored week that no longer matches is flagged `outsideTerm`, never deleted; 8 endpoints (arm grid with week list and per-account phrase memory, sparse PUT with required Idempotency-Key and last-write-wins, publish/unpublish refusing an empty week, auto-publish setting, pupil term view, completion report, illness summary behind `report.view` + `pupil.safeguarding.view`); auto-publish job at 17:00 Lagos Friday catching up to Sunday, once per arm-week so an unpublish sticks; portal term selector row + week list + day cards + appendix G PDF (cached per report revision, no use spent); frontend `/weekly` (by line with Fill across / Fill down / autosave on blur and every 30 s, by pupil) and `/weekly/completion`; `useClassChoice` promoted to `shared/pickers`. Contract `1e89286e…` +8 paths +21 schemas, additive verified by `jq`. `/code-review high` found 10, all fixed (unmount save lost mid-flight, closed-term `locked` flag, fill-down overwrote notes, manual unpublish overruled by auto-publish, last-edit taken from publish stamps, portal availability mismatch, N+1 lookups). Not built: head teacher dashboard marker (no dashboard yet).
- 2026-09-22 **CI on `origin2` (`fidelcomltd/gras_school_management_system`) — the deployment remote.** All three workflows are committed and registered **active** there, yet the repo has **0 runs ever**, and it holds **0 environments, 0 secrets, 0 variables** — so `deploy-production` cannot run at all: it requires a `production` environment plus `VPS_HOST` / `VPS_USER` / `VPS_SSH_KEY` / `VPS_KNOWN_HOSTS` (`backend/docs/DEPLOYMENT.md` §5). The orchestrator's token has **push but not admin/maintain** on that repo (repo-level Actions policy reads 403), so enabling Actions and adding the environment/secrets are **human-only** steps. Fixed on the way past, branch `ci/origin2-workflow-setup`: **`frontend-ci.yml` still triggered on `main` only** — the 2026-09-16 directive moved CI onto `staging` and changed backend-ci.yml alone, so every frontend gate, including `check:api-drift`, had been firing on `pull_request` and never on a `staging` push. **Local `staging` is 140 commits AHEAD of `origin/staging` and identical to `origin2/staging`**; the sync is a fast-forward the human must push, since the 2026-09-19 three-layer block (agent rule, `settings.json` deny, `pre-push` hook) refuses `refs/heads/staging` for every remote by design.
- 2026-09-22 **Production deployment readiness done** (branch `deploy/prod-readiness`, human's items 1-6): `Proxy` section + `UseForwardedHeaders` first in the pipeline (behind Nginx the rate-limit key, the portal's per-address pin limits and every audit `source_ip` otherwise collapse to 127.0.0.1, and HTTPS redirection loops); `DataProtection:KeyRingPath` persists the CSRF key ring (warns, not fails, when unset — blast radius is a `/auth/csrf` re-fetch); **TASK-0005b stage D done and PROVEN LIVE 2026-09-22** — `CloudinaryImageStore` (official SDK pinned 1.29.3, `type: authenticated`, `Overwrite=false`, credentials from env only, DI falls back to the in-memory fake and the validator refuses a half-configured host). Verified against the school's real account by the new `cloudinary-smoke-test` CLI subcommand (73-byte PNG, signed-URL read-back, byte-identical; refuses to pass on the fake store). **`AllowInMemoryStore` deliberately WINS over configured credentials**: the integration fixture runs as Development, `Program.cs` loads user-secrets there, so the first precedence (credentials first) would have pointed the whole integration suite at the live media library the moment a developer set user-secrets — caught 2026-09-22 when the human did exactly that; pinned by `SchoolImageStoreRegistrationTests`. The cost of that precedence is guarded in turn: `StartupEnvironmentGuard` now REFUSES to boot outside Development when `AllowInMemoryStore` is set (it ships `true` in the Development template, and a host carrying it over would accept the school's logo and lose it on the next restart, silently, with real credentials sitting right there), plus the integration fixture blanks the three credential keys so neither the flag nor a user-secret can put the suite on the network alone; `appsettings.Production.json`; and `deploy/` + `backend/Dockerfile` + `deploy-production.yml` + `backend/docs/DEPLOYMENT.md` (systemd, two Nginx hosts over one process, idempotent provisioning that generates the pin keys once, deploy = backup → install → migrate via same-commit bundle → symlink swap → restart → `/health/ready`, nightly verified dumps). Contract unmoved. **CI (Linux) then caught a defect no local run could: `KeyRingOptionsValidatorTests` asserted that BOTH path conventions validate on either platform, but `Path.IsPathRooted` answers for the running platform in both directions — `C:\...` is NOT rooted on Linux (it is a relative name there, and accepting it would create a directory literally called `C:\ProgramData\gras\keys` in the working directory). The production code was right; the test was wrong, and it passed on Windows because Windows roots both forms. Tests over `Path`/path strings must now assert per-running-platform, never "both everywhere".** `/code-review high` found 9, all fixed — 3 were first-deploy blockers (`source` truncating the connection string at its first `;`, `pg_dump --file` into a root-only directory, `mv -T` a symlink over a real directory). **Human 2026-09-22: the four hostnames are CONFIRMED** (`api.` / `results.` / `app.` / `staging-api.goldenroyalark.com`) **and the Cloudinary credentials are in local user-secrets.** Still needs the human: VPS IP + SSH access, DNS A records before certbot, Render region (staging DB allow-list), and an offsite backup destination (`/etc/gras/offsite.sh` warns on every run until then).
- 2026-09-22 **Frontend F8 (audit log) done; admin frontend plan F1-F8 complete.** `/audit` filters (Lagos dates to UTC, action, record type, outcome), Lagos-time list with before/after details, load more, CSV export (audit.export). Not built: config-version history view, arm subject exceptions UI, promotion screens (backend not built).
- 2026-09-22 **Frontend F7b (ratings settings) done**: Settings → Ratings tab: rating scales (points ordered as listed, ids kept), traits per block with each block's scale (archive rather than remove a saved trait), nursery development domains per section with indicators (DomainCard). Privileges settings.ratingscales/traits/developmentdomains.update.
- 2026-09-22 **Frontend F7a (settings) done**: `/settings` tabs — School (identity + logo/signature upload and preview via getFile), Registration numbers (format + live preview, abbreviation change with CHANGE + reason), Grading (band table, reset to standard), Assessment (components, reorder, total shown, exam radio), Result rules (method/weights, position scope, tie-break, pass/promotion, core subjects). Each saves with its group version; optional reason field for post-publication changes. F7b (rating scales, traits, development domains) next.
- 2026-09-22 **Frontend F6 (pins) done**: `/pins` batches per session + generate dialog (uses >10 typed twice), `/pins/:id` counters, print slips / distribution list as saved PDFs (new `lib/http/download.ts` getFile+saveFile, arraybuffer so problem bodies decode), mark handed out (pin.generate), revoke batch, revoke/reinstate single pins with a reason. `ReasonDialog` and `LabelledSelect` promoted to `src/shared/`.
- 2026-09-22 **Frontend F5 (results workflow) done**: `/results` readiness grid (marks Complete/part/—, ratings, attendance, both remarks), counters, blockers, needs-recompute warning, and the state-driven actions: compute, submit (disabled while blocked), approve, return (reason 10-500), publish (Idempotency-Key), withdraw (reason), reopen, and "Compute annual results" on a published Third Term. Each button needs its privilege.
- 2026-09-22 **Frontend F4 (class records) done**: `/results/class` tabs — ratings (traits for a ratesTraits section, else development domains with comments), attendance (absent derived, capped at times opened), class and head teacher remarks (changed rows only, saved phrases, head teacher fill-empty; head teacher also edits while Awaiting approval/Approved). Tab editability follows the arm-scoped privilege.
- 2026-09-22 **Frontend F3 (marks) done**: `/results/marks` term + class + subject pickers, whole-sheet grid (blank ≠ 0, ABS, live total, 0..max whole-number validation blocks save, version sent for 409), locked outside Draft/Returned, return reason shown, void with reason. `hasPrivilegeInArm` added so a class teacher sees only their arms. Keyboard-down navigation not built.
- 2026-09-22 **Frontend F2 (subjects) done**: `/subjects` catalogue (create/edit/deactivate/delete) and `/subjects/mapping` grid per term (local edits, dry-run preview, apply; copy from another term; standard-list prefill; read-only when closed). Shared `shared/pickers/term-picker.tsx` + `use-term-choice.ts` (defaults to the active session/term, derived not stored); `test/mock-me.ts` promoted. Arm-level subject exceptions have no UI yet.
- 2026-09-22 **Frontend F1 (pupils) done**: `/pupils` list (search on submit, status filter), create dialog (Section A+B, duplicate check before create, "Create anyway"), `/pupils/:id` detail with edit (dirty fields only) and reasoned number correction. New shared `components/feedback/query-states.tsx` (loading/error/form error). Admin frontend plan: F1 pupils, F2 subjects, F3 score entry, F4 ratings/attendance/remarks, F5 results workflow, F6 pins, F7 settings, F8 audit/templates.
- 2026-09-22 **Human: school domain is goldenroyalark.com.** Portal runs on its own subdomain (exact name not yet chosen); `Portal__PublicUrl` (pin slips, QR) and the cookie domain derive from it.
- 2026-09-22 **Portal 3d-2 done**: terms list links Annual Cumulative once computed and Third Term is still published; `/portal/annual/{sessionId}` page + `/pdf` ("ANNUAL REPORT SHEET", no use spent, cached per annual row id). Prints no position (F.7), no promotion status (only after a committed batch, C), no verification marks (6.9.6 names the term sheet only). Session resolution shared by term and annual views (`PortalSessionResolver`).
- 2026-09-22 **Annual computation (3d-1) done**: `POST /arms/{armId}/annual-results` (`result.annual.compute`, unscoped privilege) writes `annual_result` per pupil of the final arm (pupils with a result in its Third Term set): cumulative average simple/weighted over terms sat (weights rescaled), grade from the Third Term snapshot bands, SharedPosition rank (single-term pupils unranked; `annual_pupil_count` = ranked count, not "complete three-term" count), subject means, proposed Promoted/Repeat (a core subject never taken does not count against). 8.4.9 figures reproduced. An unscored earlier term is skipped; an unpublished one blocks with the spec copy.
- 2026-09-22 **Portal 3c done**: A4 result PDF (QuestPDF, same `ResultSheet` as the page; 58 KB for 14 subjects), disk-cached per (set, pupil, revision), `GET /portal/result/{term}/pdf` spends no use; `result_verification` token per pupil per revision issued at publish; public `/verify` + `/verify/{token}` (30/address/hour, initials only, figures only while current). QR via QRCoder 1.8.0 (MIT). Token spec conflict: 6.9.6 (22 chars, groups of 5) followed over C.7 (12, groups of 4). Verify page omits position (neither sheet prints one, §6.7.12 amendment); withdrawn-state copy is ours.
- 2026-09-22 **Portal 3b done**: on-screen result from the snapshot via `ResultSheetBuilder` (shared with the coming PDF); snapshot now includes subjects, form teacher, session, term dates, string enums. Fee block not printed (fee notice not built).
- 2026-09-22 **Portal 3a done** (§6.9): lookup, 30-min viewing sessions, blocks, spread control, 6.9.4 copies, 400 ms pad; no contract change. Global soft ceiling and the 5-pupils-per-hour address flag not built yet.
- 2026-09-22 **Human: parent portal is server-rendered HTML from the .NET app** (no framework, works without JS, §6.9.8), and runs **in the same process on its own subdomain** (not a separate deployment; restricted DB role deferred). Pin printing gate 1381/1381.
- 2026-09-22 **Pin printing done**: slips PDF (4/A4) + distribution list, QuestPDF 2026.9.0; nightly `PinMaintenanceService` purges ciphertext and marks exhausted batches. Print is a GET that writes: fetch + blob only.
- 2026-09-22 **Pin batches done** (§6.8): generate/list/detail/distribute/revoke/reinstate; Argon2id (pin cost 4 MB/1 pass) + keyed HMAC + AES-GCM; 2000 pins ~34s. Contract `5d01b080…`.
- 2026-09-22 **Human: prod = PostgreSQL + app on one Namecheap Pulsar VPS** (open question 5 resolved). **NDPA: not strict for this school**, not certifying; don't gate features on it.
- 2026-09-22 **Human: keep pins UNBOUND** (§6.8.2, reconfirmed). **Withdraw/reopen gate 1466/1466.** **PDF library: QuestPDF** (Community licence).
- 2026-09-22 **Withdraw/reopen done** (§6.7.9): Super Admin, reason ≥10; reopen needs an active term; `result_set_snapshot` keeps every revision. Contract `b4bf1cf3…`.
- 2026-09-22 **Publication done** (§6.7.9): `POST /result-sets/{id}/publish`, school-wide, snapshot written; contract `d1816d8c…`. Level-position re-check skipped: no sheet prints positions.
- 2026-09-22 **LEAN MODE** (human): orchestrator codes directly. **TASK-0005b A–C done**: upload + serving, multipart antiforgery 500 fixed; contract `90563279…`; gate 1359/1359. Stage D (Cloudinary) left.
- 2026-09-21 **TASK-0090 closed** — approve/return, school-wide; contract `e7113c87…`, 80 paths; gate 1384/1384. **The orchestrator's delta wrongly scoped both
  routes; the agent widened the privileges to comply; review reverted it** — FOURTH orchestrator delta error. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0091 closed** — client current against `e7113c87…` (`be208a0`); verify 381/381. → `decisions/2026-Q3.md`
- 2026-09-21 **HUMAN RULINGS: hosting is a VPS; file storage is Cloudinary; image library SkiaSharp.** TASK-0005b written in full, four stages;
  Cloudinary as private (`authenticated`) store, API-proxied, processed locally first, assets immutable. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0090 carded and dispatched** — approve/return, `ResultSetSummaryDto.returnReason`; one ~400-line stage. → `tasks/TASK-0090.md`
- 2026-09-21 **TASK-0089 closed** — client current against `584a4a3c…` (`2462299`); typed 422 unreachable via `ApiError`, readiness-screen card owns it. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0088 closed** — recompute triggers, row lock, readiness, submit; contract `584a4a3c…`, 78 paths. Scoped gate 1401/1401. → `decisions/2026-Q3.md`
- 2026-09-21 **HUMAN DIRECTIVE: dev agents run no integration tests and no mutation proofs; the orchestrator does both once per card.**
  Each stage is one dispatch of ~400 lines, split at carding. `gates.md` §1, `governance.md` §2, `backend-dev.md`. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0088 stage B implemented (`c9946d1`); dispatch died on the rate limit (SIXTH) mid RED/GREEN, mutation left in tree** —
  reverted by the orchestrator, which ran 17/17 new integration + RED/GREEN itself; promoted `584a4a3c…`, additive. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0088 stage A done** (`5ecd9c4`, `a2913f7`) — 12 recompute triggers + result_set row lock; scoped gate 1379/1379 local container;
  race test was vacuous on review, rebuilt deterministic, RED/GREEN by two different mutations. Dispatch died on rate limit — FIFTH occurrence. → `decisions/2026-Q3.md`
- 2026-09-21 **TASK-0088 carded** — head remark gates publication only (not submit); recompute triggers built first in the same card;
  readiness arm-routed; submit 422 is the first typed problem extension; new result_set row-lock rule. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0086 closed** — attendance, both remarks, remark templates, `ScopeResolution.AnyGrant`; contract `42d8e3b5…`, 76 paths.
  Full gate 1653/1653 on the FIRST run. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0087 closed** — client current against `42d8e3b5…`, same PR. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0086 stage A done** — attendance + both remarks, term guard; orchestrator scoped gate 1270/1270, Format fixed on
  bounce (CRLF + imports); contract drift expected until promotion after stage B. → `tasks/TASK-0086.md` log
- 2026-09-19 **TASK-0084 closed** — 401 is a legitimate interleaving (auth precedes lock); test split, deterministic, no product change.
  Scoped gate 1112/1112. Branch `task-0084` (`3cfc232`) off main, needs its own PR. → `decisions/2026-Q3.md`
- 2026-09-19 **Human rulings on TASK-0086**: L remarks 300 chars (not §6.7.7's 240); A attendance stores present only, absent derived;
  T two template lists by kind, class-teacher list at ANY scope; H head remark editable until Published. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0084 runs parallel to a contract-moving card (0086)**, bending `rules/contract.md` §3's letter on the human's "alongside"
  instruction: separate worktree off main, 0084 contract impact none and must STOP otherwise. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0083 closed** — trait and development rating entry, `ratesTraits`, R2 refusals; contract `9c2f8d55…`, 71 paths. Full gate
  1534/1534 on the FIRST run. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0085 closed** — client current against `9c2f8d55…`, same PR. → `decisions/2026-Q3.md`
- 2026-09-19 **TASK-0083 stage 2 done (`0fae7b7`)** — nursery development ratings, real indicator usage gate; unit 1055/1055,
  integration 114/114 scoped. Point deletion under ANY rating is refused (FK), not only under open sets. → `tasks/TASK-0083.md` log
- 2026-09-19 **TASK-0083 stage 1 done (`27d7bdf`)** — trait ratings, `ratesTraits`, real trait usage gate; unit 1023/1023, integration
  103/103 scoped; ~2190 lines. Mirrors score sheets, including their 404 and per-cell validation shape. → `tasks/TASK-0083.md` log
- 2026-09-19 **TASK-0083 contract delta approved** — arm-scoped GET/PUT trait-ratings and development-ratings, `SectionDto.ratesTraits`,
  R2 409s; Q1-A partial saves, Q2-A departed pupils omitted, Q3-A comment needs a point. → `decisions/2026-Q3.md`
- 2026-09-19 **Human rulings**: TASK-0083 R1-A `section.ratesTraits`, R2-A refuse scale change under open ratings, R3-A reuse
  `result.trait.enter`; TASK-0058 fail-open (403 + error log); TASK-0068 (b) comparison in SQL. → `decisions/2026-Q3.md`
- 2026-09-19 **An agent pushed `task-0072` straight to `origin/main` (3 pushes, 2026-09-18 21:34-21:55); now blocked three ways**:
  a rule in the agent files, `git push` denied in `.claude/settings.json`, and a local `pre-push` hook refusing main/staging. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0072 closed** — rating scales, development domains and traits are records; contract `8e3087d9…`, 69 paths.
  Full gate 1437/1437 on the 3rd run (a privilege-count fix, then the known concurrency flake). → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0082 closed** — client current against `8e3087d9…`, generated only, same PR as the promotion. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0072 stage 2b done (`b9ee49f`)** — `PUT /settings/development-domains`; stage 1's 10 unit failures fixed by
  reason (95 privileges). Unit 972/972 whole project. Snapshot ripple ~1720 lines; stage 3 refactors it first. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0072 stage 2a done (`fa55845`)** — domain/indicator tables, 4/45 seed, `RatingScaleUsageGate` real. Stage 1's
  unit filter hid 10 failures (privilege counts, `PipelineTests` DI fakes); dev unit runs are now whole-project. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0072 stage 1 done** — rating scales as records, `PUT /settings/rating-scales` (`db84f56`); review fix
  `d63231b` makes scale/point ids stable across saves (was: new ids every save). ~1840 hand-written lines vs ~400 budget. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0072 contract delta approved by the human** — 3 additive PUT /settings/* routes, per-block scale ids,
  3 stages, promote once at stage 3; open questions 1-4 settled as recommended. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0081 closed — client current against `0ebca075…`**, one generated file, zero wrapper code. Carded after
  PR #5 went red on frontend `check:api-drift` alone; drift and verify re-run by the orchestrator (381 tests). → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0071 closed: result computation engine + §8.4 regression fixture.** Contract `0ebca075…`, 66 paths,
  additive verified mechanically. Survived a hung session: stages 1–2 checkpointed, stage 3 re-dispatched on the partial
  files, where the agent fixed two build breaks. Full gate 1330/1330, Skipped 0, local container. → `decisions/2026-Q3.md`
- 2026-09-18 **HUMAN RULINGS on TASK-0071:** a fractional average is banded by threshold (84.60 is B, 85.00 is A),
  like `passMark`; an unknown result-set id is 403 and the contract drops the unreachable 404. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0080 closed — client current against `84b46211…`**, one generated file, zero wrapper code. Drift and
  verify re-run by the orchestrator (381 tests, Skipped 0). First dispatch under the `LEDGER ACCOUNT` rule; held. → `decisions/2026-Q3.md`
- 2026-09-18 **HUMAN RULING on the seeded result rules: keep `requireCorePass: true` and the strict validator.**
  The screen requires core subjects on first save (pre-selects English + Mathematics, admin confirms); Third Term
  publication and promotion refuse the incomplete state. Rejected: seed false, validator exemption. → `decisions/2026-Q3.md`
- 2026-09-18 **HUMAN RULING: only the orchestrator writes `.agent/**`.** Dev agents return a `LEDGER ACCOUNT`
  section; both agent definitions and `governance.md` §1 amended. Ends a twice-recorded scope breach. → `decisions/2026-Q3.md`
- 2026-09-18 **TASK-0077 closed — result rules settings exist; contract `84b46211…`, 65 paths, additive verified
  mechanically.** Three judgment calls surfaced by the agent; **two were errors in the orchestrator's own delta**
  (snake_case enums, unprefixed error code — third such instance). Optimistic concurrency added by delta amendment.
  Full gate ALL PASSED, 1267/1267, Skipped 0, local container. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0079 closed — client regenerated against `c5c4d6c6…` and `apiPut` added, ending the
  zero-new-wrapper-code streak exactly where `src/api/README.md` predicted.** CSRF needed no interceptor
  change and the orchestrator VERIFIED why (denylist, not allowlist — an allowlist would have been a silent
  bypass). Non-vacuity proven by two different mutations, the orchestrator's independent of the agent's.
  `No drift` exit 0; verify 381 tests, Skipped 0. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0076 closed — result sets, subject scores and the score sheet exist.** Contract `c5c4d6c6…`,
  64 paths, additive verified mechanically. **Two production bugs found by the orchestrator gate over a dead
  dispatch's tree**, neither self-reported: version-before-state ordering, and a `jsonb` re-serialisation bug that
  would have broken §6.7.4's autosave. Three agents, one rate-limit death. → `decisions/2026-Q3.md`
- 2026-09-17 **HUMAN RULINGS on TASK-0071**: level position from all arms' live marks, written for own arm only;
  Draft compute over gaps follows §8.3 literally. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0076 dispatch A done**: result_set, subject_score, roster, four placeholders made real, term-close
  precondition. Contract unmoved. → `decisions/2026-Q3.md`
- 2026-09-17 **HUMAN RULING: Returned for Correction blocks term close** (with marks entered); a returned set
  would otherwise be stranded uneditable. Departs from §6.3.6's literal list. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0078 closed: `ci.ps1 -UseHostedDb` is the only path to hosted Neon; Secret scan green again.**
  First local-container gate: integration 342 in 7m26s against 45+ min hosted. Pre-flight probe withdrawn by ruling. → `decisions/2026-Q3.md`
- 2026-09-17 **HUMAN DIRECTIVE: integration runs use the local container; hosted DB only on the human's per-run
  confirmation.** A TASK-0076 gate had silently run on Neon via `~/.gras/pg-test.txt`. `rules/gates.md` §7; TASK-0078.
- 2026-09-17 **TASK-0071 held at pre-dispatch; Phase 3 re-carded 0076 → 0077 → 0071.** Its input and output
  tables did not exist, nor did §6.2.8 result rules. Score-sheet routes depart from §6.7.13's query form
  because scope reads route values only. Two questions on 0071 await the human. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0070 closed — subjects, level mappings, per-arm exceptions and the §8.1 resolver
  exist.** 867 tests, Skipped 0; contract `57ea95b4`, 62 paths, additive verified mechanically. Card
  was unbuildable as written: **five defects found before dispatch**, including a seed the migration
  could never apply and a privilege split letting `Map` end every mapping in a term. **Two of the
  corrections were to the orchestrator's own delta**, which named an error code that never existed
  and was never transcribed into the archive it was approved into. → `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0070 dispatch 2 died a SECOND time, on the weekly limit (resets Sep 21 12:00).**
  Implementation complete — 8 paths, all handlers, migration, DI, fixture reseed; build clean under
  `10.0-All`, architecture 33/33. **Zero tests written**, and 7 `PipelineTests` failures traced to
  two missing `Substitute.For<>` registrations, not a DI bug. Card cannot close. →
  `decisions/2026-Q3.md`
- 2026-09-17 **TASK-0070 dispatch 2 died on a session rate limit — FOURTH occurrence** (0003, 0019,
  0005a, 0070); tree inventoried before anything was believed about it, seed verified mechanically
  against the card, agent resumed rather than re-dispatched. **A line count is not progress.** →
  `decisions/2026-Q3.md`
- 2026-09-16 **TASK-0073 closed — the password-redaction test now proves what it claims, and the
  full suite is 322/322 for the first time.** Mechanism was none of the FIVE hypotheses, including
  the orchestrator's three and the "platform" lead its own card named: `AddSerilog` defaults to
  `preserveStaticLogger: false`, so disposing ANY of the suite's 18 hosts calls `Log.CloseAndFlush()`
  and silences every other live host. The test captured nothing because nothing was logged. Fixed
  with one named parameter; `AuthLogRedactionTests.cs` has ZERO diff, so the positive control is
  intact. Verified independently by the orchestrator: 322/322, Skipped 0. → `decisions/2026-Q3.md`
- 2026-09-16 **TASK-0073 implemented by backend-dev — the redaction test's vacuous-pass mechanism
  found and fixed, not worked around.** `ObservabilitySetup.ConfigureSerilog`'s `AddSerilog` call
  defaulted to `preserveStaticLogger: false`, which (per `Serilog.Extensions.Hosting`'s own source,
  fetched and read, not assumed) makes every host's logging read the process-wide static
  `Serilog.Log.Logger` dynamically; this suite's 18 `WithWebHostBuilder` hosts each rebuild that
  logger, and disposing any one of them resets the ambient logger to Serilog's no-op
  `SilentLogger`, silencing the shared fixture's own logging (confirmed in situ via a temporary
  probe) — not a `Console.Out` bug, contrary to every prior hypothesis. Fixed with
  `preserveStaticLogger: true`; two consecutive clean full-suite runs post-fix (322/322 each,
  reproduced 321/322 three times pre-fix); not-vacuous proof done both directions (RED with an
  injected plaintext leak, GREEN after reverting it). One file changed
  (`ObservabilitySetup.cs`), no contract impact. **Awaiting the orchestrator's scoped gate run to
  close** — see `gates.md` §1. → `decisions/2026-Q3.md`, `.agent/tasks/TASK-0073.md` Log
- 2026-09-16 **TASK-0075 closed — the ledger's contract block is gated, and `CONTRACT.lock` is
  verified for the first time.** Three independent assertions in `ci.ps1` gate 11. **The existing
  contract-drift gate never read the lock at all** — trusted by every agent, verified by nothing.
  Each assertion proven to fail independently; the agent also falsified its own SELF-TEST, unasked.
  Orchestrator re-ran with a DIFFERENT mutation on a copy. **Gate runs LAST on purpose** — first
  would block a contract-moving dev agent on bookkeeping it is forbidden to fix. →
  `decisions/2026-Q3.md`
- 2026-09-16 **TASK-0065 closed — the integration suite no longer needs the network.** 322 tests in
  **3m40s offline** against 45+ min hosted; a missing database now FAILS instead of skipping. **The
  card was only possible because `docker ABSENT` in this file meant the WINDOWS HOST — Docker was
  live in WSL2 the whole time, and two probe methods gave true-but-misleading negatives that cost a
  withdrawn architectural ruling.** AC-4 proven offline by the human; the orchestrator cannot prove
  it, since it reaches this machine over the network. Closed at 321/322 by human ruling — the
  residual failure is TASK-0073. Four mechanisms for it proposed and refuted, three orchestrator's.
  → `decisions/2026-Q3.md`
- 2026-09-16 **TASK-0069 closed — grading scale and assessment structure exist.** Nine bands,
  20/20/60, ten grading rules and six assessment rules server-side, session lock, both seed
  profiles. Contract additive: 54 paths, 102 schemas, hash `152dc1c2`. Final gate 745/33/10,
  Skipped 0 everywhere. **Five review findings, none self-reported** — two "already solved"
  architecture failures that were real, a delta called additive that added required properties,
  a validator rule-order deviation, a missing `ApiTestFixture` reseed that made the fresh-database
  criterion fail, and a write outside the agent's scope. → `decisions/2026-Q3.md`
- 2026-09-16 **Conflicts 1, 2 and 4 are settled; results are unblocked.** The orchestrator had
  reported 1 and 2 as awaiting a human ruling. They were **already resolved by the school** and the
  spec was written to them — the real blocker was that `13-result-computation-rules.md` §8.4, which
  the spec itself designates as the regression fixture, still computed against the superseded
  15/15/10/60 structure and six-band scale. Restated against 20/20/60 and nine bands, holding every
  `subject_total` constant so §8.4.4-§8.4.7 carry over unchanged; every figure re-derived by an
  independent arithmetic check. Conflict 4 ruled by the human: Parent's Comment is **optional**,
  written by a teacher or administrator under the existing `weekly.enter`, portal stays read-only.
  No item in `25-open-conflicts-to-resolve.md` now blocks build. → `decisions/2026-Q3.md`

- 2026-09-16 **TASK-0067 closed — the scoped gate exists.** `-SkipIntegration` / `-IntegrationFilter`;
  a stage skipped BY REQUEST can never read as a pass, and `Skipped > 0` still fails in every mode.
  **Review caught a false-green: the zero-match check read the UNIT suite's `.trx`** when a filtered run
  wrote none. Diagnosing its own 6 network failures took 5m30s scoped vs 50m19s full. →
  `decisions/2026-Q3.md`

- 2026-09-16 **TASK-0061 closed on the FIRST scoped gate** (§ new policy): unit 700/700, arch 33/33,
  pupils integration 34/34, Skipped 0, contract unmoved — minutes, not the hour. The dispatch-time
  grep that found the shared `PupilListCursor` is what stopped the admissions queue breaking.
  **Hand-assembling the scoped gate went wrong 3x in 2 cards, none a code defect — see TASK-0067.**
  Two review findings carded as TASK-0068. → `decisions/2026-Q3.md`

- 2026-09-16 **HUMAN DIRECTIVE: the full gate is no longer run per card.** Cheap gates in full +
  scoped integration locally (minutes); the full suite is CI's job. **Root cause: `backend-ci.yml`
  triggered on `main` only while all work happened on `staging`, so the full run never fired and an
  hour of local Neon time was substituting for a CI job that was switched off.** CI now watches
  `staging`; `rules/gates.md` §0 is the new policy; TASK-0067 carded for `ci.ps1` flags.

- 2026-09-15 **TASK-0063 closed.** Reg-number correction + the permanent history alias; 1035 tests,
  Skipped 0, one Neon TLS drop re-run green in 13s against 12m51s. **A filtered `dotnet test` SKIPPED
  silently and still exited 0 — only `ci.ps1` enforces `Skipped > 0`. Read counts, never exit codes.**
  Contract `37f8b4c2d19d…` → `b293db2bc2b4…`. → `decisions/2026-Q3.md`

- 2026-09-15 TASK-0064 and TASK-0066 closed on a 10/10 gate. The admissions queue,
  approve and decline screens shipped; `frontend-dev` refused to guess two missing opaque ids and
  that refusal produced `GET /admissions/{id}` rather than a silent wrong-class defect.
  → `decisions/2026-Q3.md`

**Index only — one line per entry.** Full text: `decisions/2026-Q3.md` (grep the TASK id).
Implementation and closure of the same card are merged onto one line.

- 2026-09-15 **TASK-0051 closed.** Registration-number issue and the admission-approval transition;
  counter proven as a row lock, not a max query. 985 tests, Skipped 0, 5 triaged (2 a real stale-
  assertion regression, 3 Neon connection drops re-run green). **The orchestrator caused a gate/agent
  concurrency collision and stopped its OWN gate rather than the agent's DB-touching run.** Contract
  `de4397b4164d…` → `4b31521d833b…`. → `decisions/2026-Q3.md`
- 2026-09-15 **Two drift entries whose trigger named TASK-0051 had not been carried into the card**,
  which was written in full that same morning. The `governance.md` section 3 row 4 grep caught both.
  **Mechanical beats remembered, even for the agent who wrote the card hours earlier.** →
  `decisions/2026-Q3.md`
- 2026-09-15 **TASK-0062 closed, full green gate** (10/10, 953 tests, Skipped 0). `admission_record`
  sections A/I/J. **The orchestrator classified a BREAKING delta as additive** — a NEW required
  request field on `POST /pupils`; caught by contract-guardian at close, human signed off after the
  fact. → `decisions/2026-Q3.md`
- 2026-09-15 **TASK-0051 could not be written as one card: `admission_record` was never built and
  appeared in no dependency list, including its own.** Split three ways — TASK-0062 (the record),
  0051 (approve/decline/issue), 0063 (correction). → `decisions/2026-Q3.md`
- 2026-09-15 **Human ruling on TASK-0061: a pupil with NO open enrolment sorts LAST**, one flat
  trailing block, surname then id; non-null sentinel keys so the widened cursor never carries a
  NULL. Rejected: first, excluded (breaks search), and by-last-closed-enrolment. → `decisions/2026-Q3.md`
- 2026-09-15 **TASK-0059 closed, full green gate.** `enrolment` — the pupil-to-arm spine; the
  one-open-row invariant is a partial unique index proven in BOTH directions. 933/933, Skipped 0,
  contract unmoved. One AC split to TASK-0061. → `decisions/2026-Q3.md`
- 2026-09-15 **A card returned one AC short WITH the open question written down beats one returned
  complete and guessed.** 6.5.15 is silent on where an unenrolled pupil sorts. →
  `decisions/2026-Q3.md`
- 2026-09-15 **Judge a running gate by TWO samples, never one.** The test DB is a Neon POOLER
  endpoint, so an idle `pg_stat_activity` session is a pooled connection, not the worker; and
  `ci.ps1` logs nothing until its summary. The orchestrator misread silence as a hang twice, once
  killing a healthy run and corrupting the database. → `decisions/2026-Q3.md`
- 2026-09-14 **TASK-0053 closed, full green gate.** CSV formula injection neutralised in the audit
  export; neutralise-then-quote ordering is the substance. 917/917, Skipped 0, contract unmoved. →
  `decisions/2026-Q3.md`
- 2026-09-14 **Silence from `ci.ps1`'s integration stage is NOT evidence of a hang.** It logs nothing
  until the final summary, and `ResetDatabaseAsync` runs per test against hosted Neon at ~8s/test, so
  256 tests are 35+ minutes of silence. The orchestrator killed a healthy run, corrupting the shared
  database mid-reseed and costing ~2 hours. **Get evidence a run is stuck before killing it.** →
  `decisions/2026-Q3.md`
- 2026-09-14 **Human priority ruling: critical product features before further audit work.** TASK-0058
  deferred (not dropped; its drift trigger still names it); TASK-0059 (enrolment) opened as the first
  critical card — the stated blocker on TASK-0051, TASK-0036 and two live drift entries.
- 2026-09-14 **TASK-0041, 0042, 0043 and 0045 CLOSED** on one orchestrator gate run — back-office
  shell and guards, academic structure, admins and roles, arms. Contract unmoved. →
  `decisions/2026-Q3.md`
- 2026-09-14 **TASK-0045 was already fully implemented while the ledger called it `queued`.**
  Today's own reconciliation reinstated it as "dispatchable"; dispatching it would have rebuilt
  ~1,800 lines of tested code. **A card's `Status:` is a claim about the TREE — reconciliation
  must grep the code for the card's id before believing it.** Headers drift in BOTH directions,
  and comparing them only against the archive cannot see the under-claiming half. →
  `decisions/2026-Q3.md`
- 2026-09-14 **`src/shared/` appearing is the CONVENTION FIRING, not a violation** — created in
  the commit that promoted the first genuinely cross-feature helper, exactly as
  `CONVENTIONS.md:126-130` prescribes. `## Layout`'s "deliberately absent" line was stale and is
  corrected. → `decisions/2026-Q3.md`
- 2026-09-14 **A drift trigger arrived on TASK-0043 and no acceptance criterion carried it**
  (spec 6.1.2 self-edit). The implementing agent flagged it rather than shipping around it, which
  is `rules/governance.md` §3's second half doing the job its first half missed. →
  `decisions/2026-Q3.md`
- 2026-09-14 **Context-budget pass.** CLAUDE.md 16 KB to 5 KB (router only); STATE.md 250 KB to
  this; the rule sections split to `.agent/rules/` one-file-per-reader; decision and drift full
  text now archived at card close rather than at quarter end. Orchestrator model dropped from the
  1M-context Opus variant. Subagents no longer run the full gate on either side.
- 2026-09-14 **Card sufficiency made the explicit counterweight to the context budget**
  (`rules/governance.md` section 3). Six questions a card must answer before dispatch; a mechanical
  `grep` of this file's drift index replaces the accidental discovery that a 250 KB ledger used to
  provide; `Reads:` is a budget to spend, not a cap to squeeze; and **an implementing agent is now
  required to bounce an underspecified card rather than guess or read everything.** The budget pass
  created this risk and this is what contains it.
- 2026-09-14 **Closed cards' `## Log` sections archived to `.agent/tasks/logs/`** — 25 cards, 2,501
  log lines out of the card bodies, each leaving a pointer plus its closure entry. The convention
  already existed (applied to eight cards on 2026-09-04, then abandoned); this resumes it. Cards
  over ~120 lines fell from 32 to 16, and the remainder is genuine body. **This is what makes
  `rules/governance.md` section 3 row 3 affordable** — a card that says "follow TASK-0049" is now
  pointing at a brief, not a 234-line transcript.
- 2026-09-14 **Ledger reconciled against the card files — three real disagreements found, all
  fixed.** (1) The closed list claimed `0037–0044`, silently including 0041/0042/0043, whose card
  headers ALSO read `done`; the archive holds no closure entry for any of the three and TASK-0041's
  last Log line records nothing committed. All now read `review`. (2) TASK-0022/0024/0025/0026 and
  0031/0032 card headers read `queued`/`review` for work the archive records as closed. All now
  read `done`. (3) **TASK-0045 — a complete, dispatchable frontend card — was referenced by no
  other file in the repo** and would never have been picked up. Now in `## In flight`.
  **Card `Status:` headers had drifted in BOTH directions, so neither side was reliably
  authoritative.** What resolved each case was `decisions/2026-Q3.md` — closure is real only where
  a closure entry exists.
- 2026-09-10 **TASK-0054 closed.** Audit-log client seam typed end to end against `7a3c84e6…`.
  The contract's first non-JSON (`text/csv`) response body resolved `SuccessBody` to `never`;
  fixed with a `ResponseBodyOf` helper, proven by a throwaway type probe before any transport
  code. **Reusable shape: when a shared type-level helper widens, enumerate what can reach the new
  branch — a green suite cannot prove a widening safe.** 350 tests, Skipped 0.
- 2026-09-09 **TASK-0055 closed, first-run pass.** `entityId` filter on both audit operations,
  resolving open question 14 as the human directed. Additive; 47 paths and 86 schemas unmoved.
- 2026-09-09 **TASK-0049 closed after one reopen.** Audit log read surface (`GET /audit-events`,
  cursor-paged, eight optional filters) plus CSV export. Reopened because the export's 200 carried
  no `content`: `.Produces(200, contentType:"text/csv")` supplies no response `Type` and the
  generator silently drops `content`. `.Produces<string>(...)` fixes it. Regression test asserts
  on the generated document.
- 2026-09-09 **Ledger baseline ruling: at closure time the correct baseline is the WORKING TREE.**
  Two HEAD-vs-working-tree false contradictions in one day. Now in `rules/contract.md` section 4.
- 2026-09-09 **TASK-0052 closed.** Client regenerated against `53820aa5…`, consuming 0005c's
  reg-number move and 0050's pupils move in one pass.
- 2026-09-09 **TASK-0050 implemented.** Pupil entity, the pending-exclusion invariant, register
  read surface. Landed 2,452 hand-written lines against a ~1,000 estimate — **the estimate was the
  orchestrator's error, not padding.**
- 2026-09-09 **HUMAN SIGN-OFF: rejected audit events are written on their own connection**, not
  the ambient transaction, departing from spec 14 section 9.3.
- 2026-09-09 **HUMAN SIGN-OFF: `audit_event` append-only is enforced at BOTH layers**, and the
  two-role provisioning is deliberate drift. The migration emits `REVOKE UPDATE, DELETE`.
- 2026-09-09 **TASK-0048 implemented.** `audit_event` persistence and the append-only guarantee.
- 2026-09-09 **TASK-0047 implemented.** Client regenerated against `c3cb88ff…`; all three
  assignment operations reachable through the existing generic wrapper.
- 2026-09-08 **TASK-0044 implemented.** Client regenerated against `84a3444a…`; seven arms
  operations, zero new wrapper code.
- 2026-09-08 **TASK-0041 / 0042 / 0043 implemented, all three to review.** Back-office shell plus
  protected routing plus School Settings; sessions and terms and levels and sections; admin
  accounts and roles. No contract change on any of the three.
- 2026-09-08 **Open question 13 RESOLVED by the human: LEAVE IT.** Spec 6.4.2's rejection messages
  for chain rules 4-plural, 5 and 6 stay unreachable; rule 3's message is accepted for those cases.
- 2026-09-08 **Human priority ruling: product surface comes before further backend modules.**
- 2026-09-08 **TASK-0040 implemented.** Client regenerated against `82870944…`; nine
  sections/levels operations, zero new wrapper code.
- 2026-09-08 **TASK-0038 closed.** Sections, class levels, eight progression-chain rules. Ten
  gates PASS, 594/594, Skipped 0, line 80.55%.
- 2026-09-07 **TASK-0037 implemented.** Client regenerated against `a618db62…`; eight
  sessions/terms operations, zero new wrapper code.
- 2026-09-07 **Open question 6 RESOLVED — root `.gitattributes` added.** The repo now has one
  line-ending policy instead of one that stopped at `backend/`.
- 2026-09-07 **TASK-0034 closed — `contracts/openapi.json` was never reproducible across
  platforms, and gate 10's byte-exact hash was right to say so.** Roslyn writes XML doc files
  platform-dependently; the document is now newline-normalised.
- 2026-09-07 **TASK-0033 — an acceptance criterion was checked off with no test behind it**, found
  by the coordinator reviewing the diff, closed the same session.
- 2026-09-07 **TASK-0028 dispatch 2 closed.** Role entity persisted, five endpoints, rule 2,
  contract `73316bdb…`. The raw-SQL decision reviewed and found sounder than its own justification.
- 2026-09-06 **TASK-0032 closed — gate 9 can now see the diff it is gating.** Two gitleaks passes:
  history, plus `--no-git` over the working tree.
- 2026-09-06 **TASK-0031 closed — the gate invocation stopped being a thing an agent has to get
  right.** `ci.ps1` resolves `POSTGRES_TEST_CONNECTION` itself; the wrapper script is DELETED.
- 2026-09-06 **TASK-0028 SPLIT on a hard entity dependency** and rescoped to roles plus register.
- 2026-09-06 **TASK-0029 closed — typed client seam complete, every gate re-run by the
  ORCHESTRATOR rather than accepted on report.**
- 2026-09-06 **TASK-0027 closed after one reopen on three gaps.** All seven `/admins*` endpoints,
  contract `1a2d8aff…`. Dispatch 2 died on a session rate limit.
- 2026-09-06 **Section 5 human sign-off GRANTED for TASK-0027** (open question 12 closed).
- 2026-09-06 **TASK-0005 delta APPROVED WITH FOUR AMENDMENTS; card SPLIT three ways** —
  0005a identity and ledger, 0005b uploads, 0005c registration numbers.
- 2026-09-06 **TASK-0005a implemented; its dispatch DIED MID-RUN on a session rate limit — the
  THIRD time on this project** (0003, 0019, 0005a). The work was on disk, unverified and
  unrecorded. **Standing lesson: a dispatch that dies after writing and before verifying leaves a
  working tree that looks finished and is not — run the gates yourself before believing a silent
  dispatch.**
- 2026-09-06 **TASK-0021 implemented.** Cookie auth seam plus sign-in and landing screens; bearer
  DELETED, not disabled. Its AC-5 was stale and was amended at dispatch.
- 2026-09-06 **TASK-0019 closed — idempotency substrate shipped, contract-neutral.** 264/264,
  Skipped 0. Proven-not-vacuous on review: a real-concurrency test, and redaction asserted against
  the STORED row rather than the replayed response.
- 2026-09-06 **TASK-0019 delta reviewed; card SPLIT THREE WAYS.** Reviewing the delta against the
  spec rather than against itself found two endpoints missing from a list spec 6.1.14 literally
  enumerates. Full text: `decisions/2026-Q3-contract-deltas.md`.
- 2026-09-06 **STATE.md size cap REMOVED (human directive).** What replaces it is archive
  discipline alone. No agent may defer, trim or skip a STATE.md append to save bytes.
- 2026-09-05 **STANDING LESSONS ON GATES** (0010, 0011, 0015, 0016, 0022–0026). **(1) A check that
  cannot be shown to fail is not a check** — break what it guards, watch it go red, then accept it.
  **(2) A gate is only as trustworthy as the reproducibility of its INPUTS** — before trusting
  green, ask what it reads that is neither committed nor pinned.
- 2026-09-05 **TASK-0022: the gate self-test had NEVER been able to run in CI** — its fixtures
  were `*.trx`-ignored and never committed. Reviewing the DIFF, not the agent's report, found it.
- 2026-09-05 **TASK-0023 / 0024 / 0025 / 0026 closed.** Hermetic vitest `test.env`; SDK, gitleaks,
  analyzer version and test bridge all pinned. **`AnalysisLevel: latest-All` was the real culprit —
  `latest` means "whatever SDK is installed", so the rule set was a property of the machine.**
- 2026-09-05 **Open question 11 RESOLVED (human): follow section 7** — `src/features/<feature>/`,
  react-hook-form plus zod, Playwright; no bulk rename, `src/shared/` waits.

Earlier decisions (bootstrap through 2026-09-04): `decisions/2026-Q3.md`.

## Known drift

**Index only — one line per entry, each with its trigger and owner.** Full text:
`drift/2026-Q3.md`. STRUCK entries are closed and live only in the archive.

### Live — product and spec gaps

- 2026-12-04 **Spec 6.5.12 still chases blood group and genotype, and 6.5.7 says blood group accepts no free text; neither holds since `feat/optional-blood-genotype`** (lead's request): not chased, and the import reads common spellings and blanks the rest. *Trigger: next spec revision. Owner: human.*
- 2026-09-27 **STRUCK 2026-09-28 by TASK-0046 B (ruled (a)).** **Non-scopable operations accept a school-wide grant from any session** (settings, accounts, roles, rule 3, form-teacher and subject checks); spec 4.2.2 implies the active session. Left open by TASK-0060 because enforcing it before copy-to-session exists strands every unreassigned admin at rollover. *Trigger: TASK-0046. Owner: orchestrator (lead to rule).*
- 2026-09-21 **The head teacher's remark gates publication only, departing from the §6.7.12 amendment's submission gate list** (human ruling,
  TASK-0088). *Trigger: next spec revision; the publication card enforces it per §6.7.9. Owner: human.* → `decisions/2026-Q3.md`
- 2026-09-19 **An attendance save racing a term update can leave derived absent negative** — each reads the other's committed state only.
  Unlikely (admin lowers opened while a teacher saves). *Trigger: TASK-0088 (AC B2 carries it). Owner: `backend-dev`.*
- 2026-09-19 **§6.7.7 says remarks are 240 chars and types both attendance figures; built 300 and present-only by ruling L/A.** *Trigger: next spec revision. Owner: human.*
- 2026-09-19 **Renaming a scale point's code or label in place is ungated, even when ratings use it.** Published sheets are safe ONLY if
  publication snapshots the scale legend (§6.7.12 requires it, and publication is not built yet); open sets would show the new code mid-term.
  *Trigger: the publication/snapshot card, or the rating-scales screen card. Owner: human ruling.* → `drift/2026-Q3.md`
- 2026-09-18 ~~**Appendix E.3 headings say 13 and 16; the lists hold 14 and 15.**~~ **RESOLVED 2026-09-19**: the human confirmed 14 and 15. The heading counts are the typo, and the seed is correct as shipped. → `drift/2026-Q3.md`
- 2026-09-18 **The school has not been told how fractional averages are banded** (ruled: threshold, 84.60 is B).
  It decides printed grades and the spec is silent. *Trigger: before the first result sheet is printed. Owner: human
  plus the school.* → `decisions/2026-Q3.md`
- 2026-09-18 **The seeded default result rules cannot be saved back unchanged** — `requireCorePass: true` with empty
  `coreSubjectIds` fails the PUT validator (422). **Ruled 2026-09-18** — screen requires core subjects; publication and
  promotion refuse the incomplete state. *Trigger: the result-rules screen card, the publication card, TASK-0036
  (all three carry it). Owner: those cards.* → `drift/2026-Q3.md`
- 2026-09-17 **Sibling arms' stored level positions can go stale** (TASK-0071 ruling: compute writes own arm only).
  *Trigger: the approval/publication card. Owner: that card.* → `drift/2026-Q3.md`
- 2026-09-17 **Term close also blocks on Returned for Correction (human ruling), beyond §6.3.6's literal list.**
  *Trigger: next spec revision or a card citing §6.3.6. Owner: human.* → `drift/2026-Q3.md`
- 2026-09-17 **`needs_recompute` will be set by mark changes only** — transfer, mapping and settings
  triggers are unbuilt after TASK-0076. *Built by TASK-0088 stage A except the transfer trigger; trigger now: the card that builds pupil transfers. Owner: `backend-dev`.* → `drift/2026-Q3.md`
- 2026-09-17 **Result-rules promotion lock not built** (§6.2.8 "editable until promotion is run").
  *Trigger: TASK-0036. Owner: `backend-dev`.* → `drift/2026-Q3.md`
- 2026-09-16 **`08-module-subjects.md` §6.6.2 still says "No subjects are seeded" — rev 3.1 reversed
  that and the superseded text was never deleted; THIRD instance of the §6.2.5-§6.2.7 pattern.**
  *Trigger: any card citing §6.6.2, and the subject creation-screen card. Owner: human.* →
  `drift/2026-Q3.md`
- 2026-09-16 **`subject.code` ships NULLABLE and unseeded — deliberate departure from §6.6.2's
  `Req: Yes`; nothing prints a code today and appendix C declares it optional.** *Trigger: the arm
  broadsheet card. Owner: that card.* → `drift/2026-Q3.md`
- 2026-09-16 **Three seeded subject pairs are probably one subject spelled twice (Handwriting/Hand
  writing, Phonics/Phonics-Diction, Creative skills/Creative Art); both Handwriting spellings appear
  on the school's own sheets.** *Trigger: before the first result sheet is printed. Owner: human plus
  the school.* → `drift/2026-Q3.md`

- 2026-09-16 **`04-module-school-settings.md` §6.2.5, §6.2.6 and §6.2.7 still print seed data that
  §6.2.13 replaces, and the superseded text was never deleted.** §6.2.5 shows six bands and a
  `String 2` grade letter (now nine bands, String 3); §6.2.6 shows 15/15/10/60 (now 20/20/60);
  §6.2.7 specifies one school-wide trait scale (now per rating block). A dev who reads the section
  its card cites, and stops, builds the wrong thing — so TASK-0069 and TASK-0072 each carry an
  explicit was/now table as a workaround. **Trigger:** any card citing §6.2.5-§6.2.7. **Fix:**
  delete the superseded tables and leave a pointer to §6.2.13. **Owner:** human — the specification
  is the school's document; the 2026-09-16 authorisation covered §8.4 specifically, not the spec at
  large. Ask before the next settings card.

- 2026-09-15 **A correction whose new number equals the pupil's CURRENT number is not rejected**, and
  poisons that pupil's next correction into a `23505` instead of a clean 409. *Trigger: the next card
  touching `POST /pupils/{id}/registration-number`, or the portal card. Owner: `backend-dev`, after a
  human ruling on reject-vs-no-op.*
- 2026-09-15 **TASK-0051's ISSUANCE path does not check `pupil_reg_number_history`** — the two-table
  uniqueness rule is enforced on correction only, so a freshly issued number could duplicate a retired
  alias and make the portal lookup ambiguous. *Trigger: the portal redemption card, or any card changing
  reg-number composition or counter-reset settings. Owner: `backend-dev`.*
- 2026-09-15 ~~**`src/api/schema.d.ts` is STALE and `check:api-drift` is RED.**~~ **STRUCK 2026-09-16
  by TASK-0074** — regenerated against `152dc1c2…`; drift gate re-run by the orchestrator, `No drift`,
  exit 0. Full text: `drift/2026-Q3.md`.
- 2026-09-16 ~~**The contract's first two `PUT` operations are typed but NOT CALLABLE — `client.ts` has
  no `apiPut`.**~~ **STRUCK 2026-09-17 by TASK-0079** — `apiPut` added, mirroring `apiPatch`; CSRF
  already covered (denylist interceptor, verified). Trigger fired a step early, via a regeneration card
  rather than the feature card it named. All four PUT ops callable, none yet called. → `drift/2026-Q3.md`
- 2026-09-17 **The `@ts-expect-error` type-level tests in `src/api/` fire real unawaited HTTP requests**
  — `void apiX(...)` still executes, so the request goes out with a literal `{armId}` segment and MSW
  matches it. Pre-existing since TASK-0029, not a production defect (`buildPath` is correct), but it
  injects misleading errors into unrelated failures. *Trigger: the next card touching
  `frontend/src/api/*.test.ts`, incl. the score-entry screen card. Owner: `frontend-dev`.* → `drift/2026-Q3.md`
- 2026-09-15 **Published result snapshots do not exist, so TASK-0063's AC 6 is VACUOUS, not proven** —
  no results module, only the `IResultSetArmLookup` seam. Verified by the orchestrator, nothing invented.
  *Trigger: the results-module card that first persists a published snapshot, which must carry the test.
  Owner: `backend-dev`.*
- 2026-09-15 **The admissions queue's `missing` column cannot see steps 3 to 8** — contacts, health,
  barred/pickup persons and documents have no entity, so an empty `missing` does NOT mean "ready to
  approve". *Trigger: each step 3-to-8 entity card, and TASK-0051. Owner: `backend-dev`.*
- 2026-09-15 ~~**`headOfSchoolName` has no settings-derived default.**~~ **STRUCK 2026-09-15 by
  TASK-0051** — defaults from `settings.head_teacher_name` at approval, a supplied value still wins,
  proven both ways. The source field was an ORCHESTRATOR RULING (6.5.9 names no setting; 6.2.3 has
  exactly one field of that shape) and is one line to reverse. Full text: `drift/2026-Q3.md`.
- 2026-09-15 **Approval's blocking conditions can only see sections A, B, I and J.** Steps 3 to 8
  have no entities, so approval succeeds against a record 6.5.11 would call incomplete. *Trigger:
  the LAST step-3-to-8 entity card must complete the 6.5.11 gate. Owner: `backend-dev`.*
- 2026-09-15 **`admission` is null on `GET /pupils/{id}`** — only the create response populates it, yet
  6.5.15's detail view names the admission block. *Trigger: the pupil detail-view card. Owner:
  `backend-dev`.*
- 2026-09-15 ~~**The same null-`admission` gap also blocks `GET /admissions`'s own queue rows.**~~
  **STRUCK 2026-09-15 by TASK-0066** — `GET /admissions/{id}` (`GetAdmissionRecord`) now returns
  `AdmissionRecordDto` with `sessionId`/`classAdmittedInto`, gated `pupil.view`. TASK-0064's Approve
  dialog consumes it and is fully implemented. Full account: TASK-0064 card Log.
- 2026-09-09 **`GET /audit-events/export` writes a row on a GET and carries no CSRF token.**
  Spec-mandated by TASK-0049's card, harmless today. **It stops being harmless if the screen
  triggers the download by top-level navigation** — it must use fetch plus blob. *Trigger: the
  audit-log screen card. Owner: whoever writes it.*
- 2026-09-09 **`NigerianGeography`'s 774 LGA names are UNVERIFIED** against an authoritative
  source, and a wrong name can block a real admission (6.5.4 requires a closed list).
  *Trigger: before the first real admission. Owner: `backend-dev` plus human.*
- 2026-09-09 ~~**Arm-scoped `pupil.view` / `pupil.update` is a tested mechanism but a NO-OP against
  today's data.**~~ **STRUCK 2026-09-14 by TASK-0059** — `PupilArmOfRecordLookup` resolves a pupil's
  real arm from their open enrolment; `GetPupilHandler`/`UpdatePupilBiographicalHandler`/
  `ListPupilsHandler` all use it. Full text: `drift/2026-Q3.md`.
- 2026-09-09 **`GET /pupils` default sort omits 6.5.15's class-progression half** — it sorts
  surname then id. **TASK-0059 looked at this and deliberately did NOT build it** — needs a widened
  keyset cursor plus a product decision on where a pupil with no open enrolment sorts, neither of
  which fit that card safely. *Trigger: TASK-0061, unblocked 2026-09-15 by the human ruling it carried (unenrolled pupils sort
  LAST); now queued for dispatch. Owner: `backend-dev`.*
- 2026-09-08 **Spec 6.1.2's self-edit carve-out is not built** — an admin editing their OWN
  `staffName` / `phone` without holding `admin.update`. **Its trigger ALREADY FIRED and was
  missed: TASK-0043 was "the next `/admins` card" and carried no AC for it** (flagged anyway by
  the implementing agent — `admins/api.ts:77`). Needs the ROUTE to accept the narrower
  authorisation before any screen can offer it. *Trigger: the next card touching `PATCH
  /admins/{id}` authorisation, or a human asking why self-service editing is absent.
  Owner: `backend-dev` FIRST, then `frontend-dev`.*
- 2026-09-08 **`DELETE /levels/{id}`'s reference check is PARTIAL and MORE PERMISSIVE than spec
  6.4.2's** "delete only where nothing has ever referenced the row". *Trigger: when history tables
  exist. Owner: `backend-dev`.*
- 2026-09-07 ~~**`POST /terms/{id}/close` does not enforce spec 6.3.6's result-set precondition.**~~ **STRUCK
  2026-09-17 by TASK-0076 A**, with marks entered, plus Returned for Correction by ruling. → `drift/2026-Q3.md`
- 2026-09-06 **STRUCK 2026-09-27 (found carding TASK-0046): `DeleteRoleHandler` already archives a role that was ever assigned.** **`DELETE /roles/{id}` hard-deletes unconditionally, and section 9.4 says it must not
  once assignments exist.** *Trigger: TASK-0046 (role archive). Owner: `backend-dev`.*
- 2026-09-06 **6.1.7 rule 2 cannot be proven end-to-end by a real caller yet** — it needs an actor
  holding `role.update` and not `settings.grading.update`. *Trigger: TASK-0046.
  Owner: `backend-dev`.*
- 2026-09-06 ~~**`abbreviation.issuedCount` will ship as `null` and stay null.**~~ **STRUCK
  2026-09-15 by TASK-0051** — a live count off the pupil table by abbreviation prefix, never the
  counter. Two stale tests asserting `null` were found by the gate and corrected to `0`. Full text:
  `drift/2026-Q3.md`.
- 2026-09-06 **The logo-removal affordance is unrouted** — 6.2.11 requires rejecting "logo deleted
  with no replacement" and 6.2.12 enumerates no `DELETE` route to reject on. *Trigger: TASK-0005b.
  Owner: `backend-dev`.*
- 2026-09-06 **Admin-account audit events are LOG-ONLY**, not the transactional table 6.1.12
  describes. *Trigger: partly superseded by TASK-0048; re-check when the admin module next moves.
  Owner: `backend-dev`.*
- 2026-09-06 ~~**`mustChangePassword` is detected but there is still no change-password screen**~~ **STRUCK
  2026-09-25, branch `frontend-password-and-font`** — a flagged account is held on a set-new-password form on every
  protected route; `/account/password` for a voluntary change.
- 2026-09-06 ~~**The session-end redirect is subscribed per-screen, not once.**~~ **STRUCK
  2026-09-14 by TASK-0041** — `protected-layout.tsx:28` is now the sole production subscriber.
  Full text: `drift/2026-Q3.md`.

### Live — standing obligations on every card

- 2026-09-09 **`before_json` / `after_json` are a STANDING obligation, not a backfill card.**
  `before_json` is never populated; `after_json` carries only the pre-existing `metadata` argument.
  Every card writing an audited mutation must populate both. *Owner: `backend-dev`, every card.*
- 2026-09-09 **`beforeJson` / `afterJson` cross the wire as raw JSON TEXT, not parsed objects** —
  typed `string?` to stop the generator hoisting a shared description-less schema. Every consumer
  must `JSON.parse`. **Accepted.** *Trigger: revisit only if a third `JsonElement` case appears.*
- 2026-09-06 **Any card shipping a retry-duplicable mutation must DECLARE `Idempotency-Key` on
  that route** and mark one-time credentials with `RedactFromIdempotencyReplayAttribute`. Section
  9.8.2's four operations are EXAMPLES, not the list. *Live trigger: TASK-0005.
  Owner: `backend-dev`.*
- 2026-09-04 **The Api-to-Infrastructure arch test exempts `StartupEnvironmentGuard` as well as
  `Program.cs`.** *Trigger: a THIRD exemption must argue for itself or the type gets a port.*

### Live — defects and test gaps

- 2026-09-23 **RULE FIXED 2026-09-23, WORKAROUND STILL IN PLACE (human ruling; `ScopeResolver` resolves an EXISTING pupil with no open enrolment to `RequiresSchoolWide`, an unknown id stays `Unresolvable`, so the 2026-09-18 result-set 403 ruling is untouched; `PrivilegeDecision` unchanged). No route declares `ScopeParameterKind.Pupil` yet, so the 8 `PupilRecordAccess` handler checks remain (they also give the 404 for an unknown pupil); a NEW pupil route should declare `ScopeParameterKind.Pupil`. Migrating the 8 is optional cleanup.** ~~`PrivilegeDecision` refuses a school-wide grant when a pupil-scoped route cannot resolve the pupil's arm~~ (pending admissions, leavers: `ScopeResolution.Unresolvable` is false for every grant). Worked around per route by checking in the handler (`PupilRecordAccess`, 8 routes now), which leaves `ScopeParameterKind.Pupil` without consumers and every future pupil route one forgotten call from refusing the office. The root fix, letting Unresolvable be satisfied by a SchoolWide grant, changes authorisation for every scoped route. *Trigger: the next pupil-scoped route, or a human ruling on the rule change (full gate required). Owner: orchestrator.*
- 2026-09-23 **RESOLVED 2026-09-23 (`testTimeout` 15 s, `asyncUtilTimeout` 3 s; `verify` 419/419 twice).** ~~Frontend `verify` flakes under full-suite load.~~ `bulk-create-arms-dialog.test.tsx` (and once each `admin-detail-screen`, pins, roles) misses its first default-1 s `findBy*` when the whole suite runs; alone it always passes, and consecutive full runs alternate 419/419 and 418/419. Not caused by weekly reports (no shared code). *Trigger: the next red `verify` that is not a real failure: raise the first query's timeout or cap vitest workers. Owner: orchestrator.*
- 2026-09-23 **RESOLVED 2026-09-23 (store now chosen at resolution from bound options; unit test reproduces the late-override order; scoped gate green with user-secrets present, no workaround).** ~~Local integration runs register the Cloudinary image store despite the fixture.~~ `InfrastructureDependencyInjection` reads `Cloudinary:*` at REGISTRATION time, before the test host's in-memory overrides apply, so with the school's credentials in user-secrets (since 2026-09-22) the fixture's `AllowInMemoryStore=true` and blanked keys arrive too late: `CloudinaryGateway`'s constructor throws "Cloud name must be specified" and every portal PDF test 500s locally (CI has no user-secrets, so it is green there). It fails closed, never reaching the network. Workaround used 2026-09-23: `$env:Cloudinary__AllowInMemoryStore='true'` for the run. *Trigger: next card touching the fixture or image store: set the flag as an environment variable in the fixture, or decide the store from bound options. Owner: orchestrator.*
- 2026-09-22 **OpenAPI drops nullable dictionary values.** `SaveTraitRatingsRowInput.ratings` is `Dictionary<string,string?>` on the server (null clears a rating) but the contract says `additionalProperties: string`; the frontend widens with one commented assertion in `trait-ratings-editor.tsx`. Development ratings avoid it with `{pointId: null}`. *Trigger: next contract change touching rating inputs: add a schema transformer for nullable dictionary values. Owner: orchestrator.*
- 2026-09-22 **Result PDF cache is never pruned and the QR needs `Portal__PublicUrl`.** Files are keyed by revision, so stale ones just accumulate (~60 KB each; a few hundred MB after years); without `Portal__PublicUrl` the sheet prints no QR or token. Also `/verify` partitions its rate limit on `RemoteIpAddress` (same proxy caveat as below). *Trigger: deployment: set `Portal__PublicUrl`/`Portal__PdfCacheDirectory`, add a prune to `PinMaintenanceService` if disk matters. Owner: orchestrator.*
- 2026-09-22 **Portal source address reads `RemoteIpAddress` directly.** Behind the VPS reverse proxy every parent shares the proxy's address, so the per-address block would hit everyone. *Trigger: deployment: configure ForwardedHeaders for the proxy. Owner: orchestrator.*
- 2026-09-22 **Generating 2000 pins takes ~34s locally in one request.** *Trigger: deployment: set the reverse proxy read timeout above 60s, or make generation a background job. Owner: orchestrator.*
- 2026-09-21 **EXIF orientations 2-5, 7 and 8 are implemented but untested** (only 1 and 6 have fixtures) in `SkiaSchoolImageProcessor`. *Trigger: a real
  upload comes out mirrored or rotated, or the next card touching that file. Owner: `backend-dev`.*
- 2026-09-21 **`admin-detail-screen.test.tsx` "suspend then reactivate" timed out at 5s in a loaded `verify` run** (380/381); passed 4/4 alone in ~3s. 2026-09-22: `bulk-create-arms-dialog.test.tsx` did the same once (402/404), both green alone and on the rerun. Both type through several fields; the fix is a 15s per-test timeout like `create-level-dialog.test.tsx`.
  *Trigger: if it recurs, raise its timeout or find the slow await. Owner: `frontend-dev`.*
- 2026-09-21 **`ApiError.problem` is one generic union, so `SubmitResultSet`'s typed 422 (`readiness`) is unreachable without a cast.** *Trigger: the
  readiness-screen card. Owner: `frontend-dev`.*
- 2026-09-19 **STRUCK 2026-09-28 by TASK-0046 A** (create returns the clock's reading). **`CreateRoleAssignmentHandler` may return a default `createdAtUtc`** — `AuditingInterceptor` stamps it at SaveChanges, after the
  handler built the DTO (found by reading, UNVERIFIED; TASK-0086 used `TimeProvider` instead). *Trigger: next card touching assignments (TASK-0046). Owner: `backend-dev`.*
- 2026-09-19 **`RequireAuthenticatedCaller()`'s doc says "never an RBAC-gated business operation"; pupil and remark-template routes use it exactly so**
  (handler-level guards). *Trigger: next card adding a handler-level guard. Owner: orchestrator — amend the doc or add a named helper.*
- 2026-09-17 ~~**The `Secret scan` gate has been RED since TASK-0075.**~~ **STRUCK 2026-09-17 by TASK-0078**:
  fixture-dir allowlist, planted-credential proof, both passes `no leaks found`. → `drift/2026-Q3.md`
- 2026-09-16 ~~**A concurrency test answered 401 where it expects 409, TWICE now (recurred 2026-09-18 on TASK-0072's close gate). Carded as TASK-0084.**~~ **STRUCK 2026-09-19 by TASK-0084**: H1, racy test, product right; split per interleaving.
  `AdminAccountEndpointsTests.ChangeStatus_TwoSuperAdmins...`; did not recur in three clean runs.
  **Not obviously a flaky assertion** — the losing racer may be losing its SESSION, not the race,
  which a real user would experience as a logout rather than a conflict. *Trigger: the next card
  touching admin status changes, session invalidation or `/admins` concurrency. Owner: `backend-dev`.*
  → `drift/2026-Q3.md`
- 2026-09-16 ~~**`backend-dev` wrote to `.agent/**` despite the dispatch forbidding it.**~~ **STRUCK
  2026-09-18 by human ruling** — cause was the agent definitions both forbidding (line 7) and ordering
  (final bullet) the write. Both now hand back a `LEDGER ACCOUNT`; only the orchestrator writes the
  ledger. Held on TASK-0079 and TASK-0077. → `drift/2026-Q3.md`

- 2026-09-16 **The production seed path for `grading_band` / `assessment_component` is exercised by
  nothing.** TASK-0069's fresh-database tests pass through `ApiTestFixture`'s truncate-and-reinsert
  path, which proves the rows can be inserted and read — not that the migration's `HasData` lands on
  a genuinely empty database. Same gap applies to `school_profile`, the seeded roles and the class
  levels, which have had the same harness shape since TASK-0005a. **Trigger:** first deployment to a
  fresh environment, or any card that changes a `HasData` seed. **Owner:** whoever builds the
  deployment path (open question 5).
- 2026-09-16 ~~**`ISubjectScoreSessionLockLookup` and `IPublishedResultsGate` return false/0.**~~ **STRUCK
  2026-09-17 by TASK-0076 A**: real queries, tests fail against the placeholders. → `drift/2026-Q3.md`
- 2026-09-16 **`GradingScaleRules.ValidateWholeScale` reports rule 7 before rules 5 and 6.** Spec
  6.2.5 says "the first failure in the order listed here", so a scale that both starts above 0 and
  overlaps names the wrong rule. Cosmetic — both are real errors and the editor surfaces one at a
  time either way. **Fix:** move the rule-7 and rule-8 checks after the adjacent-pair loop.
  **Owner:** whoever next touches that method.
- 2026-09-16 **`GET /settings/impact` (6.2.12) is not built.** Depends on the same absent
  `result_set`. **Trigger:** the results module. **Owner:** that card.

- 2026-09-16 ~~**`AuthLogRedactionTests`' password-redaction test has been passing for the wrong
  reason its whole life.**~~ **STRUCK by TASK-0073** — mechanism was `AddSerilog`'s default
  `preserveStaticLogger: false` letting the suite's other `WithWebHostBuilder` hosts silence the
  shared fixture's logging, not `Console.Out`/platform. Fixed; two clean full-suite runs. →
  `drift/2026-Q3.md`, `decisions/2026-Q3.md`
- 2026-09-16 **`ci.ps1`'s "produced no `.trx` for this run" branch is UNTESTED** — the zero-match
  guard's other half (a new-path snapshot diff) is proven, but no case was constructed that makes
  VSTest write no `.trx` at all, because forcing that on demand is not reliably reproducible.
  *Trigger: the next card touching the integration stage of `ci.ps1`, or TASK-0065. Owner: `backend-dev`.*
- 2026-09-16 **STRUCK 2026-09-28 by TASK-0056** (the summary file carries the corrected N/A). **`ci.ps1` prints `PASS: Coverage threshold` live while the SUMMARY records `N/A:`** —
  `Invoke-Gate` writes its own verdict before the correction is applied. The card's requirement is about
  the SUMMARY block, so this is accepted, not a defect. *Trigger: any card making the console output
  load-bearing (e.g. TASK-0056's machine-readable gate summary). Owner: `backend-dev`.*

- 2026-09-09 **STRUCK 2026-09-27 by TASK-0058** (fail-open write, error log). **An unaudited 403 becomes a 500.** `RejectedAuditEventWriter.WriteAsync` is awaited
  with no `try` / `catch` in either `SystemAuditSink.RecordRejectionAsync` or its caller.
  *Trigger: TASK-0058 (re-pointed 2026-09-14 — the old trigger "the next audit card" FIRED on
  TASK-0053 and was deliberately not folded into an encoding-only card). Owner: `backend-dev`.*
- 2026-09-09 **STRUCK 2026-09-27 by TASK-0060** (grants are filtered by the target's session). **`PrivilegeDecision.cs:21`'s session-bearing-scope-filtering gap, RE-EXAMINED
  2026-09-14 by TASK-0059, still unresolved and no longer a `TODO(TASK-nnnn)` tag.** Enrolment
  existing does not resolve it: pupil routes still bypass `ScopeResolver`/`PrivilegeDecision`
  entirely via the handler-level `PupilAccessGuard` pattern, so `PrivilegeGrant.SessionId` is still
  never exercised by a real caller. The remark was rewritten to stop pointing at TASK-0002 (closed)
  and, since 2026-09-15, reads `TODO(TASK-0060)` — the orchestrator opened that card at TASK-0059's
  closure. **The gap in plain terms: a grant scoped to one academic session authorises the same
  action against a target in another.** *Trigger: TASK-0060. Owner: `backend-dev`.*
- 2026-09-05 **`vite build` succeeds with NO `.env` and emits a bundle that throws on boot**
  (it inlines `VITE_*` as `undefined`). CI copies `.env.example`, which masks it; nothing checks
  env at build time. *Trigger: any card touching build or deployment. Owner: UNOWNED.*
- 2026-09-05 **`gate-summary.tests.ps1:101,:108` are near-unfalsifiable** — `-match` substring
  passes even against a mangled path. *Trigger: the next card touching that suite.
  Owner: `backend-dev`.*
- 2026-09-04 **The DEFAULT rate-limit policy has no 429 test.** *Owner: `backend-dev`, no trigger.*
- 2026-08-27 **Validation is a mediator pipeline behaviour, not section 6's endpoint filter.**
  *Trigger: ratify or revert. Owner: UNOWNED.* `ASSUMPTIONS.md` section 2.2.

- 2026-09-21 ~~**Signature and logo held by Cloudinary, a third-party processor (NDPA).**~~ **STRUCK 2026-09-22 by human**: NDPA certification is not sought; revisit if that changes.

### Live — blocked on the deployment decision (open question 5)

One decision clears all four.

- 2026-09-05 **Unpersisted Data Protection key ring** (TASK-0003). *Owner: `backend-dev` plus
  human.*
- 2026-09-05 **`SameSite=Lax` assumes frontend and API share a registrable domain.** Cross-site
  needs `SameSite=None` AND a reconsidered CSRF posture. *Owner: `backend-dev` plus human.*
- 2026-08-26 **Staging and dev-test databases share one role and password.** *Owner: human.*
- 2026-09-05 **Cookie domain undecided.** *Owner: human.*

### Live — build and tooling

- 2026-09-28 **About 15 code comments cite `ASSUMPTIONS.md` with no section number** (e.g. `UpdateAbbreviation.cs`, `NigerianPhoneNumber.cs`, `ReopenTermHandler.cs`); since TASK-0057 their detail is in `assumptions/2026-Q3.md`. *Trigger: the next card touching one of those files adds the `§n`. Owner: orchestrator.*
- 2026-09-27 **The test Postgres (`postgres:17.6-alpine`, local and CI) collates bytewise; a glibc production Postgres does not.** Any ordering or comparison that differs by collation is invisible to the suite unless a test sets a collation itself (TASK-0068 does, for `pupils.surname`). *Trigger: deployment (choose the prod image/locale), or any card sorting user text. Owner: orchestrator.*
- 2026-09-18 **A UnitTests namespace segment named `Results` shadows `Microsoft.AspNetCore.Http.Results`** (and
  `Pupils` under `.Application` shadows a static field), breaking unrelated tests with CS0234. *Trigger: a new UnitTests
  folder/namespace named `Results` or `Pupils` at those levels. Owner: `backend-dev`.* → `drift/2026-Q3.md`
- 2026-09-05 **`Microsoft.Testing.Platform.MSBuild` is an unpinned transitive floor, and
  `backend/` has NO NuGet lock file.** Pinning it broke restore. *Trigger: the next `xunit.v3`
  upgrade. Owner: `backend-dev`.*

### Accepted and recorded, no action

- 2026-09-09 **PROCESS INCIDENT, repaired: `contract-guardian` reverted a dev agent's uncommitted
  work** on TASK-0052 closure, then reported the damage its own commands had caused as a check
  failure. Fully repaired. The guardian's prompt now forbids every tree-moving command. *Closed.*
- 2026-09-09 **TASK-0050 landed 2,452 hand-written lines against a ~1,000-line threshold** — the
  ESTIMATE was the orchestrator's error, not padding. *Closed; informs future card sizing.*
- 2026-09-05 **Two accepted auth exposures (TASK-0003):** the bootstrap CLI prints the temp
  password to stdout, and `PersistLockoutStateAsync` has a timing asymmetry. (The third, the DP key
  ring, is under the deployment decision above.) *Owner: `backend-dev`.*
- 2026-09-08 **THE FLAG BYPASS IS GONE.** `SuperAdminFlagEffectivePrivilegeProvider` was deleted by
  TASK-0030 and replaced with `RoleAssignmentEffectivePrivilegeProvider`. *Closed.*

## Open questions

Live only. Resolved questions 1–4 and 6–14 are in `decisions/2026-Q3.md`.

5. **RESOLVED 2026-09-22 (human): app and PostgreSQL on one Namecheap Pulsar VPS; files on Cloudinary.** The four deployment
   drift items below are now decidable at deployment: DP key ring persisted on the VPS disk; `SameSite=Lax` holds if frontend and API
   share the domain; cookie domain = the school's domain; separate DB roles per environment.

## How to read and append to this file

**No size cap** (removed 2026-09-06). Never trim, defer or skip an append to hit a byte target.

**But `## Decisions` and `## Known drift` are INDEXES, and an index entry is ONE line** (two
physical lines if it wraps). That is the format, not a budget. Added 2026-09-14, after the
decisions section reached 187 KB that every agent loaded on every dispatch to learn state that fit
in 8 KB.

**Appending a decision or a drift entry, at card close:**

1. Write the full account into `.agent/decisions/2026-Q3.md` (or `drift/2026-Q3.md`) under a dated
   heading naming the TASK id.
2. Leave ONE line here: date, bolded claim, and — for drift — its *trigger* and *owner*.
3. Never delete. A superseded entry moves to the archive with its resolution recorded.

Rules: `CLAUDE.md` section 3, `.agent/rules/governance.md` section 1.
