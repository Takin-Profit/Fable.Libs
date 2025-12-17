/// Auto-generated tests for ion-card-header
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD-HEADER TESTS
// ============================================================================

describe "Ion.cardHeader" (fun () ->

    it "creates an ion-card-header element" (fun () ->
        let el = Ion.cardHeader { "" }

        expect(el?tagName).toBe "ION-CARD-HEADER")

    it "sets color attribute" (fun () ->
        let el =
            Ion.cardHeader {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.cardHeader {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.cardHeader {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true"))
