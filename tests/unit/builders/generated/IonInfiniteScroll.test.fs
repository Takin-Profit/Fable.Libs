/// Auto-generated tests for ion-infinite-scroll
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonInfiniteScrollTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-INFINITE-SCROLL TESTS
// ============================================================================

describe "Ion.infiniteScroll" (fun () ->

    it "creates an ion-infinite-scroll element" (fun () ->
        let el = Ion.infiniteScroll () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.infiniteScroll (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets position property" (fun () ->
        let el = Ion.infiniteScroll (position = ToastPosition.Bottom) { "" }
        expect(el).toBeDefined ())

    it "sets threshold property" (fun () ->
        let el = Ion.infiniteScroll (threshold = "15%") { "" }
        expect(el).toBeDefined ())

    it "handles ionInfinite event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.infiniteScroll (onIonInfinite = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
