/// Auto-generated tests for ion-card-subtitle
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardSubtitleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-SUBTITLE TESTS
// ============================================================================

describe "Ion.cardSubtitle" (fun () ->

    it "creates an ion-card-subtitle element" (fun () ->
        let el = Ion.cardSubtitle { "" }

        expect(el?tagName).toBe "ION-CARD-SUBTITLE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.cardSubtitle {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.cardSubtitle {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
