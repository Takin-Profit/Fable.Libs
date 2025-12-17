/// Auto-generated tests for ion-segment-content
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSegmentContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT-CONTENT TESTS
// ============================================================================

describe "Ion.segmentContent" (fun () ->

    it "creates an ion-segment-content element" (fun () ->
        let el = Ion.segmentContent { "" }

        expect(el?tagName).toBe "ION-SEGMENT-CONTENT")

)
