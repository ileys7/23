---
name: vrain-unity-mcp
description: Safely validate VRAIN_Plus Unity Editor, scene, compilation, and Quest build changes.
---

# Unity Environment Validation

## Preconditions

- Inspect the active Unity version, target scene, and current Console before making a scene or configuration change.
- Do not assume Unity MCP is connected; if unavailable, state the verification limitation and use safe local evidence instead.

## Validation order

1. Wait for Unity compilation/domain reload to finish.
2. Check Console errors after code, package, asset, scene, or project-setting changes.
3. Inspect the target scene or use a screenshot when visual behavior matters.
4. For Android/Quest work, run a successful Android build and obtain headset evidence before PASS.

## Guardrails

- Never use broad asset reserialization as a fix.
- Do not modify generated folders (`Library`, `Temp`, `Logs`) or third-party/sample assets without explicit user approval.
- Report exact errors and verification gaps.
