---
name: no-auto-push
description: Prevents automatic git push operations. Use when handling git operations, commits, or repository management to ensure push is always done manually by the user.
---

# No Automatic Push Policy

## Core Rule

**NEVER execute `git push` commands automatically.**

Push operations must always be performed manually by the user.

## Prohibited Actions

❌ **Do NOT:**
- Execute `git push` in any form
- Execute `git push -u origin branch`
- Execute `git push --force`
- Execute `git push --tags`
- Execute any command that pushes to remote repositories

## Allowed Actions

✅ **You CAN:**
- Initialize repositories (`git init`)
- Add files (`git add`)
- Create commits (`git commit`)
- Create branches (`git branch`, `git checkout -b`)
- Check status (`git status`, `git log`)
- Configure git (`git config`)
- View remotes (`git remote -v`)
- Pull from remote (`git pull`)

## When User Asks to Push

If the user asks to push changes:

1. **Prepare the repository** (add files, create commit)
2. **Inform the user** that everything is ready to push
3. **Provide the exact command** they should run manually:
   ```bash
   git push
   # or
   git push -u origin main
   ```
4. **Do NOT execute the push command**

## Example Response

When user asks "commit and push changes":

```
✅ I've created the commit with your changes.
✅ Everything is ready to push.

To push manually, run:
   git push

(I don't push automatically per project policy)
```

## Rationale

Manual push allows the user to:
- Review commits one last time before pushing
- Handle authentication/credentials themselves
- Control exactly when code goes to remote
- Avoid accidental pushes to wrong repositories or branches
