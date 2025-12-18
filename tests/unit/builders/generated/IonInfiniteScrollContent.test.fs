/// Auto-generated tests for ion-infinite-scroll-content
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonInfiniteScrollContentTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-INFINITE-SCROLL-CONTENT TESTS
// ============================================================================

describe "Ion.infiniteScrollContent" (fun () ->

    it "creates an ion-infinite-scroll-content element" (fun () ->
        let el = Ion.infiniteScrollContent () { "" }
        expect(el).toBeDefined ())

    it "sets loadingSpinner property" (fun () ->
        let el = Ion.infiniteScrollContent (loadingSpinner = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets loadingText property" (fun () ->
        let el = Ion.infiniteScrollContent (loadingText = "test-value") { "" }
        expect(el).toBeDefined ()))
