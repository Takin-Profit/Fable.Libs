// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx
// Generated: 2025-12-18 02:24:00

namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-accordion
                    prop:disabled={disabled}
                    prop:mode={mode}
                    prop:readonly={readonly}
                    prop:toggleIcon={toggleIcon}
                    prop:toggleIconSlot={toggleIconSlot}
                    prop:value={value}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-accordion>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-accordion-group
                    prop:animated={animated}
                    prop:disabled={disabled}
                    prop:expand={expand}
                    prop:mode={mode}
                    prop:multiple={multiple}
                    prop:readonly={readonly}
                    prop:value={value}
                    on:ionChange={onIonChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-accordion-group>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-action-sheet
                    prop:animated={animated}
                    prop:backdropDismiss={backdropDismiss}
                    prop:buttons={buttons}
                    prop:cssClass={cssClass}
                    prop:enterAnimation={enterAnimation}
                    prop:header={header}
                    prop:htmlAttributes={htmlAttributes}
                    prop:isOpen={isOpen}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:mode={mode}
                    prop:subHeader={subHeader}
                    prop:translucent={translucent}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionActionSheetDidDismiss={onIonActionSheetDidDismiss}
                    on:ionActionSheetDidPresent={onIonActionSheetDidPresent}
                    on:ionActionSheetWillDismiss={onIonActionSheetWillDismiss}
                    on:ionActionSheetWillPresent={onIonActionSheetWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-action-sheet>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-alert
                    prop:animated={animated}
                    prop:backdropDismiss={backdropDismiss}
                    prop:buttons={buttons}
                    prop:cssClass={cssClass}
                    prop:enterAnimation={enterAnimation}
                    prop:header={header}
                    prop:htmlAttributes={htmlAttributes}
                    prop:inputs={inputs}
                    prop:isOpen={isOpen}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:message={message}
                    prop:mode={mode}
                    prop:subHeader={subHeader}
                    prop:translucent={translucent}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionAlertDidDismiss={onIonAlertDidDismiss}
                    on:ionAlertDidPresent={onIonAlertDidPresent}
                    on:ionAlertWillDismiss={onIonAlertWillDismiss}
                    on:ionAlertWillPresent={onIonAlertWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-alert>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-app
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-app>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-avatar
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-avatar>"""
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
            ?color: string,
            ?defaultHref: string,
            ?disabled: bool,
            ?icon: string,
            ?mode: IonMode,
            ?routerAnimation: obj,
            ?text: string,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-back-button
                    prop:color={color}
                    prop:defaultHref={defaultHref}
                    prop:disabled={disabled}
                    prop:icon={icon}
                    prop:mode={mode}
                    prop:routerAnimation={routerAnimation}
                    prop:text={text}
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-back-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-backdrop
                    prop:stopPropagation={stopPropagation}
                    prop:tappable={tappable}
                    prop:visible={visible}
                    on:ionBackdropTap={onIonBackdropTap}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-backdrop>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-badge
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-badge>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-breadcrumb
                    prop:active={active}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:href={href}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:separator={separator}
                    prop:target={target}
                    on:ionBlur={onIonBlur}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-breadcrumb>"""
        )

    /// <summary></summary>
    static member breadcrumbs (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-breadcrumbs
                    prop:color={color}
                    prop:itemsAfterCollapse={itemsAfterCollapse}
                    prop:itemsBeforeCollapse={itemsBeforeCollapse}
                    prop:maxItems={maxItems}
                    prop:mode={mode}
                    on:ionCollapsedClick={onIonCollapsedClick}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-breadcrumbs>"""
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
            ?color: string,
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
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-button
                    prop:buttonType={buttonType}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:expand={expand}
                    prop:fill={fill}
                    prop:form={form}
                    prop:href={href}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:shape={shape}
                    prop:size={size}
                    prop:strong={strong}
                    prop:target={target}
                    prop:type={``type``}
                    on:ionBlur={onIonBlur}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-buttons
                    prop:collapse={collapse}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-buttons>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the card</para>
    /// <para>--color - Color of the card</para>
    /// </remarks>
    static member card (
            ?button: bool,
            ?color: string,
            ?disabled: bool,
            ?download: string,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?routerAnimation: obj,
            ?routerDirection: RouterDirection,
            ?target: string,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-card
                    prop:button={button}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:href={href}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:target={target}
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-card>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-card-content
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-card-content>"""
        )

    /// <summary></summary>
    static member cardHeader (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-card-header
                    prop:color={color}
                    prop:mode={mode}
                    prop:translucent={translucent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-card-header>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the card subtitle</para>
    /// </remarks>
    static member cardSubtitle (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-card-subtitle
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-card-subtitle>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the card title</para>
    /// </remarks>
    static member cardTitle (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-card-title
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-card-title>"""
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
            ?``checked``: bool,
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-checkbox
                    prop:alignment={alignment}
                    prop:checked={``checked``}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:errorText={errorText}
                    prop:helperText={helperText}
                    prop:indeterminate={indeterminate}
                    prop:justify={justify}
                    prop:labelPlacement={labelPlacement}
                    prop:mode={mode}
                    prop:name={name}
                    prop:required={required}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-checkbox>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the chip</para>
    /// <para>--color - Color of the chip</para>
    /// </remarks>
    static member chip (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-chip
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:mode={mode}
                    prop:outline={outline}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-chip>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-col
                    prop:offset={offset}
                    prop:offsetLg={offsetLg}
                    prop:offsetMd={offsetMd}
                    prop:offsetSm={offsetSm}
                    prop:offsetXl={offsetXl}
                    prop:offsetXs={offsetXs}
                    prop:pull={pull}
                    prop:pullLg={pullLg}
                    prop:pullMd={pullMd}
                    prop:pullSm={pullSm}
                    prop:pullXl={pullXl}
                    prop:pullXs={pullXs}
                    prop:push={push}
                    prop:pushLg={pushLg}
                    prop:pushMd={pushMd}
                    prop:pushSm={pushSm}
                    prop:pushXl={pushXl}
                    prop:pushXs={pushXs}
                    prop:size={size}
                    prop:sizeLg={sizeLg}
                    prop:sizeMd={sizeMd}
                    prop:sizeSm={sizeSm}
                    prop:sizeXl={sizeXl}
                    prop:sizeXs={sizeXs}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-col>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-content
                    prop:color={color}
                    prop:fixedSlotPlacement={fixedSlotPlacement}
                    prop:forceOverscroll={forceOverscroll}
                    prop:fullscreen={fullscreen}
                    prop:scrollEvents={scrollEvents}
                    prop:scrollX={scrollX}
                    prop:scrollY={scrollY}
                    on:ionScroll={onIonScroll}
                    on:ionScrollEnd={onIonScrollEnd}
                    on:ionScrollStart={onIonScrollStart}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-content>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-datetime
                    prop:cancelText={cancelText}
                    prop:clearText={clearText}
                    prop:color={color}
                    prop:dayValues={dayValues}
                    prop:disabled={disabled}
                    prop:doneText={doneText}
                    prop:firstDayOfWeek={firstDayOfWeek}
                    prop:formatOptions={formatOptions}
                    prop:highlightedDates={highlightedDates}
                    prop:hourCycle={hourCycle}
                    prop:hourValues={hourValues}
                    prop:isDateEnabled={isDateEnabled}
                    prop:locale={locale}
                    prop:max={max}
                    prop:min={min}
                    prop:minuteValues={minuteValues}
                    prop:mode={mode}
                    prop:monthValues={monthValues}
                    prop:multiple={multiple}
                    prop:name={name}
                    prop:preferWheel={preferWheel}
                    prop:presentation={presentation}
                    prop:readonly={readonly}
                    prop:showAdjacentDays={showAdjacentDays}
                    prop:showClearButton={showClearButton}
                    prop:showDefaultButtons={showDefaultButtons}
                    prop:showDefaultTimeLabel={showDefaultTimeLabel}
                    prop:showDefaultTitle={showDefaultTitle}
                    prop:size={size}
                    prop:titleSelectedDatesFormatter={titleSelectedDatesFormatter}
                    prop:value={value}
                    prop:yearValues={yearValues}
                    on:ionBlur={onIonBlur}
                    on:ionCancel={onIonCancel}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-datetime>"""
        )

    /// <summary></summary>
    static member datetimeButton (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-datetime-button
                    prop:color={color}
                    prop:datetime={datetime}
                    prop:disabled={disabled}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-datetime-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-fab
                    prop:activated={activated}
                    prop:edge={edge}
                    prop:horizontal={horizontal}
                    prop:vertical={vertical}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-fab>"""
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
            ?color: string,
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
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-fab-button
                    prop:activated={activated}
                    prop:closeIcon={closeIcon}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:href={href}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:show={show}
                    prop:size={size}
                    prop:target={target}
                    prop:translucent={translucent}
                    prop:type={``type``}
                    on:ionBlur={onIonBlur}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-fab-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-fab-list
                    prop:activated={activated}
                    prop:side={side}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-fab-list>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-footer
                    prop:collapse={collapse}
                    prop:mode={mode}
                    prop:translucent={translucent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-footer>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-grid
                    prop:fixed={``fixed``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-grid>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-header
                    prop:collapse={collapse}
                    prop:mode={mode}
                    prop:translucent={translucent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-header>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-img
                    prop:alt={alt}
                    prop:src={src}
                    on:ionError={onIonError}
                    on:ionImgDidLoad={onIonImgDidLoad}
                    on:ionImgWillLoad={onIonImgWillLoad}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-img>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-infinite-scroll
                    prop:disabled={disabled}
                    prop:position={position}
                    prop:threshold={threshold}
                    on:ionInfinite={onIonInfinite}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-infinite-scroll>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-infinite-scroll-content
                    prop:loadingSpinner={loadingSpinner}
                    prop:loadingText={loadingText}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-infinite-scroll-content>"""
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
            ?color: string,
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
            ?``type``: TextFieldType,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-input
                    prop:autocapitalize={autocapitalize}
                    prop:autocomplete={autocomplete}
                    prop:autocorrect={autocorrect}
                    prop:autofocus={autofocus}
                    prop:clearInput={clearInput}
                    prop:clearInputIcon={clearInputIcon}
                    prop:clearOnEdit={clearOnEdit}
                    prop:color={color}
                    prop:counter={counter}
                    prop:counterFormatter={counterFormatter}
                    prop:debounce={debounce}
                    prop:disabled={disabled}
                    prop:enterkeyhint={enterkeyhint}
                    prop:errorText={errorText}
                    prop:fill={fill}
                    prop:helperText={helperText}
                    prop:inputmode={inputmode}
                    prop:label={label}
                    prop:labelPlacement={labelPlacement}
                    prop:max={max}
                    prop:maxlength={maxlength}
                    prop:min={min}
                    prop:minlength={minlength}
                    prop:mode={mode}
                    prop:multiple={multiple}
                    prop:name={name}
                    prop:pattern={pattern}
                    prop:placeholder={placeholder}
                    prop:readonly={readonly}
                    prop:required={required}
                    prop:shape={shape}
                    prop:spellcheck={spellcheck}
                    prop:step={step}
                    prop:type={``type``}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    on:ionInput={onIonInput}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-input>"""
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
            ?color: string,
            ?disabled: bool,
            ?fill: ButtonFill,
            ?inputmode: string,
            ?length: int,
            ?pattern: string,
            ?readonly: bool,
            ?separators: float,
            ?shape: ButtonShape,
            ?size: IonSize,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-input-otp
                    prop:autocapitalize={autocapitalize}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:fill={fill}
                    prop:inputmode={inputmode}
                    prop:length={length}
                    prop:pattern={pattern}
                    prop:readonly={readonly}
                    prop:separators={separators}
                    prop:shape={shape}
                    prop:size={size}
                    prop:type={``type``}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionComplete={onIonComplete}
                    on:ionFocus={onIonFocus}
                    on:ionInput={onIonInput}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-input-otp>"""
        )

    /// <summary></summary>
    static member inputPasswordToggle (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-input-password-toggle
                    prop:color={color}
                    prop:hideIcon={hideIcon}
                    prop:mode={mode}
                    prop:showIcon={showIcon}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-input-password-toggle>"""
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
            ?color: string,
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
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item
                    prop:button={button}
                    prop:color={color}
                    prop:detail={detail}
                    prop:detailIcon={detailIcon}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:href={href}
                    prop:lines={lines}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:target={target}
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item-divider
                    prop:color={color}
                    prop:mode={mode}
                    prop:sticky={sticky}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item-divider>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item-group
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item-group>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the item option</para>
    /// <para>--color - Color of the item option</para>
    /// </remarks>
    static member itemOption (
            ?color: string,
            ?disabled: bool,
            ?download: string,
            ?expandable: bool,
            ?href: string,
            ?mode: IonMode,
            ?rel: string,
            ?target: string,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item-option
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:expandable={expandable}
                    prop:href={href}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:target={target}
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item-option>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item-options
                    prop:side={side}
                    on:ionSwipe={onIonSwipe}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item-options>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-item-sliding
                    prop:disabled={disabled}
                    on:ionDrag={onIonDrag}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-item-sliding>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the label. This property is only available when using `ion-label` inside of an `ion-item`.</para>
    /// </remarks>
    static member label (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-label
                    prop:color={color}
                    prop:mode={mode}
                    prop:position={position}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-label>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-list
                    prop:inset={inset}
                    prop:lines={lines}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-list>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-list-header
                    prop:color={color}
                    prop:lines={lines}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-list-header>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-loading
                    prop:animated={animated}
                    prop:backdropDismiss={backdropDismiss}
                    prop:cssClass={cssClass}
                    prop:duration={duration}
                    prop:enterAnimation={enterAnimation}
                    prop:htmlAttributes={htmlAttributes}
                    prop:isOpen={isOpen}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:message={message}
                    prop:mode={mode}
                    prop:showBackdrop={showBackdrop}
                    prop:spinner={spinner}
                    prop:translucent={translucent}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionLoadingDidDismiss={onIonLoadingDidDismiss}
                    on:ionLoadingDidPresent={onIonLoadingDidPresent}
                    on:ionLoadingWillDismiss={onIonLoadingWillDismiss}
                    on:ionLoadingWillPresent={onIonLoadingWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-loading>"""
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
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-menu
                    prop:contentId={contentId}
                    prop:disabled={disabled}
                    prop:maxEdgeStart={maxEdgeStart}
                    prop:menuId={menuId}
                    prop:side={side}
                    prop:swipeGesture={swipeGesture}
                    prop:type={``type``}
                    on:ionDidClose={onIonDidClose}
                    on:ionDidOpen={onIonDidOpen}
                    on:ionWillClose={onIonWillClose}
                    on:ionWillOpen={onIonWillOpen}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-menu>"""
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
            ?color: string,
            ?disabled: bool,
            ?menu: string,
            ?mode: IonMode,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-menu-button
                    prop:autoHide={autoHide}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:menu={menu}
                    prop:mode={mode}
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-menu-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-menu-toggle
                    prop:autoHide={autoHide}
                    prop:menu={menu}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-menu-toggle>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-modal
                    prop:animated={animated}
                    prop:backdropBreakpoint={backdropBreakpoint}
                    prop:backdropDismiss={backdropDismiss}
                    prop:breakpoints={breakpoints}
                    prop:canDismiss={canDismiss}
                    prop:enterAnimation={enterAnimation}
                    prop:expandToScroll={expandToScroll}
                    prop:focusTrap={focusTrap}
                    prop:handle={handle}
                    prop:handleBehavior={handleBehavior}
                    prop:htmlAttributes={htmlAttributes}
                    prop:initialBreakpoint={initialBreakpoint}
                    prop:isOpen={isOpen}
                    prop:keepContentsMounted={keepContentsMounted}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:mode={mode}
                    prop:presentingElement={presentingElement}
                    prop:showBackdrop={showBackdrop}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionBreakpointDidChange={onIonBreakpointDidChange}
                    on:ionModalDidDismiss={onIonModalDidDismiss}
                    on:ionModalDidPresent={onIonModalDidPresent}
                    on:ionModalWillDismiss={onIonModalWillDismiss}
                    on:ionModalWillPresent={onIonModalWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-modal>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-nav
                    prop:animated={animated}
                    prop:animation={animation}
                    prop:root={root}
                    prop:rootParams={rootParams}
                    prop:swipeGesture={swipeGesture}
                    on:ionNavDidChange={onIonNavDidChange}
                    on:ionNavWillChange={onIonNavWillChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-nav>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-nav-link
                    prop:component={``component``}
                    prop:componentProps={componentProps}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-nav-link>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the note</para>
    /// </remarks>
    static member note (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-note
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-note>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-picker
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-picker>"""
        )

    /// <summary></summary>
    static member pickerColumn (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-picker-column
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:mode={mode}
                    prop:value={value}
                    on:ionChange={onIonChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-picker-column>"""
        )

    /// <summary></summary>
    static member pickerColumnOption (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-picker-column-option
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:value={value}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-picker-column-option>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-picker-legacy
                    prop:animated={animated}
                    prop:backdropDismiss={backdropDismiss}
                    prop:buttons={buttons}
                    prop:columns={columns}
                    prop:cssClass={cssClass}
                    prop:duration={duration}
                    prop:enterAnimation={enterAnimation}
                    prop:htmlAttributes={htmlAttributes}
                    prop:isOpen={isOpen}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:mode={mode}
                    prop:showBackdrop={showBackdrop}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionPickerDidDismiss={onIonPickerDidDismiss}
                    on:ionPickerDidPresent={onIonPickerDidPresent}
                    on:ionPickerWillDismiss={onIonPickerWillDismiss}
                    on:ionPickerWillPresent={onIonPickerWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-picker-legacy>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-popover
                    prop:alignment={alignment}
                    prop:animated={animated}
                    prop:arrow={arrow}
                    prop:backdropDismiss={backdropDismiss}
                    prop:component={``component``}
                    prop:componentProps={componentProps}
                    prop:dismissOnSelect={dismissOnSelect}
                    prop:enterAnimation={enterAnimation}
                    prop:event={event}
                    prop:focusTrap={focusTrap}
                    prop:htmlAttributes={htmlAttributes}
                    prop:isOpen={isOpen}
                    prop:keepContentsMounted={keepContentsMounted}
                    prop:keyboardClose={keyboardClose}
                    prop:leaveAnimation={leaveAnimation}
                    prop:mode={mode}
                    prop:reference={reference}
                    prop:showBackdrop={showBackdrop}
                    prop:side={side}
                    prop:size={size}
                    prop:translucent={translucent}
                    prop:trigger={trigger}
                    prop:triggerAction={triggerAction}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionPopoverDidDismiss={onIonPopoverDidDismiss}
                    on:ionPopoverDidPresent={onIonPopoverDidPresent}
                    on:ionPopoverWillDismiss={onIonPopoverWillDismiss}
                    on:ionPopoverWillPresent={onIonPopoverWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-popover>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the progress track, or the buffer bar if `buffer` is set</para>
    /// <para>--progress-background - Background of the progress bar representing the current value</para>
    /// </remarks>
    static member progressBar (
            ?buffer: float,
            ?color: string,
            ?mode: IonMode,
            ?reversed: bool,
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-progress-bar
                    prop:buffer={buffer}
                    prop:color={color}
                    prop:mode={mode}
                    prop:reversed={reversed}
                    prop:type={``type``}
                    prop:value={value}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-progress-bar>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-radio
                    prop:alignment={alignment}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:justify={justify}
                    prop:labelPlacement={labelPlacement}
                    prop:mode={mode}
                    prop:name={name}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-radio>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-radio-group
                    prop:allowEmptySelection={allowEmptySelection}
                    prop:compareWith={compareWith}
                    prop:errorText={errorText}
                    prop:helperText={helperText}
                    prop:name={name}
                    prop:value={value}
                    on:ionChange={onIonChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-radio-group>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-range
                    prop:activeBarStart={activeBarStart}
                    prop:color={color}
                    prop:debounce={debounce}
                    prop:disabled={disabled}
                    prop:dualKnobs={dualKnobs}
                    prop:label={label}
                    prop:labelPlacement={labelPlacement}
                    prop:max={max}
                    prop:min={min}
                    prop:mode={mode}
                    prop:name={name}
                    prop:pin={pin}
                    prop:pinFormatter={pinFormatter}
                    prop:snaps={snaps}
                    prop:step={step}
                    prop:ticks={ticks}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    on:ionInput={onIonInput}
                    on:ionKnobMoveEnd={onIonKnobMoveEnd}
                    on:ionKnobMoveStart={onIonKnobMoveStart}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-range>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-refresher
                    prop:closeDuration={closeDuration}
                    prop:disabled={disabled}
                    prop:mode={mode}
                    prop:pullFactor={pullFactor}
                    prop:pullMax={pullMax}
                    prop:pullMin={pullMin}
                    prop:snapbackDuration={snapbackDuration}
                    on:ionPull={onIonPull}
                    on:ionRefresh={onIonRefresh}
                    on:ionStart={onIonStart}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-refresher>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-refresher-content
                    prop:pullingIcon={pullingIcon}
                    prop:pullingText={pullingText}
                    prop:refreshingSpinner={refreshingSpinner}
                    prop:refreshingText={refreshingText}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-refresher-content>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-reorder
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-reorder>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-reorder-group
                    prop:disabled={disabled}
                    on:ionItemReorder={onIonItemReorder}
                    on:ionReorderEnd={onIonReorderEnd}
                    on:ionReorderMove={onIonReorderMove}
                    on:ionReorderStart={onIonReorderStart}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-reorder-group>"""
        )

    /// <summary></summary>
    static member rippleEffect (
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-ripple-effect
                    prop:type={``type``}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-ripple-effect>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-route
                    prop:beforeEnter={beforeEnter}
                    prop:beforeLeave={beforeLeave}
                    prop:component={``component``}
                    prop:componentProps={componentProps}
                    prop:url={url}
                    on:ionRouteDataChanged={onIonRouteDataChanged}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-route>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-route-redirect
                    prop:from={from}
                    prop:to={``to``}
                    on:ionRouteRedirectChanged={onIonRouteRedirectChanged}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-route-redirect>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-router
                    prop:root={root}
                    prop:useHash={useHash}
                    on:ionRouteDidChange={onIonRouteDidChange}
                    on:ionRouteWillChange={onIonRouteWillChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-router>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the router link</para>
    /// <para>--color - Text color of the router link</para>
    /// </remarks>
    static member routerLink (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-router-link
                    prop:color={color}
                    prop:href={href}
                    prop:rel={rel}
                    prop:routerAnimation={routerAnimation}
                    prop:routerDirection={routerDirection}
                    prop:target={target}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-router-link>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-router-outlet
                    prop:animated={animated}
                    prop:animation={animation}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-router-outlet>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-row
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-row>"""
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
            ?color: string,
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
            ?``type``: TextFieldType,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-searchbar
                    prop:animated={animated}
                    prop:autocapitalize={autocapitalize}
                    prop:autocomplete={autocomplete}
                    prop:autocorrect={autocorrect}
                    prop:cancelButtonIcon={cancelButtonIcon}
                    prop:cancelButtonText={cancelButtonText}
                    prop:clearIcon={clearIcon}
                    prop:color={color}
                    prop:debounce={debounce}
                    prop:disabled={disabled}
                    prop:enterkeyhint={enterkeyhint}
                    prop:inputmode={inputmode}
                    prop:maxlength={maxlength}
                    prop:minlength={minlength}
                    prop:mode={mode}
                    prop:name={name}
                    prop:placeholder={placeholder}
                    prop:searchIcon={searchIcon}
                    prop:showCancelButton={showCancelButton}
                    prop:showClearButton={showClearButton}
                    prop:spellcheck={spellcheck}
                    prop:type={``type``}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionCancel={onIonCancel}
                    on:ionChange={onIonChange}
                    on:ionClear={onIonClear}
                    on:ionFocus={onIonFocus}
                    on:ionInput={onIonInput}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-searchbar>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the segment button</para>
    /// </remarks>
    static member segment (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-segment
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:mode={mode}
                    prop:scrollable={scrollable}
                    prop:selectOnFocus={selectOnFocus}
                    prop:swipeGesture={swipeGesture}
                    prop:value={value}
                    on:ionChange={onIonChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-segment>"""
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
            ?``type``: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-segment-button
                    prop:contentId={contentId}
                    prop:disabled={disabled}
                    prop:layout={layout}
                    prop:mode={mode}
                    prop:type={``type``}
                    prop:value={value}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-segment-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-segment-content
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-segment-content>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-segment-view
                    prop:disabled={disabled}
                    on:ionSegmentViewScroll={onIonSegmentViewScroll}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-segment-view>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-select
                    prop:cancelText={cancelText}
                    prop:color={color}
                    prop:compareWith={compareWith}
                    prop:disabled={disabled}
                    prop:errorText={errorText}
                    prop:expandedIcon={expandedIcon}
                    prop:fill={fill}
                    prop:helperText={helperText}
                    prop:interface={``interface``}
                    prop:interfaceOptions={interfaceOptions}
                    prop:justify={justify}
                    prop:label={label}
                    prop:labelPlacement={labelPlacement}
                    prop:mode={mode}
                    prop:multiple={multiple}
                    prop:name={name}
                    prop:okText={okText}
                    prop:placeholder={placeholder}
                    prop:required={required}
                    prop:selectedText={selectedText}
                    prop:shape={shape}
                    prop:toggleIcon={toggleIcon}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionCancel={onIonCancel}
                    on:ionChange={onIonChange}
                    on:ionDismiss={onIonDismiss}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-select>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-select-modal
                    prop:header={header}
                    prop:multiple={multiple}
                    prop:options={options}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-select-modal>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-select-option
                    prop:disabled={disabled}
                    prop:value={value}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-select-option>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-skeleton-text
                    prop:animated={animated}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-skeleton-text>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Color of the spinner</para>
    /// </remarks>
    static member spinner (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-spinner
                    prop:color={color}
                    prop:duration={duration}
                    prop:name={name}
                    prop:paused={paused}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-spinner>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-split-pane
                    prop:contentId={contentId}
                    prop:disabled={disabled}
                    prop:when={``when``}
                    on:ionSplitPaneVisible={onIonSplitPaneVisible}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-split-pane>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-tab
                    prop:component={``component``}
                    prop:tab={tab}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-tab>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--background - Background of the tab bar</para>
    /// <para>--border - Border of the tab bar</para>
    /// <para>--color - Color of the tab bar</para>
    /// </remarks>
    static member tabBar (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-tab-bar
                    prop:color={color}
                    prop:mode={mode}
                    prop:selectedTab={selectedTab}
                    prop:translucent={translucent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-tab-bar>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-tab-button
                    prop:disabled={disabled}
                    prop:download={download}
                    prop:href={href}
                    prop:layout={layout}
                    prop:mode={mode}
                    prop:rel={rel}
                    prop:selected={selected}
                    prop:tab={tab}
                    prop:target={target}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-tab-button>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-tabs
                    on:ionTabsDidChange={onIonTabsDidChange}
                    on:ionTabsWillChange={onIonTabsWillChange}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-tabs>"""
        )

    /// <summary></summary>
    static member text (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-text
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-text>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-textarea
                    prop:autoGrow={autoGrow}
                    prop:autocapitalize={autocapitalize}
                    prop:autofocus={autofocus}
                    prop:clearOnEdit={clearOnEdit}
                    prop:color={color}
                    prop:cols={cols}
                    prop:counter={counter}
                    prop:counterFormatter={counterFormatter}
                    prop:debounce={debounce}
                    prop:disabled={disabled}
                    prop:enterkeyhint={enterkeyhint}
                    prop:errorText={errorText}
                    prop:fill={fill}
                    prop:helperText={helperText}
                    prop:inputmode={inputmode}
                    prop:label={label}
                    prop:labelPlacement={labelPlacement}
                    prop:maxlength={maxlength}
                    prop:minlength={minlength}
                    prop:mode={mode}
                    prop:name={name}
                    prop:placeholder={placeholder}
                    prop:readonly={readonly}
                    prop:required={required}
                    prop:rows={rows}
                    prop:shape={shape}
                    prop:spellcheck={spellcheck}
                    prop:value={value}
                    prop:wrap={wrap}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    on:ionInput={onIonInput}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-textarea>"""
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-thumbnail
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-thumbnail>"""
        )

    /// <summary></summary>
    /// <remarks>
    /// CSS Custom Properties:
    /// <para>--color - Text color of the title</para>
    /// </remarks>
    static member title (
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-title
                    prop:color={color}
                    prop:size={size}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-title>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-toast
                    prop:animated={animated}
                    prop:buttons={buttons}
                    prop:color={color}
                    prop:cssClass={cssClass}
                    prop:duration={duration}
                    prop:enterAnimation={enterAnimation}
                    prop:header={header}
                    prop:htmlAttributes={htmlAttributes}
                    prop:icon={icon}
                    prop:isOpen={isOpen}
                    prop:keyboardClose={keyboardClose}
                    prop:layout={layout}
                    prop:leaveAnimation={leaveAnimation}
                    prop:message={message}
                    prop:mode={mode}
                    prop:position={position}
                    prop:positionAnchor={positionAnchor}
                    prop:swipeGesture={swipeGesture}
                    prop:translucent={translucent}
                    prop:trigger={trigger}
                    on:didDismiss={onDidDismiss}
                    on:didPresent={onDidPresent}
                    on:ionToastDidDismiss={onIonToastDidDismiss}
                    on:ionToastDidPresent={onIonToastDidPresent}
                    on:ionToastWillDismiss={onIonToastWillDismiss}
                    on:ionToastWillPresent={onIonToastWillPresent}
                    on:willDismiss={onWillDismiss}
                    on:willPresent={onWillPresent}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-toast>"""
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
            ?``checked``: bool,
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-toggle
                    prop:alignment={alignment}
                    prop:checked={``checked``}
                    prop:color={color}
                    prop:disabled={disabled}
                    prop:enableOnOffLabels={enableOnOffLabels}
                    prop:errorText={errorText}
                    prop:helperText={helperText}
                    prop:justify={justify}
                    prop:labelPlacement={labelPlacement}
                    prop:mode={mode}
                    prop:name={name}
                    prop:required={required}
                    prop:value={value}
                    on:ionBlur={onIonBlur}
                    on:ionChange={onIonChange}
                    on:ionFocus={onIonFocus}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-toggle>"""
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
            ?color: string,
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
        ElementBuilder(fun children ->
            let c = frag children
            JSX.html $"""<ion-toolbar
                    prop:color={color}
                    prop:mode={mode}
                    onClick={onClick}
                    onDblClick={onDblClick}
                    onMouseDown={onMouseDown}
                    onMouseUp={onMouseUp}
                    onMouseEnter={onMouseEnter}
                    onMouseLeave={onMouseLeave}
                    onMouseMove={onMouseMove}
                    onMouseOver={onMouseOver}
                    onMouseOut={onMouseOut}
                    onContextMenu={onContextMenu}
                    onKeyDown={onKeyDown}
                    onKeyUp={onKeyUp}
                    onKeyPress={onKeyPress}
                    onFocus={onFocus}
                    onBlur={onBlur}
                    onInput={onInput}
                    onChange={onChange}
                    onSubmit={onSubmit}
                    onScroll={onScroll}
                    onWheel={onWheel}
                    onTouchStart={onTouchStart}
                    onTouchMove={onTouchMove}
                    onTouchEnd={onTouchEnd}
                    onTouchCancel={onTouchCancel}
                    onPointerDown={onPointerDown}
                    onPointerUp={onPointerUp}
                    onPointerMove={onPointerMove}
                    onPointerEnter={onPointerEnter}
                    onPointerLeave={onPointerLeave}
                    onPointerCancel={onPointerCancel}
                    class={class'}
                    style={style}
                    slot={slot}
                    id={id}
                    ref={ref'}
                >{c}</ion-toolbar>"""
        )

