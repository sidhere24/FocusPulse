# FocusPulse Operator Runbook

Operating procedures for the FocusPulse desktop companion. All data lives in `%LOCALAPPDATA%\FocusPulse\` on each user's machine — there is no central service, so "on-call" means supporting end-user issues and the release pipeline.

## 1. Incident Response

| Symptom | First Response | Recovery |
|---|---|---|
| App won't start / crashes on launch | Check `%LOCALAPPDATA%\FocusPulse\startup.log` and `crash.log` | Rebuild with `build.ps1`; if a config file is corrupt, delete `pulse_config.json` and relaunch (defaults restored) |
| Tracking stops / no windows detected | Confirm only one FocusPulse instance (single-instance mutex). Check `crash.log` from `BackgroundTrackingLoop` | Restart the app; on Windows ensure the build uses `PROCESS_QUERY_LIMITED_INFORMATION` so elevated processes are queryable |
| Metrics/tasks missing | `day_metrics.json`, `tasks.json`, `history.json`, `history_details.json` may be corrupt or empty | Restore from the most recent good backup (see §4); the app recreates defaults when files are absent |
| Installer won't compile | `store/FocusPulseInstaller.iss` `AppId` must be balanced `{{GUID}}` | Fix braces; re-run `build.ps1` then repackage |
| Store submission rejected | `AppxManifest.xml` Publisher CN placeholder fails certification | Set Publisher to your Partner Center certificate Subject CN; submit per-arch packages (x64/x86/ARM64) |

**Escalation path:** end-user support → engineer who owns `src/` → repository maintainer. Log every incident to `%LOCALAPPDATA%\FocusPulse\crash.log`.

## 2. Deployment Checklist

1. Bump version in `build.ps1`/`store/*` and `AppxManifest.xml`.
2. `git tag v<major>.<minor>.<patch>` and push the tag → GitHub Actions builds x64/x86/ARM64 + tarball and creates the Release.
3. Publish Win32 installer via Partner Center (Path A) or MSIX (Path B).
4. Post-release: watch `crash.log` / support tickets for 48h; roll back to previous tag if crash rate rises.
5. Update release notes and store description.

Rollback: checkout the previous tag, rebuild, re-publish the previous installer/MSIX.

## 3. Data Operations (Backup / Restore)

FocusPulse stores a JSON per store (`day_metrics.json`, `tasks.json`, `history.json`, `history_details.json`) — no built-in backup. `history_details.json` is additive (per-day dashboard records) and is synthesized from `history.json` when missing. Operators/users should:

- **Back up:** copy `%LOCALAPPDATA%\FocusPulse\*.json` to a safe location weekly or before major changes.
- **Restore:** stop FocusPulse, replace the corrupt `.json` files with the backup copies, restart. The app recreates defaults for any missing file.
- **Corruption handling:** if a JSON file fails to deserialize, `ActivityEngine` logs to `crash.log` and starts fresh for that store (data in that file is lost; other stores are unaffected).

## 4. Configuration Schema Migration

`PulseConfig` (`pulse_config.json`) has no version field. When adding/removing config keys:

1. Add the new property with a sensible default in `PulseConfig()`.
2. In `MainWindow.LoadConfiguration()`, tolerate missing/old fields (JavaScriptSerializer leaves unset properties at defaults).
3. Never rename a property without handling the old name; keep a one-release compatibility shim if a rename is required.

## 5. Health Check

A local-only, privacy-respecting health indicator is the app's own crash logs plus the HUD's status pill ("● LOCAL" / "● LOCAL SYNC"). There is no cloud telemetry. For fleet monitoring, have users submit `%LOCALAPPDATA%\FocusPulse\crash.log` on support request.
