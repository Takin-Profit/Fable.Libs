/// Auto-generated tests for ion-menu-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonMenuButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MENU-BUTTON TESTS
// ============================================================================

describe "Ion.menuButton" (fun () ->

    it "creates an ion-menu-button element" (fun () ->
        let el = Ion.menuButton { "" }

        expect(el?tagName).toBe "ION-MENU-BUTTON")

    it "sets autoHide attribute" (fun () ->
        let el =
            Ion.menuButton {
                autoHide true
                ""
            }

        expect(el?getAttribute "auto-hide").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.menuButton {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.menuButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets menu attribute" (fun () ->
        let el =
            Ion.menuButton {
                menu "test-value"
                ""
            }

        expect(el?getAttribute "menu").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.menuButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets type attribute" (fun () ->
        let el =
            Ion.menuButton {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button"))
