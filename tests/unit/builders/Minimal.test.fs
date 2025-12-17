/// Minimal F# tests that verify the builder compiles and runs
module TakinProfit.Fable.Solid.Ionic.Tests.MinimalTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// MINIMAL WORKING TESTS
// These test the simplest possible cases that should work
// ============================================================================

describe "Ion.button (minimal)" (fun () ->

    it "creates an ion-button element with text" (fun () ->
        let el = Ion.button { "Click me" }
        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?textContent).toBe "Click me")

    it "creates an empty ion-button" (fun () ->
        let el = Ion.button { "" }
        expect(el?tagName).toBe "ION-BUTTON"))

describe "Ion.content (minimal)" (fun () ->

    it "creates an ion-content element" (fun () ->
        let el = Ion.content { "Content here" }
        expect(el?tagName).toBe "ION-CONTENT"))

describe "Ion.card (minimal)" (fun () ->

    it "creates an ion-card element" (fun () ->
        let el = Ion.card { "Card content" }
        expect(el?tagName).toBe "ION-CARD"))

describe "Ion.list (minimal)" (fun () ->

    it "creates an ion-list element" (fun () ->
        let el = Ion.list { "List item" }
        expect(el?tagName).toBe "ION-LIST"))

describe "Ion.item (minimal)" (fun () ->

    it "creates an ion-item element" (fun () ->
        let el = Ion.item { "Item content" }
        expect(el?tagName).toBe "ION-ITEM"))
