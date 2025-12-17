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

/// Modal handle behavior
[<StringEnum>]
type HandleBehavior =
    | None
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
    | None

/// Item lines style
[<StringEnum>]
type ItemLines =
    | Full
    | Inset
    | None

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
