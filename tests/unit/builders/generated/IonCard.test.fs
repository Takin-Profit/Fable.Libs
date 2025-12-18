/// Auto-generated tests for ion-card
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonCardTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CARD TESTS
// ============================================================================

describe "Ion.card" (fun () ->

    it "creates an ion-card element" (fun () ->
        let el = Ion.card () { "" }
        expect(el).toBeDefined ())

    it "sets button property" (fun () ->
        let el = Ion.card (button = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.card (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.card (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.card (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.card (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.card (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.card (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets routerDirection property" (fun () ->
        let el = Ion.card (routerDirection = RouterDirection.Forward) { "" }
        expect(el).toBeDefined ())

    it "sets target property" (fun () ->
        let el = Ion.card (target = "test-value") { "" }
        expect(el).toBeDefined ()))
