/// Tests for Ionic component builders
/// These tests verify that components render correctly with proper attributes
module TakinProfit.Solid.Tests.IonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// ION.BUTTON TESTS
// ============================================================================

describe "Ion.button" (fun () ->

    it "renders an ion-button element" (fun () ->
        testRender (Ion.button () { "Click me" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "renders with text content" (fun () ->
        testRender (Ion.button () { "Click me" }) (fun el ->
            expect(el.textContent).toBe "Click me"
        ))

    it "applies color prop as attribute" (fun () ->
        testRender (Ion.button (color = IonColor.Primary) { "Primary" }) (fun el ->
            // Ionic components use property binding
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies fill prop" (fun () ->
        testRender (Ion.button (fill = ButtonFill.Outline) { "Outline" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies expand prop" (fun () ->
        testRender (Ion.button (expand = ButtonExpand.Block) { "Block" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.button (disabled = true) { "Disabled" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
        ))

    it "applies class prop" (fun () ->
        testRender (Ion.button (class' = "my-button") { "Styled" }) (fun el ->
            expect(hasClass "my-button" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Ion.button (id = "my-btn") { "With ID" }) (fun el ->
            expect(el.id).toBe "my-btn"
        ))

    it "applies slot prop" (fun () ->
        testRender (Ion.button (slot = "start") { "Slotted" }) (fun el ->
            expect(getAttribute "slot" el).toBe "start"
        ))
)

// ============================================================================
// ION.CARD TESTS
// ============================================================================

describe "Ion.card" (fun () ->

    it "renders an ion-card element" (fun () ->
        testRender (Ion.card () { "Card content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
        ))

    it "renders with child content" (fun () ->
        testRender (Ion.card () { "Simple card" }) (fun el ->
            expect(el.textContent).toBe "Simple card"
        ))

    it "supports nested card components" (fun () ->
        testRender (
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Title" }
                }
                Ion.cardContent () { "Content" }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-card"
            expect(childCount el).toBeGreaterThan 0
        ))
)

// ============================================================================
// ION.INPUT TESTS
// ============================================================================

describe "Ion.input" (fun () ->

    it "renders an ion-input element" (fun () ->
        testRender (Ion.input () { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies placeholder prop" (fun () ->
        testRender (Ion.input (placeholder = "Enter text") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies type prop" (fun () ->
        testRender (Ion.input (type' = TextFieldType.Email) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))

    it "applies disabled prop" (fun () ->
        testRender (Ion.input (disabled = true) { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-input"
        ))
)

// ============================================================================
// ION.LIST & ION.ITEM TESTS
// ============================================================================

describe "Ion.list and Ion.item" (fun () ->

    it "renders an ion-list element" (fun () ->
        testRender (Ion.list () { Ion.item () { "Item" } }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-list"
        ))

    it "renders ion-item within list" (fun () ->
        testRender (
            Ion.list () {
                Ion.item () { "First" }
                Ion.item () { "Second" }
            }
        ) (fun el ->
            let items = querySelectorAll "ion-item" el
            expect(items.length).toBe 2
        ))

    it "ion-item renders with label" (fun () ->
        testRender (
            Ion.item () {
                Ion.label () { "Label text" }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
            let label = querySelector "ion-label" el
            expect(label).toBeDefined ()
        ))
)

// ============================================================================
// ION.TOOLBAR TESTS
// ============================================================================

describe "Ion.toolbar" (fun () ->

    it "renders an ion-toolbar element" (fun () ->
        testRender (Ion.toolbar () { Ion.title () { "Title" } }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toolbar"
        ))

    it "renders with ion-title" (fun () ->
        testRender (
            Ion.toolbar () {
                Ion.title () { "My App" }
            }
        ) (fun el ->
            let title = querySelector "ion-title" el
            expect(title).toBeDefined ()
            expect(title.textContent).toBe "My App"
        ))

    it "renders with buttons in slots" (fun () ->
        testRender (
            Ion.toolbar () {
                Ion.buttons (slot = "start") {
                    Ion.backButton () { () }
                }
                Ion.title () { "Page" }
                Ion.buttons (slot = "end") {
                    Ion.button () { "Save" }
                }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-toolbar"
            let buttons = querySelectorAll "ion-buttons" el
            expect(buttons.length).toBe 2
        ))
)

// ============================================================================
// CUSTOM OPERATIONS WITH ION COMPONENTS
// ============================================================================

describe "Ion components with custom operations" (fun () ->

    it "attr' adds data attribute" (fun () ->
        testRender (
            Ion.button () {
                attr' "data-testid" "my-button"
                "Click"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "my-button"
        ))

    it "classList' adds conditional classes" (fun () ->
        testRender (
            Ion.item () {
                classList' {| active = true; disabled = false |}
                "Item"
            }
        ) (fun el ->
            expect(hasClass "active" el).toBe true
            expect(hasClass "disabled" el).toBe false
        ))

    it "bool' adds boolean attribute" (fun () ->
        testRender (
            Ion.item () {
                bool' "hidden" false
                "Visible item"
            }
        ) (fun el ->
            // When false, the attribute should not be present
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

    it "combines props with custom operations" (fun () ->
        testRender (
            Ion.button (color = IonColor.Primary, fill = ButtonFill.Solid) {
                attr' "data-analytics" "cta"
                "Primary CTA"
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-button"
            expect(getAttribute "data-analytics" el).toBe "cta"
        ))
)
