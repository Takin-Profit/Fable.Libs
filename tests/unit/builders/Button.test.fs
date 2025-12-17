/// Real F# tests for Ion component builders
/// These tests use the actual computation expression syntax
module TakinProfit.Fable.Solid.Ionic.Tests.ButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BUTTON TESTS
// ============================================================================

describe "Ion.button" (fun () ->

    it "creates an ion-button element" (fun () ->
        let el = Ion.button { "" }

        expect(el?tagName).toBe "ION-BUTTON")

    it "renders text content" (fun () ->
        let el = Ion.button { "Click me" }

        expect(el?textContent).toBe "Click me")

    it "sets color attribute" (fun () ->
        let el =
            Ion.button {
                color "primary"
                "Submit"
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.button {
                fill "outline"
                "Outlined"
            }

        expect(el?getAttribute "fill").toBe "outline")

    it "sets expand attribute" (fun () ->
        let el =
            Ion.button {
                expand "block"
                "Full Width"
            }

        expect(el?getAttribute "expand").toBe "block")

    it "sets size attribute" (fun () ->
        let el =
            Ion.button {
                size "large"
                "Large Button"
            }

        expect(el?getAttribute "size").toBe "large")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.button {
                disabled true
                "Disabled"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets shape attribute" (fun () ->
        let el =
            Ion.button {
                shape ButtonShape.Round
                "Round"
            }

        expect(el?getAttribute "shape").toBe "round")

    it "sets href attribute" (fun () ->
        let el =
            Ion.button {
                href "https://example.com"
                "Link Button"
            }

        expect(el?getAttribute "href").toBe "https://example.com")

    it "sets multiple attributes" (fun () ->
        let el =
            Ion.button {
                color IonColor.Danger
                fill "solid"
                size "small"
                "Delete"
            }

        expect(el?getAttribute "color").toBe "danger"
        expect(el?getAttribute "fill").toBe "solid"
        expect(el?getAttribute "size").toBe "small")

    it "handles click events" (fun () ->
        let mutable clicked = false

        let el =
            Ion.button {
                onClick (fun _ -> clicked <- true)
                "Click me"
            }

        // Simulate click
        el?click ()

        expect(clicked).toBe true))

// ============================================================================
// ION-INPUT TESTS
// ============================================================================

describe "Ion.input" (fun () ->

    it "creates an ion-input element" (fun () ->
        let el = Ion.input { label "Test" }

        expect(el?tagName).toBe "ION-INPUT")

    it "sets type attribute" (fun () ->
        let el =
            Ion.input {
                type' "email"
                label "Email"
            }

        expect(el?getAttribute "type").toBe "email")

    it "sets placeholder attribute" (fun () ->
        let el =
            Ion.input {
                placeholder "Enter email..."
                label "Email"
            }

        expect(el?getAttribute "placeholder").toBe "Enter email...")

    it "sets label attribute" (fun () ->
        let el = Ion.input { label "Email Address" }

        expect(el?getAttribute "label").toBe "Email Address")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.input {
                labelPlacement "floating"
                label "Email"
            }

        expect(el?getAttribute "label-placement").toBe "floating")

    it "sets value attribute" (fun () ->
        let el =
            Ion.input {
                value "test@example.com"
                label "Email"
            }

        expect(el?getAttribute "value").toBe "test@example.com")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.input {
                disabled true
                label "Disabled"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets readonly attribute" (fun () ->
        let el =
            Ion.input {
                readonly true
                label "Readonly"
            }

        expect(el?getAttribute "readonly").toBe "true"))

// ============================================================================
// ION-ICON TESTS
// ============================================================================

describe "Ion.icon" (fun () ->

    it "creates an ion-icon element" (fun () ->
        let el = Ion.icon { name "home" }

        expect(el?tagName).toBe "ION-ICON")

    it "sets name attribute" (fun () ->
        let el = Ion.icon { name "home" }

        expect(el?getAttribute "name").toBe "home")

    it "sets size attribute" (fun () ->
        let el =
            Ion.icon {
                name "settings"
                size IonSize.Large
            }

        expect(el?getAttribute "size").toBe "large")

    it "sets color attribute" (fun () ->
        let el =
            Ion.icon {
                name "heart"
                color IonColor.Danger
            }

        expect(el?getAttribute "color").toBe "danger")

    it "sets slot attribute" (fun () ->
        let el =
            Ion.icon {
                name "add"
                slot IonSlot.Start
            }

        expect(el?getAttribute "slot").toBe "start"))

// ============================================================================
// ION-CARD TESTS
// ============================================================================

describe "Ion.card" (fun () ->

    it "creates an ion-card element" (fun () ->
        let el = Ion.card { "Content" }

        expect(el?tagName).toBe "ION-CARD")

    it "sets button attribute" (fun () ->
        let el =
            Ion.card {
                button true
                "Clickable Card"
            }

        expect(el?getAttribute "button").toBe "true")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.card {
                disabled true
                "Disabled"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets href attribute" (fun () ->
        let el =
            Ion.card {
                href "/details"
                "Link Card"
            }

        expect(el?getAttribute "href").toBe "/details"))

// ============================================================================
// ION-LIST TESTS
// ============================================================================

describe "Ion.list" (fun () ->

    it "creates an ion-list element" (fun () ->
        let el = Ion.list { "Item" }

        expect(el?tagName).toBe "ION-LIST")

    it "sets inset attribute" (fun () ->
        let el =
            Ion.list {
                inset true
                "Item"
            }

        expect(el?getAttribute "inset").toBe "true")

    it "sets lines attribute" (fun () ->
        let el =
            Ion.list {
                lines "none"
                "Item"
            }

        expect(el?getAttribute "lines").toBe "none"))

// ============================================================================
// ION-ITEM TESTS
// ============================================================================

describe "Ion.item" (fun () ->

    it "creates an ion-item element" (fun () ->
        let el = Ion.item { "Content" }

        expect(el?tagName).toBe "ION-ITEM")

    it "sets button attribute" (fun () ->
        let el =
            Ion.item {
                button true
                "Clickable"
            }

        expect(el?getAttribute "button").toBe "true")

    it "sets detail attribute" (fun () ->
        let el =
            Ion.item {
                detail true
                "With Detail"
            }

        expect(el?getAttribute "detail").toBe "true")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.item {
                disabled true
                "Disabled"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets lines attribute" (fun () ->
        let el =
            Ion.item {
                lines "full"
                "Full Lines"
            }

        expect(el?getAttribute "lines").toBe "full"))
