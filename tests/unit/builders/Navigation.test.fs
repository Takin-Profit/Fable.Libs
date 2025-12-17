/// Tests for Ion navigation component builders (header, toolbar, footer, title)
module TakinProfit.Fable.Solid.Ionic.Tests.NavigationTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-HEADER TESTS
// ============================================================================

describe "Ion.header" (fun () ->

    it "creates an ion-header element" (fun () ->
        let el = Ion.header { "" }

        expect(el?tagName).toBe "ION-HEADER")

    it "sets translucent attribute" (fun () ->
        let el = Ion.header { translucent true }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets collapse attribute" (fun () ->
        let el = Ion.header { collapse "condense" }

        expect(el?getAttribute "collapse").toBe "condense")

    it "sets mode attribute with enum" (fun () ->
        let el = Ion.header { mode IonMode.Ios }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets mode attribute with string" (fun () ->
        let el = Ion.header { modeStr "md" }

        expect(el?getAttribute "mode").toBe "md"))

// ============================================================================
// ION-FOOTER TESTS
// ============================================================================

describe "Ion.footer" (fun () ->

    it "creates an ion-footer element" (fun () ->
        let el = Ion.footer { "" }

        expect(el?tagName).toBe "ION-FOOTER")

    it "sets translucent attribute" (fun () ->
        let el = Ion.footer { translucent true }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets collapse attribute" (fun () ->
        let el = Ion.footer { collapse "fade" }

        expect(el?getAttribute "collapse").toBe "fade"))

// ============================================================================
// ION-TOOLBAR TESTS
// ============================================================================

describe "Ion.toolbar" (fun () ->

    it "creates an ion-toolbar element" (fun () ->
        let el = Ion.toolbar { "" }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "sets color attribute" (fun () ->
        let el = Ion.toolbar { color "primary" }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el = Ion.toolbar { mode IonMode.Md }

        expect(el?getAttribute "mode").toBe "md"))

// ============================================================================
// ION-TITLE TESTS
// ============================================================================

describe "Ion.title" (fun () ->

    it "creates an ion-title element" (fun () ->
        let el = Ion.title { "Page Title" }

        expect(el?tagName).toBe "ION-TITLE")

    it "renders text content" (fun () ->
        let el = Ion.title { "My Page" }

        expect(el?textContent).toBe "My Page")

    it "sets size attribute" (fun () ->
        let el =
            Ion.title {
                size "large"
                "Large Title"
            }

        expect(el?getAttribute "size").toBe "large"))

// ============================================================================
// ION-BUTTONS TESTS
// ============================================================================

describe "Ion.buttons" (fun () ->

    it "creates an ion-buttons element" (fun () ->
        let el = Ion.buttons { "" }

        expect(el?tagName).toBe "ION-BUTTONS")

    it "sets slot attribute with enum" (fun () ->
        let el = Ion.buttons { slot IonSlot.End }

        expect(el?getAttribute "slot").toBe "end")

    it "sets slot attribute with string" (fun () ->
        let el = Ion.buttons { slotStr "start" }

        expect(el?getAttribute "slot").toBe "start")

    it "sets collapse attribute" (fun () ->
        let el = Ion.buttons { collapse true }

        expect(el?getAttribute "collapse").toBe "true"))

// ============================================================================
// ION-BACK-BUTTON TESTS
// ============================================================================

describe "Ion.backButton" (fun () ->

    it "creates an ion-back-button element" (fun () ->
        let el = Ion.backButton { () }

        expect(el?tagName).toBe "ION-BACK-BUTTON")

    it "sets default-href attribute" (fun () ->
        let el = Ion.backButton { defaultHref "/home" }

        expect(el?getAttribute "default-href").toBe "/home")

    it "sets text attribute" (fun () ->
        let el = Ion.backButton { text "Go Back" }

        expect(el?getAttribute "text").toBe "Go Back")

    it "sets icon attribute" (fun () ->
        let el = Ion.backButton { icon "arrow-back" }

        expect(el?getAttribute "icon").toBe "arrow-back")

    it "sets disabled attribute" (fun () ->
        let el = Ion.backButton { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.backButton { color "tertiary" }

        expect(el?getAttribute "color").toBe "tertiary"))

// ============================================================================
// ION-MENU-BUTTON TESTS
// ============================================================================

describe "Ion.menuButton" (fun () ->

    it "creates an ion-menu-button element" (fun () ->
        let el = Ion.menuButton { () }

        expect(el?tagName).toBe "ION-MENU-BUTTON")

    it "sets autoHide attribute" (fun () ->
        let el = Ion.menuButton { autoHide false }

        expect(el?getAttribute "auto-hide").toBe "false")

    it "sets menu attribute" (fun () ->
        let el = Ion.menuButton { menu "main-menu" }

        expect(el?getAttribute "menu").toBe "main-menu")

    it "sets disabled attribute" (fun () ->
        let el = Ion.menuButton { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.menuButton { color "secondary" }

        expect(el?getAttribute "color").toBe "secondary"))
