---
extends: babysit
when: Babysitting a pull request, checking on it or getting it green in this repository.
---

- **Replace** "Babysitting never authorizes merging." with: In `drive` mode, once the frontier is merge-ready, land it through `playbooks/shipping.md` without being asked. For an `ask` PR, still run the lone merge once CI is green and the verifier passes it, as the guard hook's prompt is Joshua's approval. In `check` and `threads-only` modes, report a merge-ready PR and stop.
