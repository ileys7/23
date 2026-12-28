---
name: vrain-training
description: Implement or inspect VRAIN_Plus VR training behavior while preserving shared training lifecycle, data, UI, and player contracts.
---

# VRAIN_Plus Training Runtime

Use this skill for changes under `Assets/02.Scripts/Training`, `Assets/02.Scripts/Training_old`, training data, or production training scenes.

## Contract

- Read the relevant Obsidian wiki pages before planning.
- Prefer the current `TrainingSceneBase` / `TrainingManager` flow for new production training work.
- Preserve score, question-count, timer, UI, and VR player lifecycle contracts unless the task explicitly changes them.
- Treat `Training_old` as legacy code: modify only when the task specifically targets legacy content.
- Verify affected scenes in Unity and report missing device validation as `BLOCKED`, not `PASS`.

## Evidence

Report changed paths, Console state, scene/test result, and the final `PASS | FAIL | BLOCKED` outcome.
