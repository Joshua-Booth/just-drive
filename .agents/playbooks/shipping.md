---
extends: shipping
when: Landing, shipping or merging a pull request in this repository.
---

- **Before** "Resolve the forge, then verify each PR independently before it lands." add: In this repository the git-workflow skill's merge check gives the landing authority, not a request from the user. Run it on each PR and follow the steps it prints. If you can't run it, treat the PR as `ask`.
- **Replace** "Only a verdict from an agent that did not write the code counts, because an author checks what it meant to build." with: A docs-only PR, whose outcome is `merge`, needs no verifier. For any other PR, only a verdict from an agent that did not write the code counts, because an author checks what it meant to build.
- **After** "Walk up from the lowest unmerged PR and stop at the first one without `PASS` or `PASS+NOTES`." add: A `merge` PR counts as verified once its checks pass.
