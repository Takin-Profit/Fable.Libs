/// Fable bindings for @solid-devtools/debugger
///
/// Core debugger utilities and setup functions
/// See: https://github.com/thetarnav/solid-devtools/tree/main/packages/debugger
namespace TakinProfit.SolidDevtools.Debugger

open System
open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

// =============================================================================
// Types
// =============================================================================

/// Supported IDEs for the component locator
[<RequireQualifiedAccess; StringEnum>]
type TargetIDE =
    | [<CompiledName("vscode")>] VSCode
    | [<CompiledName("webstorm")>] WebStorm
    | [<CompiledName("atom")>] Atom
    | [<CompiledName("sublime")>] Sublime
    | [<CompiledName("vim")>] Vim
    | [<CompiledName("emacs")>] Emacs

/// Modifier keys for activating the locator
[<RequireQualifiedAccess; StringEnum>]
type LocatorKey =
    | Alt
    | Ctrl
    | Meta
    | Shift

/// Options for the component locator feature
type LocatorOptions =
    { /// IDE to open source files in
      targetIDE: TargetIDE option
      /// Key to hold to activate locator
      key: LocatorKey option }

module LocatorOptions =
    let empty: LocatorOptions = { targetIDE = None; key = None }

    let vscode: LocatorOptions = { targetIDE = Some TargetIDE.VSCode; key = None }

    let webstorm: LocatorOptions = { targetIDE = Some TargetIDE.WebStorm; key = None }

    let withIDE (ide: TargetIDE) : LocatorOptions = { targetIDE = Some ide; key = None }

    let withKey (key: LocatorKey) (opts: LocatorOptions) : LocatorOptions =
        { opts with key = Some key }

    let toJsObj (opts: LocatorOptions) : obj =
        createObj [
            if opts.targetIDE.IsSome then "targetIDE" ==> opts.targetIDE.Value
            if opts.key.IsSome then "key" ==> opts.key.Value
        ]

/// Element interface for non-DOM environments
[<AllowNullLiteral>]
type ElementInterface<'T> =
    abstract isElement: obj -> bool
    abstract getNodeName: 'T -> string
    abstract getRect: 'T -> {| x: float; y: float; width: float; height: float |}

/// Solid internal types
module Solid =
    /// Internal Owner type
    [<AllowNullLiteral>]
    type Owner = interface end

    /// Internal Signal type
    [<AllowNullLiteral>]
    type Signal = interface end

    /// Internal Computation type
    [<AllowNullLiteral>]
    type Computation = interface end

/// Debugger instance interface
[<AllowNullLiteral>]
type DebuggerInstance =
    abstract enabled: unit -> bool
    abstract toggleEnabled: bool -> unit
    abstract emit: obj -> unit
    abstract listen: (obj -> unit) -> unit -> unit

// =============================================================================
// Setup Functions (from debugger/setup)
// =============================================================================

[<AutoOpen>]
module DebuggerSetup =

    /// Import setup side effects
    [<Import("*", "@solid-devtools/debugger/setup")>]
    let private debuggerSetupImport: obj = jsNative

    [<Emit("import('@solid-devtools/debugger/setup')")>]
    let private importSetup () : JS.Promise<obj> = jsNative

    /// Set options for the component locator feature
    [<Import("setLocatorOptions", "@solid-devtools/debugger/setup")>]
    let setLocatorOptions (options: obj) : unit = jsNative

    /// Set locator options using typed options
    let setLocatorOpts (options: LocatorOptions) : unit =
        setLocatorOptions (LocatorOptions.toJsObj options)

    /// Set custom element interface for non-DOM environments
    [<Import("setElementInterface", "@solid-devtools/debugger/setup")>]
    let setElementInterface (eli: ElementInterface<'T>) : unit = jsNative

    /// Set the client version
    [<Import("setClientVersion", "@solid-devtools/debugger/setup")>]
    let setClientVersion (version: string) : unit = jsNative

    /// Set the Solid.js version
    [<Import("setSolidVersion", "@solid-devtools/debugger/setup")>]
    let setSolidVersion (version: string, expected: string) : unit = jsNative

// =============================================================================
// Main Debugger Functions
// =============================================================================

[<AutoOpen>]
module DebuggerFunctions =

    /// Get the debugger instance
    [<Import("useDebugger", "@solid-devtools/debugger")>]
    let useDebugger () : DebuggerInstance = jsNative

    /// Attach the debugger to an owner
    [<Import("attachDebugger", "@solid-devtools/debugger")>]
    let attachDebugger (owner: Solid.Owner) : unit = jsNative

    /// Add a listener for Solid's update cycle
    [<Import("addSolidUpdateListener", "@solid-devtools/debugger")>]
    let addSolidUpdateListener (callback: unit -> unit) : (unit -> unit) = jsNative

// =============================================================================
// Type Guard Functions
// =============================================================================

[<AutoOpen>]
module TypeGuards =

    /// Check if owner is a Solid computation
    [<Import("isSolidComputation", "@solid-devtools/debugger")>]
    let isSolidComputation (owner: obj) : bool = jsNative

    /// Check if owner is a Solid memo
    [<Import("isSolidMemo", "@solid-devtools/debugger")>]
    let isSolidMemo (owner: obj) : bool = jsNative

    /// Check if value is a Solid signal
    [<Import("isSolidSignal", "@solid-devtools/debugger")>]
    let isSolidSignal (value: obj) : bool = jsNative

    /// Check if value is a Solid owner
    [<Import("isSolidOwner", "@solid-devtools/debugger")>]
    let isSolidOwner (value: obj) : bool = jsNative

    /// Check if owner is a Solid root
    [<Import("isSolidRoot", "@solid-devtools/debugger")>]
    let isSolidRoot (owner: obj) : bool = jsNative

    /// Check if value is a Solid store
    [<Import("isSolidStore", "@solid-devtools/debugger")>]
    let isSolidStore (value: obj) : bool = jsNative

// =============================================================================
// Utility Functions
// =============================================================================

[<AutoOpen>]
module DebuggerUtils =

    /// Get the name of a node
    [<Import("getNodeName", "@solid-devtools/debugger")>]
    let getNodeName (node: obj) : string = jsNative

    /// Get the type of a node
    [<Import("getNodeType", "@solid-devtools/debugger")>]
    let getNodeType (node: obj) : int = jsNative

    /// Get the type of an owner
    [<Import("getOwnerType", "@solid-devtools/debugger")>]
    let getOwnerType (owner: obj) : int = jsNative

    /// Lookup owner matching a predicate
    [<Import("lookupOwner", "@solid-devtools/debugger")>]
    let lookupOwner (owner: Solid.Owner, predicate: Solid.Owner -> bool) : Solid.Owner option = jsNative

    /// Register cleanup callback on owner disposal
    [<Import("onOwnerCleanup", "@solid-devtools/debugger")>]
    let onOwnerCleanup (owner: Solid.Owner, callback: unit -> unit) : unit = jsNative

    /// Register cleanup callback on parent owner disposal
    [<Import("onParentCleanup", "@solid-devtools/debugger")>]
    let onParentCleanup (owner: Solid.Owner, callback: unit -> unit) : unit = jsNative

    /// Register cleanup callback on parent owner disposal (runs first)
    [<Emit("$2($0, $1, true)")>]
    let onParentCleanupFirst (owner: Solid.Owner, callback: unit -> unit) : unit = jsNative
