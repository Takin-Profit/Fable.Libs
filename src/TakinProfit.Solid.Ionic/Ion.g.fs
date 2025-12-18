// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/ionic/GenerateIonicComponents.fsx
// Generated: 2025-12-18 17:06:41

namespace TakinProfit.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// ============================================================================
// DEFINE CUSTOM ELEMENT IMPORTS
// ============================================================================

[<AutoOpen>]
module private IonInternal =
    [<Import("defineCustomElement", "@ionic/core/components/ion-accordion")>]
    let defineIonAccordion: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-accordion-group")>]
    let defineIonAccordionGroup: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-action-sheet")>]
    let defineIonActionSheet: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-alert")>]
    let defineIonAlert: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-app")>]
    let defineIonApp: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-avatar")>]
    let defineIonAvatar: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-back-button")>]
    let defineIonBackButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-backdrop")>]
    let defineIonBackdrop: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-badge")>]
    let defineIonBadge: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-breadcrumb")>]
    let defineIonBreadcrumb: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-breadcrumbs")>]
    let defineIonBreadcrumbs: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-button")>]
    let defineIonButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-buttons")>]
    let defineIonButtons: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-card")>]
    let defineIonCard: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-card-content")>]
    let defineIonCardContent: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-card-header")>]
    let defineIonCardHeader: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-card-subtitle")>]
    let defineIonCardSubtitle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-card-title")>]
    let defineIonCardTitle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-checkbox")>]
    let defineIonCheckbox: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-chip")>]
    let defineIonChip: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-col")>]
    let defineIonCol: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-content")>]
    let defineIonContent: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-datetime")>]
    let defineIonDatetime: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-datetime-button")>]
    let defineIonDatetimeButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-fab")>]
    let defineIonFab: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-fab-button")>]
    let defineIonFabButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-fab-list")>]
    let defineIonFabList: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-footer")>]
    let defineIonFooter: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-grid")>]
    let defineIonGrid: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-header")>]
    let defineIonHeader: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-img")>]
    let defineIonImg: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-infinite-scroll")>]
    let defineIonInfiniteScroll: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-infinite-scroll-content")>]
    let defineIonInfiniteScrollContent: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-input")>]
    let defineIonInput: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-input-otp")>]
    let defineIonInputOtp: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-input-password-toggle")>]
    let defineIonInputPasswordToggle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item")>]
    let defineIonItem: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item-divider")>]
    let defineIonItemDivider: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item-group")>]
    let defineIonItemGroup: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item-option")>]
    let defineIonItemOption: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item-options")>]
    let defineIonItemOptions: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-item-sliding")>]
    let defineIonItemSliding: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-label")>]
    let defineIonLabel: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-list")>]
    let defineIonList: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-list-header")>]
    let defineIonListHeader: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-loading")>]
    let defineIonLoading: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-menu")>]
    let defineIonMenu: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-menu-button")>]
    let defineIonMenuButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-menu-toggle")>]
    let defineIonMenuToggle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-modal")>]
    let defineIonModal: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-nav")>]
    let defineIonNav: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-nav-link")>]
    let defineIonNavLink: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-note")>]
    let defineIonNote: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-picker")>]
    let defineIonPicker: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-picker-column")>]
    let defineIonPickerColumn: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-picker-column-option")>]
    let defineIonPickerColumnOption: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-picker-legacy")>]
    let defineIonPickerLegacy: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-popover")>]
    let defineIonPopover: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-progress-bar")>]
    let defineIonProgressBar: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-radio")>]
    let defineIonRadio: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-radio-group")>]
    let defineIonRadioGroup: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-range")>]
    let defineIonRange: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-refresher")>]
    let defineIonRefresher: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-refresher-content")>]
    let defineIonRefresherContent: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-reorder")>]
    let defineIonReorder: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-reorder-group")>]
    let defineIonReorderGroup: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-ripple-effect")>]
    let defineIonRippleEffect: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-route")>]
    let defineIonRoute: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-route-redirect")>]
    let defineIonRouteRedirect: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-router")>]
    let defineIonRouter: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-router-link")>]
    let defineIonRouterLink: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-router-outlet")>]
    let defineIonRouterOutlet: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-row")>]
    let defineIonRow: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-searchbar")>]
    let defineIonSearchbar: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-segment")>]
    let defineIonSegment: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-segment-button")>]
    let defineIonSegmentButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-segment-content")>]
    let defineIonSegmentContent: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-segment-view")>]
    let defineIonSegmentView: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-select")>]
    let defineIonSelect: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-select-modal")>]
    let defineIonSelectModal: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-select-option")>]
    let defineIonSelectOption: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-skeleton-text")>]
    let defineIonSkeletonText: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-spinner")>]
    let defineIonSpinner: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-split-pane")>]
    let defineIonSplitPane: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-tab")>]
    let defineIonTab: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-tab-bar")>]
    let defineIonTabBar: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-tab-button")>]
    let defineIonTabButton: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-tabs")>]
    let defineIonTabs: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-text")>]
    let defineIonText: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-textarea")>]
    let defineIonTextarea: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-thumbnail")>]
    let defineIonThumbnail: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-title")>]
    let defineIonTitle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-toast")>]
    let defineIonToast: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-toggle")>]
    let defineIonToggle: unit -> unit = jsNative

    [<Import("defineCustomElement", "@ionic/core/components/ion-toolbar")>]
    let defineIonToolbar: unit -> unit = jsNative

// ============================================================================
// ION MODULE - Function-based component builders
// ============================================================================

