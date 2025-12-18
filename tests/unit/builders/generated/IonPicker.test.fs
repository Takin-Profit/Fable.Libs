/// Auto-generated tests for ion-picker
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPickerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER TESTS
// ============================================================================

describe "Ion.picker" (fun () ->

    it "creates an ion-picker element" (fun () ->
        let el = Ion.picker () { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.picker (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
