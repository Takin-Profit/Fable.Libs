// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-divider>
type IonItemDividerBuilder() =
    inherit IonBuilderBase("ion-item-divider")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("sticky")>]
    member _.Sticky(state: BuilderState, value: bool) =
        state.Attrs.Add("sticky", box value)
        state

    [<CustomOperation("sticky'")>]
    member _.StickyReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("sticky", box accessor)
        state
