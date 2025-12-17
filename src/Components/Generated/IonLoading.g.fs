// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-loading>
type IonLoadingBuilder() =
    inherit IonBuilderBase("ion-loading")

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

    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: obj array) =
        state.Attrs.Add("cssClass", box value)
        state

    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("enterAnimation", box value)
        state

    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: string) =
        state.Attrs.Add("htmlAttributes", box value)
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

    [<CustomOperation("onIonLoadingDidDismiss")>]
    member _.OnIonLoadingDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingDidDismiss", box value)
        state

    [<CustomOperation("onIonLoadingDidPresent")>]
    member _.OnIonLoadingDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingDidPresent", box value)
        state

    [<CustomOperation("onIonLoadingWillDismiss")>]
    member _.OnIonLoadingWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingWillDismiss", box value)
        state

    [<CustomOperation("onIonLoadingWillPresent")>]
    member _.OnIonLoadingWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingWillPresent", box value)
        state

    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillDismiss", box value)
        state

    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box value)
        state

    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("showBackdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showBackdrop", box accessor)
        state

    [<CustomOperation("spinner")>]
    member _.Spinner(state: BuilderState, value: string) =
        state.Attrs.Add("spinner", box value)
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
