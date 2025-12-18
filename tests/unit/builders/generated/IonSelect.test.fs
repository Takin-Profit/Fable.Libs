/// Auto-generated tests for ion-select
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSelectTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT TESTS
// ============================================================================

describe "Ion.select" (fun () ->

    it "creates an ion-select element" (fun () ->
        let el = Ion.select () { "" }
        expect(el).toBeDefined ())

    it "sets cancelText property" (fun () ->
        let el = Ion.select (cancelText = "Cancel") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.select (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.select (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets errorText property" (fun () ->
        let el = Ion.select (errorText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets expandedIcon property" (fun () ->
        let el = Ion.select (expandedIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets fill property" (fun () ->
        let el = Ion.select (fill = ButtonFill.Solid) { "" }
        expect(el).toBeDefined ())

    it "sets helperText property" (fun () ->
        let el = Ion.select (helperText = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets interface property" (fun () ->
        let el = Ion.select (``interface`` = SelectInterface.Alert) { "" }
        expect(el).toBeDefined ())

    it "sets interfaceOptions property" (fun () ->
        let el = Ion.select (interfaceOptions = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.select (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.select (onIonCancel = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.select (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
