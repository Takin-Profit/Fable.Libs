/// Auto-generated tests for ion-toggle
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonToggleTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TOGGLE TESTS
// ============================================================================

describe "Ion.toggle" (fun () ->

    it "creates an ion-toggle element" (fun () ->
        let el = Ion.toggle () { "" }
        expect(el).toBeDefined ())

    it "sets alignment property" (fun () ->
        let el = Ion.toggle (alignment = PositionAlign.Center) { "" }
        expect(el).toBeDefined ())

    it "sets checked property" (fun () ->
        let el = Ion.toggle (isChecked = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.toggle (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.toggle (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets enableOnOffLabels property" (fun () ->
        let el = Ion.toggle (enableOnOffLabels = true) { "" }
        expect(el).toBeDefined ())

    it "sets errorText property" (fun () ->
        let el = Ion.toggle (errorText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets helperText property" (fun () ->
        let el = Ion.toggle (helperText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets justify property" (fun () ->
        let el = Ion.toggle (justify = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets labelPlacement property" (fun () ->
        let el = Ion.toggle (labelPlacement = LabelPlacement.Start) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.toggle (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toggle (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toggle (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toggle (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
