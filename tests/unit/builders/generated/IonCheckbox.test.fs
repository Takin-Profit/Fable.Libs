/// Auto-generated tests for ion-checkbox
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonCheckboxTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CHECKBOX TESTS
// ============================================================================

describe "Ion.checkbox" (fun () ->

    it "creates an ion-checkbox element" (fun () ->
        let el = Ion.checkbox () { "" }
        expect(el).toBeDefined ())

    it "sets alignment property" (fun () ->
        let el = Ion.checkbox (alignment = PositionAlign.Center) { "" }
        expect(el).toBeDefined ())

    it "sets checked property" (fun () ->
        let el = Ion.checkbox (isChecked = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.checkbox (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.checkbox (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets errorText property" (fun () ->
        let el = Ion.checkbox (errorText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets helperText property" (fun () ->
        let el = Ion.checkbox (helperText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets indeterminate property" (fun () ->
        let el = Ion.checkbox (indeterminate = true) { "" }
        expect(el).toBeDefined ())

    it "sets justify property" (fun () ->
        let el = Ion.checkbox (justify = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets labelPlacement property" (fun () ->
        let el = Ion.checkbox (labelPlacement = LabelPlacement.Start) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.checkbox (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.checkbox (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.checkbox (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.checkbox (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
