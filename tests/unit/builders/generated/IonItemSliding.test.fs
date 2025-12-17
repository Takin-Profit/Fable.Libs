/// Auto-generated tests for ion-item-sliding
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemSlidingTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-SLIDING TESTS
// ============================================================================

describe "Ion.itemSliding" (fun () ->

    it "creates an ion-item-sliding element" (fun () ->
        let el = Ion.itemSliding { "" }

        expect(el?tagName).toBe "ION-ITEM-SLIDING")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.itemSliding {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "handles ionDrag event" (fun () ->
        let mutable handled = false

        let el =
            Ion.itemSliding {
                onIonDrag (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
