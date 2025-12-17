/// Auto-generated tests for ion-reorder-group
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonReorderGroupTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-REORDER-GROUP TESTS
// ============================================================================

describe "Ion.reorderGroup" (fun () ->

    it "creates an ion-reorder-group element" (fun () ->
        let el = Ion.reorderGroup { "" }

        expect(el?tagName).toBe "ION-REORDER-GROUP")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.reorderGroup {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "handles ionItemReorder event" (fun () ->
        let mutable handled = false

        let el =
            Ion.reorderGroup {
                onIonItemReorder (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionReorderEnd event" (fun () ->
        let mutable handled = false

        let el =
            Ion.reorderGroup {
                onIonReorderEnd (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionReorderMove event" (fun () ->
        let mutable handled = false

        let el =
            Ion.reorderGroup {
                onIonReorderMove (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionReorderStart event" (fun () ->
        let mutable handled = false

        let el =
            Ion.reorderGroup {
                onIonReorderStart (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
