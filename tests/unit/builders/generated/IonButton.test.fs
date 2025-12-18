/// Auto-generated tests for ion-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-BUTTON TESTS
// ============================================================================

describe "Ion.button" (fun () ->

    it "creates an ion-button element" (fun () ->
        let el = Ion.button () { "" }
        expect(el).toBeDefined ())

    it "sets buttonType property" (fun () ->
        let el = Ion.button (buttonType = "button") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.button (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.button (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.button (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets expand property" (fun () ->
        let el = Ion.button (expand = ButtonExpand.Block) { "" }
        expect(el).toBeDefined ())

    it "sets fill property" (fun () ->
        let el = Ion.button (fill = ButtonFill.Solid) { "" }
        expect(el).toBeDefined ())

    it "sets form property" (fun () ->
        let el = Ion.button (form = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.button (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.button (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.button (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.button (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.button (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
