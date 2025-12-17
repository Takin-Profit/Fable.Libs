// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-picker-legacy>
type IonPickerLegacyBuilder() =
    inherit IonBuilderBase("ion-picker-legacy")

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

    [<CustomOperation("columns")>]
    member _.Columns(state: BuilderState, value: obj array) =
        state.Attrs.Add("columns", box value)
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

    [<CustomOperation("onIonPickerDidDismiss")>]
    member _.OnIonPickerDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerDidDismiss", box value)
        state

    [<CustomOperation("onIonPickerDidPresent")>]
    member _.OnIonPickerDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerDidPresent", box value)
        state

    [<CustomOperation("onIonPickerWillDismiss")>]
    member _.OnIonPickerWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerWillDismiss", box value)
        state

    [<CustomOperation("onIonPickerWillPresent")>]
    member _.OnIonPickerWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPickerWillPresent", box value)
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

    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state
