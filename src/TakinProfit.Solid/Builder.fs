/// Computation expression builder for collecting children and Solid JSX attributes
namespace TakinProfit.Solid

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// SOLID JSX ATTRIBUTE TYPES
// ============================================================================

/// Represents a Solid directive (use:name)
type Directive = { name: string; value: obj }

/// Represents a forced attribute (attr:name)
type ForcedAttr = { name: string; value: obj }

/// Represents a boolean attribute (bool:name)
type BoolAttr = { name: string; value: bool }

/// Represents a @once static value override for a prop
type OnceValue = { propName: string; value: obj }

/// Builder state that accumulates children and Solid-specific JSX attributes
type BuilderState = {
    Children: JSX.Element list
    Directives: Directive list
    ForcedAttrs: ForcedAttr list
    BoolAttrs: BoolAttr list
    OnceValues: OnceValue list
    ClassList: obj option
}

module BuilderState =
    let empty = {
        Children = []
        Directives = []
        ForcedAttrs = []
        BoolAttrs = []
        OnceValues = []
        ClassList = None
    }

// ============================================================================
// ELEMENT BUILDER
// ============================================================================

/// Builder for collecting children and Solid JSX attributes.
/// Props are handled by component functions to preserve SolidJS reactivity.
type ElementBuilder(render: BuilderState -> JSX.Element) =

    /// Start with empty state
    member _.Zero() : BuilderState = BuilderState.empty

    /// Yield a JSX element child
    member _.Yield(x: JSX.Element) : BuilderState =
        { BuilderState.empty with Children = [ x ] }

    /// Yield text content as a child
    member _.Yield(x: string) : BuilderState =
        { BuilderState.empty with Children = [ unbox<JSX.Element> x ] }

    /// Yield reactive int accessor (signal)
    member _.Yield(accessor: unit -> int) : BuilderState =
        { BuilderState.empty with Children = [ unbox<JSX.Element> accessor ] }

    /// Yield reactive string accessor (signal)
    member _.Yield(accessor: unit -> string) : BuilderState =
        { BuilderState.empty with Children = [ unbox<JSX.Element> accessor ] }

    /// Yield reactive float accessor (signal)
    member _.Yield(accessor: unit -> float) : BuilderState =
        { BuilderState.empty with Children = [ unbox<JSX.Element> accessor ] }

    /// Yield another ElementBuilder as a child (runs it to get JSX.Element)
    member this.Yield(builder: ElementBuilder) : BuilderState =
        // Run the child builder with empty state to get its JSX.Element
        let childElement = builder.Run(fun () -> BuilderState.empty)
        { BuilderState.empty with Children = [ childElement ] }

    /// Yield multiple children from a sequence
    member _.YieldFrom(xs: JSX.Element list) : BuilderState =
        { BuilderState.empty with Children = xs }

    /// Yield multiple children from an array
    member _.YieldFrom(xs: JSX.Element array) : BuilderState =
        { BuilderState.empty with Children = xs |> Array.toList }

    /// Combine two states
    member _.Combine(a: BuilderState, b: unit -> BuilderState) : BuilderState =
        let bState = b ()
        {
            Children = a.Children @ bState.Children
            Directives = a.Directives @ bState.Directives
            ForcedAttrs = a.ForcedAttrs @ bState.ForcedAttrs
            BoolAttrs = a.BoolAttrs @ bState.BoolAttrs
            OnceValues = a.OnceValues @ bState.OnceValues
            ClassList = match bState.ClassList with Some c -> Some c | None -> a.ClassList
        }

    /// Delay computation
    member _.Delay(f: unit -> BuilderState) = f

    /// Execute the builder and render the element
    member _.Run(f: unit -> BuilderState) : JSX.Element = render (f ())

    /// Bind for MaintainsVariableSpaceUsingBind custom operations
    member _.Bind(state: BuilderState, f: unit -> BuilderState) : BuilderState =
        let nextState = f ()
        {
            Children = state.Children @ nextState.Children
            Directives = state.Directives @ nextState.Directives
            ForcedAttrs = state.ForcedAttrs @ nextState.ForcedAttrs
            BoolAttrs = state.BoolAttrs @ nextState.BoolAttrs
            OnceValues = state.OnceValues @ nextState.OnceValues
            ClassList = match nextState.ClassList with Some c -> Some c | None -> state.ClassList
        }

    /// Return for custom operations
    member _.Return(_: unit) : BuilderState = BuilderState.empty

    // ========================================================================
    // SOLID JSX CUSTOM OPERATIONS
    // ========================================================================

    /// Add a directive (use:name={value})
    /// Example: use' "validate" [| min5Characters |]
    [<CustomOperation("use'", MaintainsVariableSpaceUsingBind=true)>]
    member _.Use(state: BuilderState, name: string, value: obj) : BuilderState =
        { state with Directives = state.Directives @ [ { name = name; value = value } ] }

    /// Add a directive with no value (use:name)
    /// Example: useDirective "validate"
    [<CustomOperation("useDirective", MaintainsVariableSpaceUsingBind=true)>]
    member _.UseNoValue(state: BuilderState, name: string) : BuilderState =
        { state with Directives = state.Directives @ [ { name = name; value = true } ] }

    /// Add a forced attribute (attr:name={value})
    /// Example: attr' "data-testid" "my-input"
    [<CustomOperation("attr'", MaintainsVariableSpaceUsingBind=true)>]
    member _.Attr(state: BuilderState, name: string, value: obj) : BuilderState =
        { state with ForcedAttrs = state.ForcedAttrs @ [ { name = name; value = value } ] }

    /// Add a boolean attribute (bool:name={value})
    /// Example: bool' "disabled" isDisabled
    [<CustomOperation("bool'", MaintainsVariableSpaceUsingBind=true)>]
    member _.Bool(state: BuilderState, name: string, value: bool) : BuilderState =
        { state with BoolAttrs = state.BoolAttrs @ [ { name = name; value = value } ] }

    /// Mark a prop as static with @once (no reactive tracking)
    /// Example: once' "color" IonColor.Primary
    [<CustomOperation("once'", MaintainsVariableSpaceUsingBind=true)>]
    member _.Once(state: BuilderState, propName: string, value: obj) : BuilderState =
        { state with OnceValues = state.OnceValues @ [ { propName = propName; value = value } ] }

    /// Add classList for reactive class toggling
    /// Example: classList' {| active = isActive(); editing = isEditing() |}
    [<CustomOperation("classList'", MaintainsVariableSpaceUsingBind=true)>]
    member _.ClassList(state: BuilderState, classes: obj) : BuilderState =
        { state with ClassList = Some classes }

