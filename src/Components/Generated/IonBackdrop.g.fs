// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-backdrop>
type IonBackdropBuilder() =
    inherit IonBuilderBase("ion-backdrop")

    [<CustomOperation("onIonBackdropTap")>]
    member _.OnIonBackdropTap(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBackdropTap", box value)
        state

    [<CustomOperation("stopPropagation")>]
    member _.StopPropagation(state: BuilderState, value: bool) =
        state.Attrs.Add("stopPropagation", box value)
        state

    [<CustomOperation("stopPropagation'")>]
    member _.StopPropagationReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("stopPropagation", box accessor)
        state

    [<CustomOperation("tappable")>]
    member _.Tappable(state: BuilderState, value: bool) =
        state.Attrs.Add("tappable", box value)
        state

    [<CustomOperation("tappable'")>]
    member _.TappableReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("tappable", box accessor)
        state

    [<CustomOperation("visible")>]
    member _.Visible(state: BuilderState, value: bool) =
        state.Attrs.Add("visible", box value)
        state

    [<CustomOperation("visible'")>]
    member _.VisibleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("visible", box accessor)
        state
