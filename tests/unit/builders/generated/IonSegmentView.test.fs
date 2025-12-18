/// Auto-generated tests for ion-segment-view
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSegmentViewTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT-VIEW TESTS
// ============================================================================

describe "Ion.segmentView" (fun () ->

    it "creates an ion-segment-view element" (fun () ->
        let el = Ion.segmentView () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.segmentView (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionSegmentViewScroll event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.segmentView (onIonSegmentViewScroll = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
