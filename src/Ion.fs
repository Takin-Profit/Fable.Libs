/// Main Ion module - aggregates all component builders
namespace TakinProfit.Fable.Solid.Ionic

/// Main Ion module exposing all component builders
[<RequireQualifiedAccess>]
module Ion =
    // ========================================================================
    // PHASE 1: Core Components
    // ========================================================================

    /// ion-app: Root application container
    let app = IonAppBuilder()

    /// ion-content: Scrollable content container
    let content = IonContentBuilder()

    /// ion-button: Interactive button component
    let button = IonButtonBuilder()

    /// ion-text: Styled text container
    let text = IonTextBuilder()

    /// ion-badge: Notification badge
    let badge = IonBadgeBuilder()

    /// ion-icon: Icon component
    let icon = IonIconBuilder()

    // ========================================================================
    // PHASE 2: Navigation Components
    // ========================================================================

    /// ion-header: Header container for toolbars
    let header = IonHeaderBuilder()

    /// ion-footer: Footer container for toolbars
    let footer = IonFooterBuilder()

    /// ion-toolbar: Toolbar container for buttons, titles, etc.
    let toolbar = IonToolbarBuilder()

    /// ion-title: Title text in toolbar
    let title = IonTitleBuilder()

    /// ion-buttons: Container for toolbar buttons
    let buttons = IonButtonsBuilder()

    /// ion-back-button: Back navigation button
    let backButton = IonBackButtonBuilder()

    /// ion-menu-button: Menu toggle button
    let menuButton = IonMenuButtonBuilder()

    // ========================================================================
    // PHASE 2: Layout Components
    // ========================================================================

    /// ion-grid: Flexbox grid container
    let grid = IonGridBuilder()

    /// ion-row: Horizontal group of columns
    let row = IonRowBuilder()

    /// ion-col: Grid column with responsive sizing
    let col = IonColBuilder()

    // ========================================================================
    // PHASE 2: Card Components
    // ========================================================================

    /// ion-card: Content container with shadow
    let card = IonCardBuilder()

    /// ion-card-header: Card header section
    let cardHeader = IonCardHeaderBuilder()

    /// ion-card-title: Card title text
    let cardTitle = IonCardTitleBuilder()

    /// ion-card-subtitle: Card subtitle text
    let cardSubtitle = IonCardSubtitleBuilder()

    /// ion-card-content: Card content area
    let cardContent = IonCardContentBuilder()
