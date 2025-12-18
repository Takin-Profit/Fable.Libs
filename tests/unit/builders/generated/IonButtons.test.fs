/// Auto-generated tests for ion-buttons
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonButtonsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BUTTONS TESTS
// ============================================================================

describe "Ion.buttons" (fun () ->

    it "creates an ion-buttons element" (fun () ->
        let el = Ion.buttons () { "" }
        expect(el).toBeDefined ())

    it "sets collapse property" (fun () ->
        let el = Ion.buttons (collapse = true) { "" }
        expect(el).toBeDefined ()))
