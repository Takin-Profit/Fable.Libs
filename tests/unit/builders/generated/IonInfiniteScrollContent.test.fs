/// Auto-generated tests for ion-infinite-scroll-content
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonInfiniteScrollContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-INFINITE-SCROLL-CONTENT TESTS
// ============================================================================

describe "Ion.infiniteScrollContent" (fun () ->

    it "creates an ion-infinite-scroll-content element" (fun () ->
        let el = Ion.infiniteScrollContent { "" }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL-CONTENT")

    it "sets loadingSpinner attribute" (fun () ->
        let el =
            Ion.infiniteScrollContent {
                loadingSpinner "test-value"
                ""
            }

        expect(el?getAttribute "loading-spinner").toBe "test-value")

    it "sets loadingText attribute" (fun () ->
        let el =
            Ion.infiniteScrollContent {
                loadingText "test-value"
                ""
            }

        expect(el?getAttribute "loading-text").toBe "test-value"))
