/// Auto-generated tests for ion-item-option
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonItemOptionTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-OPTION TESTS
// ============================================================================

describe "Ion.itemOption" (fun () ->

    it "creates an ion-item-option element" (fun () ->
        let el = Ion.itemOption () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.itemOption (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.itemOption (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.itemOption (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets expandable property" (fun () ->
        let el = Ion.itemOption (expandable = true) { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.itemOption (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.itemOption (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.itemOption (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets target property" (fun () ->
        let el = Ion.itemOption (target = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.itemOption (type' = "button") { "" }
        expect(el).toBeDefined ()))
