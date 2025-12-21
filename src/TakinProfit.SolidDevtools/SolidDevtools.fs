/// Fable bindings for solid-devtools
///
/// Main entry point that sets up the devtools runtime
/// See: https://github.com/thetarnav/solid-devtools
namespace TakinProfit.SolidDevtools

open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// Setup Import (side effect)
// =============================================================================

/// Import the devtools setup for side effects.
/// This registers the devtools runtime with Solid.js.
[<AutoOpen>]
module internal DevtoolsSetup =
    [<Import("*", "solid-devtools/setup")>]
    let private setupImport: obj = jsNative

// =============================================================================
// Re-exports from Debugger
// =============================================================================

// The main package re-exports setup functions from the debugger package.
// Users should import TakinProfit.SolidDevtools.Debugger for these types.

/// Initialize the devtools (call once at app entry point)
module SolidDevtools =

    /// Import solid-devtools/setup to initialize the devtools runtime.
    /// This should be called at the entry point of your application.
    ///
    /// Usage:
    ///   // In your main entry file
    ///   SolidDevtools.setup()
    let setup () : unit =
        // The import is already done as a side effect,
        // this function provides an explicit API
        ()

    /// Check if devtools is available
    let isAvailable () : bool =
        emitJsExpr () "typeof globalThis.SolidDevtools$$ !== 'undefined'"
