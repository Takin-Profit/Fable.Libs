/// Auto-generated tests for ion-picker-column-option
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonPickerColumnOptionTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-COLUMN-OPTION TESTS
// ============================================================================

describe "Ion.pickerColumnOption" (fun () ->

    it "creates an ion-picker-column-option element" (fun () ->
        let el = Ion.pickerColumnOption () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.pickerColumnOption (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.pickerColumnOption (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.pickerColumnOption (value = "test-value") { "" }
        expect(el).toBeDefined ()))
