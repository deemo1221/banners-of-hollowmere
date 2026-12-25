# Working on this repository

- Update `README.md` with every change that gets posted.
- **Keep the playable Unity game current.** `unity/Play` holds the built Windows game that people download and play. Every pull request that changes the Unity version (anything in `unity/Assets`, `unity/Packages` or `unity/ProjectSettings`) must also bring a new build:
  1. Raise `Release.Version` in `unity/Assets/Hollowmere/Sim/Recorder.cs`.
  2. On a Windows PC with Unity 6.3, on the pull request's branch, run `powershell -ExecutionPolicy Bypass -File tools\unity\publish-play.ps1`. It builds the game and fills `unity/Play`. The cloud has no Unity editor, so this runs on deemo's PC, in a separate worktree, so that deemo's own copy and recorded games are left alone.
  3. Start `unity/Play/Banners of Hollowmere.exe` once and check that it opens.
  4. Commit `unity/Play` on the same branch, as the last commit before merging, once. Every build that changes the pictures adds about 60 MB to the repository for good. Git on deemo's PC has no name set, so commit there with `git -c user.name=Claude -c user.email=noreply@anthropic.com commit`, and don't change its settings.
- `unity/Play/version.txt` says which version the build is. If it differs from `Release.Version`, the build is out of date. If the PC can't be reached, say in the pull request that the playable game still has to be rebuilt.
- Never commit a `replay` folder: it holds deemo's recorded games.
