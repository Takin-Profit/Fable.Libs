/// Tests for reactive utilities
/// These tests verify splitProps, mergeProps, createSignal, createEffect, Show, For
module TakinProfit.Solid.Tests.ReactiveUtilitiesTests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// splitProps TESTS
// ============================================================================

describe "Solid.splitProps" (fun () ->

    it "separates props into local and rest" (fun () ->
        testRender (
            Html.div () {
                let props = {| className = "container"; id = "main"; title = "Hello"; hidden = false |}
                let local, others = Solid.splitProps(props, [| "className"; "id" |])

                Html.span (class' = local?className, id = local?id) {
                    $"Title: {others?title}"
                }
            }
        ) (fun el ->
            let span = querySelector "span" el
            expect(hasClass "container" span).toBe true
            expect(span?id: string).toBe "main"
            expect(span.textContent).toContain "Hello"
        )
    )
)

// ============================================================================
// mergeProps TESTS
// ============================================================================

describe "Solid.mergeProps" (fun () ->

    it "merges default props with overrides" (fun () ->
        testRender (
            Html.div () {
                let defaults = {| color = "red"; size = "medium"; label = "Default" |}
                let overrides = {| color = "blue"; size = "medium"; label = "Default" |}
                let merged = Solid.mergeProps(defaults, overrides)

                let color: string = merged?color
                let size: string = merged?size
                let label: string = merged?label

                Html.span (class' = color) {
                    $"{size} - {label}"
                }
            }
        ) (fun el ->
            let span = querySelector "span" el
            expect(hasClass "blue" span).toBe true
            expect(span.textContent).toContain "medium"
            expect(span.textContent).toContain "Default"
        )
    )
)

// ============================================================================
// createSignal TESTS
// ============================================================================

describe "Solid.createSignal" (fun () ->

    it "creates signal with initial value" (fun () ->
        testRender (
            Html.div () {
                let count, _ = Solid.createSignal 42
                Html.span () { $"Count: {count()}" }
            }
        ) (fun el ->
            expect(el.textContent).toContain "42"
        )
    )

    it "signal accessor returns current value" (fun () ->
        testRender (
            Html.div () {
                let name, _ = Solid.createSignal "Alice"
                Html.span (class' = "greeting") { $"Hello, {name()}!" }
            }
        ) (fun el ->
            let span = querySelector ".greeting" el
            expect(span.textContent).toBe "Hello, Alice!"
        )
    )
)

// ============================================================================
// createEffect TESTS
// ============================================================================

describe "Solid.createEffect" (fun () ->

    it "runs effect on mount" (fun () ->
        testRender (
            Html.div () {
                let effectRan, setEffectRan = Solid.createSignal false

                Solid.createEffect(fun () ->
                    setEffectRan true
                )

                Html.span () { if effectRan() then "Effect ran" else "Not yet" }
            }
        ) (fun el ->
            expect(el.textContent).toContain "Effect ran"
        )
    )
)

// ============================================================================
// Show CONTROL FLOW TESTS
// ============================================================================

describe "Solid.Show" (fun () ->

    it "renders children when condition is true" (fun () ->
        testRender (
            Html.div () {
                let show, _ = Solid.createSignal true

                Solid.Show(``when`` = show) {
                    Html.span (class' = "visible") { "I am visible" }
                }
            }
        ) (fun el ->
            let span = querySelector ".visible" el
            expect(span).toBeDefined ()
            expect(span.textContent).toBe "I am visible"
        )
    )

    it "does not render when condition is false" (fun () ->
        testRender (
            Html.div () {
                let show, _ = Solid.createSignal false

                Html.span (class' = "always") { "Always here" }

                Solid.Show(``when`` = show) {
                    Html.span (class' = "hidden") { "Should not see this" }
                }
            }
        ) (fun el ->
            let always = querySelector ".always" el
            let hidden = querySelector ".hidden" el

            expect(always).toBeDefined ()
            expect(hidden).toBeNull ()
        )
    )

    it "renders fallback when condition is false" (fun () ->
        testRender (
            Html.div () {
                let show, _ = Solid.createSignal false

                Solid.Show(
                    ``when`` = show,
                    fallback = Html.span (class' = "fallback") { "Fallback content" }
                ) {
                    Html.span (class' = "main") { "Main content" }
                }
            }
        ) (fun el ->
            let main = querySelector ".main" el
            let fallback = querySelector ".fallback" el

            expect(main).toBeNull ()
            expect(fallback).toBeDefined ()
            expect(fallback.textContent).toBe "Fallback content"
        )
    )
)

// ============================================================================
// For CONTROL FLOW TESTS
// ============================================================================

describe "Solid.For" (fun () ->

    it "renders list items" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| "Apple"; "Banana"; "Cherry" |]

                Html.ul () {
                    Solid.For(each = items, children = fun item _ ->
                        Html.li () { item }
                    )
                }
            }
        ) (fun el ->
            let listItems = querySelectorAll "li" el
            expect(listItems.length).toBe 3
            expect(listItems.[0].textContent).toBe "Apple"
            expect(listItems.[1].textContent).toBe "Banana"
            expect(listItems.[2].textContent).toBe "Cherry"
        )
    )

    it "provides index accessor" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| "A"; "B"; "C" |]

                Html.ul () {
                    Solid.For(each = items, children = fun item index ->
                        Html.li () { $"{index()}: {item}" }
                    )
                }
            }
        ) (fun el ->
            let listItems = querySelectorAll "li" el
            expect(listItems.[0].textContent).toBe "0: A"
            expect(listItems.[1].textContent).toBe "1: B"
            expect(listItems.[2].textContent).toBe "2: C"
        )
    )
)
