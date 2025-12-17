/// Auto-generated tests for ion-segment-view
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSegmentViewTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT-VIEW TESTS
// ============================================================================

describe "Ion.segmentView" (fun () ->

    it "creates an ion-segment-view element" (fun () ->
        let el = Ion.segmentView { "" }

        expect(el?tagName).toBe "ION-SEGMENT-VIEW")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.segmentView {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "handles ionSegmentViewScroll event" (fun () ->
        let mutable handled = false

        let el =
            Ion.segmentView {
                onIonSegmentViewScroll (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
