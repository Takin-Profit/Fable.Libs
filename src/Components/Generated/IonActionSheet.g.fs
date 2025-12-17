// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-action-sheet>
/// 
type IonActionSheetBuilder() =
    inherit IonBuilderBase("ion-action-sheet")

    /// If `true`, the action sheet will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the action sheet will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// An array of buttons for the action sheet.
    [<CustomOperation("buttons")>]
    member _.Buttons(state: BuilderState, value: string) =
        state.Attrs.Add("buttons", box value)
        state

    /// Additional classes to apply for custom CSS. If multiple classes are provided the
    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: string) =
        state.Attrs.Add("css-class", box value)
        state

    /// Animation to use when the action sheet is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// Title for the action sheet.
    [<CustomOperation("header")>]
    member _.Header(state: BuilderState, value: string) =
        state.Attrs.Add("header", box value)
        state

    /// Additional attributes to pass to the action sheet.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// If `true`, the action sheet will open. If `false`, the action sheet will close. 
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

    /// Animation to use when the action sheet is dismissed.
    [<CustomOperation("leaveAnimation")>]
    member _.LeaveAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("leaveAnimation", box value)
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

    /// Subtitle for the action sheet.
    [<CustomOperation("subHeader")>]
    member _.SubHeader(state: BuilderState, value: string) =
        state.Attrs.Add("sub-header", box value)
        state

    /// If `true`, the action sheet will be translucent. Only applies when the mode is `
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the action sheet to open 
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the action sheet has dismissed. Shorthand for ionActionSheetDidDis
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the action sheet has presented. Shorthand for ionActionSheetWillDi
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the action sheet has dismissed.
    [<CustomOperation("onIonActionSheetDidDismiss")>]
    member _.OnIonActionSheetDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonActionSheetDidDismiss", box handler)
        state

    /// Emitted after the action sheet has presented.
    [<CustomOperation("onIonActionSheetDidPresent")>]
    member _.OnIonActionSheetDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonActionSheetDidPresent", box handler)
        state

    /// Emitted before the action sheet has dismissed.
    [<CustomOperation("onIonActionSheetWillDismiss")>]
    member _.OnIonActionSheetWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonActionSheetWillDismiss", box handler)
        state

    /// Emitted before the action sheet has presented.
    [<CustomOperation("onIonActionSheetWillPresent")>]
    member _.OnIonActionSheetWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonActionSheetWillPresent", box handler)
        state

    /// Emitted before the action sheet has dismissed. Shorthand for ionActionSheetWillD
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the action sheet has presented. Shorthand for ionActionSheetWillP
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
