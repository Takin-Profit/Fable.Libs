---

# Instructions for Using Beads Issue Tracker

## Beads: Git-Based Issue Tracker with Memory Decay

### Assistant Objective

Efficiently manage tasks, architectural decisions, and documentation using Beads CLI, ensuring distributed synchronization across machines and preventing context loss through memory decay.

### Core Capabilities

- ✅ **Task Management**: Hash-based IDs prevent multi-session collisions
- ✅ **Architectural Decisions**: Structured decision records with context/consequences/reasoning
- ✅ **Documentation**: Technical docs and design documents with type categorization
- ✅ **Memory Decay**: Agent-driven compaction for old closed issues
- ✅ **Git-Based Sync**: Distributed database via JSONL + SQLite cache
- ✅ **Dependency Tracking**: blocks, related, parent-child, discovered-from
- ✅ **JSON Output**: Every command has `--json` flag for programmatic use
- ✅ **Ready Work Detection**: Automatic identification of unblocked tasks

### Why This Matters to You (AI Agent)

1. **Hash IDs prevent collisions** - Multiple sessions can create issues without conflicts
2. **Memory decay solves context loss** - Compress old issues while preserving key context
3. **JSON-first design** - Built for programmatic agent interaction
4. **Distributed by design** - Sync across machines via git, no central server needed

### Key Understanding

- **Database**: `.beads/beads.db` (SQLite cache, gitignored)
- **Source of truth**: `.beads/issues.jsonl` (JSONL format, committed to git)
- **Sync branch**: `beads-sync` (dedicated branch for beads metadata)
- **Auto-sync**: Changes export to JSONL after 5 seconds, import on git pull
- **Issue prefix**: Project-specific hash IDs (e.g., `bd-a1b2`, `bd-f14c`)

---

# ⚠️ CRITICAL: Session Start Protocol

**EVERY SESSION MUST BEGIN WITH THIS BOOT SEQUENCE:**

```bash
# 1. Get architectural decisions (never compress these fully)
bd decision list --status accepted --json > /tmp/decisions.json

# 2. Get current documentation
bd doc list --json > /tmp/docs.json

# 3. Get ready work (unblocked tasks)
bd ready --limit 10 --json > /tmp/ready.json

# 4. Read the files to understand context
cat /tmp/decisions.json | jq -r '.[] | "• [\(.id)] \(.title)"'
cat /tmp/ready.json | jq -r '.[] | "• [\(.id)] \(.title) [P\(.priority)]"'
```

**Why?** This gives you architectural context and prevents re-discovering what's already decided.

---

# ⚠️ CRITICAL: Session End Protocol ("Landing the Plane")

**EVERY SESSION MUST END WITH COMPLETE GIT SYNC:**

When the user says "let's land the plane" or you're ending a session, you MUST complete ALL steps:

```bash
# 1. File issues for any remaining work discovered during session
bd create "Bug: fix memory leak in event bus" -t bug -p 1 --json

# 2. Close finished issues
bd close AgentX-a1b2 AgentX-f14c --reason "Implemented and tested" --json

# 3. Update in-progress issues
bd update AgentX-3e7a --status in_progress --json

# 4. MANDATORY: Sync to git (export, commit, push)
bd sync

# 5. Verify sync succeeded
git status  # MUST show "up to date with origin/beads-sync"
```

**CRITICAL RULES:**
- Never end session without `bd sync`
- Never say "ready to push when you are" - YOU must sync
- Plane has NOT landed until `bd sync` completes successfully

---

## 1. Core Concepts

### Issue Types

- `task` - Work to be done (default)
- `bug` - Something broken that needs fixing
- `feature` - New functionality to add
- `epic` - Large body of work with child tasks
- `chore` - Maintenance work (refactoring, cleanup)

### Issue States

- `open` - Not yet started
- `in_progress` - Currently being worked on
- `closed` - Completed or abandoned

### Priority Levels

- `0` - Critical (P0) - Drop everything
- `1` - High (P1) - Next up
- `2` - Medium (P2) - Default
- `3` - Low (P3) - When you have time

### Dependency Types

- `blocks` - Hard blocker (prevents work from starting)
- `related` - Soft relationship (connected but not blocking)
- `parent-child` - Hierarchical relationship
- `discovered-from` - Issue found while working on another issue

---

## 2. Working with Tasks

### ⚠️ CRITICAL: Task Creation Rules

**EVERY task MUST follow these rules:**

