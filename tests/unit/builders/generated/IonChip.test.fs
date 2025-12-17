/// Auto-generated tests for ion-chip
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonChipTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CHIP TESTS
// ============================================================================

describe "Ion.chip" (fun () ->

    it "creates an ion-chip element" (fun () ->
        let el = Ion.chip { "" }

        expect(el?tagName).toBe "ION-CHIP")

    it "sets color attribute" (fun () ->
        let el =
            Ion.chip {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.chip {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.chip {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets outline attribute" (fun () ->
        let el =
            Ion.chip {
                outline true
                ""
            }

        expect(el?getAttribute "outline").toBe "true"))
