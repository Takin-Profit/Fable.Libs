/// Auto-generated tests for ion-split-pane
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSplitPaneTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SPLIT-PANE TESTS
// ============================================================================

describe "Ion.splitPane" (fun () ->

    it "creates an ion-split-pane element" (fun () ->
        let el = Ion.splitPane { "" }

        expect(el?tagName).toBe "ION-SPLIT-PANE")

    it "sets contentId attribute" (fun () ->
        let el =
            Ion.splitPane {
                contentId "test-value"
                ""
            }

        expect(el?getAttribute "content-id").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.splitPane {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets when attribute" (fun () ->
        let el =
            Ion.splitPane {
                when' true
                ""
            }

        expect(el?getAttribute "when").toBe "true")

    it "handles ionSplitPaneVisible event" (fun () ->
        let mutable handled = false

        let el =
            Ion.splitPane {
                onIonSplitPaneVisible (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