1. **Always connect to a feature (epic)** - Standalone tasks create chaos
2. **Always define dependency order** - Use `blocks` dependencies for sequential work
3. **Always use labels** - Makes filtering by feature possible

**NEVER create orphan tasks.** Tasks without parents are invisible during feature work.

### Creating Tasks (Correct Workflow)

**Step 1: Create Epic (Feature Container)**
```bash
# ALWAYS start with an epic for the feature
bd create "Webhook Processing Feature" -t epic -l webhook -p 0 --json
# Returns: AgentX-a1b2

```

**Step 2: Create Child Tasks in Dependency Order**
```bash
# Create tasks as children of the epic
# CRITICAL: Think about dependency order BEFORE creating tasks

# Task 1: Foundation (no dependencies)
bd create "Design webhook schema" \
  -p AgentX-a1b2 \
  -l webhook \
  --json
# Returns: AgentX-a1b2.1

# Task 2: Depends on Task 1
bd create "Implement filter validation" \
  -p AgentX-a1b2 \
  -l webhook \
  --json
# Returns: AgentX-a1b2.2

# Task 3: Depends on Task 2
bd create "Implement webhook endpoint" \
  -p AgentX-a1b2 \
  -l webhook \
  --json
# Returns: AgentX-a1b2.3

# Task 4: Depends on Task 3
bd create "Add integration tests" \
  -p AgentX-a1b2 \
  -l webhook \
  --json
# Returns: AgentX-a1b2.4
```

**Step 3: Link Dependencies (Define Order)**
```bash
# CRITICAL: Define dependency chain to enforce order
# Task 2 blocks on Task 1
bd dep add AgentX-a1b2.2 AgentX-a1b2.1 --type blocks --json

# Task 3 blocks on Task 2
bd dep add AgentX-a1b2.3 AgentX-a1b2.2 --type blocks --json

# Task 4 blocks on Task 3
bd dep add AgentX-a1b2.4 AgentX-a1b2.3 --type blocks --json

# Verify no circular dependencies
bd dep cycles --json
```

**Step 4: Verify Ready Work**
```bash
# Only unblocked tasks show up
bd ready --label webhook --json
# Should show ONLY AgentX-a1b2.1 (all others are blocked)

# As you complete tasks, the chain unblocks
bd close AgentX-a1b2.1 --reason "Schema designed" --json
bd ready --label webhook --json
# Now shows AgentX-a1b2.2
```

### Task Discovered During Work

```bash
# If you discover work while implementing a task, use --discovered-from
bd create "Fix race condition in EventBus" \
  -t bug \
  -p 0 \
  --discovered-from AgentX-a1b2.3 \
  --json

# This automatically inherits parent's context and can be worked on immediately
```

### Viewing Tasks

```bash
# View single task (JSON for agents)
bd show AgentX-a1b2 --json

# List all tasks
bd list --json

# List by status
bd list --status open --json
bd list --status in_progress --json

# List by priority
bd list --priority 0 --json  # P0 only
bd list --priority-min 0 --priority-max 1 --json  # P0 and P1

# List by type
bd list --type bug --json

# List by labels
bd list --label auth --json
bd list --label-any frontend,backend --json  # OR logic

# Complex filters
bd list --status open --priority 1 --label auth --json
```

### Updating Tasks

```bash
# Start working on task
bd update AgentX-a1b2 --status in_progress --json

# Change priority
bd update AgentX-a1b2 --priority 0 --json

# Assign to yourself
bd update AgentX-a1b2 --assignee @agent-claude --json

# Add labels
bd label add AgentX-a1b2 auth security --json

# Remove labels
bd label remove AgentX-a1b2 security --json
```

### Completing Tasks

```bash
# Close single task
bd close AgentX-a1b2 --reason "Implemented and tested" --json

# Close multiple tasks
bd close AgentX-a1b2 AgentX-f14c AgentX-3e7a --json
```

### Finding Work

```bash
# Get ready work (no blockers, sorted by priority/age)
bd ready --json

# Ready work with filters
bd ready --priority 1 --json
bd ready --assignee @agent-claude --json
bd ready --limit 5 --json

# Sort policies
bd ready --sort priority --json   # Strict priority order
bd ready --sort oldest --json     # Oldest first (clear backlog)
bd ready --sort hybrid --json     # Default: recent by priority, old by age
```

---

## 3. Architectural Decisions

### Creating Decisions

Decisions capture **WHY** we made architectural choices. They should NEVER be fully deleted during compaction.

