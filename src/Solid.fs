/// Solid.js integration module - control flow components and reactive primitives
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

// ============================================================================
// SOLID.JS PRIMITIVES
// ============================================================================

/// Solid module for reactive primitives and control flow
[<RequireQualifiedAccess>]
module Solid =

    // ========================================================================
    // TYPE ALIASES
    // ========================================================================

    /// Reactive signal accessor
    type Signal<'T> = unit -> 'T

    /// Signal setter function
    type Setter<'T> = 'T -> unit

    // ========================================================================
    // CORE REACTIVE PRIMITIVES
    // ========================================================================

    /// Create a reactive signal
    [<Import("createSignal", "solid-js")>]
    let createSignal<'T> (initial: 'T) : Signal<'T> * Setter<'T> = jsNative

    /// Create a memoized computation
    [<Import("createMemo", "solid-js")>]
    let createMemo<'T> (fn: unit -> 'T) : Signal<'T> = jsNative

    /// Create a side effect
    [<Import("createEffect", "solid-js")>]
    let createEffect (fn: unit -> unit) : unit = jsNative

    /// Run an effect on component mount
    [<Import("onMount", "solid-js")>]
    let onMount (fn: unit -> unit) : unit = jsNative

    /// Run an effect on component cleanup
    [<Import("onCleanup", "solid-js")>]
    let onCleanup (fn: unit -> unit) : unit = jsNative

    // ========================================================================
    // CONTROL FLOW COMPONENTS
    // ========================================================================

    /// For component - iterate over a list reactively
    [<Import("For", "solid-js")>]
    let private forComponent: obj = jsNative

    /// For - reactive iteration over a collection
    let For<'T> (items: Signal<'T seq>) (renderFn: 'T -> Signal<int> -> obj) =
        JSX.create forComponent [ ("each", box (items ())); ("children", box renderFn) ]

    /// Show component - conditional rendering
    [<Import("Show", "solid-js")>]
    let private showComponent: obj = jsNative

    /// Show - conditional rendering
    let Show (condition: Signal<bool>) (content: obj) =
        JSX.create showComponent [ ("when", box (condition ())); ("children", box content) ]

    /// Show with fallback - conditional rendering with else branch
    let ShowWithFallback (condition: Signal<bool>) (fallback: obj) (content: obj) =
        JSX.create
            showComponent
            [ ("when", box (condition ()))
              ("fallback", box fallback)
              ("children", box content) ]

    /// Switch component - multiple conditions
    [<Import("Switch", "solid-js")>]
    let private switchComponent: obj = jsNative

    /// Match component - case within Switch
    [<Import("Match", "solid-js")>]
    let private matchComponent: obj = jsNative

    /// Match - single case within Switch
    let Match (condition: Signal<bool>) (content: obj) =
        JSX.create matchComponent [ ("when", box (condition ())); ("children", box content) ]

    /// Switch builder for multiple conditions
    type SwitchBuilder() =
        member _.Zero() = []
        member _.Yield(case: obj) = [ case ]
        member _.Combine(a, b) = a @ b
        member _.Delay(f) = f ()

        member _.Run(cases) =
            JSX.create switchComponent [ ("children", box (cases |> List.toArray)) ]

    /// Switch computation expression
    let Switch' = SwitchBuilder()

    // ========================================================================
    // ADDITIONAL COMPONENTS
    // ========================================================================

    /// Portal - render outside component tree
    [<Import("Portal", "solid-js/web")>]
    let Portal: obj = jsNative

    /// Suspense - async loading states with fallback
    [<Import("Suspense", "solid-js")>]
    let private suspenseComponent: obj = jsNative

    /// Suspense - show fallback while loading
    let Suspense (fallback: obj) (children: obj) =
        JSX.create suspenseComponent [ ("fallback", box fallback); ("children", box children) ]

    /// ErrorBoundary - error handling
    [<Import("ErrorBoundary", "solid-js")>]
    let private errorBoundaryComponent: obj = jsNative

    /// ErrorBoundary - catch and handle errors
    let ErrorBoundary (fallback: exn -> obj) (children: obj) =
        JSX.create errorBoundaryComponent [ ("fallback", box fallback); ("children", box children) ]
