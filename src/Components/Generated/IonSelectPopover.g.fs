// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-select-popover>
type IonSelectPopoverBuilder() =
    inherit IonBuilderBase("ion-select-popover")

    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    [<CustomOperation("message")>]
    member _.Message(state: BuilderState, value: string) =
        state.Attrs.Add("message", box value)
        state

    [<CustomOperation("multiple")>]
    member _.Multiple(state: BuilderState, value: bool) =
        state.Attrs.Add("multiple", box value)
        state

    [<CustomOperation("multiple'")>]
    member _.MultipleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("multiple", box accessor)
        state

    [<CustomOperation("options")>]
    member _.Options(state: BuilderState, value: obj array) =
        state.Attrs.Add("options", box value)
        state

    [<CustomOperation("subHeader")>]
    member _.SubHeader(state: BuilderState, value: string) =
        state.Attrs.Add("subHeader", box value)
        state
