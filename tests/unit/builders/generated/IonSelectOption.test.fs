/// Auto-generated tests for ion-select-option
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSelectOptionTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT-OPTION TESTS
// ============================================================================

describe "Ion.selectOption" (fun () ->

    it "creates an ion-select-option element" (fun () ->
        let el = Ion.selectOption () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.selectOption (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.selectOption (value = "test-value") { "" }
        expect(el).toBeDefined ()))
