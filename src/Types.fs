/// Type definitions and enums for TakinProfit.Fable.Solid.Ionic
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core

// ============================================================================
// CORE ENUMS
// ============================================================================

/// Ionic color palette
[<StringEnum>]
type IonColor =
    | Primary
    | Secondary
    | Tertiary
    | Success
    | Warning
    | Danger
    | Light
    | Medium
    | Dark

/// Platform mode
[<StringEnum>]
type IonMode =
    | [<CompiledName("ios")>] Ios
    | [<CompiledName("md")>] Md

/// Button/Input fill style
[<StringEnum>]
type IonFill =
    | Clear
    | Outline
    | Solid
    | Default

/// Component size
[<StringEnum>]
type IonSize =
    | Small
    | Default
    | Large

/// Slot positions
[<StringEnum>]
type IonSlot =
    | Start
    | End
    | Primary
    | Secondary
    | [<CompiledName("icon-only")>] IconOnly

/// Label placement for form components
[<StringEnum>]
type LabelPlacement =
    | Fixed
    | Floating
    | Stacked
    | Start
    | End

/// Input types
[<StringEnum>]
type InputType =
    | Text
    | Password
    | Email
    | Number
    | Search
    | Tel
    | Url
    | Date
    | Time
    | [<CompiledName("datetime-local")>] DatetimeLocal

/// Spinner variants
[<StringEnum>]
type SpinnerName =
    | Bubbles
    | Circles
    | Circular
    | Crescent
    | Dots
    | Lines
    | [<CompiledName("lines-small")>] LinesSmall
    | [<CompiledName("lines-sharp")>] LinesSharp
    | [<CompiledName("lines-sharp-small")>] LinesSharpSmall

/// Button expand options
[<StringEnum>]
type ButtonExpand =
    | Block
    | Full

/// Button shape
[<StringEnum>]
type ButtonShape = | Round

/// Router navigation direction (for transitions)
[<StringEnum>]
type RouterDirection =
    | Forward
    | Back
    | Root

/// Toast position
[<StringEnum>]
type ToastPosition =
    | Top
    | Bottom
    | Middle

/// Vertical position for FAB components
[<StringEnum>]
type VerticalPosition =
    | Top
    | Bottom
    | Center

/// Horizontal position for FAB components
[<StringEnum>]
type HorizontalPosition =
    | Start
    | End
    | Center

/// Modal handle behavior
[<StringEnum>]
type HandleBehavior =
    | [<CompiledName("none")>] NoBehavior
    | Cycle

/// Select interface type
[<StringEnum>]
type SelectInterface =
    | Alert
    | [<CompiledName("action-sheet")>] ActionSheet
    | Popover
    | Modal

/// Alert/Action Sheet button role
[<StringEnum>]
type AlertButtonRole =
    | Cancel
    | Destructive
    | Selected

/// Toggle/Checkbox justification
[<StringEnum>]
type Justification =
    | Start
    | End
    | [<CompiledName("space-between")>] SpaceBetween

/// Animation direction
[<StringEnum>]
type AnimationDirection =
    | Normal
    | Reverse
    | Alternate
    | [<CompiledName("alternate-reverse")>] AlternateReverse

/// Text alignment
[<StringEnum>]
type TextAlign =
    | Start
    | End
    | Left
    | Right
    | Center
    | Justify

/// List lines style
[<StringEnum>]
type ListLines =
    | Full
    | Inset
    | [<CompiledName("none")>] NoLines

/// Item lines style
[<StringEnum>]
type ItemLines =
    | Full
    | Inset
    | [<CompiledName("none")>] NoLines

/// Segment button layout
[<StringEnum>]
type SegmentButtonLayout =
    | [<CompiledName("icon-top")>] IconTop
    | [<CompiledName("icon-start")>] IconStart
    | [<CompiledName("icon-end")>] IconEnd
    | [<CompiledName("icon-bottom")>] IconBottom
    | [<CompiledName("icon-hide")>] IconHide
    | [<CompiledName("label-hide")>] LabelHide

/// Popover size
[<StringEnum>]
type PopoverSize =
    | Auto
    | Cover

