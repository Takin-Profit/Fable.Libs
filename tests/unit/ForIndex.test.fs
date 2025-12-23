/// Tests for For and Index - verifies compiled component structure
module TakinProfit.Solid.Tests.ForIndexTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Vitest

type TestItem = { name: string }

// ============================================================================
// FOR - Verify component structure and props
// ============================================================================

describe "Solid.For API Patterns" (fun () ->

    it "Pattern 1: Named types with braces - creates For component" (fun () ->
        let items, _ = Solid.createSignal [| { name = "A" } |]

        let result = Solid.For(each = items) {
            fun item _ -> Html.li () { item.name }
        }

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "Pattern 2: Anonymous records with children= - creates For component" (fun () ->
        let items, _ = Solid.createSignal [| {| name = "A" |} |]

        let result = Solid.For(each = items, children = fun item _ ->
            Html.li () { item.name }
        )

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "Pattern 3: Explicit type annotation - creates For component" (fun () ->
        let items, _ = Solid.createSignal [| {| name = "A" |} |]

        let result = Solid.For(each = items) {
            fun (item: {| name: string |}) _ ->
                Html.li () { item.name }
        }

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "For component with fallback prop" (fun () ->
        let items, _ = Solid.createSignal [| { name = "A" } |]
        let fallback = Html.div () { "No items" }

        let result = Solid.For(each = items, fallback = fallback) {
            fun item _ -> Html.li () { item.name }
        }

        expect(result).toBeDefined()
        expect(result?props?fallback).toBeDefined()
    )
)

// ============================================================================
// INDEX - Verify component structure and props
// ============================================================================

describe "Solid.Index API Patterns" (fun () ->

    it "Pattern 1: Named types with braces - creates Index component" (fun () ->
        let items, _ = Solid.createSignal [| { name = "A" } |]

        let result = Solid.Index(each = items) {
            fun getItem _ -> Html.li () { getItem().name }
        }

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "Pattern 2: Anonymous records with children= - creates Index component" (fun () ->
        let items, _ = Solid.createSignal [| {| name = "A" |} |]

        let result = Solid.Index(each = items, children = (fun getItem _ ->
            Html.li () { getItem().name }
        ))

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "Pattern 3: Explicit type annotation - creates Index component" (fun () ->
        let items, _ = Solid.createSignal [| {| name = "A" |} |]

        let result = Solid.Index(each = items) {
            fun (getItem: unit -> {| name: string |}) _ ->
                Html.li () { getItem().name }
        }

        expect(result).toBeDefined()
        expect(result?``type``).toBeDefined()
    )

    it "Index component with fallback prop" (fun () ->
        let items, _ = Solid.createSignal [| { name = "A" } |]
        let fallback = Html.div () { "No items" }

        let result = Solid.Index(each = items, fallback = fallback) {
            fun getItem _ -> Html.li () { getItem().name }
        }

        expect(result).toBeDefined()
        expect(result?props?fallback).toBeDefined()
    )
)
