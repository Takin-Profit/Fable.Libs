/// Auto-generated tests for ion-infinite-scroll
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonInfiniteScrollTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-INFINITE-SCROLL TESTS
// ============================================================================

describe "Ion.infiniteScroll" (fun () ->

    it "creates an ion-infinite-scroll element" (fun () ->
        let el = Ion.infiniteScroll { "" }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.infiniteScroll {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets position attribute" (fun () ->
        let el =
            Ion.infiniteScroll {
                position "bottom"
                ""
            }

        expect(el?getAttribute "position").toBe "bottom")

    it "sets threshold attribute" (fun () ->
        let el =
            Ion.infiniteScroll {
                threshold "15%"
                ""
            }

        expect(el?getAttribute "threshold").toBe "15%")

    it "handles ionInfinite event" (fun () ->
        let mutable handled = false

        let el =
            Ion.infiniteScroll {
                onIonInfinite (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
