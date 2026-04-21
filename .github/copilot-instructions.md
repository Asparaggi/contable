# Contable Copilot Instructions

Apply these instructions when working in this repository.

## Purpose

This file is the root entry point for Copilot behavior in this workspace.

## Non-Negotiable Rules

1. Documentation must be in English.
2. Code comments must be in English.
3. Comments must be minimal and only explain non-obvious intent.
4. Never execute `git push` (or any remote push command) automatically.
5. Preserve existing project patterns unless the user explicitly asks to refactor them.

## Git Safety Policy

### Prohibited

- Do not run `git push`.
- Do not run `git push -u origin <branch>`.
- Do not run `git push --force`.
- Do not run `git push --tags`.
- Do not run any equivalent remote push operation.

### Allowed

- `git add`, `git commit`, `git status`, `git log`, `git diff`.
- Branch creation and switching.
- `git pull`.

### If the user asks to push

1. Prepare the repository state (stage and commit if requested).
2. Confirm that changes are ready.
3. Provide the exact push command for manual execution by the user.
4. Stop without executing push.

Example response:

```text
I prepared your changes and the repository is ready to push.

Run this command manually:
git push
```

## Scoped Instructions

- `.github/instructions/csharp.instructions.md`: C# style and modern syntax.
- `.github/instructions/usings-and-comments.instructions.md`: using directives and comment policy.
- `.github/instructions/unit-testing.instructions.md`: xUnit, Shouldly, NSubstitute, WireUp, AAA.
- `.github/instructions/docs.instructions.md`: documentation language and writing style.

## Scope And Evolution

- Keep `.cursor/skills` as migration source material until the team decides to retire it.
- Prefer scoped files in `.github/instructions/` for detailed examples and anti-patterns.
