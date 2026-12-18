# Contract check before Claude commits: design

Date: 2026-12-18 · Status: draft, awaiting review

## Intent

A C# contract change sometimes gets committed and pushed without the regenerated `apps/api/openapi.json`, and then CI fails and needs a follow-up fix. When Claude makes the commit, the drift should be fixed automatically as part of that commit, and the user told about it afterwards.

## Goals

- A Claude commit always includes an up-to-date `openapi.json`: if the spec has drifted, the hook stages the regenerated spec, the commit goes ahead, and the user is told.
- Claude cannot commit while the web app fails to typecheck against the current API. That needs a code fix, so it blocks instead.
- Reuse the existing `bun run check:contracts` script, so the hook and CI share one definition of "in sync".
- Keep the hook small: a short shell script, no command parsing.

## Non-goals

- Commits made outside Claude (terminal, IDE). CI, planned but not written yet, stays the real gate.
- Fixing type errors automatically.

## Anti-goals

- Git hooks (husky, lefthook, `.git/hooks`): rejected by the user.

## Approaches

- **A. Check before each `git commit` (chosen).** A Claude Code `PreToolUse` hook runs the contract check when Claude commits code changes, adds a regenerated spec to the commit, and blocks only on type errors. Guards exactly the moment that goes wrong and costs nothing otherwise.
- B. Regenerate the spec at the end of every Claude turn that changed API code. Would show the fresh spec in the review diff, but runs far more often than commits and was not what the user asked for.
- Dropped: a git pre-commit hook (rejected), and a `/commit` skill (Claude could skip it, so it guarantees nothing).

## Design

- **Files:** `.claude/settings.json` (committed, so it applies to everyone using Claude in this repo) and `.claude/hooks/check-contracts.sh`.
- **Trigger:** `PreToolUse` on the Bash tool with `if: "Bash(git commit *)"`, so Claude Code decides when the hook runs. Timeout 200 s.
- **Script:**
  1. Run `bun run check:contracts`. If it passes, allow the commit silently.
  2. Otherwise run `git add apps/api/openapi.json` (the check has just regenerated it) and run the check again.
  3. If it still fails, the cause is a build or type error: block the commit (exit 2) and show Claude the last 40 lines of output.
  4. If it now passes, the spec had drifted: allow the commit and show the user a message that the spec was regenerated and added to the commit.
- The hook never approves the commit, so the normal permission prompt still applies.
- **Accepted limitations** (CI catches what slips through):
  - Every Claude commit runs the check, including docs-only ones (about 2 s when cached).
  - `git -C dir commit` is not matched.
  - With partly staged API changes, the staged spec can include changes that are not committed.
  - On a type error the regenerated spec is staged before the commit is blocked. Harmless, since it is correct.
  - A machine without .NET or Bun cannot commit through Claude until they are installed.
- **Docs:** one line in `.claude/rules/contract-sync.md`.

## Testing

- Run the script by hand in a scratch worktree with `CLAUDE_PROJECT_DIR` set: in sync (silent, exit 0), contract changed without the spec (spec staged, message), web type error (exit 2 with the error).
- After restarting Claude Code, make a real commit with a stale spec and check the commit includes it.

## Left to the builder

Message wording.
