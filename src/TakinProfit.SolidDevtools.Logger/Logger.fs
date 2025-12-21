/// Fable bindings for @solid-devtools/logger
///
/// Console debugging utilities for signals, computations, and props
/// See: https://github.com/thetarnav/solid-devtools/tree/main/packages/logger
namespace TakinProfit.SolidDevtools.Logger

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Option Types
// =============================================================================

/// Options for debugComputation
type DebugComputationOptions =
    { /// Hook called during initial computation run? (Defaults to true)
      initialRun: bool option }

module DebugComputationOptions =
    let empty: DebugComputationOptions = { initialRun = None }

    let withInitialRun (run: bool) : DebugComputationOptions = { initialRun = Some run }

    let skipInitialRun: DebugComputationOptions = { initialRun = Some false }

    let toJsObj (opts: DebugComputationOptions) : obj =
        createObj [
            if opts.initialRun.IsSome then "initialRun" ==> opts.initialRun.Value
        ]

/// Options for debugSignal
type DebugSignalOptions =
    { /// Track signal observers? (Defaults to true)
      trackObservers: bool option
      /// Log initial value? (Defaults to true)
      logInitialValue: bool option }

module DebugSignalOptions =
    let empty: DebugSignalOptions = { trackObservers = None; logInitialValue = None }

    let withObservers (track: bool) (opts: DebugSignalOptions) : DebugSignalOptions =
        { opts with trackObservers = Some track }

    let withInitialValue (log: bool) (opts: DebugSignalOptions) : DebugSignalOptions =
        { opts with logInitialValue = Some log }

    let skipObservers: DebugSignalOptions = { trackObservers = Some false; logInitialValue = None }

    let skipInitialValue: DebugSignalOptions = { trackObservers = None; logInitialValue = Some false }

    let toJsObj (opts: DebugSignalOptions) : obj =
        createObj [
            if opts.trackObservers.IsSome then "trackObservers" ==> opts.trackObservers.Value
            if opts.logInitialValue.IsSome then "logInitialValue" ==> opts.logInitialValue.Value
        ]

// =============================================================================
// Internal Solid Types
// =============================================================================

module internal Solid =
    [<AllowNullLiteral>]
    type Owner = interface end

    [<AllowNullLiteral>]
    type Signal = interface end

// =============================================================================
// Debug Functions
// =============================================================================

/// Note: Logger functions require the debugger setup to be initialized first.
/// Call SolidDevtools.setup() or import "solid-devtools/setup" before using these.
[<AutoOpen>]
module LoggerFunctions =

    /// Debug the current computation (must be called inside a computation)
    let debugComputation () : unit =
        emitJsExpr () "import('@solid-devtools/logger').then(m => m.debugComputation())"

    /// Debug the current computation with options
    let debugComputationWith (options: DebugComputationOptions) : unit =
        let jsOpts = DebugComputationOptions.toJsObj options
        emitJsExpr jsOpts "import('@solid-devtools/logger').then(m => m.debugComputation(undefined, $0))"

    /// Debug computations owned by the current owner
    let debugOwnerComputations () : unit =
        emitJsExpr () "import('@solid-devtools/logger').then(m => m.debugOwnerComputations())"

    /// Debug a signal accessor
    let debugSignal<'T> (accessor: Accessor<'T>) : unit =
        emitJsExpr accessor "import('@solid-devtools/logger').then(m => m.debugSignal($0))"

    /// Debug a signal accessor with options
    let debugSignalWith<'T> (accessor: Accessor<'T>) (options: DebugSignalOptions) : unit =
        let jsOpts = DebugSignalOptions.toJsObj options
        emitJsExpr (accessor, jsOpts) "import('@solid-devtools/logger').then(m => m.debugSignal($0, $1))"

    /// Debug multiple signal accessors
    let debugSignals (accessors: Accessor<obj> array) : unit =
        emitJsExpr accessors "import('@solid-devtools/logger').then(m => m.debugSignals($0))"

    /// Debug multiple signal accessors with options
    let debugSignalsWith (accessors: Accessor<obj> array) (options: DebugSignalOptions) : unit =
        let jsOpts = DebugSignalOptions.toJsObj options
        emitJsExpr (accessors, jsOpts) "import('@solid-devtools/logger').then(m => m.debugSignals($0, $1))"

    /// Debug signals owned by the current owner
    let debugOwnerSignals () : unit =
        emitJsExpr () "import('@solid-devtools/logger').then(m => m.debugOwnerSignals())"

    /// Debug signals owned by the current owner with options
    let debugOwnerSignalsWith (options: DebugSignalOptions) : unit =
        let jsOpts = DebugSignalOptions.toJsObj options
        emitJsExpr jsOpts "import('@solid-devtools/logger').then(m => m.debugOwnerSignals(undefined, $0))"

    /// Debug component props by logging their state and changes.
    let debugProps (props: 'T) : unit =
        emitJsExpr props "import('@solid-devtools/logger').then(m => m.debugProps($0))"
