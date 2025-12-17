/// Auto-generated tests for ion-skeleton-text
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSkeletonTextTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SKELETON-TEXT TESTS
// ============================================================================

describe "Ion.skeletonText" (fun () ->

    it "creates an ion-skeleton-text element" (fun () ->
        let el = Ion.skeletonText { "" }

        expect(el?tagName).toBe "ION-SKELETON-TEXT")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.skeletonText {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true"))
