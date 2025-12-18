/// Auto-generated tests for ion-picker-legacy
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonPickerLegacyTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-LEGACY TESTS
// ============================================================================

describe "Ion.pickerLegacy" (fun () ->

    it "creates an ion-picker-legacy element" (fun () ->
        let el = Ion.pickerLegacy () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.pickerLegacy (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.pickerLegacy (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets cssClass property" (fun () ->
        let el = Ion.pickerLegacy (cssClass = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets duration property" (fun () ->
        let el = Ion.pickerLegacy (duration = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets isOpen property" (fun () ->
        let el = Ion.pickerLegacy (isOpen = true) { "" }
        expect(el).toBeDefined ())

    it "sets keyboardClose property" (fun () ->
        let el = Ion.pickerLegacy (keyboardClose = true) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.pickerLegacy (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.pickerLegacy (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPickerDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.pickerLegacy (onIonPickerDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
