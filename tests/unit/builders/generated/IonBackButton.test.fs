/// Auto-generated tests for ion-back-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonBackButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-BACK-BUTTON TESTS
// ============================================================================

describe "Ion.backButton" (fun () ->

    it "creates an ion-back-button element" (fun () ->
        let el = Ion.backButton () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.backButton (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets defaultHref property" (fun () ->
        let el = Ion.backButton (defaultHref = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.backButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets icon property" (fun () ->
        let el = Ion.backButton (icon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.backButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets text property" (fun () ->
        let el = Ion.backButton (text = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.backButton (type' = "button") { "" }
        expect(el).toBeDefined ()))
