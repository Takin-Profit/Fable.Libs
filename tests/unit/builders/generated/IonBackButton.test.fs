/// Auto-generated tests for ion-back-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBackButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BACK-BUTTON TESTS
// ============================================================================

describe "Ion.backButton" (fun () ->

    it "creates an ion-back-button element" (fun () ->
        let el = Ion.backButton { "" }

        expect(el?tagName).toBe "ION-BACK-BUTTON")

    it "sets color attribute" (fun () ->
        let el =
            Ion.backButton {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets defaultHref attribute" (fun () ->
        let el =
            Ion.backButton {
                defaultHref "test-value"
                ""
            }

        expect(el?getAttribute "default-href").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.backButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets icon attribute" (fun () ->
        let el =
            Ion.backButton {
                icon "test-value"
                ""
            }

        expect(el?getAttribute "icon").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.backButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets text attribute" (fun () ->
        let el =
            Ion.backButton {
                text "test-value"
                ""
            }

        expect(el?getAttribute "text").toBe "test-value")

    it "sets type attribute" (fun () ->
        let el =
            Ion.backButton {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button"))
