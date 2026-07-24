PDM Folder Creator - GitHub ready Windows app

This is a full WinForms C# project prepared for GitHub Actions.

What it includes:
- Source code
- Blue UI
- Browse for partnumbers.txt
- Progress bar
- Log window
- GitHub Actions workflow
- Single-file publish settings
- Placeholder app.ico

How to build:
1. Push this folder to GitHub.
2. Go to the Actions tab.
3. Run the workflow.
4. Download the published artifact ZIP containing the EXE.

Notes:
- Vault name is fixed to WAT_PDM_PRD.
- The app uses the folder containing partnumbers.txt as the PDM destination.
- It uses the SOLIDWORKS PDM COM object by ProgID, so it needs PDM installed on the machine that runs it.
