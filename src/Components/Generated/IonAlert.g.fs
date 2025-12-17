// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-alert>
type IonAlertBuilder() =
    inherit IonBuilderBase("ion-alert")

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdropDismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdropDismiss", box accessor)
        state

    [<CustomOperation("buttons")>]
    member _.Buttons(state: BuilderState, value: obj array) =
        state.Attrs.Add("buttons", box value)
        state

    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: obj array) =
        state.Attrs.Add("cssClass", box value)
        state

    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("enterAnimation", box value)
        state

    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: string) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    [<CustomOperation("inputs")>]
    member _.Inputs(state: BuilderState, value: obj array) =
        state.Attrs.Add("inputs", box value)
        state

    [<CustomOperation("isOpen")>]
    member _.IsOpen(state: BuilderState, value: bool) =
        state.Attrs.Add("isOpen", box value)
        state

    [<CustomOperation("isOpen'")>]
    member _.IsOpenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("isOpen", box accessor)
        state

    [<CustomOperation("keyboardClose")>]
    member _.KeyboardClose(state: BuilderState, value: bool) =
        state.Attrs.Add("keyboardClose", box value)
        state

    [<CustomOperation("keyboardClose'")>]
    member _.KeyboardCloseReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("keyboardClose", box accessor)
        state

    [<CustomOperation("leaveAnimation")>]
    member _.LeaveAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("leaveAnimation", box value)
        state

    [<CustomOperation("message")>]
    member _.Message(state: BuilderState, value: string) =
        state.Attrs.Add("message", box value)
        state

    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidDismiss", box value)
        state

    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box value)
        state

    [<CustomOperation("onIonAlertDidDismiss")>]
    member _.OnIonAlertDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertDidDismiss", box value)
        state

    [<CustomOperation("onIonAlertDidPresent")>]
    member _.OnIonAlertDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertDidPresent", box value)
        state

    [<CustomOperation("onIonAlertWillDismiss")>]
    member _.OnIonAlertWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertWillDismiss", box value)
        state

    [<CustomOperation("onIonAlertWillPresent")>]
    member _.OnIonAlertWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertWillPresent", box value)
        state

    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillDismiss", box value)
        state

    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box value)
        state

    [<CustomOperation("subHeader")>]
    member _.SubHeader(state: BuilderState, value: string) =
        state.Attrs.Add("subHeader", box value)
        state

    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state
