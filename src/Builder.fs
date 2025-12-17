/// Base computation expression builder infrastructure for TakinProfit.Fable.Solid.Ionic
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// BASE BUILDER CLASS
// ============================================================================

/// Base builder for all Ionic components using computation expressions
[<AbstractClass>]
type IonBuilder<'T>(tagName: string) =

    /// Start with empty state
    member _.Zero() = BuilderState.empty ()

    /// Yield existing state
    member _.Yield(state: BuilderState) = state

    /// Yield text content as a child
    member _.Yield(text: string) =
        let state = BuilderState.empty ()
        state.Children.Add(box text)
        state

    /// Yield child element
    member _.Yield(child: JSX.Element) =
        let state = BuilderState.empty ()
        state.Children.Add(box child)
        state

    /// Yield signal-derived text (reactive)
    member _.Yield(accessor: unit -> string) =
        let state = BuilderState.empty ()
        state.Children.Add(box accessor)
        state

    /// Yield multiple children (for collections)
    member _.YieldFrom(children: JSX.Element seq) =
        let state = BuilderState.empty ()

        for child in children do
            state.Children.Add(box child)

        state

    /// Combine two states
    member _.Combine(state1: BuilderState, state2: BuilderState) = BuilderState.combine state1 state2

    /// Delay computation
    member _.Delay(f: unit -> BuilderState) = f

    /// Run delayed computation
    member _.Run(f: unit -> BuilderState) =
        let state = f ()

        // Convert attributes to Prop list
        let attrProps = state.Attrs |> Seq.map (fun (k, v) -> (k, v)) |> Seq.toList

        // Convert children to array and add as "children" prop if any
        let childrenArray = state.Children |> Seq.toArray

        let props =
            if childrenArray.Length > 0 then
                attrProps @ [ ("children", box childrenArray) ]
            else
                attrProps

        // Create JSX element using Fable.Core.JSX
        JSX.create tagName props

    /// For expression support
    member _.For(sequence: seq<'a>, body: 'a -> BuilderState) =
        let state = BuilderState.empty ()

        for item in sequence do
            let itemState = body item
            BuilderState.combine itemState state |> ignore

        state

/// Alias for generated code - non-generic base builder
type IonBuilderBase = IonBuilder<unit>

// ============================================================================
// COMMON CUSTOM OPERATIONS
// ============================================================================

/// Extensions for common attributes across all components
type IonBuilder<'T> with

    /// Set id attribute
    [<CustomOperation("id")>]
    member _.Id(state: BuilderState, value: string) = BuilderState.addAttr "id" value state

    /// Set class attribute
    [<CustomOperation("class'")>]
    member _.Class(state: BuilderState, value: string) =
        BuilderState.addAttr "class" value state

    /// Set style attribute
    [<CustomOperation("style")>]
    member _.Style(state: BuilderState, value: string) =
        BuilderState.addAttr "style" value state

    /// Set slot attribute
    [<CustomOperation("slot")>]
    member _.Slot(state: BuilderState, value: IonSlot) =
        BuilderState.addAttr "slot" (Core.enumToLower value) state

    /// Set slot attribute (string version)
    [<CustomOperation("slotStr")>]
    member _.SlotStr(state: BuilderState, value: string) = BuilderState.addAttr "slot" value state

    /// Set color attribute
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        BuilderState.addAttr "color" (Core.enumToLower value) state

    /// Set color attribute (reactive)
    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        BuilderState.addAttr "color" (fun () -> Core.enumToLower (accessor ())) state

    /// Set mode attribute
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        BuilderState.addAttr "mode" (Core.enumToLower value) state

    /// Set disabled attribute
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        BuilderState.addAttr "disabled" value state

    /// Set disabled attribute (reactive)
    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        BuilderState.addAttr "disabled" accessor state

    /// Generic onClick handler
    [<CustomOperation("onClick")>]
    member _.OnClick(state: BuilderState, handler: Browser.Types.MouseEvent -> unit) =
        BuilderState.addAttr "onClick" handler state

    /// Generic ref callback
    [<CustomOperation("ref")>]
    member _.Ref(state: BuilderState, callback: Browser.Types.Element -> unit) =
        BuilderState.addAttr "ref" callback state