/// Searchbar type
[<StringEnum>]
type SearchbarType =
    | Text
    | Email
    | Number
    | Password
    | Search
    | Tel
    | Url

/// Content scroll events detail
[<StringEnum>]
type ScrollDetail =
    | [<CompiledName("scroll-start")>] ScrollStart
    | [<CompiledName("scroll-end")>] ScrollEnd

// ============================================================================
// ERASED UNION TYPES
// ============================================================================
// Type aliases for properties that accept multiple types.
// Use with Fable's U2/U3 erased unions and the !^ operator.
// Example: Ion.modal (cssClass = !^"my-class") or Ion.modal (cssClass = !^[|"a"; "b"|])

/// CSS class value that can be a single string or an array of strings
type CssClassValue = U2<string, string array>

/// Element reference that can be a CSS selector string or an HTMLElement
type ElementReference = U2<string, Browser.Types.HTMLElement>

/// Callback function for canDismiss prop on overlays
/// Returns Promise<bool> indicating whether dismiss should proceed
type CanDismissCallback = obj option -> string option -> JS.Promise<bool>

/// Value type for canDismiss that accepts either a boolean or a callback
type CanDismissValue = U2<bool, CanDismissCallback>

/// Range value with lower and upper bounds
type RangeValue = {| lower: float; upper: float |}

/// Range knob value that can be a single number or a range with bounds
type RangeKnobValue = U2<float, RangeValue>

/// Value that can be a string or null/undefined
type NullableString = string option

/// Datetime value that can be a string or an array of strings
type DatetimeValue = U2<string, string array>

/// Button type that can be a string or an array of buttons
type ButtonsValue<'T> = U2<'T array, 'T array array>

// ============================================================================
// CONFIGURATION TYPES
// ============================================================================

/// Log levels for Ionic logging configuration
[<StringEnum>]
type LogLevel =
    | [<CompiledName("OFF")>] Off
    | [<CompiledName("ERROR")>] Error
    | [<CompiledName("WARN")>] Warn

/// Tab button layout options
[<StringEnum>]
type TabButtonLayout =
    | [<CompiledName("icon-top")>] IconTop
    | [<CompiledName("icon-start")>] IconStart
    | [<CompiledName("icon-end")>] IconEnd
    | [<CompiledName("icon-bottom")>] IconBottom
    | [<CompiledName("icon-hide")>] IconHide
    | [<CompiledName("label-hide")>] LabelHide

/// Menu types
[<StringEnum>]
type MenuType =
    | Overlay
    | Reveal
    | Push

/// Swipe gesture directions
[<StringEnum>]
type SwipeGestureDirection = | Vertical

// ============================================================================
// INPUT TYPES
// ============================================================================

/// Text field input types (comprehensive list from Ionic)
[<StringEnum>]
type TextFieldType =
    | Date
    | Email
    | Number
    | Password
    | Search
    | Tel
    | Text
    | Url
    | Time
    | Week
    | Month
    | [<CompiledName("datetime-local")>] DatetimeLocal

/// Autocomplete attribute values
[<StringEnum>]
type AutocompleteType =
    | On
    | Off
    | Name
    | [<CompiledName("honorific-prefix")>] HonorificPrefix
    | [<CompiledName("given-name")>] GivenName
    | [<CompiledName("additional-name")>] AdditionalName
    | [<CompiledName("family-name")>] FamilyName
    | [<CompiledName("honorific-suffix")>] HonorificSuffix
    | Nickname
    | Email
    | Username
    | [<CompiledName("new-password")>] NewPassword
    | [<CompiledName("current-password")>] CurrentPassword
    | [<CompiledName("one-time-code")>] OneTimeCode
    | [<CompiledName("organization-title")>] OrganizationTitle
    | Organization
    | [<CompiledName("street-address")>] StreetAddress
    | [<CompiledName("address-line1")>] AddressLine1
    | [<CompiledName("address-line2")>] AddressLine2
    | [<CompiledName("address-line3")>] AddressLine3
    | Country
    | [<CompiledName("country-name")>] CountryName
    | [<CompiledName("postal-code")>] PostalCode
    | [<CompiledName("cc-name")>] CcName
    | [<CompiledName("cc-number")>] CcNumber
    | [<CompiledName("cc-exp")>] CcExp
    | [<CompiledName("cc-exp-month")>] CcExpMonth
    | [<CompiledName("cc-exp-year")>] CcExpYear
    | [<CompiledName("cc-csc")>] CcCsc
    | [<CompiledName("cc-type")>] CcType
    | Tel
    | [<CompiledName("tel-country-code")>] TelCountryCode
    | [<CompiledName("tel-national")>] TelNational
    | [<CompiledName("tel-area-code")>] TelAreaCode
    | [<CompiledName("tel-local")>] TelLocal
    | Url
    | Photo
    | Bday
    | Sex

