// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-content>
/// 
type IonContentBuilder() =
    inherit IonBuilderBase("ion-content")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// Controls where the fixed content is placed relative to the main content in the D
    [<CustomOperation("fixedSlotPlacement")>]
    member _.FixedSlotPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("fixed-slot-placement", box value)
        state

    /// If `true` and the content does not cause an overflow scroll, the scroll interact
    [<CustomOperation("forceOverscroll")>]
    member _.ForceOverscroll(state: BuilderState, value: bool) =
        state.Attrs.Add("force-overscroll", box value)
        state

    [<CustomOperation("forceOverscroll'")>]
    member _.ForceOverscrollReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("force-overscroll", box accessor)
        state

    /// If `true`, the content will scroll behind the headers and footers. This effect c
    [<CustomOperation("fullscreen")>]
    member _.Fullscreen(state: BuilderState, value: bool) =
        state.Attrs.Add("fullscreen", box value)
        state

    [<CustomOperation("fullscreen'")>]
    member _.FullscreenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("fullscreen", box accessor)
        state

    /// Because of performance reasons, ionScroll events are disabled by default, in ord
    [<CustomOperation("scrollEvents")>]
    member _.ScrollEvents(state: BuilderState, value: bool) =
        state.Attrs.Add("scroll-events", box value)
        state

    [<CustomOperation("scrollEvents'")>]
    member _.ScrollEventsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scroll-events", box accessor)
        state

    /// If you want to enable the content scrolling in the X axis, set this property to 
    [<CustomOperation("scrollX")>]
    member _.ScrollX(state: BuilderState, value: bool) =
        state.Attrs.Add("scroll-x", box value)
        state

    [<CustomOperation("scrollX'")>]
    member _.ScrollXReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scroll-x", box accessor)
        state

    /// If you want to disable the content scrolling in the Y axis, set this property to
    [<CustomOperation("scrollY")>]
    member _.ScrollY(state: BuilderState, value: bool) =
        state.Attrs.Add("scroll-y", box value)
        state

    [<CustomOperation("scrollY'")>]
    member _.ScrollYReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scroll-y", box accessor)
        state

    /// Emitted while scrolling. This event is disabled by default. Set `scrollEvents` t
    [<CustomOperation("onIonScroll")>]
    member _.OnIonScroll(state: BuilderState, handler: (CustomEvent<ScrollEventDetail> -> unit)) =
        state.Attrs.Add("onIonScroll", box handler)
        state

    /// Emitted when the scroll has ended. This event is disabled by default. Set `scrol
    [<CustomOperation("onIonScrollEnd")>]
    member _.OnIonScrollEnd(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonScrollEnd", box handler)
        state

    /// Emitted when the scroll has started. This event is disabled by default. Set `scr
    [<CustomOperation("onIonScrollStart")>]
    member _.OnIonScrollStart(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonScrollStart", box handler)
        state

    /// Slot: fixed - Should be used for fixed content that should not scroll.
    /// Usage: Add slot="fixed" attribute to child element
    [<CustomOperation("slotFixed")>]
    member _.SlotFixed(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="fixed" to the child
        state.Children.Add(content)
        state
