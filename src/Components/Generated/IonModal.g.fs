// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-modal>
/// 
type IonModalBuilder() =
    inherit IonBuilderBase("ion-modal")

    /// If `true`, the modal will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// A decimal value between 0 and 1 that indicates the point after which the backdro
    [<CustomOperation("backdropBreakpoint")>]
    member _.BackdropBreakpoint(state: BuilderState, value: float) =
        state.Attrs.Add("backdrop-breakpoint", box value)
        state

    /// If `true`, the modal will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// The breakpoints to use when creating a sheet modal. Each value in the array must
    [<CustomOperation("breakpoints")>]
    member _.Breakpoints(state: BuilderState, value: float) =
        state.Attrs.Add("breakpoints", box value)
        state

    /// Determines whether or not a modal can dismiss when calling the `dismiss` method.
    [<CustomOperation("canDismiss")>]
    member _.CanDismiss(state: BuilderState, value: obj) =
        state.Attrs.Add("can-dismiss", box value)
        state

    /// Animation to use when the modal is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// Controls whether scrolling or dragging within the sheet modal expands it to a la
    [<CustomOperation("expandToScroll")>]
    member _.ExpandToScroll(state: BuilderState, value: bool) =
        state.Attrs.Add("expand-to-scroll", box value)
        state

    [<CustomOperation("expandToScroll'")>]
    member _.ExpandToScrollReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("expand-to-scroll", box accessor)
        state

    /// If `true`, focus will not be allowed to move outside of this overlay. If `false`
    [<CustomOperation("focusTrap")>]
    member _.FocusTrap(state: BuilderState, value: bool) =
        state.Attrs.Add("focus-trap", box value)
        state

    [<CustomOperation("focusTrap'")>]
    member _.FocusTrapReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("focus-trap", box accessor)
        state

    /// The horizontal line that displays at the top of a sheet modal. It is `true` by d
    [<CustomOperation("handle")>]
    member _.Handle(state: BuilderState, value: bool) =
        state.Attrs.Add("handle", box value)
        state

    [<CustomOperation("handle'")>]
    member _.HandleReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("handle", box accessor)
        state

    /// The interaction behavior for the sheet modal when the handle is pressed.  Defaul
    [<CustomOperation("handleBehavior")>]
    member _.HandleBehavior(state: BuilderState, value: HandleBehavior) =
        state.Attrs.Add("handle-behavior", box value)
        state

    [<CustomOperation("handleBehaviorStr")>]
    member _.HandleBehaviorStr(state: BuilderState, value: string) =
        state.Attrs.Add("handle-behavior", box value)
        state

    /// Additional attributes to pass to the modal.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// A decimal value between 0 and 1 that indicates the initial point the modal will 
    [<CustomOperation("initialBreakpoint")>]
    member _.InitialBreakpoint(state: BuilderState, value: float) =
        state.Attrs.Add("initial-breakpoint", box value)
        state

    /// If `true`, the modal will open. If `false`, the modal will close. Use this if yo
    [<CustomOperation("isOpen")>]
    member _.IsOpen(state: BuilderState, value: bool) =
        state.Attrs.Add("is-open", box value)
        state

    [<CustomOperation("isOpen'")>]
    member _.IsOpenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("is-open", box accessor)
        state

    /// If `true`, the component passed into `ion-modal` will automatically be mounted w
    [<CustomOperation("keepContentsMounted")>]
    member _.KeepContentsMounted(state: BuilderState, value: bool) =
        state.Attrs.Add("keep-contents-mounted", box value)
        state

    [<CustomOperation("keepContentsMounted'")>]
    member _.KeepContentsMountedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("keep-contents-mounted", box accessor)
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

    /// Animation to use when the modal is dismissed.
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

    /// The element that presented the modal. This is used for card presentation effects
    [<CustomOperation("presentingElement")>]
    member _.PresentingElement(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("presentingElement", box value)
        state

    /// If `true`, a backdrop will be displayed behind the modal. This property controls
    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("show-backdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-backdrop", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the modal to open when cl
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Emitted after the modal has dismissed. Shorthand for ionModalDidDismiss.
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the modal has presented. Shorthand for ionModalDidPresent.
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the modal breakpoint has changed.
    [<CustomOperation("onIonBreakpointDidChange")>]
    member _.OnIonBreakpointDidChange(state: BuilderState, handler: (CustomEvent<ModalBreakpointChangeEventDetail> -> unit)) =
        state.Attrs.Add("onIonBreakpointDidChange", box handler)
        state

    /// Emitted after the modal has dismissed.
    [<CustomOperation("onIonModalDidDismiss")>]
    member _.OnIonModalDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonModalDidDismiss", box handler)
        state

    /// Emitted after the modal has presented.
    [<CustomOperation("onIonModalDidPresent")>]
    member _.OnIonModalDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalDidPresent", box handler)
        state

    /// Emitted before the modal has dismissed.
    [<CustomOperation("onIonModalWillDismiss")>]
    member _.OnIonModalWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonModalWillDismiss", box handler)
        state

    /// Emitted before the modal has presented.
    [<CustomOperation("onIonModalWillPresent")>]
    member _.OnIonModalWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonModalWillPresent", box handler)
        state

    /// Emitted before the modal has dismissed. Shorthand for ionModalWillDismiss.
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the modal has presented. Shorthand for ionModalWillPresent.
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
