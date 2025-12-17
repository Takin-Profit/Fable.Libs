// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-toast>
/// 
type IonToastBuilder() =
    inherit IonBuilderBase("ion-toast")

    /// If `true`, the toast will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// An array of buttons for the toast.
    [<CustomOperation("buttons")>]
    member _.Buttons(state: BuilderState, value: string) =
        state.Attrs.Add("buttons", box value)
        state

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// Additional classes to apply for custom CSS. If multiple classes are provided the
    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: string) =
        state.Attrs.Add("css-class", box value)
        state

    /// How many milliseconds to wait before hiding the toast. By default, it will show 
    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    /// Animation to use when the toast is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// Header to be shown in the toast.
    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    /// Additional attributes to pass to the toast.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// The name of the icon to display, or the path to a valid SVG file. See `ion-icon`
    [<CustomOperation("icon")>]
    member _.Icon(state: BuilderState, value: string) =
        state.Attrs.Add("icon", box value)
        state

    /// If `true`, the toast will open. If `false`, the toast will close. Use this if yo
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

    /// Defines how the message and buttons are laid out in the toast. 'baseline': The m
    [<CustomOperation("layout")>]
    member _.Layout(state: BuilderState, value: string) =
        state.Attrs.Add("layout", box value)
        state

    /// Animation to use when the toast is dismissed.
    [<CustomOperation("leaveAnimation")>]
    member _.LeaveAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("leaveAnimation", box value)
        state

    /// Message to be shown in the toast. This property accepts custom HTML as a string.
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

    /// The starting position of the toast on the screen. Can be tweaked further using t
    [<CustomOperation("position")>]
    member _.Position(state: BuilderState, value: string) =
        state.Attrs.Add("position", box value)
        state

    /// The element to anchor the toast's position to. Can be set as a direct reference 
    [<CustomOperation("positionAnchor")>]
    member _.PositionAnchor(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("position-anchor", box value)
        state

    /// If set to 'vertical', the Toast can be dismissed with a swipe gesture. The swipe
    [<CustomOperation("swipeGesture")>]
    member _.SwipeGesture(state: BuilderState, value: string) =
        state.Attrs.Add("swipe-gesture", box value)
        state

    /// If `true`, the toast will be translucent. Only applies when the mode is `"ios"` 
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the toast to open when cl
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the toast has dismissed. Shorthand for ionToastDidDismiss.
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the toast has presented. Shorthand for ionToastWillDismiss.
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the toast has dismissed.
    [<CustomOperation("onIonToastDidDismiss")>]
    member _.OnIonToastDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonToastDidDismiss", box handler)
        state

    /// Emitted after the toast has presented.
    [<CustomOperation("onIonToastDidPresent")>]
    member _.OnIonToastDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonToastDidPresent", box handler)
        state

    /// Emitted before the toast has dismissed.
    [<CustomOperation("onIonToastWillDismiss")>]
    member _.OnIonToastWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonToastWillDismiss", box handler)
        state

    /// Emitted before the toast has presented.
    [<CustomOperation("onIonToastWillPresent")>]
    member _.OnIonToastWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonToastWillPresent", box handler)
        state

    /// Emitted before the toast has dismissed. Shorthand for ionToastWillDismiss.
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the toast has presented. Shorthand for ionToastWillPresent.
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
