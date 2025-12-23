# TakinProfit.SolidDevtools.Debugger

Fable bindings for [@solid-devtools/debugger](https://github.com/thetarnav/solid-devtools/tree/main/packages/debugger) - core debugger utilities and setup functions.

## Installation

```bash
dotnet add package TakinProfit.SolidDevtools.Debugger
npm install @solid-devtools/debugger
```

## Setup Functions

```fsharp
open TakinProfit.SolidDevtools.Debugger

// Configure the component locator
setLocatorOpts LocatorOptions.vscode

// Or with custom options
setLocatorOpts {
    targetIDE = Some TargetIDE.WebStorm
    key = Some LocatorKey.Ctrl
}
```

## LocatorOptions

```fsharp
// Preset options
LocatorOptions.empty      // No options
LocatorOptions.vscode     // VSCode IDE
LocatorOptions.webstorm   // WebStorm IDE

// Build custom options
let options =
    LocatorOptions.withIDE TargetIDE.Atom
    |> LocatorOptions.withKey LocatorKey.Alt
```

## TargetIDE Options

```fsharp
TargetIDE.VSCode
TargetIDE.WebStorm
TargetIDE.Atom
TargetIDE.Sublime
TargetIDE.Vim
TargetIDE.Emacs
```

## LocatorKey Options

```fsharp
LocatorKey.Alt    // Hold Alt to activate
LocatorKey.Ctrl   // Hold Ctrl to activate
LocatorKey.Meta   // Hold Meta/Cmd to activate
LocatorKey.Shift  // Hold Shift to activate
```

## Debugger Instance

```fsharp
// Get debugger instance
let debugger = useDebugger()

// Check if enabled
if debugger.enabled() then
    printfn "Debugger is active"

// Toggle debugger
debugger.toggleEnabled true
```

## Type Guards

```fsharp
// Check reactive node types
let obj = someReactiveValue

if isSolidSignal obj then printfn "It's a signal"
if isSolidMemo obj then printfn "It's a memo"
if isSolidComputation obj then printfn "It's a computation"
if isSolidOwner obj then printfn "It's an owner"
if isSolidStore obj then printfn "It's a store"
```

## Utilities

```fsharp
// Get node information
let name = getNodeName node
let nodeType = getNodeType node
let ownerType = getOwnerType owner

// Add update listener
let dispose = addSolidUpdateListener (fun () ->
    printfn "Solid updated!"
)

// Cleanup
dispose()
```
