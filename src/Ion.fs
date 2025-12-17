/// Main Ion module - aggregates all component builders
/// Auto-generated API exposing 97 type-safe Ionic component builders
namespace TakinProfit.Fable.Solid.Ionic

open TakinProfit.Fable.Solid.Ionic.Components

/// Main Ion module exposing all component builders
/// Use Ion.componentName { ... } syntax for declarative component creation
[<RequireQualifiedAccess>]
module Ion =
    // ========================================================================
    // App & Content
    // ========================================================================

    /// ion-app: The root component for an Ionic application
    let app = IonAppBuilder()

    /// ion-content: A scrollable content area with methods for scrolling
    let content = IonContentBuilder()

    // ========================================================================
    // Navigation & Header
    // ========================================================================

    /// ion-header: Container for toolbars at the top of the page
    let header = IonHeaderBuilder()

    /// ion-footer: Container for toolbars at the bottom of the page
    let footer = IonFooterBuilder()

    /// ion-toolbar: Container for buttons, title, and search
    let toolbar = IonToolbarBuilder()

    /// ion-title: Text component for the toolbar
    let title = IonTitleBuilder()

    /// ion-buttons: Container for toolbar buttons with proper alignment
    let buttons = IonButtonsBuilder()

    /// ion-back-button: Navigation back button
    let backButton = IonBackButtonBuilder()

    /// ion-menu-button: Button to toggle the side menu
    let menuButton = IonMenuButtonBuilder()

    // ========================================================================
    // Buttons & Interactions
    // ========================================================================

    /// ion-button: Clickable button element
    let button = IonButtonBuilder()

    /// ion-fab: Floating Action Button container
    let fab = IonFabBuilder()

    /// ion-fab-button: The actual floating action button
    let fabButton = IonFabButtonBuilder()

    /// ion-fab-list: List of fab buttons that appear on hover
    let fabList = IonFabListBuilder()

    /// ion-ripple-effect: Material design ripple effect
    let rippleEffect = IonRippleEffectBuilder()

    // ========================================================================
    // Cards
    // ========================================================================

    /// ion-card: Content container with shadow and rounded corners
    let card = IonCardBuilder()

    /// ion-card-content: Content area inside a card
    let cardContent = IonCardContentBuilder()

    /// ion-card-header: Header section of a card
    let cardHeader = IonCardHeaderBuilder()

    /// ion-card-subtitle: Subtitle text in card header
    let cardSubtitle = IonCardSubtitleBuilder()

    /// ion-card-title: Title text in card header
    let cardTitle = IonCardTitleBuilder()

    // ========================================================================
    // Lists & Items
    // ========================================================================

    /// ion-list: Container for list items
    let list = IonListBuilder()

    /// ion-list-header: Header text for a list
    let listHeader = IonListHeaderBuilder()

    /// ion-item: Multi-purpose container for list content
    let item = IonItemBuilder()

    /// ion-item-divider: Visual separator between list items
    let itemDivider = IonItemDividerBuilder()

    /// ion-item-group: Group of related list items
    let itemGroup = IonItemGroupBuilder()

    /// ion-item-sliding: Swipeable list item with options
    let itemSliding = IonItemSlidingBuilder()

    /// ion-item-options: Container for sliding item buttons
    let itemOptions = IonItemOptionsBuilder()

    /// ion-item-option: Button shown when sliding an item
    let itemOption = IonItemOptionBuilder()

    /// ion-label: Text label for items
    let label = IonLabelBuilder()

    /// ion-note: Subtle text annotation
    let note = IonNoteBuilder()

    // ========================================================================
    // Form Controls
    // ========================================================================

    /// ion-input: Text input field
    let input = IonInputBuilder()

    /// ion-input-otp: One-time password input
    let inputOtp = IonInputOtpBuilder()

    /// ion-input-password-toggle: Toggle visibility of password input
    let inputPasswordToggle = IonInputPasswordToggleBuilder()

    /// ion-textarea: Multi-line text input
    let textarea = IonTextareaBuilder()

    /// ion-searchbar: Search input with clear and cancel buttons
    let searchbar = IonSearchbarBuilder()

    /// ion-select: Dropdown select with multiple interface options
    let select = IonSelectBuilder()

    /// ion-select-modal: Modal used by ion-select for interface="action-sheet"
    let selectModal = IonSelectModalBuilder()

    /// ion-select-option: Option item within a select
    let selectOption = IonSelectOptionBuilder()

    /// ion-checkbox: Checkbox input
    let checkbox = IonCheckboxBuilder()

    /// ion-toggle: On/off toggle switch
    let toggle = IonToggleBuilder()

    /// ion-radio: Radio button input
    let radio = IonRadioBuilder()

    /// ion-radio-group: Group of mutually exclusive radio buttons
    let radioGroup = IonRadioGroupBuilder()

    /// ion-range: Slider for selecting a value within a range
    let range = IonRangeBuilder()

    /// ion-datetime: Date and time picker
    let datetime = IonDatetimeBuilder()

    /// ion-datetime-button: Button to trigger datetime picker
    let datetimeButton = IonDatetimeButtonBuilder()

    // ========================================================================
    // Overlays
    // ========================================================================

    /// ion-modal: Full-screen or sheet modal dialog
    let modal = IonModalBuilder()

    /// ion-alert: Alert dialog with buttons
    let alert = IonAlertBuilder()

    /// ion-toast: Brief notification message
    let toast = IonToastBuilder()

    /// ion-popover: Floating content anchored to an element
    let popover = IonPopoverBuilder()

    /// ion-action-sheet: Bottom sheet with action buttons
    let actionSheet = IonActionSheetBuilder()

    /// ion-loading: Loading indicator overlay
    let loading = IonLoadingBuilder()

    /// ion-backdrop: Background overlay for modals
    let backdrop = IonBackdropBuilder()

    // ========================================================================
    // Picker
    // ========================================================================

    /// ion-picker: Wheel-based selection component
    let picker = IonPickerBuilder()

    /// ion-picker-column: Column in a picker
    let pickerColumn = IonPickerColumnBuilder()

    /// ion-picker-column-option: Option in a picker column
    let pickerColumnOption = IonPickerColumnOptionBuilder()

    /// ion-picker-legacy: Legacy picker component (deprecated)
    let pickerLegacy = IonPickerLegacyBuilder()

    // ========================================================================
    // Progress & Loading
    // ========================================================================

    /// ion-progress-bar: Horizontal progress indicator
    let progressBar = IonProgressBarBuilder()

    /// ion-spinner: Animated loading spinner
    let spinner = IonSpinnerBuilder()

    /// ion-skeleton-text: Placeholder loading animation
    let skeletonText = IonSkeletonTextBuilder()

    // ========================================================================
    // Media & Display
    // ========================================================================

    /// ion-text: Styled text wrapper with color
    let text = IonTextBuilder()

    /// ion-badge: Small badge for notifications/counts
    let badge = IonBadgeBuilder()

    /// ion-chip: Compact element for tags/filters
    let chip = IonChipBuilder()

    /// ion-icon: Icon from Ionicons library
    let icon = IonIconBuilder()

    /// ion-img: Lazy-loading image component
    let img = IonImgBuilder()

    /// ion-avatar: Circular image container
    let avatar = IonAvatarBuilder()

    /// ion-thumbnail: Rectangular image container
    let thumbnail = IonThumbnailBuilder()

    // ========================================================================
    // Layout & Grid
    // ========================================================================

    /// ion-grid: Responsive grid layout container
    let grid = IonGridBuilder()

    /// ion-row: Horizontal row in grid
    let row = IonRowBuilder()

    /// ion-col: Column in grid row with responsive sizing
    let col = IonColBuilder()

    /// ion-split-pane: Two-column layout for larger screens
    let splitPane = IonSplitPaneBuilder()

    // ========================================================================
    // Accordion
    // ========================================================================

    /// ion-accordion: Expandable/collapsible content section
    let accordion = IonAccordionBuilder()

    /// ion-accordion-group: Container for multiple accordions
    let accordionGroup = IonAccordionGroupBuilder()

    // ========================================================================
    // Breadcrumbs
    // ========================================================================

    /// ion-breadcrumb: Single breadcrumb item
    let breadcrumb = IonBreadcrumbBuilder()

    /// ion-breadcrumbs: Navigation breadcrumb trail
    let breadcrumbs = IonBreadcrumbsBuilder()

    // ========================================================================
    // Segments
    // ========================================================================

    /// ion-segment: Tab-like segmented control
    let segment = IonSegmentBuilder()

    /// ion-segment-button: Button within a segment
    let segmentButton = IonSegmentButtonBuilder()

    /// ion-segment-content: Content area for segment
    let segmentContent = IonSegmentContentBuilder()

    /// ion-segment-view: Container for segment content
    let segmentView = IonSegmentViewBuilder()

    // ========================================================================
    // Tabs
    // ========================================================================

    /// ion-tabs: Tab-based navigation container
    let tabs = IonTabsBuilder()

    /// ion-tab: Individual tab content container
    let tab = IonTabBuilder()

    /// ion-tab-bar: Tab button bar
    let tabBar = IonTabBarBuilder()

    /// ion-tab-button: Button in tab bar
    let tabButton = IonTabButtonBuilder()

    // ========================================================================
    // Menu
    // ========================================================================

    /// ion-menu: Slide-out navigation menu
    let menu = IonMenuBuilder()

    /// ion-menu-button: Button to toggle menu
    /// Note: This is the same as menuButton, kept for naming consistency
    let menuToggle = IonMenuToggleBuilder()

    // ========================================================================
    // Router & Navigation
    // ========================================================================

    /// ion-router: Declarative router for navigation
    let router = IonRouterBuilder()

    /// ion-route: Route definition within router
    let route = IonRouteBuilder()

    /// ion-route-redirect: Redirect from one route to another
    let routeRedirect = IonRouteRedirectBuilder()

    /// ion-router-outlet: Container for routed content
    let routerOutlet = IonRouterOutletBuilder()

    /// ion-router-link: Navigation link with transition support
    let routerLink = IonRouterLinkBuilder()

    /// ion-nav: Stack-based navigation controller
    let nav = IonNavBuilder()

    /// ion-nav-link: Link that pushes to navigation stack
    let navLink = IonNavLinkBuilder()

    // ========================================================================
    // Scroll & Gestures
    // ========================================================================

    /// ion-refresher: Pull-to-refresh functionality
    let refresher = IonRefresherBuilder()

    /// ion-refresher-content: Content displayed during refresh
    let refresherContent = IonRefresherContentBuilder()

    /// ion-infinite-scroll: Infinite scroll trigger
    let infiniteScroll = IonInfiniteScrollBuilder()

    /// ion-infinite-scroll-content: Content displayed during infinite load
    let infiniteScrollContent = IonInfiniteScrollContentBuilder()

    /// ion-reorder: Drag handle for reordering
    let reorder = IonReorderBuilder()

    /// ion-reorder-group: Container for reorderable items
    let reorderGroup = IonReorderGroupBuilder()
