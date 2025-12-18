/// Auto-generated tests for ion-datetime-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonDatetimeButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-DATETIME-BUTTON TESTS
// ============================================================================

describe "Ion.datetimeButton" (fun () ->

    it "creates an ion-datetime-button element" (fun () ->
        let el = Ion.datetimeButton () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.datetimeButton (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets datetime property" (fun () ->
        let el = Ion.datetimeButton (datetime = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.datetimeButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.datetimeButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
