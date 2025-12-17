/// Auto-generated tests for ion-label
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonLabelTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-LABEL TESTS
// ============================================================================

describe "Ion.label" (fun () ->

    it "creates an ion-label element" (fun () ->
        let el = Ion.label { "" }

        expect(el?tagName).toBe "ION-LABEL")

    it "sets color attribute" (fun () ->
        let el =
            Ion.label {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.label {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets position attribute" (fun () ->
        let el =
            Ion.label {
                position "test-value"
                ""
            }

        expect(el?getAttribute "position").toBe "test-value"))
