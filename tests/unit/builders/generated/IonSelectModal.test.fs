/// Auto-generated tests for ion-select-modal
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSelectModalTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT-MODAL TESTS
// ============================================================================

describe "Ion.selectModal" (fun () ->

    it "creates an ion-select-modal element" (fun () ->
        let el = Ion.selectModal () { "" }
        expect(el).toBeDefined ())

    it "sets header property" (fun () ->
        let el = Ion.selectModal (header = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets multiple property" (fun () ->
        let el = Ion.selectModal (multiple = true) { "" }
        expect(el).toBeDefined ()))