// ============================================================================
// TOAST TYPES
// ============================================================================

/// Toast layout options
[<StringEnum>]
type ToastLayout =
    | Baseline
    | Stacked

/// Toast swipe gesture directions
[<StringEnum>]
type ToastSwipeGestureDirection = | Vertical

// ============================================================================
// POPOVER TYPES
// ============================================================================

/// Popover trigger actions
[<StringEnum>]
type TriggerAction =
    | Click
    | Hover
    | [<CompiledName("context-menu")>] ContextMenu

/// Popover position reference
[<StringEnum>]
type PositionReference =
    | Trigger
    | Event

/// Popover/tooltip position side
[<StringEnum>]
type PositionSide =
    | Top
    | Right
    | Bottom
    | Left
    | Start
    | End

/// Popover/tooltip position alignment
[<StringEnum>]
type PositionAlign =
    | Start
    | Center
    | End

// ============================================================================
// MODAL TYPES
// ============================================================================

/// Modal handle behavior
[<StringEnum>]
type ModalHandleBehavior =
    | [<CompiledName("none")>] NoBehavior
    | Cycle

// ============================================================================
// NAVIGATION TYPES
// ============================================================================

/// Navigation direction
[<StringEnum>]
type NavDirection =
    | Back
    | Forward
    | Root

// ============================================================================
// BUTTON TYPES
// ============================================================================

/// Button fill styles
[<StringEnum>]
type ButtonFill =
    | Clear
    | Outline
    | Solid
    | Default

// ============================================================================
// DATETIME TYPES
// ============================================================================

/// Datetime presentation modes
[<StringEnum>]
type DatetimePresentation =
    | Date
    | Time
    | [<CompiledName("date-time")>] DateTime
    | [<CompiledName("time-date")>] TimeDate
    | Month
    | Year
    | [<CompiledName("month-year")>] MonthYear

// ============================================================================
// ACTION SHEET TYPES
// ============================================================================

/// Action sheet button roles
[<StringEnum>]
type ActionSheetButtonRole =
    | Cancel
    | Destructive
    | Selected

// ============================================================================
// BUILDER STATE
// ============================================================================

/// Accumulated builder state for computation expressions
type BuilderState =
    { Attrs: ResizeArray<string * obj>
      Children: ResizeArray<obj> }

module BuilderState =
    /// Create empty builder state
    let empty () =
        { Attrs = ResizeArray()
          Children = ResizeArray() }

    /// Add an attribute to the state
    let addAttr (key: string) (value: obj) (state: BuilderState) =
        state.Attrs.Add(key, value)
        state

    /// Add a child to the state
    let addChild (child: obj) (state: BuilderState) =
        state.Children.Add(child)
        state

    /// Combine two states
    let combine (state1: BuilderState) (state2: BuilderState) =
        for attr in state1.Attrs do
            state2.Attrs.Add(attr)

        for child in state1.Children do
            state2.Children.Add(child)

        state2

// ============================================================================
// EVENT DETAIL TYPES (from @ionic/core)
// ============================================================================

/// Custom event wrapper for typed event details
type CustomEvent<'T> =
    abstract detail: 'T
    abstract target: Browser.Types.EventTarget

