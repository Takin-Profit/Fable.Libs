// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-popover>
/// 
type IonPopoverBuilder() =
    inherit IonBuilderBase("ion-popover")

    /// Describes how to align the popover content with the `reference` point. Defaults 
    [<CustomOperation("alignment")>]
    member _.Alignment(state: BuilderState, value: string) =
        state.Attrs.Add("alignment", box value)
        state

    /// If `true`, the popover will animate.
    [<CustomOperation("animated")>]
    member _.Animated(state: BuilderState, value: bool) =
        state.Attrs.Add("animated", box value)
        state

    [<CustomOperation("animated'")>]
    member _.AnimatedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("animated", box accessor)
        state

    /// If `true`, the popover will display an arrow that points at the `reference` when
    [<CustomOperation("arrow")>]
    member _.Arrow(state: BuilderState, value: bool) =
        state.Attrs.Add("arrow", box value)
        state

    [<CustomOperation("arrow'")>]
    member _.ArrowReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("arrow", box accessor)
        state

    /// If `true`, the popover will be dismissed when the backdrop is clicked.
    [<CustomOperation("backdropDismiss")>]
    member _.BackdropDismiss(state: BuilderState, value: bool) =
        state.Attrs.Add("backdrop-dismiss", box value)
        state

    [<CustomOperation("backdropDismiss'")>]
    member _.BackdropDismissReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("backdrop-dismiss", box accessor)
        state

    /// The component to display inside of the popover. You only need to use this if you
    [<CustomOperation("component'")>]
    member _.Component(state: BuilderState, value: Browser.Types.HTMLElement) =
        state.Attrs.Add("component", box value)
        state

    /// The data to pass to the popover component. You only need to use this if you are 
    [<CustomOperation("componentProps")>]
    member _.ComponentProps(state: BuilderState, value: obj) =
        state.Attrs.Add("componentProps", box value)
        state

    /// If `true`, the popover will be automatically dismissed when the content has been
    [<CustomOperation("dismissOnSelect")>]
    member _.DismissOnSelect(state: BuilderState, value: bool) =
        state.Attrs.Add("dismiss-on-select", box value)
        state

    [<CustomOperation("dismissOnSelect'")>]
    member _.DismissOnSelectReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("dismiss-on-select", box accessor)
        state

    /// Animation to use when the popover is presented.
    [<CustomOperation("enterAnimation")>]
    member _.EnterAnimation(state: BuilderState, value: obj) =
        state.Attrs.Add("enterAnimation", box value)
        state

    /// The event to pass to the popover animation.
    [<CustomOperation("event")>]
    member _.Event(state: BuilderState, value: string) =
        state.Attrs.Add("event", box value)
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

    /// Additional attributes to pass to the popover.
    [<CustomOperation("htmlAttributes")>]
    member _.HtmlAttributes(state: BuilderState, value: obj) =
        state.Attrs.Add("htmlAttributes", box value)
        state

    /// If `true`, the popover will open. If `false`, the popover will close. Use this i
    [<CustomOperation("isOpen")>]
    member _.IsOpen(state: BuilderState, value: bool) =
        state.Attrs.Add("is-open", box value)
        state

    [<CustomOperation("isOpen'")>]
    member _.IsOpenReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("is-open", box accessor)
        state

    /// If `true`, the component passed into `ion-popover` will automatically be mounted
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

    /// Animation to use when the popover is dismissed.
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

    /// Describes what to position the popover relative to. If `"trigger"`, the popover 
    [<CustomOperation("reference")>]
    member _.Reference(state: BuilderState, value: string) =
        state.Attrs.Add("reference", box value)
        state

    /// If `true`, a backdrop will be displayed behind the popover. This property contro
    [<CustomOperation("showBackdrop")>]
    member _.ShowBackdrop(state: BuilderState, value: bool) =
        state.Attrs.Add("show-backdrop", box value)
        state

    [<CustomOperation("showBackdrop'")>]
    member _.ShowBackdropReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("show-backdrop", box accessor)
        state

    /// Describes which side of the `reference` point to position the popover on. The `"
    [<CustomOperation("side")>]
    member _.Side(state: BuilderState, value: string) =
        state.Attrs.Add("side", box value)
        state

    /// Describes how to calculate the popover width. If `"cover"`, the popover width wi
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// If `true`, the popover will be translucent. Only applies when the mode is `"ios"
    [<CustomOperation("translucent")>]
    member _.Translucent(state: BuilderState, value: bool) =
        state.Attrs.Add("translucent", box value)
        state

    [<CustomOperation("translucent'")>]
    member _.TranslucentReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("translucent", box accessor)
        state

    /// An ID corresponding to the trigger element that causes the popover to open. Use 
    [<CustomOperation("trigger")>]
    member _.Trigger(state: BuilderState, value: string) =
        state.Attrs.Add("trigger", box value)
        state

    /// Describes what kind of interaction with the trigger that should cause the popove
    [<CustomOperation("triggerAction")>]
    member _.TriggerAction(state: BuilderState, value: string) =
        state.Attrs.Add("trigger-action", box value)
        state

    /// Emitted after the popover has dismissed. Shorthand for ionPopoverDidDismiss.
    [<CustomOperation("onDidDismiss")>]
    member _.OnDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onDidDismiss", box handler)
        state

    /// Emitted after the popover has presented. Shorthand for ionPopoverWillDismiss.
    [<CustomOperation("onDidPresent")>]
    member _.OnDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onDidPresent", box handler)
        state

    /// Emitted after the popover has dismissed.
    [<CustomOperation("onIonPopoverDidDismiss")>]
    member _.OnIonPopoverDidDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonPopoverDidDismiss", box handler)
        state

    /// Emitted after the popover has presented.
    [<CustomOperation("onIonPopoverDidPresent")>]
    member _.OnIonPopoverDidPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverDidPresent", box handler)
        state

    /// Emitted before the popover has dismissed.
    [<CustomOperation("onIonPopoverWillDismiss")>]
    member _.OnIonPopoverWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onIonPopoverWillDismiss", box handler)
        state

    /// Emitted before the popover has presented.
    [<CustomOperation("onIonPopoverWillPresent")>]
    member _.OnIonPopoverWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonPopoverWillPresent", box handler)
        state

    /// Emitted before the popover has dismissed. Shorthand for ionPopoverWillDismiss.
    [<CustomOperation("onWillDismiss")>]
    member _.OnWillDismiss(state: BuilderState, handler: (CustomEvent<OverlayEventDetail<obj>> -> unit)) =
        state.Attrs.Add("onWillDismiss", box handler)
        state

    /// Emitted before the popover has presented. Shorthand for ionPopoverWillPresent.
    [<CustomOperation("onWillPresent")>]
    member _.OnWillPresent(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onWillPresent", box handler)
        state
