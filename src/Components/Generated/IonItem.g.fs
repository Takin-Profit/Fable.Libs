// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item>
type IonItemBuilder() =
    inherit IonBuilderBase("ion-item")

    [<CustomOperation("button")>]
    member _.Button(state: BuilderState, value: bool) =
        state.Attrs.Add("button", box value)
        state

    [<CustomOperation("button'")>]
    member _.ButtonReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("button", box accessor)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
        state

    [<CustomOperation("detail")>]
    member _.Detail(state: BuilderState, value: bool) =
        state.Attrs.Add("detail", box value)
        state

    [<CustomOperation("detail'")>]
    member _.DetailReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("detail", box accessor)
        state

    [<CustomOperation("detailIcon")>]
    member _.DetailIcon(state: BuilderState, value: string) =
        state.Attrs.Add("detailIcon", box value)
        state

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

    [<CustomOperation("lines")>]
    member _.Lines(state: BuilderState, value: string) =
        state.Attrs.Add("lines", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("rel")>]
    member _.Rel(state: BuilderState, value: string) =
        state.Attrs.Add("rel", box value)
        state

    [<CustomOperation("routerAnimation")>]
    member _.RouterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("routerAnimation", box value)
        state

    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        state.Attrs.Add("routerDirection", box value)
        state

    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state

    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state
