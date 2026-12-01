# Publishing FocusPulse to GitHub

## 1. Create & Push the Repository

```powershell
git config user.name "Your Name"
git config user.email "your.email@example.com"

git remote add origin https://github.com/<YOUR_USERNAME>/FocusPulse.git
git push -u origin main
```

The repo already includes `.gitignore`, MIT `LICENSE`, and this README — do not re-add them on GitHub.

## 2. Automated Releases (GitHub Actions)

`.github/workflows/build-and-release.yml` builds x64/x86/ARM64 on Windows and a Unix tarball on Ubuntu, then attaches them to a GitHub Release.

```powershell
git tag v2.0.0
git push origin v2.0.0
```

Pushing a tag triggers the workflow and publishes `FocusPulse-x64.exe`, `FocusPulse-x86.exe`, `FocusPulse-ARM64.exe`, `FocusPulse.ico`, and `FocusPulse-Unix.tar.gz` to the release. The Inno Setup installer (`FocusPulse-Setup-x64.exe`) is not built in CI — build it locally from `store/FocusPulseInstaller.iss` after `build.ps1`.

## 3. Platform Distribution

| Platform | Method | Dependencies |
|---|---|---|
| Windows x64/x86/ARM64 | `run.bat` or `bin\FocusPulse-*.exe` | None (native C#/Win32) |
| macOS / Linux | `./run.sh` | None (Python 3 stdlib) |

## 4. Microsoft Store

Packaging lives in `store/`: `FocusPulseInstaller.iss` (Inno Setup Win32), `AppxManifest.xml` (MSIX), `assets/`, and `STORE_PUBLISHING_GUIDE.md` (Partner Center walkthrough). Replace `AppxManifest.xml` Publisher CN with your Partner Center certificate subject before Store submission.
