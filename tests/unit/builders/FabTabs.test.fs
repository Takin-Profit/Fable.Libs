/// Tests for Ion FAB and Tabs component builders
module TakinProfit.Fable.Solid.Ionic.Tests.FabTabsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-FAB TESTS
// ============================================================================

describe "Ion.fab" (fun () ->

    it "creates an ion-fab element" (fun () ->
        let el = Ion.fab { "" }

        expect(el?tagName).toBe "ION-FAB")

    it "sets horizontal attribute" (fun () ->
        let el = Ion.fab { horizontal "end" }

        expect(el?getAttribute "horizontal").toBe "end")

    it "sets vertical attribute" (fun () ->
        let el = Ion.fab { vertical "bottom" }

        expect(el?getAttribute "vertical").toBe "bottom")

    it "sets edge attribute" (fun () ->
        let el = Ion.fab { edge true }

        expect(el?getAttribute "edge").toBe "true")

    it "sets activated attribute (reactive)" (fun () ->
        let el = Ion.fab { activated' (fun () -> true) }

        expect(el?getAttribute "activated").toBeTruthy ()))

// ============================================================================
// ION-FAB-BUTTON TESTS
// ============================================================================

describe "Ion.fabButton" (fun () ->

    it "creates an ion-fab-button element" (fun () ->
        let el = Ion.fabButton { "" }

        expect(el?tagName).toBe "ION-FAB-BUTTON")

    it "sets color attribute" (fun () ->
        let el = Ion.fabButton { color "tertiary" }

        expect(el?getAttribute "color").toBe "tertiary")

    it "sets size attribute" (fun () ->
        let el = Ion.fabButton { size "small" }

        expect(el?getAttribute "size").toBe "small")

    it "sets disabled attribute" (fun () ->
        let el = Ion.fabButton { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets href attribute" (fun () ->
        let el = Ion.fabButton { href "/create" }

        expect(el?getAttribute "href").toBe "/create")

    it "sets activated attribute (reactive)" (fun () ->
        let el = Ion.fabButton { activated' (fun () -> true) }

        expect(el?getAttribute "activated").toBeTruthy ())

    it "sets closeIcon attribute" (fun () ->
        let el = Ion.fabButton { closeIcon "close" }

        expect(el?getAttribute "close-icon").toBe "close")

    it "renders text content" (fun () ->
        let el = Ion.fabButton { "Add" }

        expect(el?textContent).toBe "Add"))

// ============================================================================
// ION-FAB-LIST TESTS
// ============================================================================

describe "Ion.fabList" (fun () ->

    it "creates an ion-fab-list element" (fun () ->
        let el = Ion.fabList { "" }

        expect(el?tagName).toBe "ION-FAB-LIST")

    it "sets side attribute" (fun () ->
        let el = Ion.fabList { side "top" }

        expect(el?getAttribute "side").toBe "top")

    it "sets activated attribute (reactive)" (fun () ->
        let el = Ion.fabList { activated' (fun () -> true) }

        expect(el?getAttribute "activated").toBeTruthy ()))

// ============================================================================
// ION-TABS TESTS
// ============================================================================

describe "Ion.tabs" (fun () ->

    it "creates an ion-tabs element" (fun () ->
        let el = Ion.tabs { "" }

        expect(el?tagName).toBe "ION-TABS"))

// ============================================================================
// ION-TAB-BAR TESTS
// ============================================================================

describe "Ion.tabBar" (fun () ->

    it "creates an ion-tab-bar element" (fun () ->
        let el = Ion.tabBar { "" }

        expect(el?tagName).toBe "ION-TAB-BAR")

    it "sets color attribute" (fun () ->
        let el = Ion.tabBar { color "dark" }

        expect(el?getAttribute "color").toBe "dark")

    it "sets selectedTab attribute" (fun () ->
        let el = Ion.tabBar { selectedTab "home" }

        expect(el?getAttribute "selected-tab").toBe "home")

    it "sets translucent attribute" (fun () ->
        let el = Ion.tabBar { translucent true }

        expect(el?getAttribute "translucent").toBe "true"))

// ============================================================================
// ION-TAB-BUTTON TESTS
// ============================================================================

describe "Ion.tabButton" (fun () ->

    it "creates an ion-tab-button element" (fun () ->
        let el = Ion.tabButton { "" }

        expect(el?tagName).toBe "ION-TAB-BUTTON")

    it "sets tab attribute" (fun () ->
        let el = Ion.tabButton { tab "schedule" }

        expect(el?getAttribute "tab").toBe "schedule")

    it "sets href attribute" (fun () ->
        let el = Ion.tabButton { href "/schedule" }

        expect(el?getAttribute "href").toBe "/schedule")

    it "sets disabled attribute" (fun () ->
        let el = Ion.tabButton { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets selected attribute (reactive)" (fun () ->
        let el = Ion.tabButton { selected' (fun () -> true) }

        expect(el?getAttribute "selected").toBeTruthy ())

    it "sets layout attribute" (fun () ->
        let el = Ion.tabButton { layout "icon-top" }

        expect(el?getAttribute "layout").toBe "icon-top")

    it "renders text content" (fun () ->
        let el = Ion.tabButton { "Schedule" }

        expect(el?textContent).toBe "Schedule"))

// ============================================================================
// ION-TAB TESTS
// ============================================================================

describe "Ion.tab" (fun () ->

    it "creates an ion-tab element" (fun () ->
        let el = Ion.tab { "" }

        expect(el?tagName).toBe "ION-TAB")

    it "sets tab attribute" (fun () ->
        let el = Ion.tab { tab "schedule" }

        expect(el?getAttribute "tab").toBe "schedule"))
