// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-breadcrumb>
type IonBreadcrumbBuilder() =
    inherit IonBuilderBase("ion-breadcrumb")

    [<CustomOperation("active")>]
    member _.Active(state: BuilderState, value: bool) =
        state.Attrs.Add("active", box value)
        state

    [<CustomOperation("active'")>]
    member _.ActiveReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("active", box accessor)
        state

    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: IonColor) =
        state.Attrs.Add("color", box value)
        state

    [<CustomOperation("color'")>]
    member _.ColorReactive(state: BuilderState, accessor: unit -> IonColor) =
        state.Attrs.Add("color", box accessor)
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

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("onIonBlur")>]
    member _.OnIonBlur(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBlur", box value)
        state

    [<CustomOperation("onIonFocus")>]
    member _.OnIonFocus(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonFocus", box value)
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

    [<CustomOperation("separator")>]
    member _.Separator(state: BuilderState, value: bool) =
        state.Attrs.Add("separator", box value)
        state

    [<CustomOperation("separator'")>]
    member _.SeparatorReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("separator", box accessor)
        state

    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state
