/// Auto-generated tests for ion-card-title
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardTitleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-TITLE TESTS
// ============================================================================

describe "Ion.cardTitle" (fun () ->

    it "creates an ion-card-title element" (fun () ->
        let el = Ion.cardTitle { "" }

        expect(el?tagName).toBe "ION-CARD-TITLE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.cardTitle {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.cardTitle {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
