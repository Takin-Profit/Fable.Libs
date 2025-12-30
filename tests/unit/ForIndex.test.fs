/// Tests for For and Index - verifies component rendering
module TakinProfit.Solid.Tests.ForIndexTests

open TakinProfit.Solid
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

type TestItem = { name: string }

// ============================================================================
// FOR - Verify component rendering (use children= pattern which works correctly)
// ============================================================================

describe "Solid.For API Patterns" (fun () ->

    it "Pattern 1: Named types with children= - creates For component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| { name = "A" }; { name = "B" } |]

                Html.ul () {
                    Solid.For(each = items, children = fun item _ ->
                        Html.li (class' = "item") { item.name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".item" el
            expect(items.length).toBe 2
        )
    )

    it "Pattern 2: Anonymous records with children= - creates For component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| {| name = "X" |} |]

                Html.ul () {
                    Solid.For(each = items, children = fun item _ ->
                        Html.li (class' = "anon") { item.name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".anon" el
            expect(items.length).toBe 1
        )
    )

    it "Pattern 3: Explicit type annotation with children= - creates For component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| {| name = "Y" |} |]

                Html.ul () {
                    Solid.For(each = items, children = fun (item: {| name: string |}) _ ->
                        Html.li (class' = "typed") { item.name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".typed" el
            expect(items.length).toBe 1
        )
    )

    it "For component with fallback prop" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal ([||] : string[])
                let fallback = Html.div (class' = "fallback") { "No items" }

                Html.ul () {
                    Solid.For(each = items, fallback = fallback, children = fun item _ ->
                        Html.li () { item }
                    )
                }
            }
        ) (fun el ->
            let fallback = querySelector ".fallback" el
            expect(fallback).toBeDefined()
            expect(fallback.textContent).toBe "No items"
        )
    )
)

// ============================================================================
// INDEX - Verify component rendering (use children= pattern which works correctly)
// ============================================================================

describe "Solid.Index API Patterns" (fun () ->

    it "Pattern 1: Named types with children= - creates Index component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| { name = "A" }; { name = "B" } |]

                Html.ul () {
                    Solid.Index(each = items, children = fun getItem _ ->
                        Html.li (class' = "index-item") { getItem().name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".index-item" el
            expect(items.length).toBe 2
        )
    )

    it "Pattern 2: Anonymous records with children= - creates Index component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| {| name = "X" |} |]

                Html.ul () {
                    Solid.Index(each = items, children = fun getItem _ ->
                        Html.li (class' = "index-anon") { getItem().name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".index-anon" el
            expect(items.length).toBe 1
        )
    )

    it "Pattern 3: Explicit type annotation with children= - creates Index component" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal [| {| name = "Y" |} |]

                Html.ul () {
                    Solid.Index(each = items, children = fun (getItem: unit -> {| name: string |}) _ ->
                        Html.li (class' = "index-typed") { getItem().name }
                    )
                }
            }
        ) (fun el ->
            let items = querySelectorAll ".index-typed" el
            expect(items.length).toBe 1
        )
    )

    it "Index component with fallback prop" (fun () ->
        testRender (
            Html.div () {
                let items, _ = Solid.createSignal (Array.empty<TestItem>)
                let fallback = Html.div (class' = "index-fallback") { "Empty" }

                Html.ul () {
                    Solid.Index(each = items, fallback = fallback, children = fun getItem _ ->
                        Html.li () { getItem().name }
                    )
                }
            }
        ) (fun el ->
            let fallback = querySelector ".index-fallback" el
            expect(fallback).toBeDefined()
            expect(fallback.textContent).toBe "Empty"
        )
    )
)
