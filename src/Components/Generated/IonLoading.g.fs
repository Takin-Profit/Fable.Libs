// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-loading>
/// 
type IonLoadingBuilder() =
    inherit IonBuilderBase("ion-loading")

    /// If `true`, the loading indicator will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the loading indicator will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// Additional classes to apply for custom CSS. If multiple classes are provided the
    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: string) =
        state.Attrs.Add("css-class", box value)
        state

    /// Number of milliseconds to wait before dismissing the loading indicator.
    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    /// Animation to use when the loading indicator is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// Additional attributes to pass to the loader.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// If `true`, the loading indicator will open. If `false`, the loading indicator wi
    [<CustomOperation("isOpen")>]
    member _.IsOpen(state: BuilderState, value: bool) =
        state.Attrs.Add("is-open", box value)
        state

    [<CustomOperation("isOpen'")>]
    member _.IsOpenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("is-open", box accessor)
        state

    /// If `true`, the keyboard will be automatically dismissed when the overlay is pres
    [<CustomOperation("keyboardClose")>]
    member _.KeyboardClose(state: BuilderState, value: bool) =
        state.Attrs.Add("keyboard-close", box value)
        state

    [<CustomOperation("keyboardClose'")>]
    member _.KeyboardCloseReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("keyboard-close", box accessor)
        state

    /// Animation to use when the loading indicator is dismissed.
    [<CustomOperation("leaveAnimation")>]
    member _.LeaveAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("leaveAnimation", box value)
        state

    /// Optional text content to display in the loading indicator.  This property accept
    [<CustomOperation("message")>]
    member _.Message(state: BuilderState, value: string) =
        state.Attrs.Add("message", box value)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// If `true`, a backdrop will be displayed behind the loading indicator.
    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("show-backdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-backdrop", box accessor)
        state

    /// The name of the spinner to display.
    [<CustomOperation("spinner")>]
    member _.Spinner(state: BuilderState, value: string) =
        state.Attrs.Add("spinner", box value)
        state

    /// If `true`, the loading indicator will be translucent. Only applies when the mode
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the loading indicator to 
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the loading indicator has dismissed. Shorthand for ionLoadingDidDi
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the loading indicator has presented. Shorthand for ionLoadingWillD
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the loading has dismissed.
    [<CustomOperation("onIonLoadingDidDismiss")>]
    member _.OnIonLoadingDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonLoadingDidDismiss", box handler)
        state

    /// Emitted after the loading has presented.
    [<CustomOperation("onIonLoadingDidPresent")>]
    member _.OnIonLoadingDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingDidPresent", box handler)
        state

    /// Emitted before the loading has dismissed.
    [<CustomOperation("onIonLoadingWillDismiss")>]
    member _.OnIonLoadingWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonLoadingWillDismiss", box handler)
        state

    /// Emitted before the loading has presented.
    [<CustomOperation("onIonLoadingWillPresent")>]
    member _.OnIonLoadingWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonLoadingWillPresent", box handler)
        state

    /// Emitted before the loading indicator has dismissed. Shorthand for ionLoadingWill
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the loading indicator has presented. Shorthand for ionLoadingWill
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
