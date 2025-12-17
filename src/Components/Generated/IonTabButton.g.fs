// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tab-button>
type IonTabButtonBuilder() =
    inherit IonBuilderBase("ion-tab-button")

    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    [<CustomOperation("download")>]
    member _.Download(state: BuilderState, value: string) =
        state.Attrs.Add("download", box value)
        state

    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) =
        state.Attrs.Add("href", box value)
        state

    [<CustomOperation("layout")>]
    member _.Layout(state: BuilderState, value: string) =
        state.Attrs.Add("layout", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("rel")>]
    member _.Rel(state: BuilderState, value: string) =
        state.Attrs.Add("rel", box value)
        state

    [<CustomOperation("selected")>]
    member _.Selected(state: BuilderState, value: bool) =
        state.Attrs.Add("selected", box value)
        state

    [<CustomOperation("selected'")>]
    member _.SelectedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("selected", box accessor)
        state

    [<CustomOperation("tab")>]
    member _.Tab(state: BuilderState, value: string) =
        state.Attrs.Add("tab", box value)
        state

    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state
