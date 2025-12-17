// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-modal>
type IonModalBuilder() =
    inherit IonBuilderBase("ion-modal")

    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    [<CustomOperation("backdropBreakpoint")>]
    member _.BackdropBreakpoint(state: BuilderState, value: float) =
        state.Attrs.Add("backdropBreakpoint", box value)
        state

    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdropDismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdropDismiss", box accessor)
        state

    [<CustomOperation("breakpoints")>]
    member _.Breakpoints(state: BuilderState, value: float) =
        state.Attrs.Add("breakpoints", box value)
        state

    [<CustomOperation("canDismiss")>]
    member _.CanDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("canDismiss", box value)
        state

    [<CustomOperation("canDismiss'")>]
    member _.CanDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("canDismiss", box accessor)
        state

    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: string) =
        state.Attrs.Add("enterAnimation", box value)
        state

    [<CustomOperation("expandToScroll")>]
    member _.ExpandToScroll(state: BuilderState, value: bool) =
        state.Attrs.Add("expandToScroll", box value)
        state

    [<CustomOperation("expandToScroll'")>]
    member _.ExpandToScrollReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("expandToScroll", box accessor)
        state

    [<CustomOperation("focusTrap")>]
    member _.FocusTrap(state: BuilderState, value: bool) =
        state.Attrs.Add("focusTrap", box value)
        state

    [<CustomOperation("focusTrap'")>]
    member _.FocusTrapReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("focusTrap", box accessor)
        state

    [<CustomOperation("handle")>]
    member _.Handle(state: BuilderState, value: bool) =
        state.Attrs.Add("handle", box value)
        state

    [<CustomOperation("handle'")>]
    member _.HandleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("handle", box accessor)
        state

    [<CustomOperation("handleBehavior")>]
    member _.HandleBehavior(state: BuilderState, value: string) =
        state.Attrs.Add("handleBehavior", box value)
        state

    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: string) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    [<CustomOperation("initialBreakpoint")>]
    member _.InitialBreakpoint(state: BuilderState, value: float) =
        state.Attrs.Add("initialBreakpoint", box value)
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

    [<CustomOperation("onIonBreakpointDidChange")>]
    member _.OnIonBreakpointDidChange(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonBreakpointDidChange", box value)
        state

    [<CustomOperation("onIonModalDidDismiss")>]
    member _.OnIonModalDidDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalDidDismiss", box value)
        state

    [<CustomOperation("onIonModalDidPresent")>]
    member _.OnIonModalDidPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalDidPresent", box value)
        state

    [<CustomOperation("onIonModalWillDismiss")>]
    member _.OnIonModalWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalWillDismiss", box value)
        state

    [<CustomOperation("onIonModalWillPresent")>]
    member _.OnIonModalWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalWillPresent", box value)
        state

    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillDismiss", box value)
        state

    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box value)
        state

    [<CustomOperation("presentingElement")>]
    member _.PresentingElement(state: BuilderState, value: string) =
        state.Attrs.Add("presentingElement", box value)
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
