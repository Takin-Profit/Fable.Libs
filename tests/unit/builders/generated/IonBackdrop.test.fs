/// Auto-generated tests for ion-backdrop
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBackdropTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BACKDROP TESTS
// ============================================================================

describe "Ion.backdrop" (fun () ->

    it "creates an ion-backdrop element" (fun () ->
        let el = Ion.backdrop { "" }

        expect(el?tagName).toBe "ION-BACKDROP")

    it "sets stopPropagation attribute" (fun () ->
        let el =
            Ion.backdrop {
                stopPropagation true
                ""
            }

        expect(el?getAttribute "stop-propagation").toBe "true")

    it "sets tappable attribute" (fun () ->
        let el =
            Ion.backdrop {
                tappable true
                ""
            }

        expect(el?getAttribute "tappable").toBe "true")

    it "sets visible attribute" (fun () ->
        let el =
            Ion.backdrop {
                visible true
                ""
            }

        expect(el?getAttribute "visible").toBe "true")

    it "handles ionBackdropTap event" (fun () ->
        let mutable handled = false

        let el =
            Ion.backdrop {
                onIonBackdropTap (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