/// Overlay event detail (for modals, alerts, toasts, etc.)
type OverlayEventDetail<'T> =
    { data: 'T option; role: string option }

/// Modal breakpoint change event detail
type ModalBreakpointChangeEventDetail = { breakpoint: float }

/// Checkbox change event detail
type CheckboxChangeEventDetail =
    { value: string option
      ``checked``: bool }

/// Input change event detail
type InputChangeEventDetail = { value: string option }

/// Input input event detail
type InputInputEventDetail =
    { value: string option
      event: Browser.Types.Event option }

/// Toggle change event detail
type ToggleChangeEventDetail =
    { value: string option
      ``checked``: bool }

/// Radio group change event detail
type RadioGroupChangeEventDetail = { value: obj option }

/// Range change event detail
type RangeChangeEventDetail = { value: float }

/// Range knob move start event detail
type RangeKnobMoveStartEventDetail = { value: float }

/// Range knob move end event detail
type RangeKnobMoveEndEventDetail = { value: float }

/// Searchbar change event detail
type SearchbarChangeEventDetail = { value: string option }

/// Searchbar input event detail
type SearchbarInputEventDetail = { value: string option }

/// Segment change event detail
type SegmentChangeEventDetail = { value: string option }

/// Select change event detail
type SelectChangeEventDetail<'T> = { value: 'T option }

/// Textarea change event detail
type TextareaChangeEventDetail = { value: string option }

/// Textarea input event detail
type TextareaInputEventDetail = { value: string option }

/// Datetime change event detail
type DatetimeChangeEventDetail = { value: string option }

/// Accordion group change event detail
type AccordionGroupChangeEventDetail = { value: string option }

/// Refresher event detail
type RefresherEventDetail = { complete: unit -> unit }

/// Item reorder event detail
type ItemReorderEventDetail =
    { from: int
      ``to``: int
      complete: obj array -> obj array }

/// Scroll event detail (for content scroll events)
type ScrollEventDetail =
    { scrollTop: float
      scrollLeft: float
      scrollHeight: float
      scrollWidth: float
      isScrolling: bool }

/// Breadcrumb collapsed click event detail
type BreadcrumbCollapsedClickEventDetail = { collapsedBreadcrumbs: obj array }

/// Tab bar changed event detail
type TabBarChangedEventDetail = { tab: string }

/// Tab button click event detail
type TabButtonClickEventDetail = { tab: string; selected: bool }

/// Menu change event detail
type MenuChangeEventDetail = { ``open``: bool }

/// Picker change event detail
type PickerChangeEventDetail = { useInputMode: bool }

/// Picker column change event detail
type PickerColumnChangeEventDetail = { value: obj }

/// Router event detail
type RouterEventDetail =
    { from: string option
      redirectedFrom: string option
      ``to``: string }

/// Segment view scroll event
type SegmentViewScrollEvent = { scrollRatio: float }

/// Input OTP change event detail
type InputOtpChangeEventDetail = { value: string }

/// Input OTP complete event detail
type InputOtpCompleteEventDetail = { value: string }

/// Input OTP input event detail
type InputOtpInputEventDetail =
    { value: string
      event: Browser.Types.Event option }

/// Reorder move event detail
type ReorderMoveEventDetail = { from: int; ``to``: int }

/// Reorder end event detail
type ReorderEndEventDetail = { from: int; ``to``: int }

// ============================================================================
// LEGACY EVENT TYPES (keep for backwards compatibility)
// ============================================================================

/// Ionic lifecycle event detail
type IonLifecycleEventDetail = { direction: string option }

/// Ionic change event detail (for inputs, selects, etc.)
type IonChangeEventDetail<'T> = { value: 'T; isChecked: bool option }

