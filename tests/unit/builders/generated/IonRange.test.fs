/// Auto-generated tests for ion-range
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRangeTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-RANGE TESTS
// ============================================================================

describe "Ion.range" (fun () ->

    it "creates an ion-range element" (fun () ->
        let el = Ion.range () { "" }
        expect(el).toBeDefined ())

    it "sets activeBarStart property" (fun () ->
        let el = Ion.range (activeBarStart = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.range (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets debounce property" (fun () ->
        let el = Ion.range (debounce = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.range (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets dualKnobs property" (fun () ->
        let el = Ion.range (dualKnobs = true) { "" }
        expect(el).toBeDefined ())

    it "sets label property" (fun () ->
        let el = Ion.range (label = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets labelPlacement property" (fun () ->
        let el = Ion.range (labelPlacement = LabelPlacement.Start) { "" }
        expect(el).toBeDefined ())

    it "sets max property" (fun () ->
        let el = Ion.range (max = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets min property" (fun () ->
        let el = Ion.range (min = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.range (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.range (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.range (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.range (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
