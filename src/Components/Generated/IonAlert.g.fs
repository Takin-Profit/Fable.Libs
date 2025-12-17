// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-alert>
/// 
type IonAlertBuilder() =
    inherit IonBuilderBase("ion-alert")

    /// If `true`, the alert will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the alert will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// Array of buttons to be added to the alert.
    [<CustomOperation("buttons")>]
    member _.Buttons(state: BuilderState, value: string) =
        state.Attrs.Add("buttons", box value)
        state

    /// Additional classes to apply for custom CSS. If multiple classes are provided the
    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: string) =
        state.Attrs.Add("css-class", box value)
        state

    /// Animation to use when the alert is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// The main title in the heading of the alert.
    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    /// Additional attributes to pass to the alert.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// Array of input to show in the alert.
    [<CustomOperation("inputs")>]
    member _.Inputs(state: BuilderState, value: string) =
        state.Attrs.Add("inputs", box value)
        state

    /// If `true`, the alert will open. If `false`, the alert will close. Use this if yo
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

    /// Animation to use when the alert is dismissed.
    [<CustomOperation("leaveAnimation")>]
    member _.LeaveAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("leaveAnimation", box value)
        state

    /// The main message to be displayed in the alert. `message` can accept either plain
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

    /// The subtitle in the heading of the alert. Displayed under the title.
    [<CustomOperation("subHeader")>]
    member _.SubHeader(state: BuilderState, value: string) =
        state.Attrs.Add("sub-header", box value)
        state

    /// If `true`, the alert will be translucent. Only applies when the mode is `"ios"` 
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the alert to open when cl
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the alert has dismissed. Shorthand for ionAlertDidDismiss.
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the alert has presented. Shorthand for ionAlertWillDismiss.
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the alert has dismissed.
    [<CustomOperation("onIonAlertDidDismiss")>]
    member _.OnIonAlertDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonAlertDidDismiss", box handler)
        state

    /// Emitted after the alert has presented.
    [<CustomOperation("onIonAlertDidPresent")>]
    member _.OnIonAlertDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertDidPresent", box handler)
        state

    /// Emitted before the alert has dismissed.
    [<CustomOperation("onIonAlertWillDismiss")>]
    member _.OnIonAlertWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonAlertWillDismiss", box handler)
        state

    /// Emitted before the alert has presented.
    [<CustomOperation("onIonAlertWillPresent")>]
    member _.OnIonAlertWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonAlertWillPresent", box handler)
        state

    /// Emitted before the alert has dismissed. Shorthand for ionAlertWillDismiss.
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the alert has presented. Shorthand for ionAlertWillPresent.
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