/// Ionic dismiss event detail (for overlays)
type IonDismissEventDetail<'T> =
    { data: 'T option; role: string option }

/// Ionic scroll event detail
type IonScrollEventDetail =
    { scrollTop: float
      scrollLeft: float
      scrollHeight: float
      scrollWidth: float
      currentY: float
      currentX: float
      velocityY: float
      velocityX: float
      directionY: string
      directionX: string }

/// Ionic gesture event detail
type IonGestureDetail =
    { deltaX: float
      deltaY: float
      velocityX: float
      velocityY: float }

// ============================================================================
// IONIC CONFIGURATION
// ============================================================================

/// Focus manager priority for accessibility
[<StringEnum>]
type FocusManagerPriority =
    | Content
    | Heading
    | Banner

/// Ionic global configuration options
/// Used with setupIonicSolid to configure the Ionic framework
[<AllowNullLiteral>]
type IonicConfig =
    /// When false, disables all animation and transition across the app
    abstract animated: bool option with get, set
    /// When false, disables all material-design ripple-effects. Defaults to true
    abstract rippleEffect: bool option with get, set
    /// The mode determines which platform styles to use for the whole application
    abstract mode: IonMode option with get, set
    /// Whether to respond to hardware back button on Android. Defaults to true on mobile
    abstract hardwareBackButton: bool option with get, set
    /// Whether clicking the top status bar should scroll to top. Defaults to true on mobile
    abstract statusTap: bool option with get, set
    /// Overrides the default icon in all ion-back-button components
    abstract backButtonIcon: string option with get, set
    /// Overrides the default text in all ion-back-button components
    abstract backButtonText: string option with get, set
    /// Overrides the default defaultHref in all ion-back-button components
    abstract backButtonDefaultHref: string option with get, set
    /// Overrides the default icon in all ion-menu-button components
    abstract menuIcon: string option with get, set
    /// Overrides the default menu type for all ion-menu components
    abstract menuType: MenuType option with get, set
    /// Overrides the default spinner in all ion-spinner components
    abstract spinner: SpinnerName option with get, set
    /// Overrides the default enableOnOffLabels in all ion-toggle components
    abstract toggleOnOffLabels: bool option with get, set
    /// Overrides the default spinner for all ion-loading overlays
    abstract loadingSpinner: SpinnerName option with get, set
    /// Overrides the default icon in all ion-refresh-content components
    abstract refreshingIcon: string option with get, set
    /// Overrides the default spinner type in all ion-refresh-content components
    abstract refreshingSpinner: SpinnerName option with get, set
    /// Overrides the default spinner type in all ion-infinite-scroll-content components
    abstract infiniteLoadingSpinner: SpinnerName option with get, set
    /// Global switch that enables/disables swipe-to-go-back gesture across all ion-nav
    abstract swipeBackEnabled: bool option with get, set
    /// Overrides the default layout of all ion-bar-button
    abstract tabButtonLayout: TabButtonLayout option with get, set
    /// Overrides the default duration for all ion-toast components
    abstract toastDuration: float option with get, set
    /// If true, Ionic will enable a basic DOM sanitizer on component properties
    abstract sanitizerEnabled: bool option with get, set
    /// If true, innerHTML usage will be enabled in Ionic components
    abstract innerHTMLTemplatesEnabled: bool option with get, set
    /// If true, the CloseWatcher API will be used for Escape and hardware back button
    abstract experimentalCloseWatcher: bool option with get, set
    /// Configures the logging level for Ionic Framework
    abstract logLevel: LogLevel option with get, set
    /// Keyboard height configuration
    abstract keyboardHeight: float option with get, set
    /// Enable input shims
    abstract inputShims: bool option with get, set
    /// Enable scroll padding
    abstract scrollPadding: bool option with get, set
    /// Enable input blurring
    abstract inputBlurring: bool option with get, set
    /// Enable scroll assist
    abstract scrollAssist: bool option with get, set
    /// Hide caret on scroll
    abstract hideCaretOnScroll: bool option with get, set
    /// Persist configuration
    abstract persistConfig: bool option with get, set
    /// Focus manager priority for accessibility (experimental)
    abstract focusManagerPriority: FocusManagerPriority array option with get, set
    // Animation builders - typed as obj since they're complex function types
    /// Custom animation for all ion-nav and ion-router-outlet
    abstract navAnimation: obj option with get, set
    /// Custom enter animation for all ion-action-sheet
    abstract actionSheetEnter: obj option with get, set
    /// Custom enter animation for all ion-alert
    abstract alertEnter: obj option with get, set
    /// Custom enter animation for all ion-loading
    abstract loadingEnter: obj option with get, set
    /// Custom enter animation for all ion-modal
    abstract modalEnter: obj option with get, set
    /// Custom enter animation for all ion-popover
    abstract popoverEnter: obj option with get, set
    /// Custom enter animation for all ion-toast
    abstract toastEnter: obj option with get, set
    /// Custom enter animation for all ion-picker-legacy
    abstract pickerEnter: obj option with get, set
    /// Custom leave animation for all ion-action-sheet
    abstract actionSheetLeave: obj option with get, set
    /// Custom leave animation for all ion-alert
    abstract alertLeave: obj option with get, set
    /// Custom leave animation for all ion-loading
    abstract loadingLeave: obj option with get, set
    /// Custom leave animation for all ion-modal
    abstract modalLeave: obj option with get, set
    /// Custom leave animation for all ion-popover
    abstract popoverLeave: obj option with get, set
    /// Custom leave animation for all ion-toast
    abstract toastLeave: obj option with get, set
    /// Custom leave animation for all ion-picker-legacy
    abstract pickerLeave: obj option with get, set

// ============================================================================
// Overlay Element Interfaces
// ============================================================================
// These interfaces provide typed access to overlay component methods via refs.
// Usage:
//   let modalRef = ref Unchecked.defaultof<IonModalElement>
//   Ion.modal (ref' = (fun el -> modalRef.Value <- unbox el)) { ... }
//   modalRef.Value.present() |> Promise.start

/// Base interface for all overlay elements
[<AllowNullLiteral>]
type IonOverlayElement =
    inherit Browser.Types.HTMLElement
    /// The index of the overlay in the overlay stack
    abstract overlayIndex: int with get
    /// Whether the overlay is currently presented
    abstract presented: bool with get
    /// Whether to dismiss when backdrop is clicked
    abstract backdropDismiss: bool option with get, set
    /// Present the overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>

/// IonModal element interface for typed ref access
[<AllowNullLiteral>]
type IonModalElement =
    inherit IonOverlayElement
    /// Present the modal overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the modal overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the modal did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the modal will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Move a sheet style modal to a specific breakpoint
    abstract setCurrentBreakpoint: breakpoint: float -> JS.Promise<unit>
    /// Returns the current breakpoint of a sheet style modal
    abstract getCurrentBreakpoint: unit -> JS.Promise<float option>

/// IonAlert element interface for typed ref access
[<AllowNullLiteral>]
type IonAlertElement =
    inherit IonOverlayElement
    /// Present the alert overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the alert overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the alert did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the alert will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

/// IonActionSheet element interface for typed ref access
[<AllowNullLiteral>]
type IonActionSheetElement =
    inherit IonOverlayElement
    /// Present the action sheet overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the action sheet overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the action sheet did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the action sheet will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

/// IonLoading element interface for typed ref access
[<AllowNullLiteral>]
type IonLoadingElement =
    inherit IonOverlayElement
    /// Present the loading overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the loading overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the loading did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the loading will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

/// IonToast element interface for typed ref access
[<AllowNullLiteral>]
type IonToastElement =
    inherit IonOverlayElement
    /// Present the toast overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the toast overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the toast did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the toast will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

/// IonPopover element interface for typed ref access
[<AllowNullLiteral>]
type IonPopoverElement =
    inherit IonOverlayElement
    /// Present the popover overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the popover overlay (with optional dismissParentPopover flag)
    abstract dismiss: ?data: obj * ?role: string * ?dismissParentPopover: bool -> JS.Promise<bool>
    /// Returns a promise that resolves when the popover did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the popover will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>

/// IonPickerLegacy element interface for typed ref access
[<AllowNullLiteral>]
type IonPickerLegacyElement =
    inherit IonOverlayElement
    /// Present the picker overlay
    abstract present: unit -> JS.Promise<unit>
    /// Dismiss the picker overlay
    abstract dismiss: ?data: obj * ?role: string -> JS.Promise<bool>
    /// Returns a promise that resolves when the picker did dismiss
    abstract onDidDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Returns a promise that resolves when the picker will dismiss
    abstract onWillDismiss: unit -> JS.Promise<OverlayEventDetail<obj>>
    /// Get the column that matches the specified name
    abstract getColumn: name: string -> JS.Promise<obj option>