/// Ionic components using function-based API with optional parameters.
/// Props are passed as function params to preserve SolidJS reactivity.
/// Children are collected via ElementBuilder computation expression.
type Ion =
    /// <summary></summary>
    static member accordion (
            ?disabled: bool,
            ?mode: IonMode,
            ?readonly: bool,
            ?toggleIcon: string,
            ?toggleIconSlot: string,
            ?value: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonAccordion()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, mode, readonly, toggleIcon, toggleIconSlot, value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-accordion
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:readonly": $2} : {})}
            {...($3 !== undefined ? {"prop:toggleIcon": $3} : {})}
            {...($4 !== undefined ? {"prop:toggleIconSlot": $4} : {})}
            {...($5 !== undefined ? {"prop:value": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-accordion>;
    })()"""
        )

    /// <summary></summary>
    static member accordionGroup (
            ?animated: bool,
            ?disabled: bool,
            ?expand: string,
            ?mode: IonMode,
            ?multiple: bool,
            ?readonly: bool,
            ?value: string,
            ?onIonChange: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonAccordionGroup()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, disabled, expand, mode, multiple, readonly, value, onIonChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-accordion-group
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:expand": $2} : {})}
            {...($3 !== undefined ? {"prop:mode": $3} : {})}
            {...($4 !== undefined ? {"prop:multiple": $4} : {})}
            {...($5 !== undefined ? {"prop:readonly": $5} : {})}
            {...($6 !== undefined ? {"prop:value": $6} : {})}
            {...($7 !== undefined ? {"on:ionChange": $7} : {})}
            {...($8 !== undefined ? {"on:click": $8} : {})}
            {...($9 !== undefined ? {"on:dblclick": $9} : {})}
            {...($10 !== undefined ? {"on:mousedown": $10} : {})}
            {...($11 !== undefined ? {"on:mouseup": $11} : {})}
            {...($12 !== undefined ? {"on:mouseenter": $12} : {})}
            {...($13 !== undefined ? {"on:mouseleave": $13} : {})}
            {...($14 !== undefined ? {"on:mousemove": $14} : {})}
            {...($15 !== undefined ? {"on:mouseover": $15} : {})}
            {...($16 !== undefined ? {"on:mouseout": $16} : {})}
            {...($17 !== undefined ? {"on:contextmenu": $17} : {})}
            {...($18 !== undefined ? {"on:keydown": $18} : {})}
            {...($19 !== undefined ? {"on:keyup": $19} : {})}
            {...($20 !== undefined ? {"on:keypress": $20} : {})}
            {...($21 !== undefined ? {"on:focus": $21} : {})}
            {...($22 !== undefined ? {"on:blur": $22} : {})}
            {...($23 !== undefined ? {"on:input": $23} : {})}
            {...($24 !== undefined ? {"on:change": $24} : {})}
            {...($25 !== undefined ? {"on:submit": $25} : {})}
            {...($26 !== undefined ? {"on:scroll": $26} : {})}
            {...($27 !== undefined ? {"on:wheel": $27} : {})}
            {...($28 !== undefined ? {"on:touchstart": $28} : {})}
            {...($29 !== undefined ? {"on:touchmove": $29} : {})}
            {...($30 !== undefined ? {"on:touchend": $30} : {})}
            {...($31 !== undefined ? {"on:touchcancel": $31} : {})}
            {...($32 !== undefined ? {"on:pointerdown": $32} : {})}
            {...($33 !== undefined ? {"on:pointerup": $33} : {})}
            {...($34 !== undefined ? {"on:pointermove": $34} : {})}
            {...($35 !== undefined ? {"on:pointerenter": $35} : {})}
            {...($36 !== undefined ? {"on:pointerleave": $36} : {})}
            {...($37 !== undefined ? {"on:pointercancel": $37} : {})}
            {...($38 !== undefined ? {class: $38} : {})}
            {...($39 !== undefined ? {style: $39} : {})}
            {...($40 !== undefined ? {slot: $40} : {})}
            {...($41 !== undefined ? {id: $41} : {})}
            {...$44}
            {...$45}
            {...$46}
            {...($47 !== undefined ? {classList: $47} : {})}
            ref={$42}
        >{$43}</ion-accordion-group>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the action sheet group</para>
    /// <para>--button-background - Background of the action sheet button</para>
    /// <para>--button-background-activated - Background of the action sheet button when pressed. Note: setting this will interfere with the Material Design ripple.</para>
    /// <para>--button-background-activated-opacity - Opacity of the action sheet button background when pressed</para>
    /// <para>--button-background-focused - Background of the action sheet button when tabbed to</para>
    /// <para>--button-background-focused-opacity - Opacity of the action sheet button background when tabbed to</para>
    /// <para>--button-background-hover - Background of the action sheet button on hover</para>
    /// <para>--button-background-hover-opacity - Opacity of the action sheet button background on hover</para>
    /// <para>--button-background-selected - Background of the selected action sheet button</para>
    /// <para>... and 14 more CSS properties</para>
    /// </remarks>
    static member actionSheet (
            ?animated: bool,
            ?backdropDismiss: bool,
            ?buttons: string,
            ?cssClass: string,
            ?enterAnimation: obj,
            ?header: string,
            ?htmlAttributes: obj,
            ?isOpen: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?mode: IonMode,
            ?subHeader: string,
            ?translucent: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonActionSheetDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonActionSheetDidPresent: Browser.Types.Event -> unit,
            ?onIonActionSheetWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonActionSheetWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonActionSheet()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, backdropDismiss, buttons, cssClass, enterAnimation, header, htmlAttributes, isOpen, keyboardClose, leaveAnimation, mode, subHeader, translucent, trigger, onDidDismiss, onDidPresent, onIonActionSheetDidDismiss, onIonActionSheetDidPresent, onIonActionSheetWillDismiss, onIonActionSheetWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-action-sheet
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:backdropDismiss": $1} : {})}
            {...($2 !== undefined ? {"prop:buttons": $2} : {})}
            {...($3 !== undefined ? {"prop:cssClass": $3} : {})}
            {...($4 !== undefined ? {"prop:enterAnimation": $4} : {})}
            {...($5 !== undefined ? {"prop:header": $5} : {})}
            {...($6 !== undefined ? {"prop:htmlAttributes": $6} : {})}
            {...($7 !== undefined ? {"prop:isOpen": $7} : {})}
            {...($8 !== undefined ? {"prop:keyboardClose": $8} : {})}
            {...($9 !== undefined ? {"prop:leaveAnimation": $9} : {})}
            {...($10 !== undefined ? {"prop:mode": $10} : {})}
            {...($11 !== undefined ? {"prop:subHeader": $11} : {})}
            {...($12 !== undefined ? {"prop:translucent": $12} : {})}
            {...($13 !== undefined ? {"prop:trigger": $13} : {})}
            {...($14 !== undefined ? {"on:didDismiss": $14} : {})}
            {...($15 !== undefined ? {"on:didPresent": $15} : {})}
            {...($16 !== undefined ? {"on:ionActionSheetDidDismiss": $16} : {})}
            {...($17 !== undefined ? {"on:ionActionSheetDidPresent": $17} : {})}
            {...($18 !== undefined ? {"on:ionActionSheetWillDismiss": $18} : {})}
            {...($19 !== undefined ? {"on:ionActionSheetWillPresent": $19} : {})}
            {...($20 !== undefined ? {"on:willDismiss": $20} : {})}
            {...($21 !== undefined ? {"on:willPresent": $21} : {})}
            {...($22 !== undefined ? {"on:click": $22} : {})}
            {...($23 !== undefined ? {"on:dblclick": $23} : {})}
            {...($24 !== undefined ? {"on:mousedown": $24} : {})}
            {...($25 !== undefined ? {"on:mouseup": $25} : {})}
            {...($26 !== undefined ? {"on:mouseenter": $26} : {})}
            {...($27 !== undefined ? {"on:mouseleave": $27} : {})}
            {...($28 !== undefined ? {"on:mousemove": $28} : {})}
            {...($29 !== undefined ? {"on:mouseover": $29} : {})}
            {...($30 !== undefined ? {"on:mouseout": $30} : {})}
            {...($31 !== undefined ? {"on:contextmenu": $31} : {})}
            {...($32 !== undefined ? {"on:keydown": $32} : {})}
            {...($33 !== undefined ? {"on:keyup": $33} : {})}
            {...($34 !== undefined ? {"on:keypress": $34} : {})}
            {...($35 !== undefined ? {"on:focus": $35} : {})}
            {...($36 !== undefined ? {"on:blur": $36} : {})}
            {...($37 !== undefined ? {"on:input": $37} : {})}
            {...($38 !== undefined ? {"on:change": $38} : {})}
            {...($39 !== undefined ? {"on:submit": $39} : {})}
            {...($40 !== undefined ? {"on:scroll": $40} : {})}
            {...($41 !== undefined ? {"on:wheel": $41} : {})}
            {...($42 !== undefined ? {"on:touchstart": $42} : {})}
            {...($43 !== undefined ? {"on:touchmove": $43} : {})}
            {...($44 !== undefined ? {"on:touchend": $44} : {})}
            {...($45 !== undefined ? {"on:touchcancel": $45} : {})}
            {...($46 !== undefined ? {"on:pointerdown": $46} : {})}
            {...($47 !== undefined ? {"on:pointerup": $47} : {})}
            {...($48 !== undefined ? {"on:pointermove": $48} : {})}
            {...($49 !== undefined ? {"on:pointerenter": $49} : {})}
            {...($50 !== undefined ? {"on:pointerleave": $50} : {})}
            {...($51 !== undefined ? {"on:pointercancel": $51} : {})}
            {...($52 !== undefined ? {class: $52} : {})}
            {...($53 !== undefined ? {style: $53} : {})}
            {...($54 !== undefined ? {slot: $54} : {})}
            {...($55 !== undefined ? {id: $55} : {})}
            {...$58}
            {...$59}
            {...$60}
            {...($61 !== undefined ? {classList: $61} : {})}
            ref={$56}
        >{$57}</ion-action-sheet>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the alert</para>
    /// <para>--height - Height of the alert</para>
    /// <para>--max-height - Maximum height of the alert</para>
    /// <para>--max-width - Maximum width of the alert</para>
    /// <para>--min-height - Minimum height of the alert</para>
    /// <para>--min-width - Minimum width of the alert</para>
    /// <para>--width - Width of the alert</para>
    /// </remarks>
    static member alert (
            ?animated: bool,
            ?backdropDismiss: bool,
            ?buttons: string,
            ?cssClass: string,
            ?enterAnimation: obj,
            ?header: string,
            ?htmlAttributes: obj,
            ?inputs: string,
            ?isOpen: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?message: string,
            ?mode: IonMode,
            ?subHeader: string,
            ?translucent: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonAlertDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonAlertDidPresent: Browser.Types.Event -> unit,
            ?onIonAlertWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonAlertWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonAlert()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, backdropDismiss, buttons, cssClass, enterAnimation, header, htmlAttributes, inputs, isOpen, keyboardClose, leaveAnimation, message, mode, subHeader, translucent, trigger, onDidDismiss, onDidPresent, onIonAlertDidDismiss, onIonAlertDidPresent, onIonAlertWillDismiss, onIonAlertWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-alert
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:backdropDismiss": $1} : {})}
            {...($2 !== undefined ? {"prop:buttons": $2} : {})}
            {...($3 !== undefined ? {"prop:cssClass": $3} : {})}
            {...($4 !== undefined ? {"prop:enterAnimation": $4} : {})}
            {...($5 !== undefined ? {"prop:header": $5} : {})}
            {...($6 !== undefined ? {"prop:htmlAttributes": $6} : {})}
            {...($7 !== undefined ? {"prop:inputs": $7} : {})}
            {...($8 !== undefined ? {"prop:isOpen": $8} : {})}
            {...($9 !== undefined ? {"prop:keyboardClose": $9} : {})}
            {...($10 !== undefined ? {"prop:leaveAnimation": $10} : {})}
            {...($11 !== undefined ? {"prop:message": $11} : {})}
            {...($12 !== undefined ? {"prop:mode": $12} : {})}
            {...($13 !== undefined ? {"prop:subHeader": $13} : {})}
            {...($14 !== undefined ? {"prop:translucent": $14} : {})}
            {...($15 !== undefined ? {"prop:trigger": $15} : {})}
            {...($16 !== undefined ? {"on:didDismiss": $16} : {})}
            {...($17 !== undefined ? {"on:didPresent": $17} : {})}
            {...($18 !== undefined ? {"on:ionAlertDidDismiss": $18} : {})}
            {...($19 !== undefined ? {"on:ionAlertDidPresent": $19} : {})}
            {...($20 !== undefined ? {"on:ionAlertWillDismiss": $20} : {})}
            {...($21 !== undefined ? {"on:ionAlertWillPresent": $21} : {})}
            {...($22 !== undefined ? {"on:willDismiss": $22} : {})}
            {...($23 !== undefined ? {"on:willPresent": $23} : {})}
            {...($24 !== undefined ? {"on:click": $24} : {})}
            {...($25 !== undefined ? {"on:dblclick": $25} : {})}
            {...($26 !== undefined ? {"on:mousedown": $26} : {})}
            {...($27 !== undefined ? {"on:mouseup": $27} : {})}
            {...($28 !== undefined ? {"on:mouseenter": $28} : {})}
            {...($29 !== undefined ? {"on:mouseleave": $29} : {})}
            {...($30 !== undefined ? {"on:mousemove": $30} : {})}
            {...($31 !== undefined ? {"on:mouseover": $31} : {})}
            {...($32 !== undefined ? {"on:mouseout": $32} : {})}
            {...($33 !== undefined ? {"on:contextmenu": $33} : {})}
            {...($34 !== undefined ? {"on:keydown": $34} : {})}
            {...($35 !== undefined ? {"on:keyup": $35} : {})}
            {...($36 !== undefined ? {"on:keypress": $36} : {})}
            {...($37 !== undefined ? {"on:focus": $37} : {})}
            {...($38 !== undefined ? {"on:blur": $38} : {})}
            {...($39 !== undefined ? {"on:input": $39} : {})}
            {...($40 !== undefined ? {"on:change": $40} : {})}
            {...($41 !== undefined ? {"on:submit": $41} : {})}
            {...($42 !== undefined ? {"on:scroll": $42} : {})}
            {...($43 !== undefined ? {"on:wheel": $43} : {})}
            {...($44 !== undefined ? {"on:touchstart": $44} : {})}
            {...($45 !== undefined ? {"on:touchmove": $45} : {})}
            {...($46 !== undefined ? {"on:touchend": $46} : {})}
            {...($47 !== undefined ? {"on:touchcancel": $47} : {})}
            {...($48 !== undefined ? {"on:pointerdown": $48} : {})}
            {...($49 !== undefined ? {"on:pointerup": $49} : {})}
            {...($50 !== undefined ? {"on:pointermove": $50} : {})}
            {...($51 !== undefined ? {"on:pointerenter": $51} : {})}
            {...($52 !== undefined ? {"on:pointerleave": $52} : {})}
            {...($53 !== undefined ? {"on:pointercancel": $53} : {})}
            {...($54 !== undefined ? {class: $54} : {})}
            {...($55 !== undefined ? {style: $55} : {})}
            {...($56 !== undefined ? {slot: $56} : {})}
            {...($57 !== undefined ? {id: $57} : {})}
            {...$60}
            {...$61}
            {...$62}
            {...($63 !== undefined ? {classList: $63} : {})}
            ref={$58}
        >{$59}</ion-alert>;
    })()"""
        )

    /// <summary></summary>
    static member app (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonApp()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-app
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-app>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border-radius - Border radius of the avatar and inner image</para>
    /// </remarks>
    static member avatar (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonAvatar()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-avatar
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-avatar>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the button</para>
    /// <para>--background-focused - Background of the button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the button background when focused with the tab key</para>
    /// <para>--background-hover - Background of the button on hover</para>
    /// <para>--background-hover-opacity - Opacity of the background on hover</para>
    /// <para>--border-radius - Border radius of the button</para>
    /// <para>--color - Text color of the button</para>
    /// <para>--color-focused - Text color of the button when focused with the tab key</para>
    /// <para>--color-hover - Text color of the button on hover</para>
    /// <para>--icon-font-size - Font size of the button icon</para>
    /// <para>... and 22 more CSS properties</para>
    /// </remarks>
    static member backButton (
            ?color: IonColor,
            ?defaultHref: string,
            ?disabled: bool,
            ?icon: string,
            ?mode: IonMode,
            ?routerAnimation: obj,
            ?text: string,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonBackButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, defaultHref, disabled, icon, mode, routerAnimation, text, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-back-button
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:defaultHref": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:icon": $3} : {})}
            {...($4 !== undefined ? {"prop:mode": $4} : {})}
            {...($5 !== undefined ? {"prop:routerAnimation": $5} : {})}
            {...($6 !== undefined ? {"prop:text": $6} : {})}
            {...($7 !== undefined ? {"prop:type": $7} : {})}
            {...($8 !== undefined ? {"on:click": $8} : {})}
            {...($9 !== undefined ? {"on:dblclick": $9} : {})}
            {...($10 !== undefined ? {"on:mousedown": $10} : {})}
            {...($11 !== undefined ? {"on:mouseup": $11} : {})}
            {...($12 !== undefined ? {"on:mouseenter": $12} : {})}
            {...($13 !== undefined ? {"on:mouseleave": $13} : {})}
            {...($14 !== undefined ? {"on:mousemove": $14} : {})}
            {...($15 !== undefined ? {"on:mouseover": $15} : {})}
            {...($16 !== undefined ? {"on:mouseout": $16} : {})}
            {...($17 !== undefined ? {"on:contextmenu": $17} : {})}
            {...($18 !== undefined ? {"on:keydown": $18} : {})}
            {...($19 !== undefined ? {"on:keyup": $19} : {})}
            {...($20 !== undefined ? {"on:keypress": $20} : {})}
            {...($21 !== undefined ? {"on:focus": $21} : {})}
            {...($22 !== undefined ? {"on:blur": $22} : {})}
            {...($23 !== undefined ? {"on:input": $23} : {})}
            {...($24 !== undefined ? {"on:change": $24} : {})}
            {...($25 !== undefined ? {"on:submit": $25} : {})}
            {...($26 !== undefined ? {"on:scroll": $26} : {})}
            {...($27 !== undefined ? {"on:wheel": $27} : {})}
            {...($28 !== undefined ? {"on:touchstart": $28} : {})}
            {...($29 !== undefined ? {"on:touchmove": $29} : {})}
            {...($30 !== undefined ? {"on:touchend": $30} : {})}
            {...($31 !== undefined ? {"on:touchcancel": $31} : {})}
            {...($32 !== undefined ? {"on:pointerdown": $32} : {})}
            {...($33 !== undefined ? {"on:pointerup": $33} : {})}
            {...($34 !== undefined ? {"on:pointermove": $34} : {})}
            {...($35 !== undefined ? {"on:pointerenter": $35} : {})}
            {...($36 !== undefined ? {"on:pointerleave": $36} : {})}
            {...($37 !== undefined ? {"on:pointercancel": $37} : {})}
            {...($38 !== undefined ? {class: $38} : {})}
            {...($39 !== undefined ? {style: $39} : {})}
            {...($40 !== undefined ? {slot: $40} : {})}
            {...($41 !== undefined ? {id: $41} : {})}
            {...$44}
            {...$45}
            {...$46}
            {...($47 !== undefined ? {classList: $47} : {})}
            ref={$42}
        >{$43}</ion-back-button>;
    })()"""
        )

    /// <summary></summary>
    static member backdrop (
            ?stopPropagation: bool,
            ?tappable: bool,
            ?visible: bool,
            ?onIonBackdropTap: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonBackdrop()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (stopPropagation, tappable, visible, onIonBackdropTap, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-backdrop
            {...($0 !== undefined ? {"prop:stopPropagation": $0} : {})}
            {...($1 !== undefined ? {"prop:tappable": $1} : {})}
            {...($2 !== undefined ? {"prop:visible": $2} : {})}
            {...($3 !== undefined ? {"on:ionBackdropTap": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-backdrop>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the badge</para>
    /// <para>--color - Text color of the badge</para>
    /// <para>--padding-bottom - Bottom padding of the badge</para>
    /// <para>--padding-end - Right padding if direction is left-to-right, and left padding if direction is right-to-left of the badge</para>
    /// <para>--padding-start - Left padding if direction is left-to-right, and right padding if direction is right-to-left of the badge</para>
    /// <para>--padding-top - Top padding of the badge</para>
    /// </remarks>
    static member badge (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonBadge()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-badge
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-badge>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background-focused - Background color of the breadcrumb when focused</para>
    /// <para>--color - Text color of the breadcrumb</para>
    /// <para>--color-active - Text color of the active breadcrumb</para>
    /// <para>--color-focused - Text color of the breadcrumb when focused</para>
    /// <para>--color-hover - Text color of the breadcrumb on hover</para>
    /// </remarks>
    static member breadcrumb (
            ?active: bool,
            ?color: IonColor,
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?separator: bool,
            ?target: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonBreadcrumb()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (active, color, disabled, download, href, mode, rel, routerAnimation, routerDirection, separator, target, onIonBlur, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-breadcrumb
            {...($0 !== undefined ? {"prop:active": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:download": $3} : {})}
            {...($4 !== undefined ? {"prop:href": $4} : {})}
            {...($5 !== undefined ? {"prop:mode": $5} : {})}
            {...($6 !== undefined ? {"prop:rel": $6} : {})}
            {...($7 !== undefined ? {"prop:routerAnimation": $7} : {})}
            {...($8 !== undefined ? {"prop:routerDirection": $8} : {})}
            {...($9 !== undefined ? {"prop:separator": $9} : {})}
            {...($10 !== undefined ? {"prop:target": $10} : {})}
            {...($11 !== undefined ? {"on:ionBlur": $11} : {})}
            {...($12 !== undefined ? {"on:ionFocus": $12} : {})}
            {...($13 !== undefined ? {"on:click": $13} : {})}
            {...($14 !== undefined ? {"on:dblclick": $14} : {})}
            {...($15 !== undefined ? {"on:mousedown": $15} : {})}
            {...($16 !== undefined ? {"on:mouseup": $16} : {})}
            {...($17 !== undefined ? {"on:mouseenter": $17} : {})}
            {...($18 !== undefined ? {"on:mouseleave": $18} : {})}
            {...($19 !== undefined ? {"on:mousemove": $19} : {})}
            {...($20 !== undefined ? {"on:mouseover": $20} : {})}
            {...($21 !== undefined ? {"on:mouseout": $21} : {})}
            {...($22 !== undefined ? {"on:contextmenu": $22} : {})}
            {...($23 !== undefined ? {"on:keydown": $23} : {})}
            {...($24 !== undefined ? {"on:keyup": $24} : {})}
            {...($25 !== undefined ? {"on:keypress": $25} : {})}
            {...($26 !== undefined ? {"on:focus": $26} : {})}
            {...($27 !== undefined ? {"on:blur": $27} : {})}
            {...($28 !== undefined ? {"on:input": $28} : {})}
            {...($29 !== undefined ? {"on:change": $29} : {})}
            {...($30 !== undefined ? {"on:submit": $30} : {})}
            {...($31 !== undefined ? {"on:scroll": $31} : {})}
            {...($32 !== undefined ? {"on:wheel": $32} : {})}
            {...($33 !== undefined ? {"on:touchstart": $33} : {})}
            {...($34 !== undefined ? {"on:touchmove": $34} : {})}
            {...($35 !== undefined ? {"on:touchend": $35} : {})}
            {...($36 !== undefined ? {"on:touchcancel": $36} : {})}
            {...($37 !== undefined ? {"on:pointerdown": $37} : {})}
            {...($38 !== undefined ? {"on:pointerup": $38} : {})}
            {...($39 !== undefined ? {"on:pointermove": $39} : {})}
            {...($40 !== undefined ? {"on:pointerenter": $40} : {})}
            {...($41 !== undefined ? {"on:pointerleave": $41} : {})}
            {...($42 !== undefined ? {"on:pointercancel": $42} : {})}
            {...($43 !== undefined ? {class: $43} : {})}
            {...($44 !== undefined ? {style: $44} : {})}
            {...($45 !== undefined ? {slot: $45} : {})}
            {...($46 !== undefined ? {id: $46} : {})}
            {...$49}
            {...$50}
            {...$51}
            {...($52 !== undefined ? {classList: $52} : {})}
            ref={$47}
        >{$48}</ion-breadcrumb>;
    })()"""
        )

    /// <summary></summary>
    static member breadcrumbs (
            ?color: IonColor,
            ?itemsAfterCollapse: float,
            ?itemsBeforeCollapse: float,
            ?maxItems: float,
            ?mode: IonMode,
            ?onIonCollapsedClick: CustomEvent<BreadcrumbCollapsedClickEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonBreadcrumbs()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, itemsAfterCollapse, itemsBeforeCollapse, maxItems, mode, onIonCollapsedClick, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-breadcrumbs
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:itemsAfterCollapse": $1} : {})}
            {...($2 !== undefined ? {"prop:itemsBeforeCollapse": $2} : {})}
            {...($3 !== undefined ? {"prop:maxItems": $3} : {})}
            {...($4 !== undefined ? {"prop:mode": $4} : {})}
            {...($5 !== undefined ? {"on:ionCollapsedClick": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-breadcrumbs>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the button</para>
    /// <para>--background-activated - Background of the button when pressed. Note: setting this will interfere with the Material Design ripple.</para>
    /// <para>--background-activated-opacity - Opacity of the button when pressed</para>
    /// <para>--background-focused - Background of the button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the button when focused with the tab key</para>
    /// <para>--background-hover - Background of the button on hover</para>
    /// <para>--background-hover-opacity - Opacity of the background on hover</para>
    /// <para>--border-color - Border color of the button</para>
    /// <para>--border-radius - Border radius of the button</para>
    /// <para>--border-style - Border style of the button</para>
    /// <para>... and 13 more CSS properties</para>
    /// </remarks>
    static member button (
            ?buttonType: string,
            ?color: IonColor,
            ?disabled: bool,
            ?download: string,
            ?expand: ButtonExpand,
            ?fill: ButtonFill,
            ?form: string,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?shape: ButtonShape,
            ?size: IonSize,
            ?strong: bool,
            ?target: string,
            ?type': string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (buttonType, color, disabled, download, expand, fill, form, href, mode, rel, routerAnimation, routerDirection, shape, size, strong, target, type', onIonBlur, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-button
            {...($0 !== undefined ? {"prop:buttonType": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:download": $3} : {})}
            {...($4 !== undefined ? {"prop:expand": $4} : {})}
            {...($5 !== undefined ? {"prop:fill": $5} : {})}
            {...($6 !== undefined ? {"prop:form": $6} : {})}
            {...($7 !== undefined ? {"prop:href": $7} : {})}
            {...($8 !== undefined ? {"prop:mode": $8} : {})}
            {...($9 !== undefined ? {"prop:rel": $9} : {})}
            {...($10 !== undefined ? {"prop:routerAnimation": $10} : {})}
            {...($11 !== undefined ? {"prop:routerDirection": $11} : {})}
            {...($12 !== undefined ? {"prop:shape": $12} : {})}
            {...($13 !== undefined ? {"prop:size": $13} : {})}
            {...($14 !== undefined ? {"prop:strong": $14} : {})}
            {...($15 !== undefined ? {"prop:target": $15} : {})}
            {...($16 !== undefined ? {"prop:type": $16} : {})}
            {...($17 !== undefined ? {"on:ionBlur": $17} : {})}
            {...($18 !== undefined ? {"on:ionFocus": $18} : {})}
            {...($19 !== undefined ? {"on:click": $19} : {})}
            {...($20 !== undefined ? {"on:dblclick": $20} : {})}
            {...($21 !== undefined ? {"on:mousedown": $21} : {})}
            {...($22 !== undefined ? {"on:mouseup": $22} : {})}
            {...($23 !== undefined ? {"on:mouseenter": $23} : {})}
            {...($24 !== undefined ? {"on:mouseleave": $24} : {})}
            {...($25 !== undefined ? {"on:mousemove": $25} : {})}
            {...($26 !== undefined ? {"on:mouseover": $26} : {})}
            {...($27 !== undefined ? {"on:mouseout": $27} : {})}
            {...($28 !== undefined ? {"on:contextmenu": $28} : {})}
            {...($29 !== undefined ? {"on:keydown": $29} : {})}
            {...($30 !== undefined ? {"on:keyup": $30} : {})}
            {...($31 !== undefined ? {"on:keypress": $31} : {})}
            {...($32 !== undefined ? {"on:focus": $32} : {})}
            {...($33 !== undefined ? {"on:blur": $33} : {})}
            {...($34 !== undefined ? {"on:input": $34} : {})}
            {...($35 !== undefined ? {"on:change": $35} : {})}
            {...($36 !== undefined ? {"on:submit": $36} : {})}
            {...($37 !== undefined ? {"on:scroll": $37} : {})}
            {...($38 !== undefined ? {"on:wheel": $38} : {})}
            {...($39 !== undefined ? {"on:touchstart": $39} : {})}
            {...($40 !== undefined ? {"on:touchmove": $40} : {})}
            {...($41 !== undefined ? {"on:touchend": $41} : {})}
            {...($42 !== undefined ? {"on:touchcancel": $42} : {})}
            {...($43 !== undefined ? {"on:pointerdown": $43} : {})}
            {...($44 !== undefined ? {"on:pointerup": $44} : {})}
            {...($45 !== undefined ? {"on:pointermove": $45} : {})}
            {...($46 !== undefined ? {"on:pointerenter": $46} : {})}
            {...($47 !== undefined ? {"on:pointerleave": $47} : {})}
            {...($48 !== undefined ? {"on:pointercancel": $48} : {})}
            {...($49 !== undefined ? {class: $49} : {})}
            {...($50 !== undefined ? {style: $50} : {})}
            {...($51 !== undefined ? {slot: $51} : {})}
            {...($52 !== undefined ? {id: $52} : {})}
            {...$55}
            {...$56}
            {...$57}
            {...($58 !== undefined ? {classList: $58} : {})}
            ref={$53}
        >{$54}</ion-button>;
    })()"""
        )

    /// <summary></summary>
    static member buttons (
            ?collapse: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonButtons()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (collapse, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-buttons
            {...($0 !== undefined ? {"prop:collapse": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-buttons>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the card</para>
    /// <para>--color - Color of the card</para>
    /// </remarks>
    static member card (
            ?button: bool,
            ?color: IonColor,
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?target: string,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCard()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (button, color, disabled, download, href, mode, rel, routerAnimation, routerDirection, target, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-card
            {...($0 !== undefined ? {"prop:button": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:download": $3} : {})}
            {...($4 !== undefined ? {"prop:href": $4} : {})}
            {...($5 !== undefined ? {"prop:mode": $5} : {})}
            {...($6 !== undefined ? {"prop:rel": $6} : {})}
            {...($7 !== undefined ? {"prop:routerAnimation": $7} : {})}
            {...($8 !== undefined ? {"prop:routerDirection": $8} : {})}
            {...($9 !== undefined ? {"prop:target": $9} : {})}
            {...($10 !== undefined ? {"prop:type": $10} : {})}
            {...($11 !== undefined ? {"on:click": $11} : {})}
            {...($12 !== undefined ? {"on:dblclick": $12} : {})}
            {...($13 !== undefined ? {"on:mousedown": $13} : {})}
            {...($14 !== undefined ? {"on:mouseup": $14} : {})}
            {...($15 !== undefined ? {"on:mouseenter": $15} : {})}
            {...($16 !== undefined ? {"on:mouseleave": $16} : {})}
            {...($17 !== undefined ? {"on:mousemove": $17} : {})}
            {...($18 !== undefined ? {"on:mouseover": $18} : {})}
            {...($19 !== undefined ? {"on:mouseout": $19} : {})}
            {...($20 !== undefined ? {"on:contextmenu": $20} : {})}
            {...($21 !== undefined ? {"on:keydown": $21} : {})}
            {...($22 !== undefined ? {"on:keyup": $22} : {})}
            {...($23 !== undefined ? {"on:keypress": $23} : {})}
            {...($24 !== undefined ? {"on:focus": $24} : {})}
            {...($25 !== undefined ? {"on:blur": $25} : {})}
            {...($26 !== undefined ? {"on:input": $26} : {})}
            {...($27 !== undefined ? {"on:change": $27} : {})}
            {...($28 !== undefined ? {"on:submit": $28} : {})}
            {...($29 !== undefined ? {"on:scroll": $29} : {})}
            {...($30 !== undefined ? {"on:wheel": $30} : {})}
            {...($31 !== undefined ? {"on:touchstart": $31} : {})}
            {...($32 !== undefined ? {"on:touchmove": $32} : {})}
            {...($33 !== undefined ? {"on:touchend": $33} : {})}
            {...($34 !== undefined ? {"on:touchcancel": $34} : {})}
            {...($35 !== undefined ? {"on:pointerdown": $35} : {})}
            {...($36 !== undefined ? {"on:pointerup": $36} : {})}
            {...($37 !== undefined ? {"on:pointermove": $37} : {})}
            {...($38 !== undefined ? {"on:pointerenter": $38} : {})}
            {...($39 !== undefined ? {"on:pointerleave": $39} : {})}
            {...($40 !== undefined ? {"on:pointercancel": $40} : {})}
            {...($41 !== undefined ? {class: $41} : {})}
            {...($42 !== undefined ? {style: $42} : {})}
            {...($43 !== undefined ? {slot: $43} : {})}
            {...($44 !== undefined ? {id: $44} : {})}
            {...$47}
            {...$48}
            {...$49}
            {...($50 !== undefined ? {classList: $50} : {})}
            ref={$45}
        >{$46}</ion-card>;
    })()"""
        )

    /// <summary></summary>
    static member cardContent (
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCardContent()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-card-content
            {...($0 !== undefined ? {"prop:mode": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-card-content>;
    })()"""
        )

    /// <summary></summary>
    static member cardHeader (
            ?color: IonColor,
            ?mode: IonMode,
            ?translucent: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCardHeader()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, translucent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-card-header
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:translucent": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-card-header>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the card subtitle</para>
    /// </remarks>
    static member cardSubtitle (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCardSubtitle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-card-subtitle
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-card-subtitle>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the card title</para>
    /// </remarks>
    static member cardTitle (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCardTitle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-card-title
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-card-title>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border-color - Border color of the checkbox icon</para>
    /// <para>--border-color-checked - Border color of the checkbox icon when checked</para>
    /// <para>--border-radius - Border radius of the checkbox icon</para>
    /// <para>--border-style - Border style of the checkbox icon</para>
    /// <para>--border-width - Border width of the checkbox icon</para>
    /// <para>--checkbox-background - Background of the checkbox icon</para>
    /// <para>--checkbox-background-checked - Background of the checkbox icon when checked</para>
    /// <para>--checkmark-color - Color of the checkbox checkmark when checked</para>
    /// <para>--checkmark-width - Stroke width of the checkbox checkmark</para>
    /// <para>--size - Size of the checkbox icon</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member checkbox (
            ?alignment: PositionAlign,
            ?isChecked: bool,
            ?color: IonColor,
            ?disabled: bool,
            ?errorText: string,
            ?helperText: string,
            ?indeterminate: bool,
            ?justify: string,
            ?labelPlacement: LabelPlacement,
            ?mode: IonMode,
            ?name: string,
            ?required: bool,
            ?value: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<obj> -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCheckbox()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (alignment, isChecked, color, disabled, errorText, helperText, indeterminate, justify, labelPlacement, mode, name, required, value, onIonBlur, onIonChange, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-checkbox
            {...($0 !== undefined ? {"prop:alignment": $0} : {})}
            {...($1 !== undefined ? {"prop:checked": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:disabled": $3} : {})}
            {...($4 !== undefined ? {"prop:errorText": $4} : {})}
            {...($5 !== undefined ? {"prop:helperText": $5} : {})}
            {...($6 !== undefined ? {"prop:indeterminate": $6} : {})}
            {...($7 !== undefined ? {"prop:justify": $7} : {})}
            {...($8 !== undefined ? {"prop:labelPlacement": $8} : {})}
            {...($9 !== undefined ? {"prop:mode": $9} : {})}
            {...($10 !== undefined ? {"prop:name": $10} : {})}
            {...($11 !== undefined ? {"prop:required": $11} : {})}
            {...($12 !== undefined ? {"prop:value": $12} : {})}
            {...($13 !== undefined ? {"on:ionBlur": $13} : {})}
            {...($14 !== undefined ? {"on:ionChange": $14} : {})}
            {...($15 !== undefined ? {"on:ionFocus": $15} : {})}
            {...($16 !== undefined ? {"on:click": $16} : {})}
            {...($17 !== undefined ? {"on:dblclick": $17} : {})}
            {...($18 !== undefined ? {"on:mousedown": $18} : {})}
            {...($19 !== undefined ? {"on:mouseup": $19} : {})}
            {...($20 !== undefined ? {"on:mouseenter": $20} : {})}
            {...($21 !== undefined ? {"on:mouseleave": $21} : {})}
            {...($22 !== undefined ? {"on:mousemove": $22} : {})}
            {...($23 !== undefined ? {"on:mouseover": $23} : {})}
            {...($24 !== undefined ? {"on:mouseout": $24} : {})}
            {...($25 !== undefined ? {"on:contextmenu": $25} : {})}
            {...($26 !== undefined ? {"on:keydown": $26} : {})}
            {...($27 !== undefined ? {"on:keyup": $27} : {})}
            {...($28 !== undefined ? {"on:keypress": $28} : {})}
            {...($29 !== undefined ? {"on:focus": $29} : {})}
            {...($30 !== undefined ? {"on:blur": $30} : {})}
            {...($31 !== undefined ? {"on:input": $31} : {})}
            {...($32 !== undefined ? {"on:change": $32} : {})}
            {...($33 !== undefined ? {"on:submit": $33} : {})}
            {...($34 !== undefined ? {"on:scroll": $34} : {})}
            {...($35 !== undefined ? {"on:wheel": $35} : {})}
            {...($36 !== undefined ? {"on:touchstart": $36} : {})}
            {...($37 !== undefined ? {"on:touchmove": $37} : {})}
            {...($38 !== undefined ? {"on:touchend": $38} : {})}
            {...($39 !== undefined ? {"on:touchcancel": $39} : {})}
            {...($40 !== undefined ? {"on:pointerdown": $40} : {})}
            {...($41 !== undefined ? {"on:pointerup": $41} : {})}
            {...($42 !== undefined ? {"on:pointermove": $42} : {})}
            {...($43 !== undefined ? {"on:pointerenter": $43} : {})}
            {...($44 !== undefined ? {"on:pointerleave": $44} : {})}
            {...($45 !== undefined ? {"on:pointercancel": $45} : {})}
            {...($46 !== undefined ? {class: $46} : {})}
            {...($47 !== undefined ? {style: $47} : {})}
            {...($48 !== undefined ? {slot: $48} : {})}
            {...($49 !== undefined ? {id: $49} : {})}
            {...$52}
            {...$53}
            {...$54}
            {...($55 !== undefined ? {classList: $55} : {})}
            ref={$50}
        >{$51}</ion-checkbox>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the chip</para>
    /// <para>--color - Color of the chip</para>
    /// </remarks>
    static member chip (
            ?color: IonColor,
            ?disabled: bool,
            ?mode: IonMode,
            ?outline: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonChip()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, disabled, mode, outline, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-chip
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:outline": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-chip>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--ion-grid-column-padding - Padding for the Column</para>
    /// <para>--ion-grid-column-padding-lg - Padding for the Column on lg screens and up</para>
    /// <para>--ion-grid-column-padding-md - Padding for the Column on md screens and up</para>
    /// <para>--ion-grid-column-padding-sm - Padding for the Column on sm screens and up</para>
    /// <para>--ion-grid-column-padding-xl - Padding for the Column on xl screens and up</para>
    /// <para>--ion-grid-column-padding-xs - Padding for the Column on xs screens and up</para>
    /// <para>--ion-grid-columns - The number of total Columns in the Grid</para>
    /// </remarks>
    static member col (
            ?offset: string,
            ?offsetLg: string,
            ?offsetMd: string,
            ?offsetSm: string,
            ?offsetXl: string,
            ?offsetXs: string,
            ?pull: string,
            ?pullLg: string,
            ?pullMd: string,
            ?pullSm: string,
            ?pullXl: string,
            ?pullXs: string,
            ?push: string,
            ?pushLg: string,
            ?pushMd: string,
            ?pushSm: string,
            ?pushXl: string,
            ?pushXs: string,
            ?size: string,
            ?sizeLg: string,
            ?sizeMd: string,
            ?sizeSm: string,
            ?sizeXl: string,
            ?sizeXs: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonCol()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (offset, offsetLg, offsetMd, offsetSm, offsetXl, offsetXs, pull, pullLg, pullMd, pullSm, pullXl, pullXs, push, pushLg, pushMd, pushSm, pushXl, pushXs, size, sizeLg, sizeMd, sizeSm, sizeXl, sizeXs, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-col
            {...($0 !== undefined ? {"prop:offset": $0} : {})}
            {...($1 !== undefined ? {"prop:offsetLg": $1} : {})}
            {...($2 !== undefined ? {"prop:offsetMd": $2} : {})}
            {...($3 !== undefined ? {"prop:offsetSm": $3} : {})}
            {...($4 !== undefined ? {"prop:offsetXl": $4} : {})}
            {...($5 !== undefined ? {"prop:offsetXs": $5} : {})}
            {...($6 !== undefined ? {"prop:pull": $6} : {})}
            {...($7 !== undefined ? {"prop:pullLg": $7} : {})}
            {...($8 !== undefined ? {"prop:pullMd": $8} : {})}
            {...($9 !== undefined ? {"prop:pullSm": $9} : {})}
            {...($10 !== undefined ? {"prop:pullXl": $10} : {})}
            {...($11 !== undefined ? {"prop:pullXs": $11} : {})}
            {...($12 !== undefined ? {"prop:push": $12} : {})}
            {...($13 !== undefined ? {"prop:pushLg": $13} : {})}
            {...($14 !== undefined ? {"prop:pushMd": $14} : {})}
            {...($15 !== undefined ? {"prop:pushSm": $15} : {})}
            {...($16 !== undefined ? {"prop:pushXl": $16} : {})}
            {...($17 !== undefined ? {"prop:pushXs": $17} : {})}
            {...($18 !== undefined ? {"prop:size": $18} : {})}
            {...($19 !== undefined ? {"prop:sizeLg": $19} : {})}
            {...($20 !== undefined ? {"prop:sizeMd": $20} : {})}
            {...($21 !== undefined ? {"prop:sizeSm": $21} : {})}
            {...($22 !== undefined ? {"prop:sizeXl": $22} : {})}
            {...($23 !== undefined ? {"prop:sizeXs": $23} : {})}
            {...($24 !== undefined ? {"on:click": $24} : {})}
            {...($25 !== undefined ? {"on:dblclick": $25} : {})}
            {...($26 !== undefined ? {"on:mousedown": $26} : {})}
            {...($27 !== undefined ? {"on:mouseup": $27} : {})}
            {...($28 !== undefined ? {"on:mouseenter": $28} : {})}
            {...($29 !== undefined ? {"on:mouseleave": $29} : {})}
            {...($30 !== undefined ? {"on:mousemove": $30} : {})}
            {...($31 !== undefined ? {"on:mouseover": $31} : {})}
            {...($32 !== undefined ? {"on:mouseout": $32} : {})}
            {...($33 !== undefined ? {"on:contextmenu": $33} : {})}
            {...($34 !== undefined ? {"on:keydown": $34} : {})}
            {...($35 !== undefined ? {"on:keyup": $35} : {})}
            {...($36 !== undefined ? {"on:keypress": $36} : {})}
            {...($37 !== undefined ? {"on:focus": $37} : {})}
            {...($38 !== undefined ? {"on:blur": $38} : {})}
            {...($39 !== undefined ? {"on:input": $39} : {})}
            {...($40 !== undefined ? {"on:change": $40} : {})}
            {...($41 !== undefined ? {"on:submit": $41} : {})}
            {...($42 !== undefined ? {"on:scroll": $42} : {})}
            {...($43 !== undefined ? {"on:wheel": $43} : {})}
            {...($44 !== undefined ? {"on:touchstart": $44} : {})}
            {...($45 !== undefined ? {"on:touchmove": $45} : {})}
            {...($46 !== undefined ? {"on:touchend": $46} : {})}
            {...($47 !== undefined ? {"on:touchcancel": $47} : {})}
            {...($48 !== undefined ? {"on:pointerdown": $48} : {})}
            {...($49 !== undefined ? {"on:pointerup": $49} : {})}
            {...($50 !== undefined ? {"on:pointermove": $50} : {})}
            {...($51 !== undefined ? {"on:pointerenter": $51} : {})}
            {...($52 !== undefined ? {"on:pointerleave": $52} : {})}
            {...($53 !== undefined ? {"on:pointercancel": $53} : {})}
            {...($54 !== undefined ? {class: $54} : {})}
            {...($55 !== undefined ? {style: $55} : {})}
            {...($56 !== undefined ? {slot: $56} : {})}
            {...($57 !== undefined ? {id: $57} : {})}
            {...$60}
            {...$61}
            {...$62}
            {...($63 !== undefined ? {classList: $63} : {})}
            ref={$58}
        >{$59}</ion-col>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the content</para>
    /// <para>--color - Color of the content</para>
    /// <para>--keyboard-offset - Keyboard offset of the content</para>
    /// <para>--offset-bottom - Offset bottom of the content</para>
    /// <para>--offset-top - Offset top of the content</para>
    /// <para>--padding-bottom - Bottom padding of the content</para>
    /// <para>--padding-end - Right padding if direction is left-to-right, and left padding if direction is right-to-left of the content</para>
    /// <para>--padding-start - Left padding if direction is left-to-right, and right padding if direction is right-to-left of the content</para>
    /// <para>--padding-top - Top padding of the content</para>
    /// </remarks>
    static member content (
            ?color: IonColor,
            ?fixedSlotPlacement: string,
            ?forceOverscroll: bool,
            ?fullscreen: bool,
            ?scrollEvents: bool,
            ?scrollX: bool,
            ?scrollY: bool,
            ?onIonScroll: CustomEvent<ScrollEventDetail> -> unit,
            ?onIonScrollEnd: CustomEvent<obj> -> unit,
            ?onIonScrollStart: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonContent()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, fixedSlotPlacement, forceOverscroll, fullscreen, scrollEvents, scrollX, scrollY, onIonScroll, onIonScrollEnd, onIonScrollStart, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-content
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:fixedSlotPlacement": $1} : {})}
            {...($2 !== undefined ? {"prop:forceOverscroll": $2} : {})}
            {...($3 !== undefined ? {"prop:fullscreen": $3} : {})}
            {...($4 !== undefined ? {"prop:scrollEvents": $4} : {})}
            {...($5 !== undefined ? {"prop:scrollX": $5} : {})}
            {...($6 !== undefined ? {"prop:scrollY": $6} : {})}
            {...($7 !== undefined ? {"on:ionScroll": $7} : {})}
            {...($8 !== undefined ? {"on:ionScrollEnd": $8} : {})}
            {...($9 !== undefined ? {"on:ionScrollStart": $9} : {})}
            {...($10 !== undefined ? {"on:click": $10} : {})}
            {...($11 !== undefined ? {"on:dblclick": $11} : {})}
            {...($12 !== undefined ? {"on:mousedown": $12} : {})}
            {...($13 !== undefined ? {"on:mouseup": $13} : {})}
            {...($14 !== undefined ? {"on:mouseenter": $14} : {})}
            {...($15 !== undefined ? {"on:mouseleave": $15} : {})}
            {...($16 !== undefined ? {"on:mousemove": $16} : {})}
            {...($17 !== undefined ? {"on:mouseover": $17} : {})}
            {...($18 !== undefined ? {"on:mouseout": $18} : {})}
            {...($19 !== undefined ? {"on:contextmenu": $19} : {})}
            {...($20 !== undefined ? {"on:keydown": $20} : {})}
            {...($21 !== undefined ? {"on:keyup": $21} : {})}
            {...($22 !== undefined ? {"on:keypress": $22} : {})}
            {...($23 !== undefined ? {"on:focus": $23} : {})}
            {...($24 !== undefined ? {"on:blur": $24} : {})}
            {...($25 !== undefined ? {"on:input": $25} : {})}
            {...($26 !== undefined ? {"on:change": $26} : {})}
            {...($27 !== undefined ? {"on:submit": $27} : {})}
            {...($28 !== undefined ? {"on:scroll": $28} : {})}
            {...($29 !== undefined ? {"on:wheel": $29} : {})}
            {...($30 !== undefined ? {"on:touchstart": $30} : {})}
            {...($31 !== undefined ? {"on:touchmove": $31} : {})}
            {...($32 !== undefined ? {"on:touchend": $32} : {})}
            {...($33 !== undefined ? {"on:touchcancel": $33} : {})}
            {...($34 !== undefined ? {"on:pointerdown": $34} : {})}
            {...($35 !== undefined ? {"on:pointerup": $35} : {})}
            {...($36 !== undefined ? {"on:pointermove": $36} : {})}
            {...($37 !== undefined ? {"on:pointerenter": $37} : {})}
            {...($38 !== undefined ? {"on:pointerleave": $38} : {})}
            {...($39 !== undefined ? {"on:pointercancel": $39} : {})}
            {...($40 !== undefined ? {class: $40} : {})}
            {...($41 !== undefined ? {style: $41} : {})}
            {...($42 !== undefined ? {slot: $42} : {})}
            {...($43 !== undefined ? {id: $43} : {})}
            {...$46}
            {...$47}
            {...$48}
            {...($49 !== undefined ? {classList: $49} : {})}
            ref={$44}
        >{$45}</ion-content>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - The primary background of the datetime component.</para>
    /// <para>--background-rgb - The primary background of the datetime component in RGB format.</para>
    /// <para>--title-color - The text color of the title.</para>
    /// <para>--wheel-fade-background-rgb - The color of the gradient covering non-selected items when using a wheel style layout, or in the month/year picker for grid style layouts. Must be in RGB format, e.g. `255, 255, 255`.</para>
    /// <para>--wheel-highlight-background - The background of the highlight under the selected item when using a wheel style layout, or in the month/year picker for grid style layouts.</para>
    /// <para>--wheel-highlight-border-radius - The border radius of the highlight under the selected item when using a wheel style layout, or in the month/year picker for grid style layouts.</para>
    /// </remarks>
    static member datetime (
            ?cancelText: string,
            ?clearText: string,
            ?color: IonColor,
            ?dayValues: float,
            ?disabled: bool,
            ?doneText: string,
            ?firstDayOfWeek: float,
            ?formatOptions: obj,
            ?highlightedDates: obj,
            ?hourCycle: string,
            ?hourValues: float,
            ?isDateEnabled: obj,
            ?locale: string,
            ?max: string,
            ?min: string,
            ?minuteValues: float,
            ?mode: IonMode,
            ?monthValues: float,
            ?multiple: bool,
            ?name: string,
            ?preferWheel: bool,
            ?presentation: DatetimePresentation,
            ?readonly: bool,
            ?showAdjacentDays: bool,
            ?showClearButton: bool,
            ?showDefaultButtons: bool,
            ?showDefaultTimeLabel: bool,
            ?showDefaultTitle: bool,
            ?size: string,
            ?titleSelectedDatesFormatter: obj,
            ?value: string,
            ?yearValues: float,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonCancel: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<DatetimeChangeEventDetail> -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonDatetime()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (cancelText, clearText, color, dayValues, disabled, doneText, firstDayOfWeek, formatOptions, highlightedDates, hourCycle, hourValues, isDateEnabled, locale, max, min, minuteValues, mode, monthValues, multiple, name, preferWheel, presentation, readonly, showAdjacentDays, showClearButton, showDefaultButtons, showDefaultTimeLabel, showDefaultTitle, size, titleSelectedDatesFormatter, value, yearValues, onIonBlur, onIonCancel, onIonChange, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-datetime
            {...($0 !== undefined ? {"prop:cancelText": $0} : {})}
            {...($1 !== undefined ? {"prop:clearText": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:dayValues": $3} : {})}
            {...($4 !== undefined ? {"prop:disabled": $4} : {})}
            {...($5 !== undefined ? {"prop:doneText": $5} : {})}
            {...($6 !== undefined ? {"prop:firstDayOfWeek": $6} : {})}
            {...($7 !== undefined ? {"prop:formatOptions": $7} : {})}
            {...($8 !== undefined ? {"prop:highlightedDates": $8} : {})}
            {...($9 !== undefined ? {"prop:hourCycle": $9} : {})}
            {...($10 !== undefined ? {"prop:hourValues": $10} : {})}
            {...($11 !== undefined ? {"prop:isDateEnabled": $11} : {})}
            {...($12 !== undefined ? {"prop:locale": $12} : {})}
            {...($13 !== undefined ? {"prop:max": $13} : {})}
            {...($14 !== undefined ? {"prop:min": $14} : {})}
            {...($15 !== undefined ? {"prop:minuteValues": $15} : {})}
            {...($16 !== undefined ? {"prop:mode": $16} : {})}
            {...($17 !== undefined ? {"prop:monthValues": $17} : {})}
            {...($18 !== undefined ? {"prop:multiple": $18} : {})}
            {...($19 !== undefined ? {"prop:name": $19} : {})}
            {...($20 !== undefined ? {"prop:preferWheel": $20} : {})}
            {...($21 !== undefined ? {"prop:presentation": $21} : {})}
            {...($22 !== undefined ? {"prop:readonly": $22} : {})}
            {...($23 !== undefined ? {"prop:showAdjacentDays": $23} : {})}
            {...($24 !== undefined ? {"prop:showClearButton": $24} : {})}
            {...($25 !== undefined ? {"prop:showDefaultButtons": $25} : {})}
            {...($26 !== undefined ? {"prop:showDefaultTimeLabel": $26} : {})}
            {...($27 !== undefined ? {"prop:showDefaultTitle": $27} : {})}
            {...($28 !== undefined ? {"prop:size": $28} : {})}
            {...($29 !== undefined ? {"prop:titleSelectedDatesFormatter": $29} : {})}
            {...($30 !== undefined ? {"prop:value": $30} : {})}
            {...($31 !== undefined ? {"prop:yearValues": $31} : {})}
            {...($32 !== undefined ? {"on:ionBlur": $32} : {})}
            {...($33 !== undefined ? {"on:ionCancel": $33} : {})}
            {...($34 !== undefined ? {"on:ionChange": $34} : {})}
            {...($35 !== undefined ? {"on:ionFocus": $35} : {})}
            {...($36 !== undefined ? {"on:click": $36} : {})}
            {...($37 !== undefined ? {"on:dblclick": $37} : {})}
            {...($38 !== undefined ? {"on:mousedown": $38} : {})}
            {...($39 !== undefined ? {"on:mouseup": $39} : {})}
            {...($40 !== undefined ? {"on:mouseenter": $40} : {})}
            {...($41 !== undefined ? {"on:mouseleave": $41} : {})}
            {...($42 !== undefined ? {"on:mousemove": $42} : {})}
            {...($43 !== undefined ? {"on:mouseover": $43} : {})}
            {...($44 !== undefined ? {"on:mouseout": $44} : {})}
            {...($45 !== undefined ? {"on:contextmenu": $45} : {})}
            {...($46 !== undefined ? {"on:keydown": $46} : {})}
            {...($47 !== undefined ? {"on:keyup": $47} : {})}
            {...($48 !== undefined ? {"on:keypress": $48} : {})}
            {...($49 !== undefined ? {"on:focus": $49} : {})}
            {...($50 !== undefined ? {"on:blur": $50} : {})}
            {...($51 !== undefined ? {"on:input": $51} : {})}
            {...($52 !== undefined ? {"on:change": $52} : {})}
            {...($53 !== undefined ? {"on:submit": $53} : {})}
            {...($54 !== undefined ? {"on:scroll": $54} : {})}
            {...($55 !== undefined ? {"on:wheel": $55} : {})}
            {...($56 !== undefined ? {"on:touchstart": $56} : {})}
            {...($57 !== undefined ? {"on:touchmove": $57} : {})}
            {...($58 !== undefined ? {"on:touchend": $58} : {})}
            {...($59 !== undefined ? {"on:touchcancel": $59} : {})}
            {...($60 !== undefined ? {"on:pointerdown": $60} : {})}
            {...($61 !== undefined ? {"on:pointerup": $61} : {})}
            {...($62 !== undefined ? {"on:pointermove": $62} : {})}
            {...($63 !== undefined ? {"on:pointerenter": $63} : {})}
            {...($64 !== undefined ? {"on:pointerleave": $64} : {})}
            {...($65 !== undefined ? {"on:pointercancel": $65} : {})}
            {...($66 !== undefined ? {class: $66} : {})}
            {...($67 !== undefined ? {style: $67} : {})}
            {...($68 !== undefined ? {slot: $68} : {})}
            {...($69 !== undefined ? {id: $69} : {})}
            {...$72}
            {...$73}
            {...$74}
            {...($75 !== undefined ? {classList: $75} : {})}
            ref={$70}
        >{$71}</ion-datetime>;
    })()"""
        )

    /// <summary></summary>
    static member datetimeButton (
            ?color: IonColor,
            ?datetime: string,
            ?disabled: bool,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonDatetimeButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, datetime, disabled, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-datetime-button
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:datetime": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:mode": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-datetime-button>;
    })()"""
        )

    /// <summary></summary>
    static member fab (
            ?activated: bool,
            ?edge: bool,
            ?horizontal: HorizontalPosition,
            ?vertical: VerticalPosition,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonFab()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (activated, edge, horizontal, vertical, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-fab
            {...($0 !== undefined ? {"prop:activated": $0} : {})}
            {...($1 !== undefined ? {"prop:edge": $1} : {})}
            {...($2 !== undefined ? {"prop:horizontal": $2} : {})}
            {...($3 !== undefined ? {"prop:vertical": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-fab>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the button</para>
    /// <para>--background-activated - Background of the button when pressed. Note: setting this will interfere with the Material Design ripple.</para>
    /// <para>--background-activated-opacity - Opacity of the button background when pressed</para>
    /// <para>--background-focused - Background of the button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the button background when focused with the tab key</para>
    /// <para>--background-hover - Background of the button on hover</para>
    /// <para>--background-hover-opacity - Opacity of the button background on hover</para>
    /// <para>--border-color - Border color of the button</para>
    /// <para>--border-radius - Border radius of the button</para>
    /// <para>--border-style - Border style of the button</para>
    /// <para>... and 13 more CSS properties</para>
    /// </remarks>
    static member fabButton (
            ?activated: bool,
            ?closeIcon: string,
            ?color: IonColor,
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?show: bool,
            ?size: IonSize,
            ?target: string,
            ?translucent: bool,
            ?type': string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonFabButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (activated, closeIcon, color, disabled, download, href, mode, rel, routerAnimation, routerDirection, show, size, target, translucent, type', onIonBlur, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-fab-button
            {...($0 !== undefined ? {"prop:activated": $0} : {})}
            {...($1 !== undefined ? {"prop:closeIcon": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:disabled": $3} : {})}
            {...($4 !== undefined ? {"prop:download": $4} : {})}
            {...($5 !== undefined ? {"prop:href": $5} : {})}
            {...($6 !== undefined ? {"prop:mode": $6} : {})}
            {...($7 !== undefined ? {"prop:rel": $7} : {})}
            {...($8 !== undefined ? {"prop:routerAnimation": $8} : {})}
            {...($9 !== undefined ? {"prop:routerDirection": $9} : {})}
            {...($10 !== undefined ? {"prop:show": $10} : {})}
            {...($11 !== undefined ? {"prop:size": $11} : {})}
            {...($12 !== undefined ? {"prop:target": $12} : {})}
            {...($13 !== undefined ? {"prop:translucent": $13} : {})}
            {...($14 !== undefined ? {"prop:type": $14} : {})}
            {...($15 !== undefined ? {"on:ionBlur": $15} : {})}
            {...($16 !== undefined ? {"on:ionFocus": $16} : {})}
            {...($17 !== undefined ? {"on:click": $17} : {})}
            {...($18 !== undefined ? {"on:dblclick": $18} : {})}
            {...($19 !== undefined ? {"on:mousedown": $19} : {})}
            {...($20 !== undefined ? {"on:mouseup": $20} : {})}
            {...($21 !== undefined ? {"on:mouseenter": $21} : {})}
            {...($22 !== undefined ? {"on:mouseleave": $22} : {})}
            {...($23 !== undefined ? {"on:mousemove": $23} : {})}
            {...($24 !== undefined ? {"on:mouseover": $24} : {})}
            {...($25 !== undefined ? {"on:mouseout": $25} : {})}
            {...($26 !== undefined ? {"on:contextmenu": $26} : {})}
            {...($27 !== undefined ? {"on:keydown": $27} : {})}
            {...($28 !== undefined ? {"on:keyup": $28} : {})}
            {...($29 !== undefined ? {"on:keypress": $29} : {})}
            {...($30 !== undefined ? {"on:focus": $30} : {})}
            {...($31 !== undefined ? {"on:blur": $31} : {})}
            {...($32 !== undefined ? {"on:input": $32} : {})}
            {...($33 !== undefined ? {"on:change": $33} : {})}
            {...($34 !== undefined ? {"on:submit": $34} : {})}
            {...($35 !== undefined ? {"on:scroll": $35} : {})}
            {...($36 !== undefined ? {"on:wheel": $36} : {})}
            {...($37 !== undefined ? {"on:touchstart": $37} : {})}
            {...($38 !== undefined ? {"on:touchmove": $38} : {})}
            {...($39 !== undefined ? {"on:touchend": $39} : {})}
            {...($40 !== undefined ? {"on:touchcancel": $40} : {})}
            {...($41 !== undefined ? {"on:pointerdown": $41} : {})}
            {...($42 !== undefined ? {"on:pointerup": $42} : {})}
            {...($43 !== undefined ? {"on:pointermove": $43} : {})}
            {...($44 !== undefined ? {"on:pointerenter": $44} : {})}
            {...($45 !== undefined ? {"on:pointerleave": $45} : {})}
            {...($46 !== undefined ? {"on:pointercancel": $46} : {})}
            {...($47 !== undefined ? {class: $47} : {})}
            {...($48 !== undefined ? {style: $48} : {})}
            {...($49 !== undefined ? {slot: $49} : {})}
            {...($50 !== undefined ? {id: $50} : {})}
            {...$53}
            {...$54}
            {...$55}
            {...($56 !== undefined ? {classList: $56} : {})}
            ref={$51}
        >{$52}</ion-fab-button>;
    })()"""
        )

    /// <summary></summary>
    static member fabList (
            ?activated: bool,
            ?side: PositionSide,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonFabList()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (activated, side, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-fab-list
            {...($0 !== undefined ? {"prop:activated": $0} : {})}
            {...($1 !== undefined ? {"prop:side": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-fab-list>;
    })()"""
        )

    /// <summary></summary>
    static member footer (
            ?collapse: string,
            ?mode: IonMode,
            ?translucent: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonFooter()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (collapse, mode, translucent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-footer
            {...($0 !== undefined ? {"prop:collapse": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:translucent": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-footer>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--ion-grid-padding - Padding for the Grid</para>
    /// <para>--ion-grid-padding-lg - Padding for the Grid on lg screens</para>
    /// <para>--ion-grid-padding-md - Padding for the Grid on md screens</para>
    /// <para>--ion-grid-padding-sm - Padding for the Grid on sm screens</para>
    /// <para>--ion-grid-padding-xl - Padding for the Grid on xl screens</para>
    /// <para>--ion-grid-padding-xs - Padding for the Grid on xs screens</para>
    /// <para>--ion-grid-width - Width of the fixed Grid</para>
    /// <para>--ion-grid-width-lg - Width of the fixed Grid on lg screens</para>
    /// <para>--ion-grid-width-md - Width of the fixed Grid on md screens</para>
    /// <para>--ion-grid-width-sm - Width of the fixed Grid on sm screens</para>
    /// <para>... and 2 more CSS properties</para>
    /// </remarks>
    static member grid (
            ?``fixed``: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonGrid()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (``fixed``, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-grid
            {...($0 !== undefined ? {"prop:fixed": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-grid>;
    })()"""
        )

    /// <summary></summary>
    static member header (
            ?collapse: string,
            ?mode: IonMode,
            ?translucent: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonHeader()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (collapse, mode, translucent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-header
            {...($0 !== undefined ? {"prop:collapse": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:translucent": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-header>;
    })()"""
        )

    /// <summary></summary>
    static member img (
            ?alt: string,
            ?src: string,
            ?onIonError: Browser.Types.Event -> unit,
            ?onIonImgDidLoad: Browser.Types.Event -> unit,
            ?onIonImgWillLoad: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonImg()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (alt, src, onIonError, onIonImgDidLoad, onIonImgWillLoad, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-img
            {...($0 !== undefined ? {"prop:alt": $0} : {})}
            {...($1 !== undefined ? {"prop:src": $1} : {})}
            {...($2 !== undefined ? {"on:ionError": $2} : {})}
            {...($3 !== undefined ? {"on:ionImgDidLoad": $3} : {})}
            {...($4 !== undefined ? {"on:ionImgWillLoad": $4} : {})}
            {...($5 !== undefined ? {"on:click": $5} : {})}
            {...($6 !== undefined ? {"on:dblclick": $6} : {})}
            {...($7 !== undefined ? {"on:mousedown": $7} : {})}
            {...($8 !== undefined ? {"on:mouseup": $8} : {})}
            {...($9 !== undefined ? {"on:mouseenter": $9} : {})}
            {...($10 !== undefined ? {"on:mouseleave": $10} : {})}
            {...($11 !== undefined ? {"on:mousemove": $11} : {})}
            {...($12 !== undefined ? {"on:mouseover": $12} : {})}
            {...($13 !== undefined ? {"on:mouseout": $13} : {})}
            {...($14 !== undefined ? {"on:contextmenu": $14} : {})}
            {...($15 !== undefined ? {"on:keydown": $15} : {})}
            {...($16 !== undefined ? {"on:keyup": $16} : {})}
            {...($17 !== undefined ? {"on:keypress": $17} : {})}
            {...($18 !== undefined ? {"on:focus": $18} : {})}
            {...($19 !== undefined ? {"on:blur": $19} : {})}
            {...($20 !== undefined ? {"on:input": $20} : {})}
            {...($21 !== undefined ? {"on:change": $21} : {})}
            {...($22 !== undefined ? {"on:submit": $22} : {})}
            {...($23 !== undefined ? {"on:scroll": $23} : {})}
            {...($24 !== undefined ? {"on:wheel": $24} : {})}
            {...($25 !== undefined ? {"on:touchstart": $25} : {})}
            {...($26 !== undefined ? {"on:touchmove": $26} : {})}
            {...($27 !== undefined ? {"on:touchend": $27} : {})}
            {...($28 !== undefined ? {"on:touchcancel": $28} : {})}
            {...($29 !== undefined ? {"on:pointerdown": $29} : {})}
            {...($30 !== undefined ? {"on:pointerup": $30} : {})}
            {...($31 !== undefined ? {"on:pointermove": $31} : {})}
            {...($32 !== undefined ? {"on:pointerenter": $32} : {})}
            {...($33 !== undefined ? {"on:pointerleave": $33} : {})}
            {...($34 !== undefined ? {"on:pointercancel": $34} : {})}
            {...($35 !== undefined ? {class: $35} : {})}
            {...($36 !== undefined ? {style: $36} : {})}
            {...($37 !== undefined ? {slot: $37} : {})}
            {...($38 !== undefined ? {id: $38} : {})}
            {...$41}
            {...$42}
            {...$43}
            {...($44 !== undefined ? {classList: $44} : {})}
            ref={$39}
        >{$40}</ion-img>;
    })()"""
        )

    /// <summary></summary>
    static member infiniteScroll (
            ?disabled: bool,
            ?position: ToastPosition,
            ?threshold: string,
            ?onIonInfinite: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonInfiniteScroll()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, position, threshold, onIonInfinite, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-infinite-scroll
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"prop:position": $1} : {})}
            {...($2 !== undefined ? {"prop:threshold": $2} : {})}
            {...($3 !== undefined ? {"on:ionInfinite": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-infinite-scroll>;
    })()"""
        )

    /// <summary></summary>
    static member infiniteScrollContent (
            ?loadingSpinner: string,
            ?loadingText: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonInfiniteScrollContent()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (loadingSpinner, loadingText, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-infinite-scroll-content
            {...($0 !== undefined ? {"prop:loadingSpinner": $0} : {})}
            {...($1 !== undefined ? {"prop:loadingText": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-infinite-scroll-content>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the input</para>
    /// <para>--border-color - Color of the border below the input when using helper text, error text, or counter</para>
    /// <para>--border-radius - Radius of the input. A large radius may display unevenly when using fill=&quot;outline&quot;; if needed, use shape=&quot;round&quot; instead or increase --padding-start.</para>
    /// <para>--border-style - Style of the border below the input when using helper text, error text, or counter</para>
    /// <para>--border-width - Width of the border below the input when using helper text, error text, or counter</para>
    /// <para>--color - Color of the input text</para>
    /// <para>--highlight-color-focused - The color of the highlight on the input when focused</para>
    /// <para>--highlight-color-invalid - The color of the highlight on the input when invalid</para>
    /// <para>--highlight-color-valid - The color of the highlight on the input when valid</para>
    /// <para>--highlight-height - The height of the highlight on the input. Only applies to md mode.</para>
    /// <para>... and 8 more CSS properties</para>
    /// </remarks>
    static member input (
            ?autocapitalize: string,
            ?autocomplete: AutocompleteType,
            ?autocorrect: string,
            ?autofocus: bool,
            ?clearInput: bool,
            ?clearInputIcon: string,
            ?clearOnEdit: bool,
            ?color: IonColor,
            ?counter: bool,
            ?counterFormatter: obj,
            ?debounce: float,
            ?disabled: bool,
            ?enterkeyhint: string,
            ?errorText: string,
            ?fill: ButtonFill,
            ?helperText: string,
            ?inputmode: string,
            ?label: string,
            ?labelPlacement: LabelPlacement,
            ?max: float,
            ?maxlength: float,
            ?min: float,
            ?minlength: float,
            ?mode: IonMode,
            ?multiple: bool,
            ?name: string,
            ?pattern: string,
            ?placeholder: string,
            ?readonly: bool,
            ?required: bool,
            ?shape: ButtonShape,
            ?spellcheck: bool,
            ?step: string,
            ?type': TextFieldType,
            ?value: string,
            ?onIonBlur: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonChange: CustomEvent<InputChangeEventDetail> -> unit,
            ?onIonFocus: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonInput: CustomEvent<InputInputEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonInput()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (autocapitalize, autocomplete, autocorrect, autofocus, clearInput, clearInputIcon, clearOnEdit, color, counter, counterFormatter, debounce, disabled, enterkeyhint, errorText, fill, helperText, inputmode, label, labelPlacement, max, maxlength, min, minlength, mode, multiple, name, pattern, placeholder, readonly, required, shape, spellcheck, step, type', value, onIonBlur, onIonChange, onIonFocus, onIonInput, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-input
            {...($0 !== undefined ? {"prop:autocapitalize": $0} : {})}
            {...($1 !== undefined ? {"prop:autocomplete": $1} : {})}
            {...($2 !== undefined ? {"prop:autocorrect": $2} : {})}
            {...($3 !== undefined ? {"prop:autofocus": $3} : {})}
            {...($4 !== undefined ? {"prop:clearInput": $4} : {})}
            {...($5 !== undefined ? {"prop:clearInputIcon": $5} : {})}
            {...($6 !== undefined ? {"prop:clearOnEdit": $6} : {})}
            {...($7 !== undefined ? {"prop:color": $7} : {})}
            {...($8 !== undefined ? {"prop:counter": $8} : {})}
            {...($9 !== undefined ? {"prop:counterFormatter": $9} : {})}
            {...($10 !== undefined ? {"prop:debounce": $10} : {})}
            {...($11 !== undefined ? {"prop:disabled": $11} : {})}
            {...($12 !== undefined ? {"prop:enterkeyhint": $12} : {})}
            {...($13 !== undefined ? {"prop:errorText": $13} : {})}
            {...($14 !== undefined ? {"prop:fill": $14} : {})}
            {...($15 !== undefined ? {"prop:helperText": $15} : {})}
            {...($16 !== undefined ? {"prop:inputmode": $16} : {})}
            {...($17 !== undefined ? {"prop:label": $17} : {})}
            {...($18 !== undefined ? {"prop:labelPlacement": $18} : {})}
            {...($19 !== undefined ? {"prop:max": $19} : {})}
            {...($20 !== undefined ? {"prop:maxlength": $20} : {})}
            {...($21 !== undefined ? {"prop:min": $21} : {})}
            {...($22 !== undefined ? {"prop:minlength": $22} : {})}
            {...($23 !== undefined ? {"prop:mode": $23} : {})}
            {...($24 !== undefined ? {"prop:multiple": $24} : {})}
            {...($25 !== undefined ? {"prop:name": $25} : {})}
            {...($26 !== undefined ? {"prop:pattern": $26} : {})}
            {...($27 !== undefined ? {"prop:placeholder": $27} : {})}
            {...($28 !== undefined ? {"prop:readonly": $28} : {})}
            {...($29 !== undefined ? {"prop:required": $29} : {})}
            {...($30 !== undefined ? {"prop:shape": $30} : {})}
            {...($31 !== undefined ? {"prop:spellcheck": $31} : {})}
            {...($32 !== undefined ? {"prop:step": $32} : {})}
            {...($33 !== undefined ? {"prop:type": $33} : {})}
            {...($34 !== undefined ? {"prop:value": $34} : {})}
            {...($35 !== undefined ? {"on:ionBlur": $35} : {})}
            {...($36 !== undefined ? {"on:ionChange": $36} : {})}
            {...($37 !== undefined ? {"on:ionFocus": $37} : {})}
            {...($38 !== undefined ? {"on:ionInput": $38} : {})}
            {...($39 !== undefined ? {"on:click": $39} : {})}
            {...($40 !== undefined ? {"on:dblclick": $40} : {})}
            {...($41 !== undefined ? {"on:mousedown": $41} : {})}
            {...($42 !== undefined ? {"on:mouseup": $42} : {})}
            {...($43 !== undefined ? {"on:mouseenter": $43} : {})}
            {...($44 !== undefined ? {"on:mouseleave": $44} : {})}
            {...($45 !== undefined ? {"on:mousemove": $45} : {})}
            {...($46 !== undefined ? {"on:mouseover": $46} : {})}
            {...($47 !== undefined ? {"on:mouseout": $47} : {})}
            {...($48 !== undefined ? {"on:contextmenu": $48} : {})}
            {...($49 !== undefined ? {"on:keydown": $49} : {})}
            {...($50 !== undefined ? {"on:keyup": $50} : {})}
            {...($51 !== undefined ? {"on:keypress": $51} : {})}
            {...($52 !== undefined ? {"on:focus": $52} : {})}
            {...($53 !== undefined ? {"on:blur": $53} : {})}
            {...($54 !== undefined ? {"on:input": $54} : {})}
            {...($55 !== undefined ? {"on:change": $55} : {})}
            {...($56 !== undefined ? {"on:submit": $56} : {})}
            {...($57 !== undefined ? {"on:scroll": $57} : {})}
            {...($58 !== undefined ? {"on:wheel": $58} : {})}
            {...($59 !== undefined ? {"on:touchstart": $59} : {})}
            {...($60 !== undefined ? {"on:touchmove": $60} : {})}
            {...($61 !== undefined ? {"on:touchend": $61} : {})}
            {...($62 !== undefined ? {"on:touchcancel": $62} : {})}
            {...($63 !== undefined ? {"on:pointerdown": $63} : {})}
            {...($64 !== undefined ? {"on:pointerup": $64} : {})}
            {...($65 !== undefined ? {"on:pointermove": $65} : {})}
            {...($66 !== undefined ? {"on:pointerenter": $66} : {})}
            {...($67 !== undefined ? {"on:pointerleave": $67} : {})}
            {...($68 !== undefined ? {"on:pointercancel": $68} : {})}
            {...($69 !== undefined ? {class: $69} : {})}
            {...($70 !== undefined ? {style: $70} : {})}
            {...($71 !== undefined ? {slot: $71} : {})}
            {...($72 !== undefined ? {id: $72} : {})}
            {...$75}
            {...$76}
            {...$77}
            {...($78 !== undefined ? {classList: $78} : {})}
            ref={$73}
        >{$74}</ion-input>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background color of the input boxes</para>
    /// <para>--border-color - Border color of the input boxes</para>
    /// <para>--border-radius - Border radius of the input boxes</para>
    /// <para>--border-width - Border width of the input boxes</para>
    /// <para>--color - Text color of the input</para>
    /// <para>--height - Height of input boxes</para>
    /// <para>--highlight-color-focused - The color of the highlight on the input when focused</para>
    /// <para>--highlight-color-invalid - The color of the highlight on the input when invalid</para>
    /// <para>--highlight-color-valid - The color of the highlight on the input when valid</para>
    /// <para>--margin-bottom - Bottom margin of the input group</para>
    /// <para>... and 13 more CSS properties</para>
    /// </remarks>
    static member inputOtp (
            ?autocapitalize: string,
            ?color: IonColor,
            ?disabled: bool,
            ?fill: ButtonFill,
            ?inputmode: string,
            ?length: int,
            ?pattern: string,
            ?readonly: bool,
            ?separators: float,
            ?shape: ButtonShape,
            ?size: IonSize,
            ?type': string,
            ?value: string,
            ?onIonBlur: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonChange: CustomEvent<InputOtpChangeEventDetail> -> unit,
            ?onIonComplete: CustomEvent<InputOtpCompleteEventDetail> -> unit,
            ?onIonFocus: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonInput: CustomEvent<InputOtpInputEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonInputOtp()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (autocapitalize, color, disabled, fill, inputmode, length, pattern, readonly, separators, shape, size, type', value, onIonBlur, onIonChange, onIonComplete, onIonFocus, onIonInput, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-input-otp
            {...($0 !== undefined ? {"prop:autocapitalize": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:fill": $3} : {})}
            {...($4 !== undefined ? {"prop:inputmode": $4} : {})}
            {...($5 !== undefined ? {"prop:length": $5} : {})}
            {...($6 !== undefined ? {"prop:pattern": $6} : {})}
            {...($7 !== undefined ? {"prop:readonly": $7} : {})}
            {...($8 !== undefined ? {"prop:separators": $8} : {})}
            {...($9 !== undefined ? {"prop:shape": $9} : {})}
            {...($10 !== undefined ? {"prop:size": $10} : {})}
            {...($11 !== undefined ? {"prop:type": $11} : {})}
            {...($12 !== undefined ? {"prop:value": $12} : {})}
            {...($13 !== undefined ? {"on:ionBlur": $13} : {})}
            {...($14 !== undefined ? {"on:ionChange": $14} : {})}
            {...($15 !== undefined ? {"on:ionComplete": $15} : {})}
            {...($16 !== undefined ? {"on:ionFocus": $16} : {})}
            {...($17 !== undefined ? {"on:ionInput": $17} : {})}
            {...($18 !== undefined ? {"on:click": $18} : {})}
            {...($19 !== undefined ? {"on:dblclick": $19} : {})}
            {...($20 !== undefined ? {"on:mousedown": $20} : {})}
            {...($21 !== undefined ? {"on:mouseup": $21} : {})}
            {...($22 !== undefined ? {"on:mouseenter": $22} : {})}
            {...($23 !== undefined ? {"on:mouseleave": $23} : {})}
            {...($24 !== undefined ? {"on:mousemove": $24} : {})}
            {...($25 !== undefined ? {"on:mouseover": $25} : {})}
            {...($26 !== undefined ? {"on:mouseout": $26} : {})}
            {...($27 !== undefined ? {"on:contextmenu": $27} : {})}
            {...($28 !== undefined ? {"on:keydown": $28} : {})}
            {...($29 !== undefined ? {"on:keyup": $29} : {})}
            {...($30 !== undefined ? {"on:keypress": $30} : {})}
            {...($31 !== undefined ? {"on:focus": $31} : {})}
            {...($32 !== undefined ? {"on:blur": $32} : {})}
            {...($33 !== undefined ? {"on:input": $33} : {})}
            {...($34 !== undefined ? {"on:change": $34} : {})}
            {...($35 !== undefined ? {"on:submit": $35} : {})}
            {...($36 !== undefined ? {"on:scroll": $36} : {})}
            {...($37 !== undefined ? {"on:wheel": $37} : {})}
            {...($38 !== undefined ? {"on:touchstart": $38} : {})}
            {...($39 !== undefined ? {"on:touchmove": $39} : {})}
            {...($40 !== undefined ? {"on:touchend": $40} : {})}
            {...($41 !== undefined ? {"on:touchcancel": $41} : {})}
            {...($42 !== undefined ? {"on:pointerdown": $42} : {})}
            {...($43 !== undefined ? {"on:pointerup": $43} : {})}
            {...($44 !== undefined ? {"on:pointermove": $44} : {})}
            {...($45 !== undefined ? {"on:pointerenter": $45} : {})}
            {...($46 !== undefined ? {"on:pointerleave": $46} : {})}
            {...($47 !== undefined ? {"on:pointercancel": $47} : {})}
            {...($48 !== undefined ? {class: $48} : {})}
            {...($49 !== undefined ? {style: $49} : {})}
            {...($50 !== undefined ? {slot: $50} : {})}
            {...($51 !== undefined ? {id: $51} : {})}
            {...$54}
            {...$55}
            {...$56}
            {...($57 !== undefined ? {classList: $57} : {})}
            ref={$52}
        >{$53}</ion-input-otp>;
    })()"""
        )

    /// <summary></summary>
    static member inputPasswordToggle (
            ?color: IonColor,
            ?hideIcon: string,
            ?mode: IonMode,
            ?showIcon: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonInputPasswordToggle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, hideIcon, mode, showIcon, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-input-password-toggle
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:hideIcon": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:showIcon": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-input-password-toggle>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the item</para>
    /// <para>--background-activated - Background of the item when pressed. Note: setting this will interfere with the Material Design ripple.</para>
    /// <para>--background-activated-opacity - Opacity of the item background when pressed</para>
    /// <para>--background-focused - Background of the item when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the item background when focused with the tab key</para>
    /// <para>--background-hover - Background of the item on hover</para>
    /// <para>--background-hover-opacity - Opacity of the background of the item on hover</para>
    /// <para>--border-color - Color of the item border</para>
    /// <para>--border-radius - Radius of the item border</para>
    /// <para>--border-style - Style of the item border</para>
    /// <para>... and 21 more CSS properties</para>
    /// </remarks>
    static member item (
            ?button: bool,
            ?color: IonColor,
            ?detail: bool,
            ?detailIcon: string,
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?lines: ItemLines,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?target: string,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItem()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (button, color, detail, detailIcon, disabled, download, href, lines, mode, rel, routerAnimation, routerDirection, target, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item
            {...($0 !== undefined ? {"prop:button": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:detail": $2} : {})}
            {...($3 !== undefined ? {"prop:detailIcon": $3} : {})}
            {...($4 !== undefined ? {"prop:disabled": $4} : {})}
            {...($5 !== undefined ? {"prop:download": $5} : {})}
            {...($6 !== undefined ? {"prop:href": $6} : {})}
            {...($7 !== undefined ? {"prop:lines": $7} : {})}
            {...($8 !== undefined ? {"prop:mode": $8} : {})}
            {...($9 !== undefined ? {"prop:rel": $9} : {})}
            {...($10 !== undefined ? {"prop:routerAnimation": $10} : {})}
            {...($11 !== undefined ? {"prop:routerDirection": $11} : {})}
            {...($12 !== undefined ? {"prop:target": $12} : {})}
            {...($13 !== undefined ? {"prop:type": $13} : {})}
            {...($14 !== undefined ? {"on:click": $14} : {})}
            {...($15 !== undefined ? {"on:dblclick": $15} : {})}
            {...($16 !== undefined ? {"on:mousedown": $16} : {})}
            {...($17 !== undefined ? {"on:mouseup": $17} : {})}
            {...($18 !== undefined ? {"on:mouseenter": $18} : {})}
            {...($19 !== undefined ? {"on:mouseleave": $19} : {})}
            {...($20 !== undefined ? {"on:mousemove": $20} : {})}
            {...($21 !== undefined ? {"on:mouseover": $21} : {})}
            {...($22 !== undefined ? {"on:mouseout": $22} : {})}
            {...($23 !== undefined ? {"on:contextmenu": $23} : {})}
            {...($24 !== undefined ? {"on:keydown": $24} : {})}
            {...($25 !== undefined ? {"on:keyup": $25} : {})}
            {...($26 !== undefined ? {"on:keypress": $26} : {})}
            {...($27 !== undefined ? {"on:focus": $27} : {})}
            {...($28 !== undefined ? {"on:blur": $28} : {})}
            {...($29 !== undefined ? {"on:input": $29} : {})}
            {...($30 !== undefined ? {"on:change": $30} : {})}
            {...($31 !== undefined ? {"on:submit": $31} : {})}
            {...($32 !== undefined ? {"on:scroll": $32} : {})}
            {...($33 !== undefined ? {"on:wheel": $33} : {})}
            {...($34 !== undefined ? {"on:touchstart": $34} : {})}
            {...($35 !== undefined ? {"on:touchmove": $35} : {})}
            {...($36 !== undefined ? {"on:touchend": $36} : {})}
            {...($37 !== undefined ? {"on:touchcancel": $37} : {})}
            {...($38 !== undefined ? {"on:pointerdown": $38} : {})}
            {...($39 !== undefined ? {"on:pointerup": $39} : {})}
            {...($40 !== undefined ? {"on:pointermove": $40} : {})}
            {...($41 !== undefined ? {"on:pointerenter": $41} : {})}
            {...($42 !== undefined ? {"on:pointerleave": $42} : {})}
            {...($43 !== undefined ? {"on:pointercancel": $43} : {})}
            {...($44 !== undefined ? {class: $44} : {})}
            {...($45 !== undefined ? {style: $45} : {})}
            {...($46 !== undefined ? {slot: $46} : {})}
            {...($47 !== undefined ? {id: $47} : {})}
            {...$50}
            {...$51}
            {...$52}
            {...($53 !== undefined ? {classList: $53} : {})}
            ref={$48}
        >{$49}</ion-item>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the item divider</para>
    /// <para>--color - Color of the item divider</para>
    /// <para>--inner-padding-bottom - Bottom inner padding of the item divider</para>
    /// <para>--inner-padding-end - End inner padding of the item divider</para>
    /// <para>--inner-padding-start - Start inner padding of the item divider</para>
    /// <para>--inner-padding-top - Top inner padding of the item divider</para>
    /// <para>--padding-bottom - Bottom padding of the item divider</para>
    /// <para>--padding-end - Right padding if direction is left-to-right, and left padding if direction is right-to-left of the item divider</para>
    /// <para>--padding-start - Left padding if direction is left-to-right, and right padding if direction is right-to-left of the item divider</para>
    /// <para>--padding-top - Top padding of the item divider</para>
    /// </remarks>
    static member itemDivider (
            ?color: IonColor,
            ?mode: IonMode,
            ?sticky: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItemDivider()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, sticky, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item-divider
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:sticky": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-item-divider>;
    })()"""
        )

    /// <summary></summary>
    static member itemGroup (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItemGroup()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item-group
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-item-group>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the item option</para>
    /// <para>--color - Color of the item option</para>
    /// </remarks>
    static member itemOption (
            ?color: IonColor,
            ?disabled: bool,
            ?download: string,
            ?expandable: bool,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?target: string,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItemOption()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, disabled, download, expandable, href, mode, rel, target, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item-option
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:download": $2} : {})}
            {...($3 !== undefined ? {"prop:expandable": $3} : {})}
            {...($4 !== undefined ? {"prop:href": $4} : {})}
            {...($5 !== undefined ? {"prop:mode": $5} : {})}
            {...($6 !== undefined ? {"prop:rel": $6} : {})}
            {...($7 !== undefined ? {"prop:target": $7} : {})}
            {...($8 !== undefined ? {"prop:type": $8} : {})}
            {...($9 !== undefined ? {"on:click": $9} : {})}
            {...($10 !== undefined ? {"on:dblclick": $10} : {})}
            {...($11 !== undefined ? {"on:mousedown": $11} : {})}
            {...($12 !== undefined ? {"on:mouseup": $12} : {})}
            {...($13 !== undefined ? {"on:mouseenter": $13} : {})}
            {...($14 !== undefined ? {"on:mouseleave": $14} : {})}
            {...($15 !== undefined ? {"on:mousemove": $15} : {})}
            {...($16 !== undefined ? {"on:mouseover": $16} : {})}
            {...($17 !== undefined ? {"on:mouseout": $17} : {})}
            {...($18 !== undefined ? {"on:contextmenu": $18} : {})}
            {...($19 !== undefined ? {"on:keydown": $19} : {})}
            {...($20 !== undefined ? {"on:keyup": $20} : {})}
            {...($21 !== undefined ? {"on:keypress": $21} : {})}
            {...($22 !== undefined ? {"on:focus": $22} : {})}
            {...($23 !== undefined ? {"on:blur": $23} : {})}
            {...($24 !== undefined ? {"on:input": $24} : {})}
            {...($25 !== undefined ? {"on:change": $25} : {})}
            {...($26 !== undefined ? {"on:submit": $26} : {})}
            {...($27 !== undefined ? {"on:scroll": $27} : {})}
            {...($28 !== undefined ? {"on:wheel": $28} : {})}
            {...($29 !== undefined ? {"on:touchstart": $29} : {})}
            {...($30 !== undefined ? {"on:touchmove": $30} : {})}
            {...($31 !== undefined ? {"on:touchend": $31} : {})}
            {...($32 !== undefined ? {"on:touchcancel": $32} : {})}
            {...($33 !== undefined ? {"on:pointerdown": $33} : {})}
            {...($34 !== undefined ? {"on:pointerup": $34} : {})}
            {...($35 !== undefined ? {"on:pointermove": $35} : {})}
            {...($36 !== undefined ? {"on:pointerenter": $36} : {})}
            {...($37 !== undefined ? {"on:pointerleave": $37} : {})}
            {...($38 !== undefined ? {"on:pointercancel": $38} : {})}
            {...($39 !== undefined ? {class: $39} : {})}
            {...($40 !== undefined ? {style: $40} : {})}
            {...($41 !== undefined ? {slot: $41} : {})}
            {...($42 !== undefined ? {id: $42} : {})}
            {...$45}
            {...$46}
            {...$47}
            {...($48 !== undefined ? {classList: $48} : {})}
            ref={$43}
        >{$44}</ion-item-option>;
    })()"""
        )

    /// <summary></summary>
    static member itemOptions (
            ?side: PositionSide,
            ?onIonSwipe: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItemOptions()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (side, onIonSwipe, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item-options
            {...($0 !== undefined ? {"prop:side": $0} : {})}
            {...($1 !== undefined ? {"on:ionSwipe": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-item-options>;
    })()"""
        )

    /// <summary></summary>
    static member itemSliding (
            ?disabled: bool,
            ?onIonDrag: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonItemSliding()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, onIonDrag, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-item-sliding
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"on:ionDrag": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-item-sliding>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the label. This property is only available when using `ion-label` inside of an `ion-item`.</para>
    /// </remarks>
    static member label (
            ?color: IonColor,
            ?mode: IonMode,
            ?position: LabelPlacement,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonLabel()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, position, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-label
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:position": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-label>;
    })()"""
        )

    /// <summary></summary>
    static member list (
            ?inset: bool,
            ?lines: ItemLines,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonList()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (inset, lines, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-list
            {...($0 !== undefined ? {"prop:inset": $0} : {})}
            {...($1 !== undefined ? {"prop:lines": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-list>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the list header</para>
    /// <para>--border-color - Color of the list header border</para>
    /// <para>--border-style - Style of the list header border</para>
    /// <para>--border-width - Width of the list header border</para>
    /// <para>--color - Color of the list header text</para>
    /// <para>--inner-border-width - Width of the inner list header border</para>
    /// </remarks>
    static member listHeader (
            ?color: IonColor,
            ?lines: ItemLines,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonListHeader()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, lines, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-list-header
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:lines": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-list-header>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the loading dialog</para>
    /// <para>--height - Height of the loading dialog</para>
    /// <para>--max-height - Maximum height of the loading dialog</para>
    /// <para>--max-width - Maximum width of the loading dialog</para>
    /// <para>--min-height - Minimum height of the loading dialog</para>
    /// <para>--min-width - Minimum width of the loading dialog</para>
    /// <para>--spinner-color - Color of the loading spinner</para>
    /// <para>--width - Width of the loading dialog</para>
    /// </remarks>
    static member loading (
            ?animated: bool,
            ?backdropDismiss: bool,
            ?cssClass: string,
            ?duration: float,
            ?enterAnimation: obj,
            ?htmlAttributes: obj,
            ?isOpen: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?message: string,
            ?mode: IonMode,
            ?showBackdrop: bool,
            ?spinner: SpinnerName,
            ?translucent: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonLoadingDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonLoadingDidPresent: Browser.Types.Event -> unit,
            ?onIonLoadingWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonLoadingWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonLoading()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, backdropDismiss, cssClass, duration, enterAnimation, htmlAttributes, isOpen, keyboardClose, leaveAnimation, message, mode, showBackdrop, spinner, translucent, trigger, onDidDismiss, onDidPresent, onIonLoadingDidDismiss, onIonLoadingDidPresent, onIonLoadingWillDismiss, onIonLoadingWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-loading
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:backdropDismiss": $1} : {})}
            {...($2 !== undefined ? {"prop:cssClass": $2} : {})}
            {...($3 !== undefined ? {"prop:duration": $3} : {})}
            {...($4 !== undefined ? {"prop:enterAnimation": $4} : {})}
            {...($5 !== undefined ? {"prop:htmlAttributes": $5} : {})}
            {...($6 !== undefined ? {"prop:isOpen": $6} : {})}
            {...($7 !== undefined ? {"prop:keyboardClose": $7} : {})}
            {...($8 !== undefined ? {"prop:leaveAnimation": $8} : {})}
            {...($9 !== undefined ? {"prop:message": $9} : {})}
            {...($10 !== undefined ? {"prop:mode": $10} : {})}
            {...($11 !== undefined ? {"prop:showBackdrop": $11} : {})}
            {...($12 !== undefined ? {"prop:spinner": $12} : {})}
            {...($13 !== undefined ? {"prop:translucent": $13} : {})}
            {...($14 !== undefined ? {"prop:trigger": $14} : {})}
            {...($15 !== undefined ? {"on:didDismiss": $15} : {})}
            {...($16 !== undefined ? {"on:didPresent": $16} : {})}
            {...($17 !== undefined ? {"on:ionLoadingDidDismiss": $17} : {})}
            {...($18 !== undefined ? {"on:ionLoadingDidPresent": $18} : {})}
            {...($19 !== undefined ? {"on:ionLoadingWillDismiss": $19} : {})}
            {...($20 !== undefined ? {"on:ionLoadingWillPresent": $20} : {})}
            {...($21 !== undefined ? {"on:willDismiss": $21} : {})}
            {...($22 !== undefined ? {"on:willPresent": $22} : {})}
            {...($23 !== undefined ? {"on:click": $23} : {})}
            {...($24 !== undefined ? {"on:dblclick": $24} : {})}
            {...($25 !== undefined ? {"on:mousedown": $25} : {})}
            {...($26 !== undefined ? {"on:mouseup": $26} : {})}
            {...($27 !== undefined ? {"on:mouseenter": $27} : {})}
            {...($28 !== undefined ? {"on:mouseleave": $28} : {})}
            {...($29 !== undefined ? {"on:mousemove": $29} : {})}
            {...($30 !== undefined ? {"on:mouseover": $30} : {})}
            {...($31 !== undefined ? {"on:mouseout": $31} : {})}
            {...($32 !== undefined ? {"on:contextmenu": $32} : {})}
            {...($33 !== undefined ? {"on:keydown": $33} : {})}
            {...($34 !== undefined ? {"on:keyup": $34} : {})}
            {...($35 !== undefined ? {"on:keypress": $35} : {})}
            {...($36 !== undefined ? {"on:focus": $36} : {})}
            {...($37 !== undefined ? {"on:blur": $37} : {})}
            {...($38 !== undefined ? {"on:input": $38} : {})}
            {...($39 !== undefined ? {"on:change": $39} : {})}
            {...($40 !== undefined ? {"on:submit": $40} : {})}
            {...($41 !== undefined ? {"on:scroll": $41} : {})}
            {...($42 !== undefined ? {"on:wheel": $42} : {})}
            {...($43 !== undefined ? {"on:touchstart": $43} : {})}
            {...($44 !== undefined ? {"on:touchmove": $44} : {})}
            {...($45 !== undefined ? {"on:touchend": $45} : {})}
            {...($46 !== undefined ? {"on:touchcancel": $46} : {})}
            {...($47 !== undefined ? {"on:pointerdown": $47} : {})}
            {...($48 !== undefined ? {"on:pointerup": $48} : {})}
            {...($49 !== undefined ? {"on:pointermove": $49} : {})}
            {...($50 !== undefined ? {"on:pointerenter": $50} : {})}
            {...($51 !== undefined ? {"on:pointerleave": $51} : {})}
            {...($52 !== undefined ? {"on:pointercancel": $52} : {})}
            {...($53 !== undefined ? {class: $53} : {})}
            {...($54 !== undefined ? {style: $54} : {})}
            {...($55 !== undefined ? {slot: $55} : {})}
            {...($56 !== undefined ? {id: $56} : {})}
            {...$59}
            {...$60}
            {...$61}
            {...($62 !== undefined ? {classList: $62} : {})}
            ref={$57}
        >{$58}</ion-loading>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the menu</para>
    /// <para>--height - Height of the menu</para>
    /// <para>--max-height - Maximum height of the menu</para>
    /// <para>--max-width - Maximum width of the menu</para>
    /// <para>--min-height - Minimum height of the menu</para>
    /// <para>--min-width - Minimum width of the menu</para>
    /// <para>--width - Width of the menu</para>
    /// </remarks>
    static member menu (
            ?contentId: string,
            ?disabled: bool,
            ?maxEdgeStart: float,
            ?menuId: string,
            ?side: PositionSide,
            ?swipeGesture: bool,
            ?type': string,
            ?onIonDidClose: CustomEvent<MenuChangeEventDetail> -> unit,
            ?onIonDidOpen: Browser.Types.Event -> unit,
            ?onIonWillClose: CustomEvent<MenuChangeEventDetail> -> unit,
            ?onIonWillOpen: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonMenu()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (contentId, disabled, maxEdgeStart, menuId, side, swipeGesture, type', onIonDidClose, onIonDidOpen, onIonWillClose, onIonWillOpen, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-menu
            {...($0 !== undefined ? {"prop:contentId": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:maxEdgeStart": $2} : {})}
            {...($3 !== undefined ? {"prop:menuId": $3} : {})}
            {...($4 !== undefined ? {"prop:side": $4} : {})}
            {...($5 !== undefined ? {"prop:swipeGesture": $5} : {})}
            {...($6 !== undefined ? {"prop:type": $6} : {})}
            {...($7 !== undefined ? {"on:ionDidClose": $7} : {})}
            {...($8 !== undefined ? {"on:ionDidOpen": $8} : {})}
            {...($9 !== undefined ? {"on:ionWillClose": $9} : {})}
            {...($10 !== undefined ? {"on:ionWillOpen": $10} : {})}
            {...($11 !== undefined ? {"on:click": $11} : {})}
            {...($12 !== undefined ? {"on:dblclick": $12} : {})}
            {...($13 !== undefined ? {"on:mousedown": $13} : {})}
            {...($14 !== undefined ? {"on:mouseup": $14} : {})}
            {...($15 !== undefined ? {"on:mouseenter": $15} : {})}
            {...($16 !== undefined ? {"on:mouseleave": $16} : {})}
            {...($17 !== undefined ? {"on:mousemove": $17} : {})}
            {...($18 !== undefined ? {"on:mouseover": $18} : {})}
            {...($19 !== undefined ? {"on:mouseout": $19} : {})}
            {...($20 !== undefined ? {"on:contextmenu": $20} : {})}
            {...($21 !== undefined ? {"on:keydown": $21} : {})}
            {...($22 !== undefined ? {"on:keyup": $22} : {})}
            {...($23 !== undefined ? {"on:keypress": $23} : {})}
            {...($24 !== undefined ? {"on:focus": $24} : {})}
            {...($25 !== undefined ? {"on:blur": $25} : {})}
            {...($26 !== undefined ? {"on:input": $26} : {})}
            {...($27 !== undefined ? {"on:change": $27} : {})}
            {...($28 !== undefined ? {"on:submit": $28} : {})}
            {...($29 !== undefined ? {"on:scroll": $29} : {})}
            {...($30 !== undefined ? {"on:wheel": $30} : {})}
            {...($31 !== undefined ? {"on:touchstart": $31} : {})}
            {...($32 !== undefined ? {"on:touchmove": $32} : {})}
            {...($33 !== undefined ? {"on:touchend": $33} : {})}
            {...($34 !== undefined ? {"on:touchcancel": $34} : {})}
            {...($35 !== undefined ? {"on:pointerdown": $35} : {})}
            {...($36 !== undefined ? {"on:pointerup": $36} : {})}
            {...($37 !== undefined ? {"on:pointermove": $37} : {})}
            {...($38 !== undefined ? {"on:pointerenter": $38} : {})}
            {...($39 !== undefined ? {"on:pointerleave": $39} : {})}
            {...($40 !== undefined ? {"on:pointercancel": $40} : {})}
            {...($41 !== undefined ? {class: $41} : {})}
            {...($42 !== undefined ? {style: $42} : {})}
            {...($43 !== undefined ? {slot: $43} : {})}
            {...($44 !== undefined ? {id: $44} : {})}
            {...$47}
            {...$48}
            {...$49}
            {...($50 !== undefined ? {classList: $50} : {})}
            ref={$45}
        >{$46}</ion-menu>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the menu button</para>
    /// <para>--background-focused - Background of the menu button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the menu button background when focused with the tab key</para>
    /// <para>--background-hover - Background of the menu button on hover</para>
    /// <para>--background-hover-opacity - Opacity of the background on hover</para>
    /// <para>--border-radius - Border radius of the menu button</para>
    /// <para>--color - Color of the menu button</para>
    /// <para>--color-focused - Color of the menu button when focused with the tab key</para>
    /// <para>--color-hover - Color of the menu button on hover</para>
    /// <para>--padding-bottom - Bottom padding of the button</para>
    /// <para>... and 3 more CSS properties</para>
    /// </remarks>
    static member menuButton (
            ?autoHide: bool,
            ?color: IonColor,
            ?disabled: bool,
            ?menu: string,
            ?mode: IonMode,
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonMenuButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (autoHide, color, disabled, menu, mode, type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-menu-button
            {...($0 !== undefined ? {"prop:autoHide": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:menu": $3} : {})}
            {...($4 !== undefined ? {"prop:mode": $4} : {})}
            {...($5 !== undefined ? {"prop:type": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-menu-button>;
    })()"""
        )

    /// <summary></summary>
    static member menuToggle (
            ?autoHide: bool,
            ?menu: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonMenuToggle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (autoHide, menu, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-menu-toggle
            {...($0 !== undefined ? {"prop:autoHide": $0} : {})}
            {...($1 !== undefined ? {"prop:menu": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-menu-toggle>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the modal content</para>
    /// <para>--border-color - Border color of the modal content</para>
    /// <para>--border-radius - Border radius of the modal content</para>
    /// <para>--border-style - Border style of the modal content</para>
    /// <para>--border-width - Border width of the modal content</para>
    /// <para>--height - Height of the modal</para>
    /// <para>--max-height - Maximum height of the modal</para>
    /// <para>--max-width - Maximum width of the modal</para>
    /// <para>--min-height - Minimum height of the modal</para>
    /// <para>... and 2 more CSS properties</para>
    /// </remarks>
    static member modal (
            ?animated: bool,
            ?backdropBreakpoint: float,
            ?backdropDismiss: bool,
            ?breakpoints: float,
            ?canDismiss: obj,
            ?enterAnimation: obj,
            ?expandToScroll: bool,
            ?focusTrap: bool,
            ?handle: bool,
            ?handleBehavior: HandleBehavior,
            ?htmlAttributes: obj,
            ?initialBreakpoint: float,
            ?isOpen: bool,
            ?keepContentsMounted: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?mode: IonMode,
            ?presentingElement: Browser.Types.HTMLElement,
            ?showBackdrop: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonBreakpointDidChange: CustomEvent<ModalBreakpointChangeEventDetail> -> unit,
            ?onIonModalDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonModalDidPresent: Browser.Types.Event -> unit,
            ?onIonModalWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonModalWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonModal()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, backdropBreakpoint, backdropDismiss, breakpoints, canDismiss, enterAnimation, expandToScroll, focusTrap, handle, handleBehavior, htmlAttributes, initialBreakpoint, isOpen, keepContentsMounted, keyboardClose, leaveAnimation, mode, presentingElement, showBackdrop, trigger, onDidDismiss, onDidPresent, onIonBreakpointDidChange, onIonModalDidDismiss, onIonModalDidPresent, onIonModalWillDismiss, onIonModalWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-modal
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:backdropBreakpoint": $1} : {})}
            {...($2 !== undefined ? {"prop:backdropDismiss": $2} : {})}
            {...($3 !== undefined ? {"prop:breakpoints": $3} : {})}
            {...($4 !== undefined ? {"prop:canDismiss": $4} : {})}
            {...($5 !== undefined ? {"prop:enterAnimation": $5} : {})}
            {...($6 !== undefined ? {"prop:expandToScroll": $6} : {})}
            {...($7 !== undefined ? {"prop:focusTrap": $7} : {})}
            {...($8 !== undefined ? {"prop:handle": $8} : {})}
            {...($9 !== undefined ? {"prop:handleBehavior": $9} : {})}
            {...($10 !== undefined ? {"prop:htmlAttributes": $10} : {})}
            {...($11 !== undefined ? {"prop:initialBreakpoint": $11} : {})}
            {...($12 !== undefined ? {"prop:isOpen": $12} : {})}
            {...($13 !== undefined ? {"prop:keepContentsMounted": $13} : {})}
            {...($14 !== undefined ? {"prop:keyboardClose": $14} : {})}
            {...($15 !== undefined ? {"prop:leaveAnimation": $15} : {})}
            {...($16 !== undefined ? {"prop:mode": $16} : {})}
            {...($17 !== undefined ? {"prop:presentingElement": $17} : {})}
            {...($18 !== undefined ? {"prop:showBackdrop": $18} : {})}
            {...($19 !== undefined ? {"prop:trigger": $19} : {})}
            {...($20 !== undefined ? {"on:didDismiss": $20} : {})}
            {...($21 !== undefined ? {"on:didPresent": $21} : {})}
            {...($22 !== undefined ? {"on:ionBreakpointDidChange": $22} : {})}
            {...($23 !== undefined ? {"on:ionModalDidDismiss": $23} : {})}
            {...($24 !== undefined ? {"on:ionModalDidPresent": $24} : {})}
            {...($25 !== undefined ? {"on:ionModalWillDismiss": $25} : {})}
            {...($26 !== undefined ? {"on:ionModalWillPresent": $26} : {})}
            {...($27 !== undefined ? {"on:willDismiss": $27} : {})}
            {...($28 !== undefined ? {"on:willPresent": $28} : {})}
            {...($29 !== undefined ? {"on:click": $29} : {})}
            {...($30 !== undefined ? {"on:dblclick": $30} : {})}
            {...($31 !== undefined ? {"on:mousedown": $31} : {})}
            {...($32 !== undefined ? {"on:mouseup": $32} : {})}
            {...($33 !== undefined ? {"on:mouseenter": $33} : {})}
            {...($34 !== undefined ? {"on:mouseleave": $34} : {})}
            {...($35 !== undefined ? {"on:mousemove": $35} : {})}
            {...($36 !== undefined ? {"on:mouseover": $36} : {})}
            {...($37 !== undefined ? {"on:mouseout": $37} : {})}
            {...($38 !== undefined ? {"on:contextmenu": $38} : {})}
            {...($39 !== undefined ? {"on:keydown": $39} : {})}
            {...($40 !== undefined ? {"on:keyup": $40} : {})}
            {...($41 !== undefined ? {"on:keypress": $41} : {})}
            {...($42 !== undefined ? {"on:focus": $42} : {})}
            {...($43 !== undefined ? {"on:blur": $43} : {})}
            {...($44 !== undefined ? {"on:input": $44} : {})}
            {...($45 !== undefined ? {"on:change": $45} : {})}
            {...($46 !== undefined ? {"on:submit": $46} : {})}
            {...($47 !== undefined ? {"on:scroll": $47} : {})}
            {...($48 !== undefined ? {"on:wheel": $48} : {})}
            {...($49 !== undefined ? {"on:touchstart": $49} : {})}
            {...($50 !== undefined ? {"on:touchmove": $50} : {})}
            {...($51 !== undefined ? {"on:touchend": $51} : {})}
            {...($52 !== undefined ? {"on:touchcancel": $52} : {})}
            {...($53 !== undefined ? {"on:pointerdown": $53} : {})}
            {...($54 !== undefined ? {"on:pointerup": $54} : {})}
            {...($55 !== undefined ? {"on:pointermove": $55} : {})}
            {...($56 !== undefined ? {"on:pointerenter": $56} : {})}
            {...($57 !== undefined ? {"on:pointerleave": $57} : {})}
            {...($58 !== undefined ? {"on:pointercancel": $58} : {})}
            {...($59 !== undefined ? {class: $59} : {})}
            {...($60 !== undefined ? {style: $60} : {})}
            {...($61 !== undefined ? {slot: $61} : {})}
            {...($62 !== undefined ? {id: $62} : {})}
            {...$65}
            {...$66}
            {...$67}
            {...($68 !== undefined ? {classList: $68} : {})}
            ref={$63}
        >{$64}</ion-modal>;
    })()"""
        )

    /// <summary></summary>
    static member nav (
            ?animated: bool,
            ?animation: obj,
            ?root: Browser.Types.HTMLElement,
            ?rootParams: obj,
            ?swipeGesture: bool,
            ?onIonNavDidChange: Browser.Types.Event -> unit,
            ?onIonNavWillChange: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonNav()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, animation, root, rootParams, swipeGesture, onIonNavDidChange, onIonNavWillChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-nav
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:animation": $1} : {})}
            {...($2 !== undefined ? {"prop:root": $2} : {})}
            {...($3 !== undefined ? {"prop:rootParams": $3} : {})}
            {...($4 !== undefined ? {"prop:swipeGesture": $4} : {})}
            {...($5 !== undefined ? {"on:ionNavDidChange": $5} : {})}
            {...($6 !== undefined ? {"on:ionNavWillChange": $6} : {})}
            {...($7 !== undefined ? {"on:click": $7} : {})}
            {...($8 !== undefined ? {"on:dblclick": $8} : {})}
            {...($9 !== undefined ? {"on:mousedown": $9} : {})}
            {...($10 !== undefined ? {"on:mouseup": $10} : {})}
            {...($11 !== undefined ? {"on:mouseenter": $11} : {})}
            {...($12 !== undefined ? {"on:mouseleave": $12} : {})}
            {...($13 !== undefined ? {"on:mousemove": $13} : {})}
            {...($14 !== undefined ? {"on:mouseover": $14} : {})}
            {...($15 !== undefined ? {"on:mouseout": $15} : {})}
            {...($16 !== undefined ? {"on:contextmenu": $16} : {})}
            {...($17 !== undefined ? {"on:keydown": $17} : {})}
            {...($18 !== undefined ? {"on:keyup": $18} : {})}
            {...($19 !== undefined ? {"on:keypress": $19} : {})}
            {...($20 !== undefined ? {"on:focus": $20} : {})}
            {...($21 !== undefined ? {"on:blur": $21} : {})}
            {...($22 !== undefined ? {"on:input": $22} : {})}
            {...($23 !== undefined ? {"on:change": $23} : {})}
            {...($24 !== undefined ? {"on:submit": $24} : {})}
            {...($25 !== undefined ? {"on:scroll": $25} : {})}
            {...($26 !== undefined ? {"on:wheel": $26} : {})}
            {...($27 !== undefined ? {"on:touchstart": $27} : {})}
            {...($28 !== undefined ? {"on:touchmove": $28} : {})}
            {...($29 !== undefined ? {"on:touchend": $29} : {})}
            {...($30 !== undefined ? {"on:touchcancel": $30} : {})}
            {...($31 !== undefined ? {"on:pointerdown": $31} : {})}
            {...($32 !== undefined ? {"on:pointerup": $32} : {})}
            {...($33 !== undefined ? {"on:pointermove": $33} : {})}
            {...($34 !== undefined ? {"on:pointerenter": $34} : {})}
            {...($35 !== undefined ? {"on:pointerleave": $35} : {})}
            {...($36 !== undefined ? {"on:pointercancel": $36} : {})}
            {...($37 !== undefined ? {class: $37} : {})}
            {...($38 !== undefined ? {style: $38} : {})}
            {...($39 !== undefined ? {slot: $39} : {})}
            {...($40 !== undefined ? {id: $40} : {})}
            {...$43}
            {...$44}
            {...$45}
            {...($46 !== undefined ? {classList: $46} : {})}
            ref={$41}
        >{$42}</ion-nav>;
    })()"""
        )

    /// <summary></summary>
    static member navLink (
            ?``component``: Browser.Types.HTMLElement,
            ?componentProps: obj,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonNavLink()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (``component``, componentProps, routerAnimation, routerDirection, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-nav-link
            {...($0 !== undefined ? {"prop:component": $0} : {})}
            {...($1 !== undefined ? {"prop:componentProps": $1} : {})}
            {...($2 !== undefined ? {"prop:routerAnimation": $2} : {})}
            {...($3 !== undefined ? {"prop:routerDirection": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-nav-link>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the note</para>
    /// </remarks>
    static member note (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonNote()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-note
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-note>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--fade-background-rgb - Background of the gradient covering non-selected items in rgb format</para>
    /// <para>--highlight-background - Background of the picker highlight for the selected item</para>
    /// <para>--highlight-border-radius - Border radius of the picker highlight for the selected item</para>
    /// </remarks>
    static member picker (
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonPicker()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-picker
            {...($0 !== undefined ? {"prop:mode": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-picker>;
    })()"""
        )

    /// <summary></summary>
    static member pickerColumn (
            ?color: IonColor,
            ?disabled: bool,
            ?mode: IonMode,
            ?value: float,
            ?onIonChange: CustomEvent<PickerColumnChangeEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonPickerColumn()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, disabled, mode, value, onIonChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-picker-column
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:value": $3} : {})}
            {...($4 !== undefined ? {"on:ionChange": $4} : {})}
            {...($5 !== undefined ? {"on:click": $5} : {})}
            {...($6 !== undefined ? {"on:dblclick": $6} : {})}
            {...($7 !== undefined ? {"on:mousedown": $7} : {})}
            {...($8 !== undefined ? {"on:mouseup": $8} : {})}
            {...($9 !== undefined ? {"on:mouseenter": $9} : {})}
            {...($10 !== undefined ? {"on:mouseleave": $10} : {})}
            {...($11 !== undefined ? {"on:mousemove": $11} : {})}
            {...($12 !== undefined ? {"on:mouseover": $12} : {})}
            {...($13 !== undefined ? {"on:mouseout": $13} : {})}
            {...($14 !== undefined ? {"on:contextmenu": $14} : {})}
            {...($15 !== undefined ? {"on:keydown": $15} : {})}
            {...($16 !== undefined ? {"on:keyup": $16} : {})}
            {...($17 !== undefined ? {"on:keypress": $17} : {})}
            {...($18 !== undefined ? {"on:focus": $18} : {})}
            {...($19 !== undefined ? {"on:blur": $19} : {})}
            {...($20 !== undefined ? {"on:input": $20} : {})}
            {...($21 !== undefined ? {"on:change": $21} : {})}
            {...($22 !== undefined ? {"on:submit": $22} : {})}
            {...($23 !== undefined ? {"on:scroll": $23} : {})}
            {...($24 !== undefined ? {"on:wheel": $24} : {})}
            {...($25 !== undefined ? {"on:touchstart": $25} : {})}
            {...($26 !== undefined ? {"on:touchmove": $26} : {})}
            {...($27 !== undefined ? {"on:touchend": $27} : {})}
            {...($28 !== undefined ? {"on:touchcancel": $28} : {})}
            {...($29 !== undefined ? {"on:pointerdown": $29} : {})}
            {...($30 !== undefined ? {"on:pointerup": $30} : {})}
            {...($31 !== undefined ? {"on:pointermove": $31} : {})}
            {...($32 !== undefined ? {"on:pointerenter": $32} : {})}
            {...($33 !== undefined ? {"on:pointerleave": $33} : {})}
            {...($34 !== undefined ? {"on:pointercancel": $34} : {})}
            {...($35 !== undefined ? {class: $35} : {})}
            {...($36 !== undefined ? {style: $36} : {})}
            {...($37 !== undefined ? {slot: $37} : {})}
            {...($38 !== undefined ? {id: $38} : {})}
            {...$41}
            {...$42}
            {...$43}
            {...($44 !== undefined ? {classList: $44} : {})}
            ref={$39}
        >{$40}</ion-picker-column>;
    })()"""
        )

    /// <summary></summary>
    static member pickerColumnOption (
            ?color: IonColor,
            ?disabled: bool,
            ?value: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonPickerColumnOption()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, disabled, value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-picker-column-option
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:value": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-picker-column-option>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the picker</para>
    /// <para>--background-rgb - Background of the picker in rgb format</para>
    /// <para>--border-color - Border color of the picker</para>
    /// <para>--border-radius - Border radius of the picker</para>
    /// <para>--border-style - Border style of the picker</para>
    /// <para>--border-width - Border width of the picker</para>
    /// <para>--height - Height of the picker</para>
    /// <para>--max-height - Maximum height of the picker</para>
    /// <para>--max-width - Maximum width of the picker</para>
    /// <para>... and 3 more CSS properties</para>
    /// </remarks>
    static member pickerLegacy (
            ?animated: bool,
            ?backdropDismiss: bool,
            ?buttons: string,
            ?columns: string,
            ?cssClass: string,
            ?duration: float,
            ?enterAnimation: obj,
            ?htmlAttributes: obj,
            ?isOpen: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?mode: IonMode,
            ?showBackdrop: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonPickerDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonPickerDidPresent: Browser.Types.Event -> unit,
            ?onIonPickerWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonPickerWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonPickerLegacy()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, backdropDismiss, buttons, columns, cssClass, duration, enterAnimation, htmlAttributes, isOpen, keyboardClose, leaveAnimation, mode, showBackdrop, trigger, onDidDismiss, onDidPresent, onIonPickerDidDismiss, onIonPickerDidPresent, onIonPickerWillDismiss, onIonPickerWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-picker-legacy
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:backdropDismiss": $1} : {})}
            {...($2 !== undefined ? {"prop:buttons": $2} : {})}
            {...($3 !== undefined ? {"prop:columns": $3} : {})}
            {...($4 !== undefined ? {"prop:cssClass": $4} : {})}
            {...($5 !== undefined ? {"prop:duration": $5} : {})}
            {...($6 !== undefined ? {"prop:enterAnimation": $6} : {})}
            {...($7 !== undefined ? {"prop:htmlAttributes": $7} : {})}
            {...($8 !== undefined ? {"prop:isOpen": $8} : {})}
            {...($9 !== undefined ? {"prop:keyboardClose": $9} : {})}
            {...($10 !== undefined ? {"prop:leaveAnimation": $10} : {})}
            {...($11 !== undefined ? {"prop:mode": $11} : {})}
            {...($12 !== undefined ? {"prop:showBackdrop": $12} : {})}
            {...($13 !== undefined ? {"prop:trigger": $13} : {})}
            {...($14 !== undefined ? {"on:didDismiss": $14} : {})}
            {...($15 !== undefined ? {"on:didPresent": $15} : {})}
            {...($16 !== undefined ? {"on:ionPickerDidDismiss": $16} : {})}
            {...($17 !== undefined ? {"on:ionPickerDidPresent": $17} : {})}
            {...($18 !== undefined ? {"on:ionPickerWillDismiss": $18} : {})}
            {...($19 !== undefined ? {"on:ionPickerWillPresent": $19} : {})}
            {...($20 !== undefined ? {"on:willDismiss": $20} : {})}
            {...($21 !== undefined ? {"on:willPresent": $21} : {})}
            {...($22 !== undefined ? {"on:click": $22} : {})}
            {...($23 !== undefined ? {"on:dblclick": $23} : {})}
            {...($24 !== undefined ? {"on:mousedown": $24} : {})}
            {...($25 !== undefined ? {"on:mouseup": $25} : {})}
            {...($26 !== undefined ? {"on:mouseenter": $26} : {})}
            {...($27 !== undefined ? {"on:mouseleave": $27} : {})}
            {...($28 !== undefined ? {"on:mousemove": $28} : {})}
            {...($29 !== undefined ? {"on:mouseover": $29} : {})}
            {...($30 !== undefined ? {"on:mouseout": $30} : {})}
            {...($31 !== undefined ? {"on:contextmenu": $31} : {})}
            {...($32 !== undefined ? {"on:keydown": $32} : {})}
            {...($33 !== undefined ? {"on:keyup": $33} : {})}
            {...($34 !== undefined ? {"on:keypress": $34} : {})}
            {...($35 !== undefined ? {"on:focus": $35} : {})}
            {...($36 !== undefined ? {"on:blur": $36} : {})}
            {...($37 !== undefined ? {"on:input": $37} : {})}
            {...($38 !== undefined ? {"on:change": $38} : {})}
            {...($39 !== undefined ? {"on:submit": $39} : {})}
            {...($40 !== undefined ? {"on:scroll": $40} : {})}
            {...($41 !== undefined ? {"on:wheel": $41} : {})}
            {...($42 !== undefined ? {"on:touchstart": $42} : {})}
            {...($43 !== undefined ? {"on:touchmove": $43} : {})}
            {...($44 !== undefined ? {"on:touchend": $44} : {})}
            {...($45 !== undefined ? {"on:touchcancel": $45} : {})}
            {...($46 !== undefined ? {"on:pointerdown": $46} : {})}
            {...($47 !== undefined ? {"on:pointerup": $47} : {})}
            {...($48 !== undefined ? {"on:pointermove": $48} : {})}
            {...($49 !== undefined ? {"on:pointerenter": $49} : {})}
            {...($50 !== undefined ? {"on:pointerleave": $50} : {})}
            {...($51 !== undefined ? {"on:pointercancel": $51} : {})}
            {...($52 !== undefined ? {class: $52} : {})}
            {...($53 !== undefined ? {style: $53} : {})}
            {...($54 !== undefined ? {slot: $54} : {})}
            {...($55 !== undefined ? {id: $55} : {})}
            {...$58}
            {...$59}
            {...$60}
            {...($61 !== undefined ? {classList: $61} : {})}
            ref={$56}
        >{$57}</ion-picker-legacy>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--backdrop-opacity - Opacity of the backdrop</para>
    /// <para>--background - Background of the popover</para>
    /// <para>--box-shadow - Box shadow of the popover</para>
    /// <para>--height - Height of the popover</para>
    /// <para>--max-height - Maximum height of the popover</para>
    /// <para>--max-width - Maximum width of the popover</para>
    /// <para>--min-height - Minimum height of the popover</para>
    /// <para>--min-width - Minimum width of the popover</para>
    /// <para>--offset-x - The amount to move the popover by on the x-axis</para>
    /// <para>--offset-y - The amount to move the popover by on the y-axis</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member popover (
            ?alignment: PositionAlign,
            ?animated: bool,
            ?arrow: bool,
            ?backdropDismiss: bool,
            ?``component``: Browser.Types.HTMLElement,
            ?componentProps: obj,
            ?dismissOnSelect: bool,
            ?enterAnimation: obj,
            ?event: string,
            ?focusTrap: bool,
            ?htmlAttributes: obj,
            ?isOpen: bool,
            ?keepContentsMounted: bool,
            ?keyboardClose: bool,
            ?leaveAnimation: obj,
            ?mode: IonMode,
            ?reference: string,
            ?showBackdrop: bool,
            ?side: PositionSide,
            ?size: PopoverSize,
            ?translucent: bool,
            ?trigger: string,
            ?triggerAction: TriggerAction,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonPopoverDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonPopoverDidPresent: Browser.Types.Event -> unit,
            ?onIonPopoverWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonPopoverWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonPopover()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (alignment, animated, arrow, backdropDismiss, ``component``, componentProps, dismissOnSelect, enterAnimation, event, focusTrap, htmlAttributes, isOpen, keepContentsMounted, keyboardClose, leaveAnimation, mode, reference, showBackdrop, side, size, translucent, trigger, triggerAction, onDidDismiss, onDidPresent, onIonPopoverDidDismiss, onIonPopoverDidPresent, onIonPopoverWillDismiss, onIonPopoverWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-popover
            {...($0 !== undefined ? {"prop:alignment": $0} : {})}
            {...($1 !== undefined ? {"prop:animated": $1} : {})}
            {...($2 !== undefined ? {"prop:arrow": $2} : {})}
            {...($3 !== undefined ? {"prop:backdropDismiss": $3} : {})}
            {...($4 !== undefined ? {"prop:component": $4} : {})}
            {...($5 !== undefined ? {"prop:componentProps": $5} : {})}
            {...($6 !== undefined ? {"prop:dismissOnSelect": $6} : {})}
            {...($7 !== undefined ? {"prop:enterAnimation": $7} : {})}
            {...($8 !== undefined ? {"prop:event": $8} : {})}
            {...($9 !== undefined ? {"prop:focusTrap": $9} : {})}
            {...($10 !== undefined ? {"prop:htmlAttributes": $10} : {})}
            {...($11 !== undefined ? {"prop:isOpen": $11} : {})}
            {...($12 !== undefined ? {"prop:keepContentsMounted": $12} : {})}
            {...($13 !== undefined ? {"prop:keyboardClose": $13} : {})}
            {...($14 !== undefined ? {"prop:leaveAnimation": $14} : {})}
            {...($15 !== undefined ? {"prop:mode": $15} : {})}
            {...($16 !== undefined ? {"prop:reference": $16} : {})}
            {...($17 !== undefined ? {"prop:showBackdrop": $17} : {})}
            {...($18 !== undefined ? {"prop:side": $18} : {})}
            {...($19 !== undefined ? {"prop:size": $19} : {})}
            {...($20 !== undefined ? {"prop:translucent": $20} : {})}
            {...($21 !== undefined ? {"prop:trigger": $21} : {})}
            {...($22 !== undefined ? {"prop:triggerAction": $22} : {})}
            {...($23 !== undefined ? {"on:didDismiss": $23} : {})}
            {...($24 !== undefined ? {"on:didPresent": $24} : {})}
            {...($25 !== undefined ? {"on:ionPopoverDidDismiss": $25} : {})}
            {...($26 !== undefined ? {"on:ionPopoverDidPresent": $26} : {})}
            {...($27 !== undefined ? {"on:ionPopoverWillDismiss": $27} : {})}
            {...($28 !== undefined ? {"on:ionPopoverWillPresent": $28} : {})}
            {...($29 !== undefined ? {"on:willDismiss": $29} : {})}
            {...($30 !== undefined ? {"on:willPresent": $30} : {})}
            {...($31 !== undefined ? {"on:click": $31} : {})}
            {...($32 !== undefined ? {"on:dblclick": $32} : {})}
            {...($33 !== undefined ? {"on:mousedown": $33} : {})}
            {...($34 !== undefined ? {"on:mouseup": $34} : {})}
            {...($35 !== undefined ? {"on:mouseenter": $35} : {})}
            {...($36 !== undefined ? {"on:mouseleave": $36} : {})}
            {...($37 !== undefined ? {"on:mousemove": $37} : {})}
            {...($38 !== undefined ? {"on:mouseover": $38} : {})}
            {...($39 !== undefined ? {"on:mouseout": $39} : {})}
            {...($40 !== undefined ? {"on:contextmenu": $40} : {})}
            {...($41 !== undefined ? {"on:keydown": $41} : {})}
            {...($42 !== undefined ? {"on:keyup": $42} : {})}
            {...($43 !== undefined ? {"on:keypress": $43} : {})}
            {...($44 !== undefined ? {"on:focus": $44} : {})}
            {...($45 !== undefined ? {"on:blur": $45} : {})}
            {...($46 !== undefined ? {"on:input": $46} : {})}
            {...($47 !== undefined ? {"on:change": $47} : {})}
            {...($48 !== undefined ? {"on:submit": $48} : {})}
            {...($49 !== undefined ? {"on:scroll": $49} : {})}
            {...($50 !== undefined ? {"on:wheel": $50} : {})}
            {...($51 !== undefined ? {"on:touchstart": $51} : {})}
            {...($52 !== undefined ? {"on:touchmove": $52} : {})}
            {...($53 !== undefined ? {"on:touchend": $53} : {})}
            {...($54 !== undefined ? {"on:touchcancel": $54} : {})}
            {...($55 !== undefined ? {"on:pointerdown": $55} : {})}
            {...($56 !== undefined ? {"on:pointerup": $56} : {})}
            {...($57 !== undefined ? {"on:pointermove": $57} : {})}
            {...($58 !== undefined ? {"on:pointerenter": $58} : {})}
            {...($59 !== undefined ? {"on:pointerleave": $59} : {})}
            {...($60 !== undefined ? {"on:pointercancel": $60} : {})}
            {...($61 !== undefined ? {class: $61} : {})}
            {...($62 !== undefined ? {style: $62} : {})}
            {...($63 !== undefined ? {slot: $63} : {})}
            {...($64 !== undefined ? {id: $64} : {})}
            {...$67}
            {...$68}
            {...$69}
            {...($70 !== undefined ? {classList: $70} : {})}
            ref={$65}
        >{$66}</ion-popover>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the progress track, or the buffer bar if `buffer` is set</para>
    /// <para>--progress-background - Background of the progress bar representing the current value</para>
    /// </remarks>
    static member progressBar (
            ?buffer: float,
            ?color: IonColor,
            ?mode: IonMode,
            ?reversed: bool,
            ?type': string,
            ?value: float,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonProgressBar()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (buffer, color, mode, reversed, type', value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-progress-bar
            {...($0 !== undefined ? {"prop:buffer": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:reversed": $3} : {})}
            {...($4 !== undefined ? {"prop:type": $4} : {})}
            {...($5 !== undefined ? {"prop:value": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-progress-bar>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border-radius - Border radius of the radio</para>
    /// <para>--color - Color of the radio</para>
    /// <para>--color-checked - Color of the checked radio</para>
    /// <para>--inner-border-radius - Border radius of the inner checked radio</para>
    /// </remarks>
    static member radio (
            ?alignment: PositionAlign,
            ?color: IonColor,
            ?disabled: bool,
            ?justify: string,
            ?labelPlacement: LabelPlacement,
            ?mode: IonMode,
            ?name: string,
            ?value: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRadio()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (alignment, color, disabled, justify, labelPlacement, mode, name, value, onIonBlur, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-radio
            {...($0 !== undefined ? {"prop:alignment": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:disabled": $2} : {})}
            {...($3 !== undefined ? {"prop:justify": $3} : {})}
            {...($4 !== undefined ? {"prop:labelPlacement": $4} : {})}
            {...($5 !== undefined ? {"prop:mode": $5} : {})}
            {...($6 !== undefined ? {"prop:name": $6} : {})}
            {...($7 !== undefined ? {"prop:value": $7} : {})}
            {...($8 !== undefined ? {"on:ionBlur": $8} : {})}
            {...($9 !== undefined ? {"on:ionFocus": $9} : {})}
            {...($10 !== undefined ? {"on:click": $10} : {})}
            {...($11 !== undefined ? {"on:dblclick": $11} : {})}
            {...($12 !== undefined ? {"on:mousedown": $12} : {})}
            {...($13 !== undefined ? {"on:mouseup": $13} : {})}
            {...($14 !== undefined ? {"on:mouseenter": $14} : {})}
            {...($15 !== undefined ? {"on:mouseleave": $15} : {})}
            {...($16 !== undefined ? {"on:mousemove": $16} : {})}
            {...($17 !== undefined ? {"on:mouseover": $17} : {})}
            {...($18 !== undefined ? {"on:mouseout": $18} : {})}
            {...($19 !== undefined ? {"on:contextmenu": $19} : {})}
            {...($20 !== undefined ? {"on:keydown": $20} : {})}
            {...($21 !== undefined ? {"on:keyup": $21} : {})}
            {...($22 !== undefined ? {"on:keypress": $22} : {})}
            {...($23 !== undefined ? {"on:focus": $23} : {})}
            {...($24 !== undefined ? {"on:blur": $24} : {})}
            {...($25 !== undefined ? {"on:input": $25} : {})}
            {...($26 !== undefined ? {"on:change": $26} : {})}
            {...($27 !== undefined ? {"on:submit": $27} : {})}
            {...($28 !== undefined ? {"on:scroll": $28} : {})}
            {...($29 !== undefined ? {"on:wheel": $29} : {})}
            {...($30 !== undefined ? {"on:touchstart": $30} : {})}
            {...($31 !== undefined ? {"on:touchmove": $31} : {})}
            {...($32 !== undefined ? {"on:touchend": $32} : {})}
            {...($33 !== undefined ? {"on:touchcancel": $33} : {})}
            {...($34 !== undefined ? {"on:pointerdown": $34} : {})}
            {...($35 !== undefined ? {"on:pointerup": $35} : {})}
            {...($36 !== undefined ? {"on:pointermove": $36} : {})}
            {...($37 !== undefined ? {"on:pointerenter": $37} : {})}
            {...($38 !== undefined ? {"on:pointerleave": $38} : {})}
            {...($39 !== undefined ? {"on:pointercancel": $39} : {})}
            {...($40 !== undefined ? {class: $40} : {})}
            {...($41 !== undefined ? {style: $41} : {})}
            {...($42 !== undefined ? {slot: $42} : {})}
            {...($43 !== undefined ? {id: $43} : {})}
            {...$46}
            {...$47}
            {...$48}
            {...($49 !== undefined ? {classList: $49} : {})}
            ref={$44}
        >{$45}</ion-radio>;
    })()"""
        )

    /// <summary></summary>
    static member radioGroup (
            ?allowEmptySelection: bool,
            ?compareWith: obj,
            ?errorText: string,
            ?helperText: string,
            ?name: string,
            ?value: string,
            ?onIonChange: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRadioGroup()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (allowEmptySelection, compareWith, errorText, helperText, name, value, onIonChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-radio-group
            {...($0 !== undefined ? {"prop:allowEmptySelection": $0} : {})}
            {...($1 !== undefined ? {"prop:compareWith": $1} : {})}
            {...($2 !== undefined ? {"prop:errorText": $2} : {})}
            {...($3 !== undefined ? {"prop:helperText": $3} : {})}
            {...($4 !== undefined ? {"prop:name": $4} : {})}
            {...($5 !== undefined ? {"prop:value": $5} : {})}
            {...($6 !== undefined ? {"on:ionChange": $6} : {})}
            {...($7 !== undefined ? {"on:click": $7} : {})}
            {...($8 !== undefined ? {"on:dblclick": $8} : {})}
            {...($9 !== undefined ? {"on:mousedown": $9} : {})}
            {...($10 !== undefined ? {"on:mouseup": $10} : {})}
            {...($11 !== undefined ? {"on:mouseenter": $11} : {})}
            {...($12 !== undefined ? {"on:mouseleave": $12} : {})}
            {...($13 !== undefined ? {"on:mousemove": $13} : {})}
            {...($14 !== undefined ? {"on:mouseover": $14} : {})}
            {...($15 !== undefined ? {"on:mouseout": $15} : {})}
            {...($16 !== undefined ? {"on:contextmenu": $16} : {})}
            {...($17 !== undefined ? {"on:keydown": $17} : {})}
            {...($18 !== undefined ? {"on:keyup": $18} : {})}
            {...($19 !== undefined ? {"on:keypress": $19} : {})}
            {...($20 !== undefined ? {"on:focus": $20} : {})}
            {...($21 !== undefined ? {"on:blur": $21} : {})}
            {...($22 !== undefined ? {"on:input": $22} : {})}
            {...($23 !== undefined ? {"on:change": $23} : {})}
            {...($24 !== undefined ? {"on:submit": $24} : {})}
            {...($25 !== undefined ? {"on:scroll": $25} : {})}
            {...($26 !== undefined ? {"on:wheel": $26} : {})}
            {...($27 !== undefined ? {"on:touchstart": $27} : {})}
            {...($28 !== undefined ? {"on:touchmove": $28} : {})}
            {...($29 !== undefined ? {"on:touchend": $29} : {})}
            {...($30 !== undefined ? {"on:touchcancel": $30} : {})}
            {...($31 !== undefined ? {"on:pointerdown": $31} : {})}
            {...($32 !== undefined ? {"on:pointerup": $32} : {})}
            {...($33 !== undefined ? {"on:pointermove": $33} : {})}
            {...($34 !== undefined ? {"on:pointerenter": $34} : {})}
            {...($35 !== undefined ? {"on:pointerleave": $35} : {})}
            {...($36 !== undefined ? {"on:pointercancel": $36} : {})}
            {...($37 !== undefined ? {class: $37} : {})}
            {...($38 !== undefined ? {style: $38} : {})}
            {...($39 !== undefined ? {slot: $39} : {})}
            {...($40 !== undefined ? {id: $40} : {})}
            {...$43}
            {...$44}
            {...$45}
            {...($46 !== undefined ? {classList: $46} : {})}
            ref={$41}
        >{$42}</ion-radio-group>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--bar-background - Background of the range bar</para>
    /// <para>--bar-background-active - Background of the active range bar</para>
    /// <para>--bar-border-radius - Border radius of the range bar</para>
    /// <para>--bar-height - Height of the range bar</para>
    /// <para>--height - Height of the range</para>
    /// <para>--knob-background - Background of the range knob</para>
    /// <para>--knob-border-radius - Border radius of the range knob</para>
    /// <para>--knob-box-shadow - Box shadow of the range knob</para>
    /// <para>--knob-size - Size of the range knob</para>
    /// <para>--pin-background - Background of the range pin (only available in MD mode)</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member range (
            ?activeBarStart: float,
            ?color: IonColor,
            ?debounce: float,
            ?disabled: bool,
            ?dualKnobs: bool,
            ?label: string,
            ?labelPlacement: LabelPlacement,
            ?max: float,
            ?min: float,
            ?mode: IonMode,
            ?name: string,
            ?pin: bool,
            ?pinFormatter: obj,
            ?snaps: bool,
            ?step: float,
            ?ticks: bool,
            ?value: float,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<RangeChangeEventDetail> -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onIonInput: CustomEvent<RangeChangeEventDetail> -> unit,
            ?onIonKnobMoveEnd: CustomEvent<RangeKnobMoveEndEventDetail> -> unit,
            ?onIonKnobMoveStart: CustomEvent<RangeKnobMoveStartEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRange()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (activeBarStart, color, debounce, disabled, dualKnobs, label, labelPlacement, max, min, mode, name, pin, pinFormatter, snaps, step, ticks, value, onIonBlur, onIonChange, onIonFocus, onIonInput, onIonKnobMoveEnd, onIonKnobMoveStart, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-range
            {...($0 !== undefined ? {"prop:activeBarStart": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:debounce": $2} : {})}
            {...($3 !== undefined ? {"prop:disabled": $3} : {})}
            {...($4 !== undefined ? {"prop:dualKnobs": $4} : {})}
            {...($5 !== undefined ? {"prop:label": $5} : {})}
            {...($6 !== undefined ? {"prop:labelPlacement": $6} : {})}
            {...($7 !== undefined ? {"prop:max": $7} : {})}
            {...($8 !== undefined ? {"prop:min": $8} : {})}
            {...($9 !== undefined ? {"prop:mode": $9} : {})}
            {...($10 !== undefined ? {"prop:name": $10} : {})}
            {...($11 !== undefined ? {"prop:pin": $11} : {})}
            {...($12 !== undefined ? {"prop:pinFormatter": $12} : {})}
            {...($13 !== undefined ? {"prop:snaps": $13} : {})}
            {...($14 !== undefined ? {"prop:step": $14} : {})}
            {...($15 !== undefined ? {"prop:ticks": $15} : {})}
            {...($16 !== undefined ? {"prop:value": $16} : {})}
            {...($17 !== undefined ? {"on:ionBlur": $17} : {})}
            {...($18 !== undefined ? {"on:ionChange": $18} : {})}
            {...($19 !== undefined ? {"on:ionFocus": $19} : {})}
            {...($20 !== undefined ? {"on:ionInput": $20} : {})}
            {...($21 !== undefined ? {"on:ionKnobMoveEnd": $21} : {})}
            {...($22 !== undefined ? {"on:ionKnobMoveStart": $22} : {})}
            {...($23 !== undefined ? {"on:click": $23} : {})}
            {...($24 !== undefined ? {"on:dblclick": $24} : {})}
            {...($25 !== undefined ? {"on:mousedown": $25} : {})}
            {...($26 !== undefined ? {"on:mouseup": $26} : {})}
            {...($27 !== undefined ? {"on:mouseenter": $27} : {})}
            {...($28 !== undefined ? {"on:mouseleave": $28} : {})}
            {...($29 !== undefined ? {"on:mousemove": $29} : {})}
            {...($30 !== undefined ? {"on:mouseover": $30} : {})}
            {...($31 !== undefined ? {"on:mouseout": $31} : {})}
            {...($32 !== undefined ? {"on:contextmenu": $32} : {})}
            {...($33 !== undefined ? {"on:keydown": $33} : {})}
            {...($34 !== undefined ? {"on:keyup": $34} : {})}
            {...($35 !== undefined ? {"on:keypress": $35} : {})}
            {...($36 !== undefined ? {"on:focus": $36} : {})}
            {...($37 !== undefined ? {"on:blur": $37} : {})}
            {...($38 !== undefined ? {"on:input": $38} : {})}
            {...($39 !== undefined ? {"on:change": $39} : {})}
            {...($40 !== undefined ? {"on:submit": $40} : {})}
            {...($41 !== undefined ? {"on:scroll": $41} : {})}
            {...($42 !== undefined ? {"on:wheel": $42} : {})}
            {...($43 !== undefined ? {"on:touchstart": $43} : {})}
            {...($44 !== undefined ? {"on:touchmove": $44} : {})}
            {...($45 !== undefined ? {"on:touchend": $45} : {})}
            {...($46 !== undefined ? {"on:touchcancel": $46} : {})}
            {...($47 !== undefined ? {"on:pointerdown": $47} : {})}
            {...($48 !== undefined ? {"on:pointerup": $48} : {})}
            {...($49 !== undefined ? {"on:pointermove": $49} : {})}
            {...($50 !== undefined ? {"on:pointerenter": $50} : {})}
            {...($51 !== undefined ? {"on:pointerleave": $51} : {})}
            {...($52 !== undefined ? {"on:pointercancel": $52} : {})}
            {...($53 !== undefined ? {class: $53} : {})}
            {...($54 !== undefined ? {style: $54} : {})}
            {...($55 !== undefined ? {slot: $55} : {})}
            {...($56 !== undefined ? {id: $56} : {})}
            {...$59}
            {...$60}
            {...$61}
            {...($62 !== undefined ? {classList: $62} : {})}
            ref={$57}
        >{$58}</ion-range>;
    })()"""
        )

    /// <summary></summary>
    static member refresher (
            ?closeDuration: string,
            ?disabled: bool,
            ?mode: IonMode,
            ?pullFactor: float,
            ?pullMax: float,
            ?pullMin: float,
            ?snapbackDuration: string,
            ?onIonPull: Browser.Types.Event -> unit,
            ?onIonRefresh: CustomEvent<RefresherEventDetail> -> unit,
            ?onIonStart: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRefresher()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (closeDuration, disabled, mode, pullFactor, pullMax, pullMin, snapbackDuration, onIonPull, onIonRefresh, onIonStart, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-refresher
            {...($0 !== undefined ? {"prop:closeDuration": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:pullFactor": $3} : {})}
            {...($4 !== undefined ? {"prop:pullMax": $4} : {})}
            {...($5 !== undefined ? {"prop:pullMin": $5} : {})}
            {...($6 !== undefined ? {"prop:snapbackDuration": $6} : {})}
            {...($7 !== undefined ? {"on:ionPull": $7} : {})}
            {...($8 !== undefined ? {"on:ionRefresh": $8} : {})}
            {...($9 !== undefined ? {"on:ionStart": $9} : {})}
            {...($10 !== undefined ? {"on:click": $10} : {})}
            {...($11 !== undefined ? {"on:dblclick": $11} : {})}
            {...($12 !== undefined ? {"on:mousedown": $12} : {})}
            {...($13 !== undefined ? {"on:mouseup": $13} : {})}
            {...($14 !== undefined ? {"on:mouseenter": $14} : {})}
            {...($15 !== undefined ? {"on:mouseleave": $15} : {})}
            {...($16 !== undefined ? {"on:mousemove": $16} : {})}
            {...($17 !== undefined ? {"on:mouseover": $17} : {})}
            {...($18 !== undefined ? {"on:mouseout": $18} : {})}
            {...($19 !== undefined ? {"on:contextmenu": $19} : {})}
            {...($20 !== undefined ? {"on:keydown": $20} : {})}
            {...($21 !== undefined ? {"on:keyup": $21} : {})}
            {...($22 !== undefined ? {"on:keypress": $22} : {})}
            {...($23 !== undefined ? {"on:focus": $23} : {})}
            {...($24 !== undefined ? {"on:blur": $24} : {})}
            {...($25 !== undefined ? {"on:input": $25} : {})}
            {...($26 !== undefined ? {"on:change": $26} : {})}
            {...($27 !== undefined ? {"on:submit": $27} : {})}
            {...($28 !== undefined ? {"on:scroll": $28} : {})}
            {...($29 !== undefined ? {"on:wheel": $29} : {})}
            {...($30 !== undefined ? {"on:touchstart": $30} : {})}
            {...($31 !== undefined ? {"on:touchmove": $31} : {})}
            {...($32 !== undefined ? {"on:touchend": $32} : {})}
            {...($33 !== undefined ? {"on:touchcancel": $33} : {})}
            {...($34 !== undefined ? {"on:pointerdown": $34} : {})}
            {...($35 !== undefined ? {"on:pointerup": $35} : {})}
            {...($36 !== undefined ? {"on:pointermove": $36} : {})}
            {...($37 !== undefined ? {"on:pointerenter": $37} : {})}
            {...($38 !== undefined ? {"on:pointerleave": $38} : {})}
            {...($39 !== undefined ? {"on:pointercancel": $39} : {})}
            {...($40 !== undefined ? {class: $40} : {})}
            {...($41 !== undefined ? {style: $41} : {})}
            {...($42 !== undefined ? {slot: $42} : {})}
            {...($43 !== undefined ? {id: $43} : {})}
            {...$46}
            {...$47}
            {...$48}
            {...($49 !== undefined ? {classList: $49} : {})}
            ref={$44}
        >{$45}</ion-refresher>;
    })()"""
        )

    /// <summary></summary>
    static member refresherContent (
            ?pullingIcon: string,
            ?pullingText: string,
            ?refreshingSpinner: string,
            ?refreshingText: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRefresherContent()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (pullingIcon, pullingText, refreshingSpinner, refreshingText, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-refresher-content
            {...($0 !== undefined ? {"prop:pullingIcon": $0} : {})}
            {...($1 !== undefined ? {"prop:pullingText": $1} : {})}
            {...($2 !== undefined ? {"prop:refreshingSpinner": $2} : {})}
            {...($3 !== undefined ? {"prop:refreshingText": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-refresher-content>;
    })()"""
        )

    /// <summary></summary>
    static member reorder (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonReorder()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-reorder
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-reorder>;
    })()"""
        )

    /// <summary></summary>
    static member reorderGroup (
            ?disabled: bool,
            ?onIonItemReorder: CustomEvent<ItemReorderEventDetail> -> unit,
            ?onIonReorderEnd: CustomEvent<ReorderEndEventDetail> -> unit,
            ?onIonReorderMove: CustomEvent<ReorderMoveEventDetail> -> unit,
            ?onIonReorderStart: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonReorderGroup()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, onIonItemReorder, onIonReorderEnd, onIonReorderMove, onIonReorderStart, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-reorder-group
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"on:ionItemReorder": $1} : {})}
            {...($2 !== undefined ? {"on:ionReorderEnd": $2} : {})}
            {...($3 !== undefined ? {"on:ionReorderMove": $3} : {})}
            {...($4 !== undefined ? {"on:ionReorderStart": $4} : {})}
            {...($5 !== undefined ? {"on:click": $5} : {})}
            {...($6 !== undefined ? {"on:dblclick": $6} : {})}
            {...($7 !== undefined ? {"on:mousedown": $7} : {})}
            {...($8 !== undefined ? {"on:mouseup": $8} : {})}
            {...($9 !== undefined ? {"on:mouseenter": $9} : {})}
            {...($10 !== undefined ? {"on:mouseleave": $10} : {})}
            {...($11 !== undefined ? {"on:mousemove": $11} : {})}
            {...($12 !== undefined ? {"on:mouseover": $12} : {})}
            {...($13 !== undefined ? {"on:mouseout": $13} : {})}
            {...($14 !== undefined ? {"on:contextmenu": $14} : {})}
            {...($15 !== undefined ? {"on:keydown": $15} : {})}
            {...($16 !== undefined ? {"on:keyup": $16} : {})}
            {...($17 !== undefined ? {"on:keypress": $17} : {})}
            {...($18 !== undefined ? {"on:focus": $18} : {})}
            {...($19 !== undefined ? {"on:blur": $19} : {})}
            {...($20 !== undefined ? {"on:input": $20} : {})}
            {...($21 !== undefined ? {"on:change": $21} : {})}
            {...($22 !== undefined ? {"on:submit": $22} : {})}
            {...($23 !== undefined ? {"on:scroll": $23} : {})}
            {...($24 !== undefined ? {"on:wheel": $24} : {})}
            {...($25 !== undefined ? {"on:touchstart": $25} : {})}
            {...($26 !== undefined ? {"on:touchmove": $26} : {})}
            {...($27 !== undefined ? {"on:touchend": $27} : {})}
            {...($28 !== undefined ? {"on:touchcancel": $28} : {})}
            {...($29 !== undefined ? {"on:pointerdown": $29} : {})}
            {...($30 !== undefined ? {"on:pointerup": $30} : {})}
            {...($31 !== undefined ? {"on:pointermove": $31} : {})}
            {...($32 !== undefined ? {"on:pointerenter": $32} : {})}
            {...($33 !== undefined ? {"on:pointerleave": $33} : {})}
            {...($34 !== undefined ? {"on:pointercancel": $34} : {})}
            {...($35 !== undefined ? {class: $35} : {})}
            {...($36 !== undefined ? {style: $36} : {})}
            {...($37 !== undefined ? {slot: $37} : {})}
            {...($38 !== undefined ? {id: $38} : {})}
            {...$41}
            {...$42}
            {...$43}
            {...($44 !== undefined ? {classList: $44} : {})}
            ref={$39}
        >{$40}</ion-reorder-group>;
    })()"""
        )

    /// <summary></summary>
    static member rippleEffect (
            ?type': string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRippleEffect()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (type', onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-ripple-effect
            {...($0 !== undefined ? {"prop:type": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-ripple-effect>;
    })()"""
        )

    /// <summary></summary>
    static member route (
            ?beforeEnter: obj,
            ?beforeLeave: obj,
            ?``component``: string,
            ?componentProps: obj,
            ?url: string,
            ?onIonRouteDataChanged: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRoute()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (beforeEnter, beforeLeave, ``component``, componentProps, url, onIonRouteDataChanged, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-route
            {...($0 !== undefined ? {"prop:beforeEnter": $0} : {})}
            {...($1 !== undefined ? {"prop:beforeLeave": $1} : {})}
            {...($2 !== undefined ? {"prop:component": $2} : {})}
            {...($3 !== undefined ? {"prop:componentProps": $3} : {})}
            {...($4 !== undefined ? {"prop:url": $4} : {})}
            {...($5 !== undefined ? {"on:ionRouteDataChanged": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-route>;
    })()"""
        )

    /// <summary></summary>
    static member routeRedirect (
            ?from: string,
            ?``to``: string,
            ?onIonRouteRedirectChanged: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRouteRedirect()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (from, ``to``, onIonRouteRedirectChanged, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-route-redirect
            {...($0 !== undefined ? {"prop:from": $0} : {})}
            {...($1 !== undefined ? {"prop:to": $1} : {})}
            {...($2 !== undefined ? {"on:ionRouteRedirectChanged": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-route-redirect>;
    })()"""
        )

    /// <summary></summary>
    static member router (
            ?root: string,
            ?useHash: bool,
            ?onIonRouteDidChange: CustomEvent<RouterEventDetail> -> unit,
            ?onIonRouteWillChange: CustomEvent<RouterEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRouter()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (root, useHash, onIonRouteDidChange, onIonRouteWillChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-router
            {...($0 !== undefined ? {"prop:root": $0} : {})}
            {...($1 !== undefined ? {"prop:useHash": $1} : {})}
            {...($2 !== undefined ? {"on:ionRouteDidChange": $2} : {})}
            {...($3 !== undefined ? {"on:ionRouteWillChange": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-router>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the router link</para>
    /// <para>--color - Text color of the router link</para>
    /// </remarks>
    static member routerLink (
            ?color: IonColor,
            ?href: string,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?target: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRouterLink()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, href, rel, routerAnimation, routerDirection, target, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-router-link
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:href": $1} : {})}
            {...($2 !== undefined ? {"prop:rel": $2} : {})}
            {...($3 !== undefined ? {"prop:routerAnimation": $3} : {})}
            {...($4 !== undefined ? {"prop:routerDirection": $4} : {})}
            {...($5 !== undefined ? {"prop:target": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-router-link>;
    })()"""
        )

    /// <summary></summary>
    static member routerOutlet (
            ?animated: bool,
            ?animation: obj,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRouterOutlet()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, animation, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-router-outlet
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:animation": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-router-outlet>;
    })()"""
        )

    /// <summary></summary>
    static member row (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonRow()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-row
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-row>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the searchbar input</para>
    /// <para>--border-radius - Border radius of the searchbar input</para>
    /// <para>--box-shadow - Box shadow of the searchbar input</para>
    /// <para>--cancel-button-color - Color of the searchbar cancel button</para>
    /// <para>--clear-button-color - Color of the searchbar clear button</para>
    /// <para>--color - Color of the searchbar text</para>
    /// <para>--icon-color - Color of the searchbar icon</para>
    /// <para>--placeholder-color - Color of the searchbar placeholder</para>
    /// <para>--placeholder-font-style - Font style of the searchbar placeholder</para>
    /// <para>--placeholder-font-weight - Font weight of the searchbar placeholder</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member searchbar (
            ?animated: bool,
            ?autocapitalize: string,
            ?autocomplete: AutocompleteType,
            ?autocorrect: string,
            ?cancelButtonIcon: string,
            ?cancelButtonText: string,
            ?clearIcon: string,
            ?color: IonColor,
            ?debounce: float,
            ?disabled: bool,
            ?enterkeyhint: string,
            ?inputmode: string,
            ?maxlength: float,
            ?minlength: float,
            ?mode: IonMode,
            ?name: string,
            ?placeholder: string,
            ?searchIcon: string,
            ?showCancelButton: string,
            ?showClearButton: string,
            ?spellcheck: bool,
            ?type': TextFieldType,
            ?value: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonCancel: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<SearchbarChangeEventDetail> -> unit,
            ?onIonClear: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onIonInput: CustomEvent<SearchbarInputEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSearchbar()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, autocapitalize, autocomplete, autocorrect, cancelButtonIcon, cancelButtonText, clearIcon, color, debounce, disabled, enterkeyhint, inputmode, maxlength, minlength, mode, name, placeholder, searchIcon, showCancelButton, showClearButton, spellcheck, type', value, onIonBlur, onIonCancel, onIonChange, onIonClear, onIonFocus, onIonInput, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-searchbar
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:autocapitalize": $1} : {})}
            {...($2 !== undefined ? {"prop:autocomplete": $2} : {})}
            {...($3 !== undefined ? {"prop:autocorrect": $3} : {})}
            {...($4 !== undefined ? {"prop:cancelButtonIcon": $4} : {})}
            {...($5 !== undefined ? {"prop:cancelButtonText": $5} : {})}
            {...($6 !== undefined ? {"prop:clearIcon": $6} : {})}
            {...($7 !== undefined ? {"prop:color": $7} : {})}
            {...($8 !== undefined ? {"prop:debounce": $8} : {})}
            {...($9 !== undefined ? {"prop:disabled": $9} : {})}
            {...($10 !== undefined ? {"prop:enterkeyhint": $10} : {})}
            {...($11 !== undefined ? {"prop:inputmode": $11} : {})}
            {...($12 !== undefined ? {"prop:maxlength": $12} : {})}
            {...($13 !== undefined ? {"prop:minlength": $13} : {})}
            {...($14 !== undefined ? {"prop:mode": $14} : {})}
            {...($15 !== undefined ? {"prop:name": $15} : {})}
            {...($16 !== undefined ? {"prop:placeholder": $16} : {})}
            {...($17 !== undefined ? {"prop:searchIcon": $17} : {})}
            {...($18 !== undefined ? {"prop:showCancelButton": $18} : {})}
            {...($19 !== undefined ? {"prop:showClearButton": $19} : {})}
            {...($20 !== undefined ? {"prop:spellcheck": $20} : {})}
            {...($21 !== undefined ? {"prop:type": $21} : {})}
            {...($22 !== undefined ? {"prop:value": $22} : {})}
            {...($23 !== undefined ? {"on:ionBlur": $23} : {})}
            {...($24 !== undefined ? {"on:ionCancel": $24} : {})}
            {...($25 !== undefined ? {"on:ionChange": $25} : {})}
            {...($26 !== undefined ? {"on:ionClear": $26} : {})}
            {...($27 !== undefined ? {"on:ionFocus": $27} : {})}
            {...($28 !== undefined ? {"on:ionInput": $28} : {})}
            {...($29 !== undefined ? {"on:click": $29} : {})}
            {...($30 !== undefined ? {"on:dblclick": $30} : {})}
            {...($31 !== undefined ? {"on:mousedown": $31} : {})}
            {...($32 !== undefined ? {"on:mouseup": $32} : {})}
            {...($33 !== undefined ? {"on:mouseenter": $33} : {})}
            {...($34 !== undefined ? {"on:mouseleave": $34} : {})}
            {...($35 !== undefined ? {"on:mousemove": $35} : {})}
            {...($36 !== undefined ? {"on:mouseover": $36} : {})}
            {...($37 !== undefined ? {"on:mouseout": $37} : {})}
            {...($38 !== undefined ? {"on:contextmenu": $38} : {})}
            {...($39 !== undefined ? {"on:keydown": $39} : {})}
            {...($40 !== undefined ? {"on:keyup": $40} : {})}
            {...($41 !== undefined ? {"on:keypress": $41} : {})}
            {...($42 !== undefined ? {"on:focus": $42} : {})}
            {...($43 !== undefined ? {"on:blur": $43} : {})}
            {...($44 !== undefined ? {"on:input": $44} : {})}
            {...($45 !== undefined ? {"on:change": $45} : {})}
            {...($46 !== undefined ? {"on:submit": $46} : {})}
            {...($47 !== undefined ? {"on:scroll": $47} : {})}
            {...($48 !== undefined ? {"on:wheel": $48} : {})}
            {...($49 !== undefined ? {"on:touchstart": $49} : {})}
            {...($50 !== undefined ? {"on:touchmove": $50} : {})}
            {...($51 !== undefined ? {"on:touchend": $51} : {})}
            {...($52 !== undefined ? {"on:touchcancel": $52} : {})}
            {...($53 !== undefined ? {"on:pointerdown": $53} : {})}
            {...($54 !== undefined ? {"on:pointerup": $54} : {})}
            {...($55 !== undefined ? {"on:pointermove": $55} : {})}
            {...($56 !== undefined ? {"on:pointerenter": $56} : {})}
            {...($57 !== undefined ? {"on:pointerleave": $57} : {})}
            {...($58 !== undefined ? {"on:pointercancel": $58} : {})}
            {...($59 !== undefined ? {class: $59} : {})}
            {...($60 !== undefined ? {style: $60} : {})}
            {...($61 !== undefined ? {slot: $61} : {})}
            {...($62 !== undefined ? {id: $62} : {})}
            {...$65}
            {...$66}
            {...$67}
            {...($68 !== undefined ? {classList: $68} : {})}
            ref={$63}
        >{$64}</ion-searchbar>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the segment button</para>
    /// </remarks>
    static member segment (
            ?color: IonColor,
            ?disabled: bool,
            ?mode: IonMode,
            ?scrollable: bool,
            ?selectOnFocus: bool,
            ?swipeGesture: bool,
            ?value: float,
            ?onIonChange: CustomEvent<SegmentChangeEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSegment()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, disabled, mode, scrollable, selectOnFocus, swipeGesture, value, onIonChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-segment
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:mode": $2} : {})}
            {...($3 !== undefined ? {"prop:scrollable": $3} : {})}
            {...($4 !== undefined ? {"prop:selectOnFocus": $4} : {})}
            {...($5 !== undefined ? {"prop:swipeGesture": $5} : {})}
            {...($6 !== undefined ? {"prop:value": $6} : {})}
            {...($7 !== undefined ? {"on:ionChange": $7} : {})}
            {...($8 !== undefined ? {"on:click": $8} : {})}
            {...($9 !== undefined ? {"on:dblclick": $9} : {})}
            {...($10 !== undefined ? {"on:mousedown": $10} : {})}
            {...($11 !== undefined ? {"on:mouseup": $11} : {})}
            {...($12 !== undefined ? {"on:mouseenter": $12} : {})}
            {...($13 !== undefined ? {"on:mouseleave": $13} : {})}
            {...($14 !== undefined ? {"on:mousemove": $14} : {})}
            {...($15 !== undefined ? {"on:mouseover": $15} : {})}
            {...($16 !== undefined ? {"on:mouseout": $16} : {})}
            {...($17 !== undefined ? {"on:contextmenu": $17} : {})}
            {...($18 !== undefined ? {"on:keydown": $18} : {})}
            {...($19 !== undefined ? {"on:keyup": $19} : {})}
            {...($20 !== undefined ? {"on:keypress": $20} : {})}
            {...($21 !== undefined ? {"on:focus": $21} : {})}
            {...($22 !== undefined ? {"on:blur": $22} : {})}
            {...($23 !== undefined ? {"on:input": $23} : {})}
            {...($24 !== undefined ? {"on:change": $24} : {})}
            {...($25 !== undefined ? {"on:submit": $25} : {})}
            {...($26 !== undefined ? {"on:scroll": $26} : {})}
            {...($27 !== undefined ? {"on:wheel": $27} : {})}
            {...($28 !== undefined ? {"on:touchstart": $28} : {})}
            {...($29 !== undefined ? {"on:touchmove": $29} : {})}
            {...($30 !== undefined ? {"on:touchend": $30} : {})}
            {...($31 !== undefined ? {"on:touchcancel": $31} : {})}
            {...($32 !== undefined ? {"on:pointerdown": $32} : {})}
            {...($33 !== undefined ? {"on:pointerup": $33} : {})}
            {...($34 !== undefined ? {"on:pointermove": $34} : {})}
            {...($35 !== undefined ? {"on:pointerenter": $35} : {})}
            {...($36 !== undefined ? {"on:pointerleave": $36} : {})}
            {...($37 !== undefined ? {"on:pointercancel": $37} : {})}
            {...($38 !== undefined ? {class: $38} : {})}
            {...($39 !== undefined ? {style: $39} : {})}
            {...($40 !== undefined ? {slot: $40} : {})}
            {...($41 !== undefined ? {id: $41} : {})}
            {...$44}
            {...$45}
            {...$46}
            {...($47 !== undefined ? {classList: $47} : {})}
            ref={$42}
        >{$43}</ion-segment>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the segment button</para>
    /// <para>--background-checked - Background of the checked segment button</para>
    /// <para>--background-focused - Background of the segment button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the segment button background when focused with the tab key</para>
    /// <para>--background-hover - Background of the segment button on hover</para>
    /// <para>--background-hover-opacity - Opacity of the segment button background on hover</para>
    /// <para>--border-color - Color of the segment button border</para>
    /// <para>--border-radius - Radius of the segment button border</para>
    /// <para>--border-style - Style of the segment button border</para>
    /// <para>--border-width - Width of the segment button border</para>
    /// <para>... and 18 more CSS properties</para>
    /// </remarks>
    static member segmentButton (
            ?contentId: string,
            ?disabled: bool,
            ?layout: SegmentButtonLayout,
            ?mode: IonMode,
            ?type': string,
            ?value: float,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSegmentButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (contentId, disabled, layout, mode, type', value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-segment-button
            {...($0 !== undefined ? {"prop:contentId": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:layout": $2} : {})}
            {...($3 !== undefined ? {"prop:mode": $3} : {})}
            {...($4 !== undefined ? {"prop:type": $4} : {})}
            {...($5 !== undefined ? {"prop:value": $5} : {})}
            {...($6 !== undefined ? {"on:click": $6} : {})}
            {...($7 !== undefined ? {"on:dblclick": $7} : {})}
            {...($8 !== undefined ? {"on:mousedown": $8} : {})}
            {...($9 !== undefined ? {"on:mouseup": $9} : {})}
            {...($10 !== undefined ? {"on:mouseenter": $10} : {})}
            {...($11 !== undefined ? {"on:mouseleave": $11} : {})}
            {...($12 !== undefined ? {"on:mousemove": $12} : {})}
            {...($13 !== undefined ? {"on:mouseover": $13} : {})}
            {...($14 !== undefined ? {"on:mouseout": $14} : {})}
            {...($15 !== undefined ? {"on:contextmenu": $15} : {})}
            {...($16 !== undefined ? {"on:keydown": $16} : {})}
            {...($17 !== undefined ? {"on:keyup": $17} : {})}
            {...($18 !== undefined ? {"on:keypress": $18} : {})}
            {...($19 !== undefined ? {"on:focus": $19} : {})}
            {...($20 !== undefined ? {"on:blur": $20} : {})}
            {...($21 !== undefined ? {"on:input": $21} : {})}
            {...($22 !== undefined ? {"on:change": $22} : {})}
            {...($23 !== undefined ? {"on:submit": $23} : {})}
            {...($24 !== undefined ? {"on:scroll": $24} : {})}
            {...($25 !== undefined ? {"on:wheel": $25} : {})}
            {...($26 !== undefined ? {"on:touchstart": $26} : {})}
            {...($27 !== undefined ? {"on:touchmove": $27} : {})}
            {...($28 !== undefined ? {"on:touchend": $28} : {})}
            {...($29 !== undefined ? {"on:touchcancel": $29} : {})}
            {...($30 !== undefined ? {"on:pointerdown": $30} : {})}
            {...($31 !== undefined ? {"on:pointerup": $31} : {})}
            {...($32 !== undefined ? {"on:pointermove": $32} : {})}
            {...($33 !== undefined ? {"on:pointerenter": $33} : {})}
            {...($34 !== undefined ? {"on:pointerleave": $34} : {})}
            {...($35 !== undefined ? {"on:pointercancel": $35} : {})}
            {...($36 !== undefined ? {class: $36} : {})}
            {...($37 !== undefined ? {style: $37} : {})}
            {...($38 !== undefined ? {slot: $38} : {})}
            {...($39 !== undefined ? {id: $39} : {})}
            {...$42}
            {...$43}
            {...$44}
            {...($45 !== undefined ? {classList: $45} : {})}
            ref={$40}
        >{$41}</ion-segment-button>;
    })()"""
        )

    /// <summary></summary>
    static member segmentContent (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSegmentContent()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-segment-content
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-segment-content>;
    })()"""
        )

    /// <summary></summary>
    static member segmentView (
            ?disabled: bool,
            ?onIonSegmentViewScroll: CustomEvent<SegmentViewScrollEvent> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSegmentView()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, onIonSegmentViewScroll, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-segment-view
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"on:ionSegmentViewScroll": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-segment-view>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the select</para>
    /// <para>--border-color - Color of the select border</para>
    /// <para>--border-radius - Radius of the select border. A large radius may display unevenly when using fill=&quot;outline&quot;; if needed, use shape=&quot;round&quot; instead or increase --padding-start.</para>
    /// <para>--border-style - Style of the select border</para>
    /// <para>--border-width - Width of the select border</para>
    /// <para>--highlight-color-focused - The color of the highlight on the select when focused</para>
    /// <para>--highlight-color-invalid - The color of the highlight on the select when invalid</para>
    /// <para>--highlight-color-valid - The color of the highlight on the select when valid</para>
    /// <para>--highlight-height - The height of the highlight on the select. Only applies to md mode.</para>
    /// <para>--padding-bottom - Bottom padding of the select</para>
    /// <para>... and 6 more CSS properties</para>
    /// </remarks>
    static member select (
            ?cancelText: string,
            ?color: IonColor,
            ?compareWith: obj,
            ?disabled: bool,
            ?errorText: string,
            ?expandedIcon: string,
            ?fill: ButtonFill,
            ?helperText: string,
            ?``interface``: SelectInterface,
            ?interfaceOptions: string,
            ?justify: string,
            ?label: string,
            ?labelPlacement: LabelPlacement,
            ?mode: IonMode,
            ?multiple: bool,
            ?name: string,
            ?okText: string,
            ?placeholder: string,
            ?required: bool,
            ?selectedText: string,
            ?shape: ButtonShape,
            ?toggleIcon: string,
            ?value: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonCancel: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<obj> -> unit,
            ?onIonDismiss: Browser.Types.Event -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSelect()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (cancelText, color, compareWith, disabled, errorText, expandedIcon, fill, helperText, ``interface``, interfaceOptions, justify, label, labelPlacement, mode, multiple, name, okText, placeholder, required, selectedText, shape, toggleIcon, value, onIonBlur, onIonCancel, onIonChange, onIonDismiss, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-select
            {...($0 !== undefined ? {"prop:cancelText": $0} : {})}
            {...($1 !== undefined ? {"prop:color": $1} : {})}
            {...($2 !== undefined ? {"prop:compareWith": $2} : {})}
            {...($3 !== undefined ? {"prop:disabled": $3} : {})}
            {...($4 !== undefined ? {"prop:errorText": $4} : {})}
            {...($5 !== undefined ? {"prop:expandedIcon": $5} : {})}
            {...($6 !== undefined ? {"prop:fill": $6} : {})}
            {...($7 !== undefined ? {"prop:helperText": $7} : {})}
            {...($8 !== undefined ? {"prop:interface": $8} : {})}
            {...($9 !== undefined ? {"prop:interfaceOptions": $9} : {})}
            {...($10 !== undefined ? {"prop:justify": $10} : {})}
            {...($11 !== undefined ? {"prop:label": $11} : {})}
            {...($12 !== undefined ? {"prop:labelPlacement": $12} : {})}
            {...($13 !== undefined ? {"prop:mode": $13} : {})}
            {...($14 !== undefined ? {"prop:multiple": $14} : {})}
            {...($15 !== undefined ? {"prop:name": $15} : {})}
            {...($16 !== undefined ? {"prop:okText": $16} : {})}
            {...($17 !== undefined ? {"prop:placeholder": $17} : {})}
            {...($18 !== undefined ? {"prop:required": $18} : {})}
            {...($19 !== undefined ? {"prop:selectedText": $19} : {})}
            {...($20 !== undefined ? {"prop:shape": $20} : {})}
            {...($21 !== undefined ? {"prop:toggleIcon": $21} : {})}
            {...($22 !== undefined ? {"prop:value": $22} : {})}
            {...($23 !== undefined ? {"on:ionBlur": $23} : {})}
            {...($24 !== undefined ? {"on:ionCancel": $24} : {})}
            {...($25 !== undefined ? {"on:ionChange": $25} : {})}
            {...($26 !== undefined ? {"on:ionDismiss": $26} : {})}
            {...($27 !== undefined ? {"on:ionFocus": $27} : {})}
            {...($28 !== undefined ? {"on:click": $28} : {})}
            {...($29 !== undefined ? {"on:dblclick": $29} : {})}
            {...($30 !== undefined ? {"on:mousedown": $30} : {})}
            {...($31 !== undefined ? {"on:mouseup": $31} : {})}
            {...($32 !== undefined ? {"on:mouseenter": $32} : {})}
            {...($33 !== undefined ? {"on:mouseleave": $33} : {})}
            {...($34 !== undefined ? {"on:mousemove": $34} : {})}
            {...($35 !== undefined ? {"on:mouseover": $35} : {})}
            {...($36 !== undefined ? {"on:mouseout": $36} : {})}
            {...($37 !== undefined ? {"on:contextmenu": $37} : {})}
            {...($38 !== undefined ? {"on:keydown": $38} : {})}
            {...($39 !== undefined ? {"on:keyup": $39} : {})}
            {...($40 !== undefined ? {"on:keypress": $40} : {})}
            {...($41 !== undefined ? {"on:focus": $41} : {})}
            {...($42 !== undefined ? {"on:blur": $42} : {})}
            {...($43 !== undefined ? {"on:input": $43} : {})}
            {...($44 !== undefined ? {"on:change": $44} : {})}
            {...($45 !== undefined ? {"on:submit": $45} : {})}
            {...($46 !== undefined ? {"on:scroll": $46} : {})}
            {...($47 !== undefined ? {"on:wheel": $47} : {})}
            {...($48 !== undefined ? {"on:touchstart": $48} : {})}
            {...($49 !== undefined ? {"on:touchmove": $49} : {})}
            {...($50 !== undefined ? {"on:touchend": $50} : {})}
            {...($51 !== undefined ? {"on:touchcancel": $51} : {})}
            {...($52 !== undefined ? {"on:pointerdown": $52} : {})}
            {...($53 !== undefined ? {"on:pointerup": $53} : {})}
            {...($54 !== undefined ? {"on:pointermove": $54} : {})}
            {...($55 !== undefined ? {"on:pointerenter": $55} : {})}
            {...($56 !== undefined ? {"on:pointerleave": $56} : {})}
            {...($57 !== undefined ? {"on:pointercancel": $57} : {})}
            {...($58 !== undefined ? {class: $58} : {})}
            {...($59 !== undefined ? {style: $59} : {})}
            {...($60 !== undefined ? {slot: $60} : {})}
            {...($61 !== undefined ? {id: $61} : {})}
            {...$64}
            {...$65}
            {...$66}
            {...($67 !== undefined ? {classList: $67} : {})}
            ref={$62}
        >{$63}</ion-select>;
    })()"""
        )

    /// <summary></summary>
    static member selectModal (
            ?header: string,
            ?multiple: bool,
            ?options: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSelectModal()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (header, multiple, options, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-select-modal
            {...($0 !== undefined ? {"prop:header": $0} : {})}
            {...($1 !== undefined ? {"prop:multiple": $1} : {})}
            {...($2 !== undefined ? {"prop:options": $2} : {})}
            {...($3 !== undefined ? {"on:click": $3} : {})}
            {...($4 !== undefined ? {"on:dblclick": $4} : {})}
            {...($5 !== undefined ? {"on:mousedown": $5} : {})}
            {...($6 !== undefined ? {"on:mouseup": $6} : {})}
            {...($7 !== undefined ? {"on:mouseenter": $7} : {})}
            {...($8 !== undefined ? {"on:mouseleave": $8} : {})}
            {...($9 !== undefined ? {"on:mousemove": $9} : {})}
            {...($10 !== undefined ? {"on:mouseover": $10} : {})}
            {...($11 !== undefined ? {"on:mouseout": $11} : {})}
            {...($12 !== undefined ? {"on:contextmenu": $12} : {})}
            {...($13 !== undefined ? {"on:keydown": $13} : {})}
            {...($14 !== undefined ? {"on:keyup": $14} : {})}
            {...($15 !== undefined ? {"on:keypress": $15} : {})}
            {...($16 !== undefined ? {"on:focus": $16} : {})}
            {...($17 !== undefined ? {"on:blur": $17} : {})}
            {...($18 !== undefined ? {"on:input": $18} : {})}
            {...($19 !== undefined ? {"on:change": $19} : {})}
            {...($20 !== undefined ? {"on:submit": $20} : {})}
            {...($21 !== undefined ? {"on:scroll": $21} : {})}
            {...($22 !== undefined ? {"on:wheel": $22} : {})}
            {...($23 !== undefined ? {"on:touchstart": $23} : {})}
            {...($24 !== undefined ? {"on:touchmove": $24} : {})}
            {...($25 !== undefined ? {"on:touchend": $25} : {})}
            {...($26 !== undefined ? {"on:touchcancel": $26} : {})}
            {...($27 !== undefined ? {"on:pointerdown": $27} : {})}
            {...($28 !== undefined ? {"on:pointerup": $28} : {})}
            {...($29 !== undefined ? {"on:pointermove": $29} : {})}
            {...($30 !== undefined ? {"on:pointerenter": $30} : {})}
            {...($31 !== undefined ? {"on:pointerleave": $31} : {})}
            {...($32 !== undefined ? {"on:pointercancel": $32} : {})}
            {...($33 !== undefined ? {class: $33} : {})}
            {...($34 !== undefined ? {style: $34} : {})}
            {...($35 !== undefined ? {slot: $35} : {})}
            {...($36 !== undefined ? {id: $36} : {})}
            {...$39}
            {...$40}
            {...$41}
            {...($42 !== undefined ? {classList: $42} : {})}
            ref={$37}
        >{$38}</ion-select-modal>;
    })()"""
        )

    /// <summary></summary>
    static member selectOption (
            ?disabled: bool,
            ?value: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSelectOption()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, value, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-select-option
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"prop:value": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-select-option>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the skeleton text</para>
    /// <para>--background-rgb - Background of the skeleton text in rgb format</para>
    /// <para>--border-radius - Border radius of the skeleton text</para>
    /// </remarks>
    static member skeletonText (
            ?animated: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSkeletonText()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-skeleton-text
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"on:click": $1} : {})}
            {...($2 !== undefined ? {"on:dblclick": $2} : {})}
            {...($3 !== undefined ? {"on:mousedown": $3} : {})}
            {...($4 !== undefined ? {"on:mouseup": $4} : {})}
            {...($5 !== undefined ? {"on:mouseenter": $5} : {})}
            {...($6 !== undefined ? {"on:mouseleave": $6} : {})}
            {...($7 !== undefined ? {"on:mousemove": $7} : {})}
            {...($8 !== undefined ? {"on:mouseover": $8} : {})}
            {...($9 !== undefined ? {"on:mouseout": $9} : {})}
            {...($10 !== undefined ? {"on:contextmenu": $10} : {})}
            {...($11 !== undefined ? {"on:keydown": $11} : {})}
            {...($12 !== undefined ? {"on:keyup": $12} : {})}
            {...($13 !== undefined ? {"on:keypress": $13} : {})}
            {...($14 !== undefined ? {"on:focus": $14} : {})}
            {...($15 !== undefined ? {"on:blur": $15} : {})}
            {...($16 !== undefined ? {"on:input": $16} : {})}
            {...($17 !== undefined ? {"on:change": $17} : {})}
            {...($18 !== undefined ? {"on:submit": $18} : {})}
            {...($19 !== undefined ? {"on:scroll": $19} : {})}
            {...($20 !== undefined ? {"on:wheel": $20} : {})}
            {...($21 !== undefined ? {"on:touchstart": $21} : {})}
            {...($22 !== undefined ? {"on:touchmove": $22} : {})}
            {...($23 !== undefined ? {"on:touchend": $23} : {})}
            {...($24 !== undefined ? {"on:touchcancel": $24} : {})}
            {...($25 !== undefined ? {"on:pointerdown": $25} : {})}
            {...($26 !== undefined ? {"on:pointerup": $26} : {})}
            {...($27 !== undefined ? {"on:pointermove": $27} : {})}
            {...($28 !== undefined ? {"on:pointerenter": $28} : {})}
            {...($29 !== undefined ? {"on:pointerleave": $29} : {})}
            {...($30 !== undefined ? {"on:pointercancel": $30} : {})}
            {...($31 !== undefined ? {class: $31} : {})}
            {...($32 !== undefined ? {style: $32} : {})}
            {...($33 !== undefined ? {slot: $33} : {})}
            {...($34 !== undefined ? {id: $34} : {})}
            {...$37}
            {...$38}
            {...$39}
            {...($40 !== undefined ? {classList: $40} : {})}
            ref={$35}
        >{$36}</ion-skeleton-text>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the spinner</para>
    /// </remarks>
    static member spinner (
            ?color: IonColor,
            ?duration: float,
            ?name: SpinnerName,
            ?paused: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSpinner()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, duration, name, paused, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-spinner
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:duration": $1} : {})}
            {...($2 !== undefined ? {"prop:name": $2} : {})}
            {...($3 !== undefined ? {"prop:paused": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-spinner>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border - Border between panes</para>
    /// <para>--side-max-width - Maximum width of the side pane. Does not apply when split pane is collapsed.</para>
    /// <para>--side-min-width - Minimum width of the side pane. Does not apply when split pane is collapsed.</para>
    /// <para>--side-width - Width of the side pane. Does not apply when split pane is collapsed.</para>
    /// </remarks>
    static member splitPane (
            ?contentId: string,
            ?disabled: bool,
            ?``when``: bool,
            ?onIonSplitPaneVisible: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonSplitPane()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (contentId, disabled, ``when``, onIonSplitPaneVisible, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-split-pane
            {...($0 !== undefined ? {"prop:contentId": $0} : {})}
            {...($1 !== undefined ? {"prop:disabled": $1} : {})}
            {...($2 !== undefined ? {"prop:when": $2} : {})}
            {...($3 !== undefined ? {"on:ionSplitPaneVisible": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-split-pane>;
    })()"""
        )

    /// <summary></summary>
    static member tab (
            ?``component``: Browser.Types.HTMLElement,
            ?tab: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTab()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (``component``, tab, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-tab
            {...($0 !== undefined ? {"prop:component": $0} : {})}
            {...($1 !== undefined ? {"prop:tab": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-tab>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the tab bar</para>
    /// <para>--border - Border of the tab bar</para>
    /// <para>--color - Color of the tab bar</para>
    /// </remarks>
    static member tabBar (
            ?color: IonColor,
            ?mode: IonMode,
            ?selectedTab: string,
            ?translucent: bool,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTabBar()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, selectedTab, translucent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-tab-bar
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"prop:selectedTab": $2} : {})}
            {...($3 !== undefined ? {"prop:translucent": $3} : {})}
            {...($4 !== undefined ? {"on:click": $4} : {})}
            {...($5 !== undefined ? {"on:dblclick": $5} : {})}
            {...($6 !== undefined ? {"on:mousedown": $6} : {})}
            {...($7 !== undefined ? {"on:mouseup": $7} : {})}
            {...($8 !== undefined ? {"on:mouseenter": $8} : {})}
            {...($9 !== undefined ? {"on:mouseleave": $9} : {})}
            {...($10 !== undefined ? {"on:mousemove": $10} : {})}
            {...($11 !== undefined ? {"on:mouseover": $11} : {})}
            {...($12 !== undefined ? {"on:mouseout": $12} : {})}
            {...($13 !== undefined ? {"on:contextmenu": $13} : {})}
            {...($14 !== undefined ? {"on:keydown": $14} : {})}
            {...($15 !== undefined ? {"on:keyup": $15} : {})}
            {...($16 !== undefined ? {"on:keypress": $16} : {})}
            {...($17 !== undefined ? {"on:focus": $17} : {})}
            {...($18 !== undefined ? {"on:blur": $18} : {})}
            {...($19 !== undefined ? {"on:input": $19} : {})}
            {...($20 !== undefined ? {"on:change": $20} : {})}
            {...($21 !== undefined ? {"on:submit": $21} : {})}
            {...($22 !== undefined ? {"on:scroll": $22} : {})}
            {...($23 !== undefined ? {"on:wheel": $23} : {})}
            {...($24 !== undefined ? {"on:touchstart": $24} : {})}
            {...($25 !== undefined ? {"on:touchmove": $25} : {})}
            {...($26 !== undefined ? {"on:touchend": $26} : {})}
            {...($27 !== undefined ? {"on:touchcancel": $27} : {})}
            {...($28 !== undefined ? {"on:pointerdown": $28} : {})}
            {...($29 !== undefined ? {"on:pointerup": $29} : {})}
            {...($30 !== undefined ? {"on:pointermove": $30} : {})}
            {...($31 !== undefined ? {"on:pointerenter": $31} : {})}
            {...($32 !== undefined ? {"on:pointerleave": $32} : {})}
            {...($33 !== undefined ? {"on:pointercancel": $33} : {})}
            {...($34 !== undefined ? {class: $34} : {})}
            {...($35 !== undefined ? {style: $35} : {})}
            {...($36 !== undefined ? {slot: $36} : {})}
            {...($37 !== undefined ? {id: $37} : {})}
            {...$40}
            {...$41}
            {...$42}
            {...($43 !== undefined ? {classList: $43} : {})}
            ref={$38}
        >{$39}</ion-tab-bar>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the tab button</para>
    /// <para>--background-focused - Background of the tab button when focused with the tab key</para>
    /// <para>--background-focused-opacity - Opacity of the tab button background when focused with the tab key</para>
    /// <para>--color - Color of the tab button</para>
    /// <para>--color-focused - Color of the tab button when focused with the tab key</para>
    /// <para>--color-selected - Color of the selected tab button</para>
    /// <para>--padding-bottom - Bottom padding of the tab button</para>
    /// <para>--padding-end - Right padding if direction is left-to-right, and left padding if direction is right-to-left of the tab button</para>
    /// <para>--padding-start - Left padding if direction is left-to-right, and right padding if direction is right-to-left of the tab button</para>
    /// <para>--padding-top - Top padding of the tab button</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member tabButton (
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?layout: SegmentButtonLayout,
            ?mode: IonMode,
            ?rel: string,
            ?selected: bool,
            ?tab: string,
            ?target: string,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTabButton()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (disabled, download, href, layout, mode, rel, selected, tab, target, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-tab-button
            {...($0 !== undefined ? {"prop:disabled": $0} : {})}
            {...($1 !== undefined ? {"prop:download": $1} : {})}
            {...($2 !== undefined ? {"prop:href": $2} : {})}
            {...($3 !== undefined ? {"prop:layout": $3} : {})}
            {...($4 !== undefined ? {"prop:mode": $4} : {})}
            {...($5 !== undefined ? {"prop:rel": $5} : {})}
            {...($6 !== undefined ? {"prop:selected": $6} : {})}
            {...($7 !== undefined ? {"prop:tab": $7} : {})}
            {...($8 !== undefined ? {"prop:target": $8} : {})}
            {...($9 !== undefined ? {"on:click": $9} : {})}
            {...($10 !== undefined ? {"on:dblclick": $10} : {})}
            {...($11 !== undefined ? {"on:mousedown": $11} : {})}
            {...($12 !== undefined ? {"on:mouseup": $12} : {})}
            {...($13 !== undefined ? {"on:mouseenter": $13} : {})}
            {...($14 !== undefined ? {"on:mouseleave": $14} : {})}
            {...($15 !== undefined ? {"on:mousemove": $15} : {})}
            {...($16 !== undefined ? {"on:mouseover": $16} : {})}
            {...($17 !== undefined ? {"on:mouseout": $17} : {})}
            {...($18 !== undefined ? {"on:contextmenu": $18} : {})}
            {...($19 !== undefined ? {"on:keydown": $19} : {})}
            {...($20 !== undefined ? {"on:keyup": $20} : {})}
            {...($21 !== undefined ? {"on:keypress": $21} : {})}
            {...($22 !== undefined ? {"on:focus": $22} : {})}
            {...($23 !== undefined ? {"on:blur": $23} : {})}
            {...($24 !== undefined ? {"on:input": $24} : {})}
            {...($25 !== undefined ? {"on:change": $25} : {})}
            {...($26 !== undefined ? {"on:submit": $26} : {})}
            {...($27 !== undefined ? {"on:scroll": $27} : {})}
            {...($28 !== undefined ? {"on:wheel": $28} : {})}
            {...($29 !== undefined ? {"on:touchstart": $29} : {})}
            {...($30 !== undefined ? {"on:touchmove": $30} : {})}
            {...($31 !== undefined ? {"on:touchend": $31} : {})}
            {...($32 !== undefined ? {"on:touchcancel": $32} : {})}
            {...($33 !== undefined ? {"on:pointerdown": $33} : {})}
            {...($34 !== undefined ? {"on:pointerup": $34} : {})}
            {...($35 !== undefined ? {"on:pointermove": $35} : {})}
            {...($36 !== undefined ? {"on:pointerenter": $36} : {})}
            {...($37 !== undefined ? {"on:pointerleave": $37} : {})}
            {...($38 !== undefined ? {"on:pointercancel": $38} : {})}
            {...($39 !== undefined ? {class: $39} : {})}
            {...($40 !== undefined ? {style: $40} : {})}
            {...($41 !== undefined ? {slot: $41} : {})}
            {...($42 !== undefined ? {id: $42} : {})}
            {...$45}
            {...$46}
            {...$47}
            {...($48 !== undefined ? {classList: $48} : {})}
            ref={$43}
        >{$44}</ion-tab-button>;
    })()"""
        )

    /// <summary></summary>
    static member tabs (
            ?onIonTabsDidChange: CustomEvent<obj> -> unit,
            ?onIonTabsWillChange: CustomEvent<obj> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTabs()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onIonTabsDidChange, onIonTabsWillChange, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-tabs
            {...($0 !== undefined ? {"on:ionTabsDidChange": $0} : {})}
            {...($1 !== undefined ? {"on:ionTabsWillChange": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-tabs>;
    })()"""
        )

    /// <summary></summary>
    static member text (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonText()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-text
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-text>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the textarea</para>
    /// <para>--border-color - Color of the border below the textarea when using helper text, error text, or counter</para>
    /// <para>--border-radius - Border radius of the textarea</para>
    /// <para>--border-style - Style of the border below the textarea when using helper text, error text, or counter</para>
    /// <para>--border-width - Width of the border below the textarea when using helper text, error text, or counter</para>
    /// <para>--color - Color of the text</para>
    /// <para>--highlight-color-focused - The color of the highlight on the textarea when focused</para>
    /// <para>--highlight-color-invalid - The color of the highlight on the textarea when invalid</para>
    /// <para>--highlight-color-valid - The color of the highlight on the textarea when valid</para>
    /// <para>--highlight-height - The height of the highlight on the textarea. Only applies to md mode.</para>
    /// <para>... and 8 more CSS properties</para>
    /// </remarks>
    static member textarea (
            ?autoGrow: bool,
            ?autocapitalize: string,
            ?autofocus: bool,
            ?clearOnEdit: bool,
            ?color: IonColor,
            ?cols: float,
            ?counter: bool,
            ?counterFormatter: obj,
            ?debounce: float,
            ?disabled: bool,
            ?enterkeyhint: string,
            ?errorText: string,
            ?fill: ButtonFill,
            ?helperText: string,
            ?inputmode: string,
            ?label: string,
            ?labelPlacement: LabelPlacement,
            ?maxlength: float,
            ?minlength: float,
            ?mode: IonMode,
            ?name: string,
            ?placeholder: string,
            ?readonly: bool,
            ?required: bool,
            ?rows: float,
            ?shape: ButtonShape,
            ?spellcheck: bool,
            ?value: string,
            ?wrap: string,
            ?onIonBlur: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonChange: CustomEvent<TextareaChangeEventDetail> -> unit,
            ?onIonFocus: CustomEvent<Browser.Types.FocusEvent> -> unit,
            ?onIonInput: CustomEvent<TextareaInputEventDetail> -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTextarea()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (autoGrow, autocapitalize, autofocus, clearOnEdit, color, cols, counter, counterFormatter, debounce, disabled, enterkeyhint, errorText, fill, helperText, inputmode, label, labelPlacement, maxlength, minlength, mode, name, placeholder, readonly, required, rows, shape, spellcheck, value, wrap, onIonBlur, onIonChange, onIonFocus, onIonInput, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-textarea
            {...($0 !== undefined ? {"prop:autoGrow": $0} : {})}
            {...($1 !== undefined ? {"prop:autocapitalize": $1} : {})}
            {...($2 !== undefined ? {"prop:autofocus": $2} : {})}
            {...($3 !== undefined ? {"prop:clearOnEdit": $3} : {})}
            {...($4 !== undefined ? {"prop:color": $4} : {})}
            {...($5 !== undefined ? {"prop:cols": $5} : {})}
            {...($6 !== undefined ? {"prop:counter": $6} : {})}
            {...($7 !== undefined ? {"prop:counterFormatter": $7} : {})}
            {...($8 !== undefined ? {"prop:debounce": $8} : {})}
            {...($9 !== undefined ? {"prop:disabled": $9} : {})}
            {...($10 !== undefined ? {"prop:enterkeyhint": $10} : {})}
            {...($11 !== undefined ? {"prop:errorText": $11} : {})}
            {...($12 !== undefined ? {"prop:fill": $12} : {})}
            {...($13 !== undefined ? {"prop:helperText": $13} : {})}
            {...($14 !== undefined ? {"prop:inputmode": $14} : {})}
            {...($15 !== undefined ? {"prop:label": $15} : {})}
            {...($16 !== undefined ? {"prop:labelPlacement": $16} : {})}
            {...($17 !== undefined ? {"prop:maxlength": $17} : {})}
            {...($18 !== undefined ? {"prop:minlength": $18} : {})}
            {...($19 !== undefined ? {"prop:mode": $19} : {})}
            {...($20 !== undefined ? {"prop:name": $20} : {})}
            {...($21 !== undefined ? {"prop:placeholder": $21} : {})}
            {...($22 !== undefined ? {"prop:readonly": $22} : {})}
            {...($23 !== undefined ? {"prop:required": $23} : {})}
            {...($24 !== undefined ? {"prop:rows": $24} : {})}
            {...($25 !== undefined ? {"prop:shape": $25} : {})}
            {...($26 !== undefined ? {"prop:spellcheck": $26} : {})}
            {...($27 !== undefined ? {"prop:value": $27} : {})}
            {...($28 !== undefined ? {"prop:wrap": $28} : {})}
            {...($29 !== undefined ? {"on:ionBlur": $29} : {})}
            {...($30 !== undefined ? {"on:ionChange": $30} : {})}
            {...($31 !== undefined ? {"on:ionFocus": $31} : {})}
            {...($32 !== undefined ? {"on:ionInput": $32} : {})}
            {...($33 !== undefined ? {"on:click": $33} : {})}
            {...($34 !== undefined ? {"on:dblclick": $34} : {})}
            {...($35 !== undefined ? {"on:mousedown": $35} : {})}
            {...($36 !== undefined ? {"on:mouseup": $36} : {})}
            {...($37 !== undefined ? {"on:mouseenter": $37} : {})}
            {...($38 !== undefined ? {"on:mouseleave": $38} : {})}
            {...($39 !== undefined ? {"on:mousemove": $39} : {})}
            {...($40 !== undefined ? {"on:mouseover": $40} : {})}
            {...($41 !== undefined ? {"on:mouseout": $41} : {})}
            {...($42 !== undefined ? {"on:contextmenu": $42} : {})}
            {...($43 !== undefined ? {"on:keydown": $43} : {})}
            {...($44 !== undefined ? {"on:keyup": $44} : {})}
            {...($45 !== undefined ? {"on:keypress": $45} : {})}
            {...($46 !== undefined ? {"on:focus": $46} : {})}
            {...($47 !== undefined ? {"on:blur": $47} : {})}
            {...($48 !== undefined ? {"on:input": $48} : {})}
            {...($49 !== undefined ? {"on:change": $49} : {})}
            {...($50 !== undefined ? {"on:submit": $50} : {})}
            {...($51 !== undefined ? {"on:scroll": $51} : {})}
            {...($52 !== undefined ? {"on:wheel": $52} : {})}
            {...($53 !== undefined ? {"on:touchstart": $53} : {})}
            {...($54 !== undefined ? {"on:touchmove": $54} : {})}
            {...($55 !== undefined ? {"on:touchend": $55} : {})}
            {...($56 !== undefined ? {"on:touchcancel": $56} : {})}
            {...($57 !== undefined ? {"on:pointerdown": $57} : {})}
            {...($58 !== undefined ? {"on:pointerup": $58} : {})}
            {...($59 !== undefined ? {"on:pointermove": $59} : {})}
            {...($60 !== undefined ? {"on:pointerenter": $60} : {})}
            {...($61 !== undefined ? {"on:pointerleave": $61} : {})}
            {...($62 !== undefined ? {"on:pointercancel": $62} : {})}
            {...($63 !== undefined ? {class: $63} : {})}
            {...($64 !== undefined ? {style: $64} : {})}
            {...($65 !== undefined ? {slot: $65} : {})}
            {...($66 !== undefined ? {id: $66} : {})}
            {...$69}
            {...$70}
            {...$71}
            {...($72 !== undefined ? {classList: $72} : {})}
            ref={$67}
        >{$68}</ion-textarea>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border-radius - Border radius of the thumbnail</para>
    /// <para>--size - Size of the thumbnail</para>
    /// </remarks>
    static member thumbnail (
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonThumbnail()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-thumbnail
            {...($0 !== undefined ? {"on:click": $0} : {})}
            {...($1 !== undefined ? {"on:dblclick": $1} : {})}
            {...($2 !== undefined ? {"on:mousedown": $2} : {})}
            {...($3 !== undefined ? {"on:mouseup": $3} : {})}
            {...($4 !== undefined ? {"on:mouseenter": $4} : {})}
            {...($5 !== undefined ? {"on:mouseleave": $5} : {})}
            {...($6 !== undefined ? {"on:mousemove": $6} : {})}
            {...($7 !== undefined ? {"on:mouseover": $7} : {})}
            {...($8 !== undefined ? {"on:mouseout": $8} : {})}
            {...($9 !== undefined ? {"on:contextmenu": $9} : {})}
            {...($10 !== undefined ? {"on:keydown": $10} : {})}
            {...($11 !== undefined ? {"on:keyup": $11} : {})}
            {...($12 !== undefined ? {"on:keypress": $12} : {})}
            {...($13 !== undefined ? {"on:focus": $13} : {})}
            {...($14 !== undefined ? {"on:blur": $14} : {})}
            {...($15 !== undefined ? {"on:input": $15} : {})}
            {...($16 !== undefined ? {"on:change": $16} : {})}
            {...($17 !== undefined ? {"on:submit": $17} : {})}
            {...($18 !== undefined ? {"on:scroll": $18} : {})}
            {...($19 !== undefined ? {"on:wheel": $19} : {})}
            {...($20 !== undefined ? {"on:touchstart": $20} : {})}
            {...($21 !== undefined ? {"on:touchmove": $21} : {})}
            {...($22 !== undefined ? {"on:touchend": $22} : {})}
            {...($23 !== undefined ? {"on:touchcancel": $23} : {})}
            {...($24 !== undefined ? {"on:pointerdown": $24} : {})}
            {...($25 !== undefined ? {"on:pointerup": $25} : {})}
            {...($26 !== undefined ? {"on:pointermove": $26} : {})}
            {...($27 !== undefined ? {"on:pointerenter": $27} : {})}
            {...($28 !== undefined ? {"on:pointerleave": $28} : {})}
            {...($29 !== undefined ? {"on:pointercancel": $29} : {})}
            {...($30 !== undefined ? {class: $30} : {})}
            {...($31 !== undefined ? {style: $31} : {})}
            {...($32 !== undefined ? {slot: $32} : {})}
            {...($33 !== undefined ? {id: $33} : {})}
            {...$36}
            {...$37}
            {...$38}
            {...($39 !== undefined ? {classList: $39} : {})}
            ref={$34}
        >{$35}</ion-thumbnail>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Text color of the title</para>
    /// </remarks>
    static member title (
            ?color: IonColor,
            ?size: IonSize,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonTitle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, size, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-title
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:size": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-title>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the toast</para>
    /// <para>--border-color - Border color of the toast</para>
    /// <para>--border-radius - Border radius of the toast</para>
    /// <para>--border-style - Border style of the toast</para>
    /// <para>--border-width - Border width of the toast</para>
    /// <para>--box-shadow - Box shadow of the toast</para>
    /// <para>--button-color - Color of the button text</para>
    /// <para>--color - Color of the toast text</para>
    /// <para>--end - Position from the right if direction is left-to-right, and from the left if direction is right-to-left</para>
    /// <para>--height - Height of the toast</para>
    /// <para>... and 7 more CSS properties</para>
    /// </remarks>
    static member toast (
            ?animated: bool,
            ?buttons: string,
            ?color: IonColor,
            ?cssClass: string,
            ?duration: float,
            ?enterAnimation: obj,
            ?header: string,
            ?htmlAttributes: obj,
            ?icon: string,
            ?isOpen: bool,
            ?keyboardClose: bool,
            ?layout: ToastLayout,
            ?leaveAnimation: obj,
            ?message: string,
            ?mode: IonMode,
            ?position: ToastPosition,
            ?positionAnchor: Browser.Types.HTMLElement,
            ?swipeGesture: string,
            ?translucent: bool,
            ?trigger: string,
            ?onDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onDidPresent: Browser.Types.Event -> unit,
            ?onIonToastDidDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonToastDidPresent: Browser.Types.Event -> unit,
            ?onIonToastWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onIonToastWillPresent: Browser.Types.Event -> unit,
            ?onWillDismiss: CustomEvent<OverlayEventDetail<obj>> -> unit,
            ?onWillPresent: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonToast()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (animated, buttons, color, cssClass, duration, enterAnimation, header, htmlAttributes, icon, isOpen, keyboardClose, layout, leaveAnimation, message, mode, position, positionAnchor, swipeGesture, translucent, trigger, onDidDismiss, onDidPresent, onIonToastDidDismiss, onIonToastDidPresent, onIonToastWillDismiss, onIonToastWillPresent, onWillDismiss, onWillPresent, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-toast
            {...($0 !== undefined ? {"prop:animated": $0} : {})}
            {...($1 !== undefined ? {"prop:buttons": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:cssClass": $3} : {})}
            {...($4 !== undefined ? {"prop:duration": $4} : {})}
            {...($5 !== undefined ? {"prop:enterAnimation": $5} : {})}
            {...($6 !== undefined ? {"prop:header": $6} : {})}
            {...($7 !== undefined ? {"prop:htmlAttributes": $7} : {})}
            {...($8 !== undefined ? {"prop:icon": $8} : {})}
            {...($9 !== undefined ? {"prop:isOpen": $9} : {})}
            {...($10 !== undefined ? {"prop:keyboardClose": $10} : {})}
            {...($11 !== undefined ? {"prop:layout": $11} : {})}
            {...($12 !== undefined ? {"prop:leaveAnimation": $12} : {})}
            {...($13 !== undefined ? {"prop:message": $13} : {})}
            {...($14 !== undefined ? {"prop:mode": $14} : {})}
            {...($15 !== undefined ? {"prop:position": $15} : {})}
            {...($16 !== undefined ? {"prop:positionAnchor": $16} : {})}
            {...($17 !== undefined ? {"prop:swipeGesture": $17} : {})}
            {...($18 !== undefined ? {"prop:translucent": $18} : {})}
            {...($19 !== undefined ? {"prop:trigger": $19} : {})}
            {...($20 !== undefined ? {"on:didDismiss": $20} : {})}
            {...($21 !== undefined ? {"on:didPresent": $21} : {})}
            {...($22 !== undefined ? {"on:ionToastDidDismiss": $22} : {})}
            {...($23 !== undefined ? {"on:ionToastDidPresent": $23} : {})}
            {...($24 !== undefined ? {"on:ionToastWillDismiss": $24} : {})}
            {...($25 !== undefined ? {"on:ionToastWillPresent": $25} : {})}
            {...($26 !== undefined ? {"on:willDismiss": $26} : {})}
            {...($27 !== undefined ? {"on:willPresent": $27} : {})}
            {...($28 !== undefined ? {"on:click": $28} : {})}
            {...($29 !== undefined ? {"on:dblclick": $29} : {})}
            {...($30 !== undefined ? {"on:mousedown": $30} : {})}
            {...($31 !== undefined ? {"on:mouseup": $31} : {})}
            {...($32 !== undefined ? {"on:mouseenter": $32} : {})}
            {...($33 !== undefined ? {"on:mouseleave": $33} : {})}
            {...($34 !== undefined ? {"on:mousemove": $34} : {})}
            {...($35 !== undefined ? {"on:mouseover": $35} : {})}
            {...($36 !== undefined ? {"on:mouseout": $36} : {})}
            {...($37 !== undefined ? {"on:contextmenu": $37} : {})}
            {...($38 !== undefined ? {"on:keydown": $38} : {})}
            {...($39 !== undefined ? {"on:keyup": $39} : {})}
            {...($40 !== undefined ? {"on:keypress": $40} : {})}
            {...($41 !== undefined ? {"on:focus": $41} : {})}
            {...($42 !== undefined ? {"on:blur": $42} : {})}
            {...($43 !== undefined ? {"on:input": $43} : {})}
            {...($44 !== undefined ? {"on:change": $44} : {})}
            {...($45 !== undefined ? {"on:submit": $45} : {})}
            {...($46 !== undefined ? {"on:scroll": $46} : {})}
            {...($47 !== undefined ? {"on:wheel": $47} : {})}
            {...($48 !== undefined ? {"on:touchstart": $48} : {})}
            {...($49 !== undefined ? {"on:touchmove": $49} : {})}
            {...($50 !== undefined ? {"on:touchend": $50} : {})}
            {...($51 !== undefined ? {"on:touchcancel": $51} : {})}
            {...($52 !== undefined ? {"on:pointerdown": $52} : {})}
            {...($53 !== undefined ? {"on:pointerup": $53} : {})}
            {...($54 !== undefined ? {"on:pointermove": $54} : {})}
            {...($55 !== undefined ? {"on:pointerenter": $55} : {})}
            {...($56 !== undefined ? {"on:pointerleave": $56} : {})}
            {...($57 !== undefined ? {"on:pointercancel": $57} : {})}
            {...($58 !== undefined ? {class: $58} : {})}
            {...($59 !== undefined ? {style: $59} : {})}
            {...($60 !== undefined ? {slot: $60} : {})}
            {...($61 !== undefined ? {id: $61} : {})}
            {...$64}
            {...$65}
            {...$66}
            {...($67 !== undefined ? {classList: $67} : {})}
            ref={$62}
        >{$63}</ion-toast>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--border-radius - Border radius of the toggle track</para>
    /// <para>--handle-background - Background of the toggle handle</para>
    /// <para>--handle-background-checked - Background of the toggle handle when checked</para>
    /// <para>--handle-border-radius - Border radius of the toggle handle</para>
    /// <para>--handle-box-shadow - Box shadow of the toggle handle</para>
    /// <para>--handle-height - Height of the toggle handle</para>
    /// <para>--handle-max-height - Maximum height of the toggle handle</para>
    /// <para>--handle-spacing - Horizontal spacing around the toggle handle</para>
    /// <para>--handle-transition - Transition of the toggle handle</para>
    /// <para>--handle-width - Width of the toggle handle</para>
    /// <para>... and 2 more CSS properties</para>
    /// </remarks>
    static member toggle (
            ?alignment: PositionAlign,
            ?isChecked: bool,
            ?color: IonColor,
            ?disabled: bool,
            ?enableOnOffLabels: bool,
            ?errorText: string,
            ?helperText: string,
            ?justify: string,
            ?labelPlacement: LabelPlacement,
            ?mode: IonMode,
            ?name: string,
            ?required: bool,
            ?value: string,
            ?onIonBlur: Browser.Types.Event -> unit,
            ?onIonChange: CustomEvent<obj> -> unit,
            ?onIonFocus: Browser.Types.Event -> unit,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonToggle()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (alignment, isChecked, color, disabled, enableOnOffLabels, errorText, helperText, justify, labelPlacement, mode, name, required, value, onIonBlur, onIonChange, onIonFocus, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-toggle
            {...($0 !== undefined ? {"prop:alignment": $0} : {})}
            {...($1 !== undefined ? {"prop:checked": $1} : {})}
            {...($2 !== undefined ? {"prop:color": $2} : {})}
            {...($3 !== undefined ? {"prop:disabled": $3} : {})}
            {...($4 !== undefined ? {"prop:enableOnOffLabels": $4} : {})}
            {...($5 !== undefined ? {"prop:errorText": $5} : {})}
            {...($6 !== undefined ? {"prop:helperText": $6} : {})}
            {...($7 !== undefined ? {"prop:justify": $7} : {})}
            {...($8 !== undefined ? {"prop:labelPlacement": $8} : {})}
            {...($9 !== undefined ? {"prop:mode": $9} : {})}
            {...($10 !== undefined ? {"prop:name": $10} : {})}
            {...($11 !== undefined ? {"prop:required": $11} : {})}
            {...($12 !== undefined ? {"prop:value": $12} : {})}
            {...($13 !== undefined ? {"on:ionBlur": $13} : {})}
            {...($14 !== undefined ? {"on:ionChange": $14} : {})}
            {...($15 !== undefined ? {"on:ionFocus": $15} : {})}
            {...($16 !== undefined ? {"on:click": $16} : {})}
            {...($17 !== undefined ? {"on:dblclick": $17} : {})}
            {...($18 !== undefined ? {"on:mousedown": $18} : {})}
            {...($19 !== undefined ? {"on:mouseup": $19} : {})}
            {...($20 !== undefined ? {"on:mouseenter": $20} : {})}
            {...($21 !== undefined ? {"on:mouseleave": $21} : {})}
            {...($22 !== undefined ? {"on:mousemove": $22} : {})}
            {...($23 !== undefined ? {"on:mouseover": $23} : {})}
            {...($24 !== undefined ? {"on:mouseout": $24} : {})}
            {...($25 !== undefined ? {"on:contextmenu": $25} : {})}
            {...($26 !== undefined ? {"on:keydown": $26} : {})}
            {...($27 !== undefined ? {"on:keyup": $27} : {})}
            {...($28 !== undefined ? {"on:keypress": $28} : {})}
            {...($29 !== undefined ? {"on:focus": $29} : {})}
            {...($30 !== undefined ? {"on:blur": $30} : {})}
            {...($31 !== undefined ? {"on:input": $31} : {})}
            {...($32 !== undefined ? {"on:change": $32} : {})}
            {...($33 !== undefined ? {"on:submit": $33} : {})}
            {...($34 !== undefined ? {"on:scroll": $34} : {})}
            {...($35 !== undefined ? {"on:wheel": $35} : {})}
            {...($36 !== undefined ? {"on:touchstart": $36} : {})}
            {...($37 !== undefined ? {"on:touchmove": $37} : {})}
            {...($38 !== undefined ? {"on:touchend": $38} : {})}
            {...($39 !== undefined ? {"on:touchcancel": $39} : {})}
            {...($40 !== undefined ? {"on:pointerdown": $40} : {})}
            {...($41 !== undefined ? {"on:pointerup": $41} : {})}
            {...($42 !== undefined ? {"on:pointermove": $42} : {})}
            {...($43 !== undefined ? {"on:pointerenter": $43} : {})}
            {...($44 !== undefined ? {"on:pointerleave": $44} : {})}
            {...($45 !== undefined ? {"on:pointercancel": $45} : {})}
            {...($46 !== undefined ? {class: $46} : {})}
            {...($47 !== undefined ? {style: $47} : {})}
            {...($48 !== undefined ? {slot: $48} : {})}
            {...($49 !== undefined ? {id: $49} : {})}
            {...$52}
            {...$53}
            {...$54}
            {...($55 !== undefined ? {classList: $55} : {})}
            ref={$50}
        >{$51}</ion-toggle>;
    })()"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the toolbar</para>
    /// <para>--border-color - Color of the toolbar border</para>
    /// <para>--border-style - Style of the toolbar border</para>
    /// <para>--border-width - Width of the toolbar border</para>
    /// <para>--color - Color of the toolbar text</para>
    /// <para>--min-height - Minimum height of the toolbar</para>
    /// <para>--opacity - Opacity of the toolbar background</para>
    /// <para>--padding-bottom - Bottom padding of the toolbar</para>
    /// <para>--padding-end - Right padding if direction is left-to-right, and left padding if direction is right-to-left of the toolbar</para>
    /// <para>--padding-start - Left padding if direction is left-to-right, and right padding if direction is right-to-left of the toolbar</para>
    /// <para>... and 1 more CSS properties</para>
    /// </remarks>
    static member toolbar (
            ?color: IonColor,
            ?mode: IonMode,
            ?onClick: Browser.Types.MouseEvent -> unit,
            ?onDblClick: Browser.Types.MouseEvent -> unit,
            ?onMouseDown: Browser.Types.MouseEvent -> unit,
            ?onMouseUp: Browser.Types.MouseEvent -> unit,
            ?onMouseEnter: Browser.Types.MouseEvent -> unit,
            ?onMouseLeave: Browser.Types.MouseEvent -> unit,
            ?onMouseMove: Browser.Types.MouseEvent -> unit,
            ?onMouseOver: Browser.Types.MouseEvent -> unit,
            ?onMouseOut: Browser.Types.MouseEvent -> unit,
            ?onContextMenu: Browser.Types.MouseEvent -> unit,
            ?onKeyDown: Browser.Types.KeyboardEvent -> unit,
            ?onKeyUp: Browser.Types.KeyboardEvent -> unit,
            ?onKeyPress: Browser.Types.KeyboardEvent -> unit,
            ?onFocus: Browser.Types.FocusEvent -> unit,
            ?onBlur: Browser.Types.FocusEvent -> unit,
            ?onInput: Browser.Types.Event -> unit,
            ?onChange: Browser.Types.Event -> unit,
            ?onSubmit: Browser.Types.Event -> unit,
            ?onScroll: Browser.Types.UIEvent -> unit,
            ?onWheel: Browser.Types.WheelEvent -> unit,
            ?onTouchStart: Browser.Types.TouchEvent -> unit,
            ?onTouchMove: Browser.Types.TouchEvent -> unit,
            ?onTouchEnd: Browser.Types.TouchEvent -> unit,
            ?onTouchCancel: Browser.Types.TouchEvent -> unit,
            ?onPointerDown: Browser.Types.PointerEvent -> unit,
            ?onPointerUp: Browser.Types.PointerEvent -> unit,
            ?onPointerMove: Browser.Types.PointerEvent -> unit,
            ?onPointerEnter: Browser.Types.PointerEvent -> unit,
            ?onPointerLeave: Browser.Types.PointerEvent -> unit,
            ?onPointerCancel: Browser.Types.PointerEvent -> unit,
            ?class': string,
            ?style: string,
            ?slot: string,
            ?id: string,
            ?ref': Browser.Types.Element -> unit
        ) =
        defineIonToolbar()
        ElementBuilder(fun state ->
            let c = frag state.Children
            let directivesObj = directivesToObj state.Directives
            let forcedAttrsObj = forcedAttrsToObj state.ForcedAttrs
            let boolAttrsObj = boolAttrsToObj state.BoolAttrs
            let classListObj = state.ClassList
            emitJsExpr (color, mode, onClick, onDblClick, onMouseDown, onMouseUp, onMouseEnter, onMouseLeave, onMouseMove, onMouseOver, onMouseOut, onContextMenu, onKeyDown, onKeyUp, onKeyPress, onFocus, onBlur, onInput, onChange, onSubmit, onScroll, onWheel, onTouchStart, onTouchMove, onTouchEnd, onTouchCancel, onPointerDown, onPointerUp, onPointerMove, onPointerEnter, onPointerLeave, onPointerCancel, class', style, slot, id, ref', c, directivesObj, forcedAttrsObj, boolAttrsObj, classListObj) """(() => {
        return <ion-toolbar
            {...($0 !== undefined ? {"prop:color": $0} : {})}
            {...($1 !== undefined ? {"prop:mode": $1} : {})}
            {...($2 !== undefined ? {"on:click": $2} : {})}
            {...($3 !== undefined ? {"on:dblclick": $3} : {})}
            {...($4 !== undefined ? {"on:mousedown": $4} : {})}
            {...($5 !== undefined ? {"on:mouseup": $5} : {})}
            {...($6 !== undefined ? {"on:mouseenter": $6} : {})}
            {...($7 !== undefined ? {"on:mouseleave": $7} : {})}
            {...($8 !== undefined ? {"on:mousemove": $8} : {})}
            {...($9 !== undefined ? {"on:mouseover": $9} : {})}
            {...($10 !== undefined ? {"on:mouseout": $10} : {})}
            {...($11 !== undefined ? {"on:contextmenu": $11} : {})}
            {...($12 !== undefined ? {"on:keydown": $12} : {})}
            {...($13 !== undefined ? {"on:keyup": $13} : {})}
            {...($14 !== undefined ? {"on:keypress": $14} : {})}
            {...($15 !== undefined ? {"on:focus": $15} : {})}
            {...($16 !== undefined ? {"on:blur": $16} : {})}
            {...($17 !== undefined ? {"on:input": $17} : {})}
            {...($18 !== undefined ? {"on:change": $18} : {})}
            {...($19 !== undefined ? {"on:submit": $19} : {})}
            {...($20 !== undefined ? {"on:scroll": $20} : {})}
            {...($21 !== undefined ? {"on:wheel": $21} : {})}
            {...($22 !== undefined ? {"on:touchstart": $22} : {})}
            {...($23 !== undefined ? {"on:touchmove": $23} : {})}
            {...($24 !== undefined ? {"on:touchend": $24} : {})}
            {...($25 !== undefined ? {"on:touchcancel": $25} : {})}
            {...($26 !== undefined ? {"on:pointerdown": $26} : {})}
            {...($27 !== undefined ? {"on:pointerup": $27} : {})}
            {...($28 !== undefined ? {"on:pointermove": $28} : {})}
            {...($29 !== undefined ? {"on:pointerenter": $29} : {})}
            {...($30 !== undefined ? {"on:pointerleave": $30} : {})}
            {...($31 !== undefined ? {"on:pointercancel": $31} : {})}
            {...($32 !== undefined ? {class: $32} : {})}
            {...($33 !== undefined ? {style: $33} : {})}
            {...($34 !== undefined ? {slot: $34} : {})}
            {...($35 !== undefined ? {id: $35} : {})}
            {...$38}
            {...$39}
            {...$40}
            {...($41 !== undefined ? {classList: $41} : {})}
            ref={$36}
        >{$37}</ion-toolbar>;
    })()"""
        )

