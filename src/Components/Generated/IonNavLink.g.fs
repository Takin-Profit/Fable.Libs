// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-nav-link>
/// 
type IonNavLinkBuilder() =
    inherit IonBuilderBase("ion-nav-link")

    /// Component to navigate to. Only used if the `routerDirection` is `"forward"` or `
    [<CustomOperation("component'")>]
    member _.Component(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("component", box value)
        state

    /// Data you want to pass to the component as props. Only used if the `"routerDirect
    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: obj) =
        state.Attrs.Add("componentProps", box value)
        state

    /// The transition animation when navigating to another page.
    [<CustomOperation("routerAnimation")>]
    member _.RouterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("routerAnimation", box value)
        state

    /// The transition direction when navigating to another page.
    [<CustomOperation("routerDirection")>]
    member _.RouterDirection(state: BuilderState, value: RouterDirection) =
        state.Attrs.Add("router-direction", box value)
        state

    [<CustomOperation("routerDirectionStr")>]
    member _.RouterDirectionStr(state: BuilderState, value: string) =
        state.Attrs.Add("router-direction", box value)
        state
