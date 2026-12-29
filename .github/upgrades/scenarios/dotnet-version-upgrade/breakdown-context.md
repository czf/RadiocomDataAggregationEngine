## Detected Hints

### hint: multi-project-dependency-ordering
- **Status**: resolved by explicit user-selected strategy
- **Priority**: MUST
- **Evidence**: Nine projects form a dependency chain; All-at-Once execution constraints explicitly prohibit dependency-tier ordering.
- **Detected**: During task 03 research.

### hint: test-project-lifecycle
- **Status**: resolved
- **Priority**: MUST
- **Evidence**: One test project consumes Cache, Event.Repository, the engine, and other upgraded projects; its direct Table SDK source usage is included with the production API migration.
- **Detected**: During task 03 research.

## Breakdown Decisions

### task: 03-upgrade-solution-net11
- Kept one atomic task to honor the user's explicit All-at-Once strategy; no subtasks created. Production Azure Table Storage was confirmed by the user before implementation, resolving the Table SDK decision gate.
