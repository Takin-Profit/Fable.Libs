// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-popover>
type IonPopoverBuilder() =
    inherit IonBuilderBase("ion-popover")

    [<CustomOperation("alignment")>]
    member _.Alignment(state: BuilderState, value: string) =
        state.Attrs.Add("alignment", box value)
        state

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("arrow")>]
    member _.Arrow(state: BuilderState, value: bool) =
        state.Attrs.Add("arrow", box value)
        state

    [<CustomOperation("arrow'")>]
    member _.ArrowReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("arrow", box accessor)
        state

    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdropDismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdropDismiss", box accessor)
        state

    [<CustomOperation("component")>]
    member _.Component(state: BuilderState, value: string) =
        state.Attrs.Add("component", box value)
        state

    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: string) =
        state.Attrs.Add("componentProps", box value)
        state

    [<CustomOperation("dismissOnSelect")>]
    member _.DismissOnSelect(state: BuilderState, value: bool) =
        state.Attrs.Add("dismissOnSelect", box value)
        state

    [<CustomOperation("dismissOnSelect'")>]
    member _.DismissOnSelectReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("dismissOnSelect", box accessor)
        state

    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("enterAnimation", box value)
        state

    [<CustomOperation("event")>]
    member _.Event(state: BuilderState, value: string) =
        state.Attrs.Add("event", box value)
        state

    [<CustomOperation("focusTrap")>]
    member _.FocusTrap(state: BuilderState, value: bool) =
        state.Attrs.Add("focusTrap", box value)
        state

    [<CustomOperation("focusTrap'")>]
    member _.FocusTrapReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("focusTrap", box accessor)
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

    [<CustomOperation("keepContentsMounted")>]
    member _.KeepContentsMounted(state: BuilderState, value: bool) =
        state.Attrs.Add("keepContentsMounted", box value)
        state

    [<CustomOperation("keepContentsMounted'")>]
    member _.KeepContentsMountedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("keepContentsMounted", box accessor)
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

    [<CustomOperation("onIonPopoverDidDismiss")>]
    member _.OnIonPopoverDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverDidDismiss", box value)
        state

    [<CustomOperation("onIonPopoverDidPresent")>]
    member _.OnIonPopoverDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverDidPresent", box value)
        state

    [<CustomOperation("onIonPopoverWillDismiss")>]
    member _.OnIonPopoverWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverWillDismiss", box value)
        state

    [<CustomOperation("onIonPopoverWillPresent")>]
    member _.OnIonPopoverWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverWillPresent", box value)
        state

    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillDismiss", box value)
        state

    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box value)
        state

    [<CustomOperation("reference")>]
    member _.Reference(state: BuilderState, value: string) =
        state.Attrs.Add("reference", box value)
        state

    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("showBackdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("showBackdrop", box accessor)
        state

    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state

    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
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

    [<CustomOperation("triggerAction")>]
    member _.TriggerAction(state: BuilderState, value: string) =
        state.Attrs.Add("triggerAction", box value)
        state
