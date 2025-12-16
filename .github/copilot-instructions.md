# GitHub Copilot Instructions for TakinProfit.Fable.Solid.Ionic

## Project Overview

F# bindings for Ionic Framework using Fable, Solid.js, and Computation Expressions.

**Key Features:**
- Clean, declarative API using F# computation expressions
- Complete Ionic coverage (95 components)
- Native Solid.js integration (For, Show, Switch, signals)
- Type-safe attributes, events, colors, sizes, slots
- Tree-shakeable output

## Tech Stack

- **Language**: F# with Fable compiler
- **Target**: JavaScript/TypeScript
- **UI Framework**: Ionic Framework 8.x
- **Reactivity**: Solid.js 1.9.x
- **Icons**: Ionicons (1,357 icons)
- **Runtime**: Bun (NOT Node.js)
- **Testing**: Bun test, Playwright for E2E

## Coding Guidelines

### Bun-First Development
- Use `bun` for all operations (NOT npm/node)
- Use `bun test` for testing
- Use `bun run <script>` for scripts
- Use `Bun.serve()` for dev server (NOT vite/webpack)

### F# Style
- Use computation expressions for component builders
- Use discriminated unions for type-safe enums
- Use `[<StringEnum>]` for JS string enums
- Follow existing patterns in planned module structure

### Testing
- Write tests using Bun's test runner
- Use Playwright for E2E browser tests
- Test CE output correctness with render helpers

## Issue Tracking with bd

**CRITICAL**: This project uses **bd (beads)** for ALL task tracking. Do NOT create markdown TODO lists.

### Essential Commands

```bash
# Find work
bd ready --json                    # Unblocked issues
bd list --status open --json       # All open issues

# Create and manage
bd create "Title" -t bug|feature|task|epic -p 0-4 --json
bd create "Subtask" --parent <epic-id> --json  # Hierarchical subtask
bd update <id> --status in_progress --json
bd close <id> --reason "Done" --json

# Sync (CRITICAL at end of session!)
bd sync
```

### Workflow

1. **Check ready work**: `bd ready --json`
2. **Claim task**: `bd update <id> --status in_progress`
3. **Work on it**: Implement, test, document
4. **Discover new work?** `bd create "Found bug" -p 1 --deps discovered-from:<parent-id> --json`
5. **Complete**: `bd close <id> --reason "Done" --json`
6. **Sync**: `bd sync`

### Priorities

- `0` - Critical (security, data loss, broken builds)
- `1` - High (major features, important bugs)
- `2` - Medium (default)
- `3` - Low (polish, optimization)
- `4` - Backlog (future ideas)

## Project Structure (Planned)

```
src/
├── TakinProfit.Fable.Solid.Ionic/
│   ├── Core.fs                 # Initialization, CSS imports
│   ├── Types.fs                # Enums, events, interfaces
│   ├── Builder.fs              # Base CE infrastructure
│   ├── Components/             # All Ionic component builders
│   │   ├── App.fs, Forms.fs, Lists.fs, Overlays.fs, Router.fs, etc.
│   ├── Controllers.fs          # Programmatic overlay APIs
│   ├── Solid.fs                # Solid.js integration
│   ├── Ionicons.g.fs           # Generated icon constants
│   └── Ion.fs                  # Main module
└── scripts/
    └── GenerateIcons.fsx       # Icon code generation
```

## Key Documentation

- **FABLE_IONIC_PLAN.md** - Complete implementation plan
- **AGENTS.md** - AI agent workflow guide
- **CLAUDE.md** - Bun-specific development guidelines
- **docs/api/** - Ionic component documentation (95 files)
- **docs/api/icons.json** - All 1,357 Ionicons

## CLI Help

Run `bd <command> --help` for all available flags.

## Important Rules

- ✅ Use bd for ALL task tracking
- ✅ Always use `--json` flag for programmatic bd commands
- ✅ Use Bun (NOT npm/node)
- ✅ Follow the FABLE_IONIC_PLAN.md phases
- ❌ Do NOT create markdown TODO lists
- ❌ Do NOT use vite/webpack (use Bun.serve)
- ❌ Do NOT use npm/yarn/pnpm (use bun)

---

**For detailed implementation plan, see [FABLE_IONIC_PLAN.md](../FABLE_IONIC_PLAN.md)**
**For AI workflow details, see [AGENTS.md](../AGENTS.md)**
