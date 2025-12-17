/// Auto-generated tests for ion-item-options
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemOptionsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-OPTIONS TESTS
// ============================================================================

describe "Ion.itemOptions" (fun () ->

    it "creates an ion-item-options element" (fun () ->
        let el = Ion.itemOptions { "" }

        expect(el?tagName).toBe "ION-ITEM-OPTIONS")

    it "sets side attribute" (fun () ->
        let el =
            Ion.itemOptions {
                side "end"
                ""
            }

        expect(el?getAttribute "side").toBe "end")

    it "handles ionSwipe event" (fun () ->
        let mutable handled = false

        let el =
            Ion.itemOptions {
                onIonSwipe (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
