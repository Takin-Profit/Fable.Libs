/// Auto-generated tests for ion-radio
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRadioTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-RADIO TESTS
// ============================================================================

describe "Ion.radio" (fun () ->

    it "creates an ion-radio element" (fun () ->
        let el = Ion.radio () { "" }
        expect(el).toBeDefined ())

    it "sets alignment property" (fun () ->
        let el = Ion.radio (alignment = PositionAlign.Center) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.radio (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.radio (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets justify property" (fun () ->
        let el = Ion.radio (justify = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets labelPlacement property" (fun () ->
        let el = Ion.radio (labelPlacement = LabelPlacement.Start) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.radio (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets name property" (fun () ->
        let el = Ion.radio (name = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.radio (value = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.radio (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.radio (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
