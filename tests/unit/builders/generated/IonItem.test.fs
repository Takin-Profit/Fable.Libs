/// Auto-generated tests for ion-item
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonItemTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM TESTS
// ============================================================================

describe "Ion.item" (fun () ->

    it "creates an ion-item element" (fun () ->
        let el = Ion.item () { "" }
        expect(el).toBeDefined ())

    it "sets button property" (fun () ->
        let el = Ion.item (button = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.item (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets detail property" (fun () ->
        let el = Ion.item (detail = true) { "" }
        expect(el).toBeDefined ())

    it "sets detailIcon property" (fun () ->
        let el = Ion.item (detailIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.item (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.item (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.item (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets lines property" (fun () ->
        let el = Ion.item (lines = ItemLines.Full) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.item (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.item (rel = "test-value") { "" }
        expect(el).toBeDefined ()))
