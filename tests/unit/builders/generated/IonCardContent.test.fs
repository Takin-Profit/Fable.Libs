/// Auto-generated tests for ion-card-content
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-CONTENT TESTS
// ============================================================================

describe "Ion.cardContent" (fun () ->

    it "creates an ion-card-content element" (fun () ->
        let el = Ion.cardContent { "" }

        expect(el?tagName).toBe "ION-CARD-CONTENT")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.cardContent {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
