/// Computation expression builder for collecting children - props are handled by component functions
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core

// ============================================================================
// ELEMENT BUILDER
// ============================================================================

/// Builder for collecting children only - props are handled by component functions.
/// This preserves SolidJS reactivity because props are passed as function parameters
/// (not evaluated early by CE CustomOperations).
type ElementBuilder(render: JSX.Element list -> JSX.Element) =

    /// Start with empty children list
    member _.Zero() : JSX.Element list = []

    /// Yield a JSX element child
    member _.Yield(x: JSX.Element) : JSX.Element list = [ x ]

    /// Yield text content as a child
    member _.Yield(x: string) : JSX.Element list = [ unbox<JSX.Element> x ]

    /// Yield reactive int accessor (signal)
    member _.Yield(accessor: unit -> int) : JSX.Element list = [ unbox<JSX.Element> accessor ]

    /// Yield reactive string accessor (signal)
    member _.Yield(accessor: unit -> string) : JSX.Element list = [ unbox<JSX.Element> accessor ]

    /// Yield reactive float accessor (signal)
    member _.Yield(accessor: unit -> float) : JSX.Element list = [ unbox<JSX.Element> accessor ]

    /// Yield multiple children from a sequence
    member _.YieldFrom(xs: JSX.Element list) : JSX.Element list = xs

    /// Yield multiple children from an array
    member _.YieldFrom(xs: JSX.Element array) : JSX.Element list = xs |> Array.toList

    /// Combine two child lists
    member _.Combine(a: JSX.Element list, b: unit -> JSX.Element list) : JSX.Element list = a @ b ()

    /// Delay computation
    member _.Delay(f: unit -> JSX.Element list) = f

    /// Execute the builder and render the element
    member _.Run(f: unit -> JSX.Element list) : JSX.Element = render (f ())

// ============================================================================
// FRAGMENT HELPER
// ============================================================================

[<AutoOpen>]
module BuilderHelpers =
    /// Helper to wrap children as a fragment for JSX interpolation.
    /// Handles empty, single, and multiple children cases.
    let frag (items: JSX.Element list) : JSX.Element =
        let arr = items |> List.toArray

        match arr with
        | [||] -> JSX.html $"""<></>"""
        | [| single |] -> single
        | many -> JSX.html $"""<>{many}</>"""

