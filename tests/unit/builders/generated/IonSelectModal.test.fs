/// Auto-generated tests for ion-select-modal
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSelectModalTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT-MODAL TESTS
// ============================================================================

describe "Ion.selectModal" (fun () ->

    it "creates an ion-select-modal element" (fun () ->
        let el = Ion.selectModal { "" }

        expect(el?tagName).toBe "ION-SELECT-MODAL")

    it "sets header attribute" (fun () ->
        let el =
            Ion.selectModal {
                header "test-value"
                ""
            }

        expect(el?getAttribute "header").toBe "test-value")

    it "sets multiple attribute" (fun () ->
        let el =
            Ion.selectModal {
                multiple true
                ""
            }

        expect(el?getAttribute "multiple").toBe "true"))
