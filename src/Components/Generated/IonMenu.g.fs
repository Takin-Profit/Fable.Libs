// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-menu>
/// 
type IonMenuBuilder() =
    inherit IonBuilderBase("ion-menu")

    /// The `id` of the main content. When using a router this is typically `ion-router-
    [<CustomOperation("contentId")>]
    member _.ContentId(state: BuilderState, value: string) =
        state.Attrs.Add("content-id", box value)
        state

    /// If `true`, the menu is disabled.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// The edge threshold for dragging the menu open. If a drag/swipe happens over this
    [<CustomOperation("maxEdgeStart")>]
    member _.MaxEdgeStart(state: BuilderState, value: float) =
        state.Attrs.Add("max-edge-start", box value)
        state

    /// An id for the menu.
    [<CustomOperation("menuId")>]
    member _.MenuId(state: BuilderState, value: string) =
        state.Attrs.Add("menu-id", box value)
        state

    /// Which side of the view the menu should be placed.
    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state

    /// If `true`, swiping the menu is enabled.
    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: bool) =
        state.Attrs.Add("swipe-gesture", box value)
        state

    [<CustomOperation("swipeGesture'")>]
    member _.SwipeGestureReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("swipe-gesture", box accessor)
        state

    /// The display type of the menu. Available options: `"overlay"`, `"reveal"`, `"push
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// Emitted when the menu is closed.
    [<CustomOperation("onIonDidClose")>]
    member _.OnIonDidClose(state: BuilderState, handler: (CustomEvent<MenuChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonDidClose", box handler)
        state

    /// Emitted when the menu is open.
    [<CustomOperation("onIonDidOpen")>]
    member _.OnIonDidOpen(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonDidOpen", box handler)
        state

    /// Emitted when the menu is about to be closed.
    [<CustomOperation("onIonWillClose")>]
    member _.OnIonWillClose(state: BuilderState, handler: (CustomEvent<MenuChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonWillClose", box handler)
        state

    /// Emitted when the menu is about to be opened.
    [<CustomOperation("onIonWillOpen")>]
    member _.OnIonWillOpen(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonWillOpen", box handler)
        state
