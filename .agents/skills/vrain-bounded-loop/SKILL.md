---
name: vrain-bounded-loop
description: Run VRAIN_Plus changes through a bounded plan, implementation, and independent verification loop.
---

# Bounded Engineering Loop

Use `PLAN → IMPLEMENT → UNITY_VERIFY → DECIDE → FINAL_VERIFY → DONE`.

- Default budget: 2 rounds. Hard limit: 3 rounds without user approval; absolute limit is 5 with explicit user approval.
- A round must focus on one failure cause or one unresolved assumption.
- Planner and verifier are read-only roles; the verifier must not validate its own implementation.
- Stop with `PASS`, `FAIL`, or `BLOCKED` and include the evidence for that outcome.
- Stop early when the identical error repeats twice, required Unity verification remains unavailable after retry, the task needs a user decision, or the requested scope would overwrite protected worktree changes.
- After a substantive project change, run `D:\Obsidian\hyeok\scripts\Capture-VrainPlusChange.ps1`, inspect its record, and update only materially affected wiki pages, index, and log.
