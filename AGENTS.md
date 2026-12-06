<!-- git-workflow:start -->

## Commits

- Commits use gitmoji with a lowercase imperative subject, checked by commitlint. Don't skip the hooks.
- Before the first commit in a fresh clone, install the hooks with `pnpm install`.
- Commits on a branch get a short body with context. PRs are squash-merged, so the default branch gets one subject-only commit.
- A PR's title is the subject its squash commit lands with, in the same style, even where another tool suggests a different format.

## Merging

- Merge with a lone `gh pr merge <n> --squash --match-head-commit <sha>`, never chained with other commands. Never use `--admin` or `--auto`. In a cloud session, use the GitHub MCP merge tool with `merge_method` set to `squash` and `expectedHeadSha` set to the head commit.
- The git-workflow skill's merge check prints each PR's outcome and the steps it needs.
- `merge`, for a PR of only docs and notes, merges once CI is green.
- `verify`, for code, tests, config and everything else, merges once CI is green and an independent verifier that didn't write the code passes it.
- `ask`, for security, data, deploys, CI, agent policy and PRs from a fork or an unknown author, merges once CI is green, a verifier passes it and Joshua approves the guard hook's prompt.
- If you can't run the merge check, treat the PR as `ask`.

<!-- git-workflow:end -->
