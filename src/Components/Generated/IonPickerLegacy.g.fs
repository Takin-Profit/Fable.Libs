// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-picker-legacy>
/// 
type IonPickerLegacyBuilder() =
    inherit IonBuilderBase("ion-picker-legacy")

    /// If `true`, the picker will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the picker will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// Array of buttons to be displayed at the top of the picker.
    [<CustomOperation("buttons")>]
    member _.Buttons(state: BuilderState, value: string) =
        state.Attrs.Add("buttons", box value)
        state

    /// Array of columns to be displayed in the picker.
    [<CustomOperation("columns")>]
    member _.Columns(state: BuilderState, value: string) =
        state.Attrs.Add("columns", box value)
        state

    /// Additional classes to apply for custom CSS. If multiple classes are provided the
    [<CustomOperation("cssClass")>]
    member _.CssClass(state: BuilderState, value: string) =
        state.Attrs.Add("css-class", box value)
        state

    /// Number of milliseconds to wait before dismissing the picker.
    [<CustomOperation("duration")>]
    member _.Duration(state: BuilderState, value: float) =
        state.Attrs.Add("duration", box value)
        state

    /// Animation to use when the picker is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// Additional attributes to pass to the picker.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// If `true`, the picker will open. If `false`, the picker will close. Use this if 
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

    /// Animation to use when the picker is dismissed.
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

    /// If `true`, a backdrop will be displayed behind the picker.
    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("show-backdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-backdrop", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the picker to open when c
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the picker has dismissed. Shorthand for ionPickerDidDismiss.
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the picker has presented. Shorthand for ionPickerWillDismiss.
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the picker has dismissed.
    [<CustomOperation("onIonPickerDidDismiss")>]
    member _.OnIonPickerDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonPickerDidDismiss", box handler)
        state

    /// Emitted after the picker has presented.
    [<CustomOperation("onIonPickerDidPresent")>]
    member _.OnIonPickerDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerDidPresent", box handler)
        state

    /// Emitted before the picker has dismissed.
    [<CustomOperation("onIonPickerWillDismiss")>]
    member _.OnIonPickerWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonPickerWillDismiss", box handler)
        state

    /// Emitted before the picker has presented.
    [<CustomOperation("onIonPickerWillPresent")>]
    member _.OnIonPickerWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerWillPresent", box handler)
        state

    /// Emitted before the picker has dismissed. Shorthand for ionPickerWillDismiss.
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the picker has presented. Shorthand for ionPickerWillPresent.
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
