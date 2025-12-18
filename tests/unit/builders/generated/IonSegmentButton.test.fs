/// Auto-generated tests for ion-segment-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSegmentButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT-BUTTON TESTS
// ============================================================================

describe "Ion.segmentButton" (fun () ->

    it "creates an ion-segment-button element" (fun () ->
        let el = Ion.segmentButton () { "" }
        expect(el).toBeDefined ())

    it "sets contentId property" (fun () ->
        let el = Ion.segmentButton (contentId = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.segmentButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets layout property" (fun () ->
        let el = Ion.segmentButton (layout = SegmentButtonLayout.IconTop) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.segmentButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.segmentButton (type' = "button") { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.segmentButton (value = 42.0) { "" }
        expect(el).toBeDefined ()))