```bash
# Simple decision
bd decision create "Use Stellar.FastDB instead of LiteDB" \
  --status accepted \
  --json

# Full decision with context
bd decision create "Event-based history replaces execution tracking" \
  --status accepted \
  --context "TypeScript had separate execution tracking (executions.ts)" \
  --decision "C# uses unified event-based history (BaseHistoryEvent, StrategyExecutedEvent)" \
  --consequences "Better audit trail, pub/sub integration, unified history" \
  --alternatives "Could have ported executions.ts directly" \
  --reasoning "Event system provides better architecture and extensibility" \
  --json
```

### Decision Status

- `proposed` - Under consideration
- `accepted` - Adopted and implemented
- `rejected` - Considered but not adopted
- `deprecated` - Previously accepted, now superseded

### Viewing Decisions

```bash
# List all accepted decisions
bd decision list --status accepted --json

# Search decisions
bd decision list --title-contains "database" --json
bd decision list --desc-contains "performance" --json

# View single decision
bd decision show dec-a1b2 --json
```

---

## 4. Documentation

### Creating Documentation

```bash
# Simple doc
bd doc create "Webhook Processing Architecture" --json

# Doc from existing file
bd doc create "Gap Analysis" -f TYPESCRIPT_TO_CSHARP_GAP_ANALYSIS.md --json

# Doc with type and path
bd doc create "API Guidelines" \
  -t technical \
  -p docs/api \
  --json

# Doc types
# - technical: Architecture, design docs
# - guide: How-to guides
# - reference: API reference, specifications
# - decision: Architectural decision records (use bd decision instead)
```

### Viewing Documentation

```bash
# List all docs
bd doc list --json

# List by type
bd doc list --type technical --json

# Search docs
bd doc list --title-contains "webhook" --json

# View single doc
bd doc show doc-a1b2 --json
```

---

## 5. Dependencies

### Adding Dependencies

```bash
# Add blocker (AgentX-f14c blocks AgentX-a1b2)
bd dep add AgentX-a1b2 AgentX-f14c --type blocks --json

# Add related issue
bd dep add AgentX-a1b2 AgentX-3e7a --type related --json

# Add parent-child relationship
bd dep add AgentX-a1b2.1 AgentX-a1b2 --type parent-child --json

# Add discovered-from (inherit parent's source_repo)
bd dep add AgentX-new AgentX-parent --type discovered-from --json
```

### Viewing Dependencies

```bash
# Show dependency tree
bd dep tree AgentX-a1b2 --json

# Detect circular dependencies
bd dep cycles --json
```

### Removing Dependencies

```bash
# Remove specific dependency
bd dep remove AgentX-a1b2 AgentX-f14c --json
```

---

## 6. Memory Decay (Compaction)

**This is THE killer feature for agent memory management.**

### Why Compaction Matters

After 30+ days, closed issues accumulate context that:
- Clutters search results
- Wastes tokens when querying
- Contains implementation details no longer relevant

**Solution**: Compress old issues to summaries, preserving decisions/outcomes.

### Agent-Driven Compaction

```bash
# 1. Analyze candidates (closed 30+ days)
bd compact --analyze --json > /tmp/candidates.json

# 2. Review candidate content
cat /tmp/candidates.json | jq -r '.[] | "\(.id): \(.title) (\(.size) chars)"'

# 3. For each candidate, create summary
bd show AgentX-old --json | jq -r '.description' > /tmp/to-summarize.txt
# (Use any LLM to summarize)
echo "Implemented webhook filter validation using regex patterns" > /tmp/summary.txt

# 4. Apply compaction
bd compact --apply --id AgentX-old --summary /tmp/summary.txt --json

# 5. Verify compaction
bd show AgentX-old --json
# Returns: {"compacted": true, "summary": "...", "original_size": 500, "compacted_size": 80}
```

### Compaction Strategy

**Never fully compact:**
- Architectural decisions (`bd decision`)
- Critical design documents
- Issues with discovered-from dependencies

**Always compact:**
- Routine bug fixes (30+ days old)
- Simple feature implementations (90+ days old)
- Chores and maintenance tasks (30+ days old)

---

## 7. Git Sync Workflow

### Auto-Sync Behavior

Beads automatically syncs database ↔ JSONL:
- **Export**: After mutations (5-second debounce)
- **Import**: When JSONL is newer (e.g., after `git pull`)

### Manual Sync

```bash
# Immediate export + commit + push
bd sync
```

**When to use:**
- End of session (MANDATORY)
- Before switching branches
- After major changes
- Before pulling from remote
