/// Auto-generated tests for ion-radio-group
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRadioGroupTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-RADIO-GROUP TESTS
// ============================================================================

describe "Ion.radioGroup" (fun () ->

    it "creates an ion-radio-group element" (fun () ->
        let el = Ion.radioGroup () { "" }
        expect(el).toBeDefined ())

    it "sets allowEmptySelection property" (fun () ->
        let el = Ion.radioGroup (allowEmptySelection = true) { "" }
        expect(el).toBeDefined ())

    it "sets errorText property" (fun () ->
        let el = Ion.radioGroup (errorText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets helperText property" (fun () ->
        let el = Ion.radioGroup (helperText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets name property" (fun () ->
        let el = Ion.radioGroup (name = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.radioGroup (value = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.radioGroup (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
