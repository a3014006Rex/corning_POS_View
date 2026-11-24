---
name: handoff
description: Compact the current conversation into a handoff document for another agent to pick up. Use when the user requests a session handoff, pauses execution, or transfers context to a new agent.
license: MIT
metadata:
  argument-hint: "What will the next session be used for?"
  source: https://github.com/mattpocock/skills/tree/d574778f94cf620fcc8ce741584093bc650a61d3/skills/handoff
---

Write a handoff document summarising the current conversation so a fresh agent can continue the work. Use the requested path. When a temporary file is appropriate, create a uniquely named Markdown file in the system temp directory using tools available on the current OS.

Suggest the skills to be used, if any, by the next session.

Do not duplicate content already captured in other artifacts (PRDs, plans, ADRs, issues, commits, diffs). Reference them by path or URL instead.

If the user passed arguments, treat them as a description of what the next session will focus on and tailor the doc accordingly.
