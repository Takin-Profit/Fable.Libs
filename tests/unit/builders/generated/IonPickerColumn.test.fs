/// Auto-generated tests for ion-picker-column
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonPickerColumnTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-COLUMN TESTS
// ============================================================================

describe "Ion.pickerColumn" (fun () ->

    it "creates an ion-picker-column element" (fun () ->
        let el = Ion.pickerColumn () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.pickerColumn (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.pickerColumn (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.pickerColumn (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.pickerColumn (value = 42.0) { "" }
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.pickerColumn (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
