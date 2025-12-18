/// Auto-generated tests for ion-input-password-toggle
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonInputPasswordToggleTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT-PASSWORD-TOGGLE TESTS
// ============================================================================

describe "Ion.inputPasswordToggle" (fun () ->

    it "creates an ion-input-password-toggle element" (fun () ->
        let el = Ion.inputPasswordToggle () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.inputPasswordToggle (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets hideIcon property" (fun () ->
        let el = Ion.inputPasswordToggle (hideIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.inputPasswordToggle (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets showIcon property" (fun () ->
        let el = Ion.inputPasswordToggle (showIcon = "test-value") { "" }
        expect(el).toBeDefined ()))