// ============================================================================
// HELPER FUNCTIONS
// ============================================================================

[<AutoOpen>]
module BuilderHelpers =
    /// Helper to wrap children as a fragment for JSX interpolation.
    /// Always wraps in a fragment to ensure reactive functions are properly handled.
    let frag (items: JSX.Element list) : JSX.Element =
        let arr = items |> List.toArray

        match arr with
        | [||] -> JSX.html $"""<></>"""
        // Always wrap in fragment to preserve reactivity for function children
        | _ -> JSX.html $"""<>{arr}</>"""

    /// Convert directives list to a JS object for spreading
    /// Creates: { "use:name1": value1, "use:name2": value2 }
    [<Emit("""(() => {
        const result = {};
        for (const d of $0) {
            result["use:" + d.name] = d.value;
        }
        return result;
    })()""")>]
    let directivesToObj (directives: Directive list) : obj = jsNative

    /// Convert forced attrs list to a JS object for spreading
    /// Creates: { "attr:name1": value1, "attr:name2": value2 }
    [<Emit("""(() => {
        const result = {};
        for (const a of $0) {
            result["attr:" + a.name] = a.value;
        }
        return result;
    })()""")>]
    let forcedAttrsToObj (attrs: ForcedAttr list) : obj = jsNative

    /// Convert bool attrs list to a JS object for spreading
    /// Creates: { "bool:name1": value1, "bool:name2": value2 }
    [<Emit("""(() => {
        const result = {};
        for (const a of $0) {
            result["bool:" + a.name] = a.value;
        }
        return result;
    })()""")>]
    let boolAttrsToObj (attrs: BoolAttr list) : obj = jsNative

    /// Convert once values to a JS object with @once markers
    /// These need special handling in the JSX generation
    [<Emit("""(() => {
        const result = {};
        for (const o of $0) {
            result[o.propName] = o.value;
        }
        return result;
    })()""")>]
    let onceValuesToObj (values: OnceValue list) : obj = jsNative

    /// Check if state has any Solid-specific attributes
    let hasSpecialAttrs (state: BuilderState) : bool =
        not (List.isEmpty state.Directives) ||
        not (List.isEmpty state.ForcedAttrs) ||
        not (List.isEmpty state.BoolAttrs) ||
        not (List.isEmpty state.OnceValues) ||
        Option.isSome state.ClassList


