# Project Knowledge and LLM Wiki

This Unity project uses the knowledge base at `D:\Obsidian\hyeok\wiki`.

Before planning or changing project behavior, read `D:\Obsidian\hyeok\wiki\index.md` and the relevant linked pages. Compare the task against the Wiki and identify missing implementation, stale documentation, and unknowns before making assumptions.

After a substantive code, asset, package, scene, or configuration change, run:

```powershell
& 'D:\Obsidian\hyeok\scripts\Capture-VrainPlusChange.ps1'
```

The first run only creates a baseline. Later runs write a raw evidence record to `D:\Obsidian\hyeok\raw\project-changes\`. Review the affected files and ingest that record through the LLM Wiki workflow; update only pages materially affected, then update `wiki/index.md` and `wiki/log.md`.

Full workflow: `D:\Obsidian\hyeok\docs\vrain-plus-wiki-bridge.md`.

## NY_VR Agent Harness

This project uses a bounded, evidence-driven agent workflow. Read the applicable files in `.agents/skills/` and `.codex/agents/` before undertaking a substantive task.

- Do not create Git commits, amend commits, push branches, or open pull requests.
- Treat the existing dirty Unity/URP migration worktree as protected user state. Never revert, reset, delete, or broadly reserialize unrelated assets.
- Use the smallest change set that satisfies the task. Third-party/sample trees (`Assets/Plugins`, `Assets/Samples`, `Assets/RemoteLectureSystem`, `Assets/FastIK`) are read-only unless the user explicitly asks to change them.
- For Unity changes, check compilation and Console errors. For Quest/Android changes, require a successful Android build and device evidence before claiming PASS.

### Operating loop

`PLAN → IMPLEMENT → VERIFY → DECIDE → FINAL_VERIFY → DONE`

- Default to two rounds; never exceed three rounds without user approval.
- Each round resolves one failure cause or uncertainty.
- Finish with `PASS`, `FAIL`, or `BLOCKED`, backed by concrete evidence. Do not call an unverified outcome PASS.
