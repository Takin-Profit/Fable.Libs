// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-input-password-toggle>
type IonInputPasswordToggleBuilder() =
    inherit IonBuilderBase("ion-input-password-toggle")

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("hideIcon")>]
    member _.HideIcon(state: BuilderState, value: string) =
        state.Attrs.Add("hideIcon", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("showIcon")>]
    member _.ShowIcon(state: BuilderState, value: string) =
        state.Attrs.Add("showIcon", box value)
        state
