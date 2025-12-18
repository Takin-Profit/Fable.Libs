# Ionic + Fable + SolidJS Example

This example demonstrates the **TakinProfit.Fable.Solid.Ionic** library in action with a counter application.

## 🚀 Quick Start

```bash
# Install dependencies
bun install

# Run development server
bun run dev
```

Then open http://localhost:5173/ in your browser.

## 📝 Important: Optional Parameters Syntax

When using Ionic components with optional parameters and computation expression syntax, you **must** call the function with `()` if not providing any parameters:

```fsharp
// ❌ DOESN'T WORK - F# compiler error
Ion.app {
    Ion.title { "Test" }
}

// ✅ WORKS - Call with () when not providing parameters
Ion.app () {
    Ion.title () { "Test" }
}

// ✅ ALSO WORKS - When providing a named parameter
Ion.toolbar (color = "primary") {
    Ion.title () { "Test" }
}
```

This is an F# language requirement when using computation expressions with functions that have optional parameters.

## 📦 Scripts

- `bun run dev` - Compile F# and start dev server
- `bun run dev:watch` - Watch mode: auto-recompile on changes
- `bun run fable` - Compile F# to JSX only
- `bun run fable:watch` - Watch mode: compile only

## 🔍 Example Code

The example shows:

✅ **Reactive State** - Using SolidJS signals with `Solid.createSignal`  
✅ **Event Handlers** - Standard DOM events (onClick) on Ionic components  
✅ **Component Nesting** - Nested computation expressions for complex layouts  
✅ **Ionic Styling** - Using Ionic's color system and CSS utilities  

## 📁 Project Structure

```
example/
├── App.fs              # F# source code
├── Example.fsproj      # F# project file
├── fable_output/       # Generated JSX (gitignored)
│   └── App.jsx        # Compiled output
├── ionic.css          # Ionic CSS imports
├── index.html         # Entry point
└── package.json       # Dependencies
```

## 🛠️ How It Works

1. **F# Code** (`App.fs`) - Write your app in F#
2. **Fable Compilation** - Compiles to JSX preserving SolidJS reactivity
3. **Vite Dev Server** - Bundles and serves with hot reload
4. **Ionic Components** - Rendered as web components in the browser

## ⚡ Features Used

- `Ion.app`, `Ion.header`, `Ion.toolbar` - Layout components
- `Ion.card`, `Ion.cardHeader`, `Ion.cardTitle` - Card components  
- `Ion.button` with `color` and `onClick` - Interactive buttons
- `Ion.content` with `class'` - Content container with Ionic padding
- `Solid.createSignal` - Reactive state management

## 📚 Learn More

- [Ionic Components Documentation](https://ionicframework.com/docs/components)
- [SolidJS Documentation](https://www.solidjs.com/)
- [Fable Documentation](https://fable.io/)
