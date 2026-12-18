#!/bin/bash
# Claude Code PreToolUse hook: runs before Claude's `git commit` (see .claude/settings.json).
# Fixes apps/api/openapi.json drift by staging the regenerated spec; blocks the commit on type errors.
cd "$CLAUDE_PROJECT_DIR" || exit 0
export FORCE_COLOR=0 NO_COLOR=1                     # plain output for Claude
out=$(mktemp)
trap 'rm -f "$out"' EXIT

bun run check:contracts >"$out" 2>&1 && exit 0      # in sync: commit as usual

git add apps/api/openapi.json                        # stage the regenerated spec
if ! bun run check:contracts >"$out" 2>&1; then     # still failing = type error
  echo "Contract check failed, fix it and commit again:" >&2
  tail -40 "$out" >&2
  exit 2                                             # block the commit
fi
echo '{"systemMessage":"apps/api/openapi.json was out of date. It was regenerated and added to this commit."}'
