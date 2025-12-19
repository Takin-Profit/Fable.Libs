/// Tests for Solid JSX custom operations (use', attr', bool', classList')
/// These custom operations allow adding Solid-specific JSX attributes
module TakinProfit.Solid.Tests.CustomOperationsTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// ATTR' OPERATION TESTS
// ============================================================================

describe "attr' operation" (fun () ->
    
    it "adds data-testid attribute to Ionic element" (fun () ->
        testRender (
            Ion.item () {
                attr' "data-testid" "test-item"
                Ion.label () { "Test Label" }
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-item"
        ))

    it "adds data-testid attribute to HTML element" (fun () ->
        testRender (
            Html.div () {
                attr' "data-testid" "my-div"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "my-div"
        ))

    it "can add multiple data attributes" (fun () ->
        testRender (
            Ion.item () {
                attr' "data-testid" "test-item"
                attr' "data-custom" "custom-value"
                Ion.label () { "Test Label" }
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "test-item"
            expect(getAttribute "data-custom" el).toBe "custom-value"
        ))
)

// ============================================================================
// CLASSLIST' OPERATION TESTS
// ============================================================================

describe "classList' operation" (fun () ->
    
    it "adds active class when true" (fun () ->
        testRender (
            Ion.item () {
                classList' {| active = true; disabled = false |}
                Ion.label () { "Test Label" }
            }
        ) (fun el ->
            expect(hasClass "active" el).toBe true
            expect(hasClass "disabled" el).toBe false
        ))

    it "works with dynamic values" (fun () ->
        let isActive = true
        testRender (
            Html.div () {
                classList' {| active = isActive; highlighted = not isActive |}
                "Content"
            }
        ) (fun el ->
            expect(hasClass "active" el).toBe true
            expect(hasClass "highlighted" el).toBe false
        ))

    it "combines with other operations" (fun () ->
        testRender (
            Ion.item () {
                attr' "data-testid" "styled-item"
                classList' {| active = true |}
                Ion.label () { "Styled Item" }
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "styled-item"
            expect(hasClass "active" el).toBe true
        ))
)

// ============================================================================
// USE' OPERATION TESTS (DIRECTIVES)
// ============================================================================

describe "use' operation (directives)" (fun () ->
    
    // Note: Directives are runtime behaviors, we can only verify elements render
    it "adds directive without breaking render" (fun () ->
        let handler = fun () -> ()
        testRender (
            Ion.item () {
                use' "clickOutside" handler
                Ion.label () { "Click Outside" }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))

    it "adds directive with object value" (fun () ->
        let config = {| threshold = 100; debounce = 50 |}
        testRender (
            Html.div () {
                use' "scroll" config
                "Scrollable content"
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "div"
        ))

    it "combines multiple directives" (fun () ->
        testRender (
            Ion.item () {
                use' "directive1" "value1"
                use' "directive2" "value2"
                "Content"
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ion-item"
        ))
)

// ============================================================================
// BOOL' OPERATION TESTS
// ============================================================================

describe "bool' operation" (fun () ->
    
    it "adds hidden attribute when true" (fun () ->
        testRender (
            Html.div () {
                bool' "hidden" true
                "Hidden content"
            }
        ) (fun el ->
            expect(hasAttribute "hidden" el).toBe true
        ))

    it "omits hidden attribute when false" (fun () ->
        testRender (
            Html.div () {
                bool' "hidden" false
                "Visible content"
            }
        ) (fun el ->
            expect(hasAttribute "hidden" el).toBe false
        ))

    it "works with dynamic boolean" (fun () ->
        let isHidden = false
        testRender (
            Html.div () {
                bool' "hidden" isHidden
                "Dynamic Visibility"
            }
        ) (fun el ->
            expect(hasAttribute "hidden" el).toBe false
        ))
)

// ============================================================================
// COMBINED OPERATIONS TESTS
// ============================================================================

describe "Combined operations" (fun () ->
    
    it "uses all custom operations together" (fun () ->
        let isActive = true
        let handleClick = fun () -> ()
        testRender (
            Ion.item () {
                attr' "data-testid" "full-featured"
                classList' {| active = isActive; editing = false |}
                use' "clickOutside" handleClick
                bool' "hidden" false
                Ion.label () { "Full Featured Item" }
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "full-featured"
            expect(hasClass "active" el).toBe true
            expect(hasClass "editing" el).toBe false
            expect(hasAttribute "hidden" el).toBe false
        ))

    it "maintains children with custom operations" (fun () ->
        testRender (
            Ion.card () {
                attr' "data-testid" "card-with-children"
                
                Ion.cardHeader () {
                    Ion.cardTitle () { "Title" }
                }
                
                Ion.cardContent () {
                    "Card content here"
                }
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "card-with-children"
            expect(childCount el).toBeGreaterThan 0
        ))

    it "custom operations with component props" (fun () ->
        testRender (
            Ion.button (color = IonColor.Primary, fill = ButtonFill.Solid) {
                attr' "data-analytics" "cta-button"
                "Click Me"
            }
        ) (fun el ->
            expect(getAttribute "data-analytics" el).toBe "cta-button"
            expect(el.textContent).toBe "Click Me"
        ))
)

// ============================================================================
// BUILDERSTATE TESTS
// ============================================================================

describe "BuilderState" (fun () ->
    
    it "BuilderState.empty has empty collections" (fun () ->
        let empty = BuilderState.empty
        expect(empty.Children).toEqual []
        expect(empty.Directives).toEqual []
        expect(empty.ForcedAttrs).toEqual []
        expect(empty.BoolAttrs).toEqual []
        expect(empty.OnceValues).toEqual []
        expect(empty.ClassList).toBeUndefined ()
    )
)
