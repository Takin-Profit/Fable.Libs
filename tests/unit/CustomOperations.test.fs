/// Tests for Solid JSX custom operations (use', attr', bool', classList')
/// These custom operations allow adding Solid-specific JSX attributes
module TakinProfit.Solid.Ionic.Tests.CustomOperationsTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// CUSTOM OPERATION TESTS
// ============================================================================

describe "Custom Operations" (fun () ->

    describe "attr' operation" (fun () ->
        
        it "adds data attribute to element" (fun () ->
            let el = Ion.item () {
                attr' "data-testid" "test-item"
                Ion.label () { "Test Label" }
            }
            expect(el).toBeDefined ())

        it "can add multiple attributes" (fun () ->
            let el = Ion.item () {
                attr' "data-testid" "test-item"
                attr' "data-custom" "custom-value"
                Ion.label () { "Test Label" }
            }
            expect(el).toBeDefined ())

        it "works with various attribute values" (fun () ->
            let el = Ion.text () {
                attr' "data-count" 42
                attr' "data-enabled" true
                "Content"
            }
            expect(el).toBeDefined ())
    )

    describe "classList' operation" (fun () ->
        
        it "adds classList to element with static value" (fun () ->
            let el = Ion.item () {
                classList' ({| active = true; disabled = false |})
                Ion.label () { "Test Label" }
            }
            expect(el).toBeDefined ())

        it "works with dynamic values" (fun () ->
            let isActive = true
            let el = Ion.item () {
                classList' ({| active = isActive; highlighted = not isActive |})
                "Content"
            }
            expect(el).toBeDefined ())

        it "combines with other operations" (fun () ->
            let el = Ion.item () {
                attr' "data-testid" "styled-item"
                classList' ({| active = true |})
                Ion.label () { "Styled Item" }
            }
            expect(el).toBeDefined ())
    )

    describe "use' operation (directives)" (fun () ->
        
        it "adds directive with value" (fun () ->
            let handler = fun () -> ()
            let el = Ion.item () {
                use' "clickOutside" handler
                Ion.label () { "Click Outside" }
            }
            expect(el).toBeDefined ())

        it "adds directive with object value" (fun () ->
            let config = {| threshold = 100; debounce = 50 |}
            let el = Ion.item () {
                use' "scroll" config
                "Scrollable content"
            }
            expect(el).toBeDefined ())

        it "adds directive with string value" (fun () ->
            let el = Ion.item () {
                use' "logMount" "Item component mounted"
                Ion.label () { "Logged Item" }
            }
            expect(el).toBeDefined ())

        it "combines multiple directives" (fun () ->
            let el = Ion.item () {
                use' "directive1" "value1"
                use' "directive2" "value2"
                "Content"
            }
            expect(el).toBeDefined ())
    )

    describe "useDirective operation (no-value directives)" (fun () ->
        
        it "adds directive without value" (fun () ->
            let el = Ion.item () {
                useDirective "focus"
                Ion.label () { "Focused Item" }
            }
            expect(el).toBeDefined ())
    )

    describe "bool' operation" (fun () ->
        
        it "adds boolean attribute with true" (fun () ->
            let el = Ion.item () {
                bool' "hidden" true
                Ion.label () { "Hidden Item" }
            }
            expect(el).toBeDefined ())

        it "adds boolean attribute with false" (fun () ->
            let el = Ion.item () {
                bool' "hidden" false
                Ion.label () { "Visible Item" }
            }
            expect(el).toBeDefined ())

        it "works with dynamic boolean" (fun () ->
            let isHidden = false
            let el = Ion.item () {
                bool' "hidden" isHidden
                Ion.label () { "Dynamic Visibility" }
            }
            expect(el).toBeDefined ())
    )

    describe "Combined operations" (fun () ->
        
        it "uses all custom operations together" (fun () ->
            let isActive = true
            let handleClick = fun () -> ()
            let el = Ion.item () {
                attr' "data-testid" "full-featured"
                classList' ({| active = isActive; editing = false |})
                use' "clickOutside" handleClick
                bool' "hidden" false
                Ion.label () { "Full Featured Item" }
            }
            expect(el).toBeDefined ())

        it "maintains children with custom operations" (fun () ->
            let el = Ion.card () {
                attr' "data-testid" "card-with-children"
                
                Ion.cardHeader () {
                    Ion.cardTitle () { "Title" }
                }
                
                Ion.cardContent () {
                    "Card content here"
                }
            }
            expect(el).toBeDefined ())

        it "custom operations with component props" (fun () ->
            let el = Ion.button (color = IonColor.Primary, fill = ButtonFill.Solid) {
                attr' "data-analytics" "cta-button"
                "Click Me"
            }
            expect(el).toBeDefined ())
    )
)

// ============================================================================
// BUILDER STATE TESTS
// ============================================================================

describe "BuilderState" (fun () ->
    
    it "BuilderState.empty has empty collections" (fun () ->
        let empty = BuilderState.empty
        expect(empty.Children).toEqual ([])
        expect(empty.Directives).toEqual ([])
        expect(empty.ForcedAttrs).toEqual ([])
        expect(empty.BoolAttrs).toEqual ([])
        expect(empty.OnceValues).toEqual ([])
        expect(empty.ClassList).toBeUndefined ())
)
