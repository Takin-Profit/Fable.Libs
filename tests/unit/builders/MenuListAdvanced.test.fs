/// Tests for Ion menu and advanced list component builders
module TakinProfit.Fable.Solid.Ionic.Tests.MenuListAdvancedTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MENU TESTS
// ============================================================================

describe "Ion.menu" (fun () ->

    it "creates an ion-menu element" (fun () ->
        let el = Ion.menu { "" }

        expect(el?tagName).toBe "ION-MENU")

    it "sets contentId attribute" (fun () ->
        let el = Ion.menu { contentId "main-content" }

        expect(el?getAttribute "content-id").toBe "main-content")

    it "sets menuId attribute" (fun () ->
        let el = Ion.menu { menuId "main-menu" }

        expect(el?getAttribute "menu-id").toBe "main-menu")

    it "sets side attribute" (fun () ->
        let el = Ion.menu { side "start" }

        expect(el?getAttribute "side").toBe "start")

    it "sets type attribute" (fun () ->
        let el = Ion.menu { type' "overlay" }

        expect(el?getAttribute "type").toBe "overlay")

    it "sets disabled attribute" (fun () ->
        let el = Ion.menu { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets swipeGesture attribute" (fun () ->
        let el = Ion.menu { swipeGesture true }

        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "sets maxEdgeStart attribute" (fun () ->
        let el = Ion.menu { maxEdgeStart 50.0 }

        expect(el?getAttribute "max-edge-start").toBe "50"))

// ============================================================================
// ION-MENU-TOGGLE TESTS
// ============================================================================

describe "Ion.menuToggle" (fun () ->

    it "creates an ion-menu-toggle element" (fun () ->
        let el = Ion.menuToggle { "" }

        expect(el?tagName).toBe "ION-MENU-TOGGLE")

    it "sets menu attribute" (fun () ->
        let el = Ion.menuToggle { menu "main-menu" }

        expect(el?getAttribute "menu").toBe "main-menu")

    it "sets autoHide attribute" (fun () ->
        let el = Ion.menuToggle { autoHide false }

        expect(el?getAttribute "auto-hide").toBe "false"))

// ============================================================================
// ION-SPLIT-PANE TESTS
// ============================================================================

describe "Ion.splitPane" (fun () ->

    it "creates an ion-split-pane element" (fun () ->
        let el = Ion.splitPane { "" }

        expect(el?tagName).toBe "ION-SPLIT-PANE")

    it "sets contentId attribute" (fun () ->
        let el = Ion.splitPane { contentId "main-content" }

        expect(el?getAttribute "content-id").toBe "main-content")

    it "sets when attribute (reactive)" (fun () ->
        let el = Ion.splitPane { when'' (fun () -> true) }

        expect(el?getAttribute "when").toBeTruthy ())

    it "sets disabled attribute" (fun () ->
        let el = Ion.splitPane { disabled true }

        expect(el?getAttribute "disabled").toBe "true"))

// ============================================================================
// ION-ITEM-SLIDING TESTS
// ============================================================================

describe "Ion.itemSliding" (fun () ->

    it "creates an ion-item-sliding element" (fun () ->
        let el = Ion.itemSliding { "" }

        expect(el?tagName).toBe "ION-ITEM-SLIDING")

    it "sets disabled attribute" (fun () ->
        let el = Ion.itemSliding { disabled true }

        expect(el?getAttribute "disabled").toBe "true"))

// ============================================================================
// ION-ITEM-OPTIONS TESTS
// ============================================================================

describe "Ion.itemOptions" (fun () ->

    it "creates an ion-item-options element" (fun () ->
        let el = Ion.itemOptions { "" }

        expect(el?tagName).toBe "ION-ITEM-OPTIONS")

    it "sets side attribute" (fun () ->
        let el = Ion.itemOptions { side "end" }

        expect(el?getAttribute "side").toBe "end"))

// ============================================================================
// ION-ITEM-OPTION TESTS
// ============================================================================

describe "Ion.itemOption" (fun () ->

    it "creates an ion-item-option element" (fun () ->
        let el = Ion.itemOption { "" }

        expect(el?tagName).toBe "ION-ITEM-OPTION")

    it "sets color attribute" (fun () ->
        let el = Ion.itemOption { color "danger" }

        expect(el?getAttribute "color").toBe "danger")

    it "sets disabled attribute" (fun () ->
        let el = Ion.itemOption { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets expandable attribute" (fun () ->
        let el = Ion.itemOption { expandable true }

        expect(el?getAttribute "expandable").toBe "true")

    it "renders text content" (fun () ->
        let el = Ion.itemOption { "Delete" }

        expect(el?textContent).toBe "Delete"))

// ============================================================================
// ION-ITEM-DIVIDER TESTS
// ============================================================================

describe "Ion.itemDivider" (fun () ->

    it "creates an ion-item-divider element" (fun () ->
        let el = Ion.itemDivider { "" }

        expect(el?tagName).toBe "ION-ITEM-DIVIDER")

    it "sets color attribute" (fun () ->
        let el = Ion.itemDivider { color "light" }

        expect(el?getAttribute "color").toBe "light")

    it "sets sticky attribute" (fun () ->
        let el = Ion.itemDivider { sticky true }

        expect(el?getAttribute "sticky").toBe "true")

    it "renders text content" (fun () ->
        let el = Ion.itemDivider { "Section A" }

        expect(el?textContent).toBe "Section A"))

// ============================================================================
// ION-ITEM-GROUP TESTS
// ============================================================================

describe "Ion.itemGroup" (fun () ->

    it "creates an ion-item-group element" (fun () ->
        let el = Ion.itemGroup { "" }

        expect(el?tagName).toBe "ION-ITEM-GROUP"))

// ============================================================================
// ION-LIST-HEADER TESTS
// ============================================================================

describe "Ion.listHeader" (fun () ->

    it "creates an ion-list-header element" (fun () ->
        let el = Ion.listHeader { "" }

        expect(el?tagName).toBe "ION-LIST-HEADER")

    it "sets color attribute" (fun () ->
        let el = Ion.listHeader { color "primary" }

        expect(el?getAttribute "color").toBe "primary")

    it "sets lines attribute" (fun () ->
        let el = Ion.listHeader { lines "full" }

        expect(el?getAttribute "lines").toBe "full")

    it "renders text content" (fun () ->
        let el = Ion.listHeader { "Recent Items" }

        expect(el?textContent).toBe "Recent Items"))

// ============================================================================
// ION-LABEL TESTS
// ============================================================================

describe "Ion.label" (fun () ->

    it "creates an ion-label element" (fun () ->
        let el = Ion.label { "" }

        expect(el?tagName).toBe "ION-LABEL")

    it "sets color attribute" (fun () ->
        let el = Ion.label { color "medium" }

        expect(el?getAttribute "color").toBe "medium")

    it "sets position attribute" (fun () ->
        let el = Ion.label { position "floating" }

        expect(el?getAttribute "position").toBe "floating")

    it "renders text content" (fun () ->
        let el = Ion.label { "Username" }

        expect(el?textContent).toBe "Username"))

// ============================================================================
// ION-NOTE TESTS
// ============================================================================

describe "Ion.note" (fun () ->

    it "creates an ion-note element" (fun () ->
        let el = Ion.note { "" }

        expect(el?tagName).toBe "ION-NOTE")

    it "sets color attribute" (fun () ->
        let el = Ion.note { color "medium" }

        expect(el?getAttribute "color").toBe "medium")

    it "renders text content" (fun () ->
        let el = Ion.note { "10:30 AM" }

        expect(el?textContent).toBe "10:30 AM"))

// ============================================================================
// ION-REORDER TESTS
// ============================================================================

describe "Ion.reorder" (fun () ->

    it "creates an ion-reorder element" (fun () ->
        let el = Ion.reorder { () }

        expect(el?tagName).toBe "ION-REORDER"))

// ============================================================================
// ION-REORDER-GROUP TESTS
// ============================================================================

describe "Ion.reorderGroup" (fun () ->

    it "creates an ion-reorder-group element" (fun () ->
        let el = Ion.reorderGroup { "" }

        expect(el?tagName).toBe "ION-REORDER-GROUP")

    it "sets disabled attribute" (fun () ->
        let el = Ion.reorderGroup { disabled true }

        expect(el?getAttribute "disabled").toBe "true"))

// ============================================================================
// ION-BREADCRUMBS TESTS
// ============================================================================

describe "Ion.breadcrumbs" (fun () ->

    it "creates an ion-breadcrumbs element" (fun () ->
        let el = Ion.breadcrumbs { "" }

        expect(el?tagName).toBe "ION-BREADCRUMBS")

    it "sets color attribute" (fun () ->
        let el = Ion.breadcrumbs { color "dark" }

        expect(el?getAttribute "color").toBe "dark")

    it "sets itemsBeforeCollapse attribute" (fun () ->
        let el = Ion.breadcrumbs { itemsBeforeCollapse 1.0 }

        expect(el?getAttribute "items-before-collapse").toBe "1")

    it "sets itemsAfterCollapse attribute" (fun () ->
        let el = Ion.breadcrumbs { itemsAfterCollapse 1.0 }

        expect(el?getAttribute "items-after-collapse").toBe "1")

    it "sets maxItems attribute" (fun () ->
        let el = Ion.breadcrumbs { maxItems 4.0 }

        expect(el?getAttribute "max-items").toBe "4"))

// ============================================================================
// ION-BREADCRUMB TESTS
// ============================================================================

describe "Ion.breadcrumb" (fun () ->

    it "creates an ion-breadcrumb element" (fun () ->
        let el = Ion.breadcrumb { "" }

        expect(el?tagName).toBe "ION-BREADCRUMB")

    it "sets href attribute" (fun () ->
        let el = Ion.breadcrumb { href "/home" }

        expect(el?getAttribute "href").toBe "/home")

    it "sets disabled attribute" (fun () ->
        let el = Ion.breadcrumb { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets active attribute (reactive)" (fun () ->
        let el = Ion.breadcrumb { active' (fun () -> true) }

        expect(el?getAttribute "active").toBeTruthy ())

    it "sets download attribute" (fun () ->
        let el = Ion.breadcrumb { download "file.pdf" }

        expect(el?getAttribute "download").toBe "file.pdf")

    it "sets target attribute" (fun () ->
        let el = Ion.breadcrumb { target "_blank" }

        expect(el?getAttribute "target").toBe "_blank")

    it "renders text content" (fun () ->
        let el = Ion.breadcrumb { "Home" }

        expect(el?textContent).toBe "Home"))
