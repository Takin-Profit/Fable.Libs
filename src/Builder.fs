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

    /// Yield unit (for sequencing after custom operations)
    member _.Yield(_: unit) = BuilderState.empty ()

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

    /// Combine two states - second argument is delayed
    member _.Combine(state1: BuilderState, state2: unit -> BuilderState) = BuilderState.combine state1 (state2 ())

    /// For method required by custom operations - sequences operations together
    /// When F# sees: builder { customOp1 arg1; customOp2 arg2 }
    /// it uses For to sequence the custom operations
    member _.For(state: BuilderState, fn: unit -> BuilderState) = BuilderState.combine state (fn ())

    /// Delay computation
    member _.Delay(f: unit -> BuilderState) = f

    /// Run delayed computation
    member _.Run(f: unit -> BuilderState) =
        let state = f ()

        // Use emitJsStatement to directly create the element
        // Solid uses JSX which compiles to direct DOM manipulation
        // For custom elements like ion-*, we use document.createElement
        let propsObj = createObj (state.Attrs |> Seq.toList)
        let childrenArray = state.Children |> Seq.toArray

        // Emit JavaScript that creates the element and applies props/children
        emitJsExpr
            (tagName, propsObj, childrenArray)
            """
            (() => {
                const el = document.createElement($0);
                Object.keys($1).forEach(key => {
                    if (key.startsWith('on')) {
                        const eventName = key.substring(2).toLowerCase();
                        el.addEventListener(eventName, $1[key]);
                    } else if (key === 'ref') {
                        if (typeof $1[key] === 'function') {
                            $1[key](el);
                        } else {
                            $1[key].contents = el;
                        }
                    } else {
                        el.setAttribute(key, $1[key]);
                    }
                });
                $2.forEach(child => {
                    if (typeof child === 'string') {
                        el.appendChild(document.createTextNode(child));
                    } else if (child) {
                        el.appendChild(child);
                    }
                });
                return el;
            })()
        """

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

    /// Set slot attribute (enum version for type safety)
    [<CustomOperation("slot")>]
    member _.Slot(state: BuilderState, value: IonSlot) =
        BuilderState.addAttr "slot" (Core.enumToLower value) state

    /// Set slot attribute (string version for flexibility)
    [<CustomOperation("slotStr")>]
    member _.SlotStr(state: BuilderState, value: string) = BuilderState.addAttr "slot" value state

    /// Set color attribute (enum version for type safety)
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        BuilderState.addAttr "color" (Core.enumToLower value) state

    /// Set color attribute (string version for flexibility)
    [<CustomOperation("colorStr")>]
    member _.ColorStr(state: BuilderState, value: string) =
        BuilderState.addAttr "color" value state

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
