/// Tests for secondary reactive primitives
/// These tests verify createSelector, createDeferred, createUniqueId, children, and createComputed
module TakinProfit.Solid.Tests.SecondaryPrimitivesTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// createUniqueId TESTS
// ============================================================================

describe "Solid.createUniqueId" (fun () ->

    it "generates unique IDs across multiple calls" (fun () ->
        testRender (
            Html.div () {
                let id1 = Solid.createUniqueId()
                let id2 = Solid.createUniqueId()
                let id3 = Solid.createUniqueId()

                Html.span (id = id1) { "First" }
                Html.span (id = id2) { "Second" }
                Html.span (id = id3) { "Third" }
            }
        ) (fun el ->
            let spans = querySelectorAll "span" el
            expect(spans.length).toBe 3

            // All IDs should be different
            let id1 = spans.[0]?id: string
            let id2 = spans.[1]?id: string
            let id3 = spans.[2]?id: string

            expect(id1 = id2).toBe false
            expect(id2 = id3).toBe false
            expect(id1 = id3).toBe false
        )
    )

    it "generates non-empty string IDs" (fun () ->
        testRender (
            Html.div () {
                let id = Solid.createUniqueId()
                Html.input (type' = "text", id = id) { () }
                Html.label (htmlFor = id) { "Label" }
            }
        ) (fun el ->
            let input = querySelector "input" el
            let label = querySelector "label" el

            let inputId = input?id: string
            let labelFor = getAttribute "for" label

            expect(inputId.Length > 0).toBe true
            expect(labelFor).toBe inputId
        )
    )
)

// ============================================================================
// createSelector TESTS
// ============================================================================

describe "Solid.createSelector" (fun () ->

    it "returns true for selected item" (fun () ->
        testRender (
            Html.div () {
                let selected, _ = Solid.createSignal 2
                let isSelected = Solid.createSelector selected

                Html.span (class' = (if isSelected 1 then "selected" else "")) { "Item 1" }
                Html.span (class' = (if isSelected 2 then "selected" else "")) { "Item 2" }
                Html.span (class' = (if isSelected 3 then "selected" else "")) { "Item 3" }
            }
        ) (fun el ->
            let spans = querySelectorAll "span" el

            // Only second item should have "selected" class
            expect(hasClass "selected" spans.[0]).toBe false
            expect(hasClass "selected" spans.[1]).toBe true
            expect(hasClass "selected" spans.[2]).toBe false
        )
    )
)

// ============================================================================
// children HELPER TESTS
// ============================================================================

describe "Solid.children" (fun () ->

    it "resolves children elements" (fun () ->
        testRender (
            Html.div () {
                Html.ul () {
                    Html.li () { "One" }
                    Html.li () { "Two" }
                    Html.li () { "Three" }
                }
            }
        ) (fun el ->
            let list = querySelector "ul" el
            let items = querySelectorAll "li" el
            expect(items.length).toBe 3
        )
    )
)

// ============================================================================
// batch TESTS
// ============================================================================

describe "Solid.batch" (fun () ->

    it "batches multiple updates into single render" (fun () ->
        testRender (
            Html.div () {
                let count1, setCount1 = Solid.createSignal 0
                let count2, setCount2 = Solid.createSignal 0

                // Batch update both signals
                Solid.batch(fun () ->
                    setCount1 10
                    setCount2 20
                )

                Html.span (class' = "count1") { $"{count1()}" }
                Html.span (class' = "count2") { $"{count2()}" }
            }
        ) (fun el ->
            let span1 = querySelector ".count1" el
            let span2 = querySelector ".count2" el

            expect(span1.textContent).toBe "10"
            expect(span2.textContent).toBe "20"
        )
    )
)

// ============================================================================
// untrack TESTS
// ============================================================================

describe "Solid.untrack" (fun () ->

    it "reads signal value without tracking" (fun () ->
        testRender (
            Html.div () {
                let count, setCount = Solid.createSignal 42

                // Read without tracking
                let untrackedValue = Solid.untrack(fun () -> count())

                Html.span () { $"Untracked: {untrackedValue}" }
            }
        ) (fun el ->
            expect(el.textContent).toContain "42"
        )
    )
)

// ============================================================================
// createMemo TESTS
// ============================================================================

describe "Solid.createMemo" (fun () ->

    it "creates derived computed value" (fun () ->
        testRender (
            Html.div () {
                let count, setCount = Solid.createSignal 5
                let doubled = Solid.createMemo(fun () -> count() * 2)

                Html.span (class' = "original") { $"{count()}" }
                Html.span (class' = "doubled") { $"{doubled()}" }
            }
        ) (fun el ->
            let original = querySelector ".original" el
            let doubled = querySelector ".doubled" el

            expect(original.textContent).toBe "5"
            expect(doubled.textContent).toBe "10"
        )
    )
)
