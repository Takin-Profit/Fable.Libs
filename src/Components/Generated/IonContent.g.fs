// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-content>
type IonContentBuilder() =
    inherit IonBuilderBase("ion-content")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("fixedSlotPlacement")>]
    member _.FixedSlotPlacement(state: BuilderState, value: string) =
        state.Attrs.Add("fixedSlotPlacement", box value)
        state

    [<CustomOperation("forceOverscroll")>]
    member _.ForceOverscroll(state: BuilderState, value: bool) =
        state.Attrs.Add("forceOverscroll", box value)
        state

    [<CustomOperation("forceOverscroll'")>]
    member _.ForceOverscrollReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("forceOverscroll", box accessor)
        state

    [<CustomOperation("fullscreen")>]
    member _.Fullscreen(state: BuilderState, value: bool) =
        state.Attrs.Add("fullscreen", box value)
        state

    [<CustomOperation("fullscreen'")>]
    member _.FullscreenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("fullscreen", box accessor)
        state

    [<CustomOperation("onIonScroll")>]
    member _.OnIonScroll(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonScroll", box value)
        state

    [<CustomOperation("onIonScrollEnd")>]
    member _.OnIonScrollEnd(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonScrollEnd", box value)
        state

    [<CustomOperation("onIonScrollStart")>]
    member _.OnIonScrollStart(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonScrollStart", box value)
        state

    [<CustomOperation("scrollEvents")>]
    member _.ScrollEvents(state: BuilderState, value: bool) =
        state.Attrs.Add("scrollEvents", box value)
        state

    [<CustomOperation("scrollEvents'")>]
    member _.ScrollEventsReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scrollEvents", box accessor)
        state

    [<CustomOperation("scrollX")>]
    member _.ScrollX(state: BuilderState, value: bool) =
        state.Attrs.Add("scrollX", box value)
        state

    [<CustomOperation("scrollX'")>]
    member _.ScrollXReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scrollX", box accessor)
        state

    [<CustomOperation("scrollY")>]
    member _.ScrollY(state: BuilderState, value: bool) =
        state.Attrs.Add("scrollY", box value)
        state

    [<CustomOperation("scrollY'")>]
    member _.ScrollYReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("scrollY", box accessor)
        state
