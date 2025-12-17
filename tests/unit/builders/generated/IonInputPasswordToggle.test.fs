/// Auto-generated tests for ion-input-password-toggle
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonInputPasswordToggleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT-PASSWORD-TOGGLE TESTS
// ============================================================================

describe "Ion.inputPasswordToggle" (fun () ->

    it "creates an ion-input-password-toggle element" (fun () ->
        let el = Ion.inputPasswordToggle { "" }

        expect(el?tagName).toBe "ION-INPUT-PASSWORD-TOGGLE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.inputPasswordToggle {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets hideIcon attribute" (fun () ->
        let el =
            Ion.inputPasswordToggle {
                hideIcon "test-value"
                ""
            }

        expect(el?getAttribute "hide-icon").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.inputPasswordToggle {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets showIcon attribute" (fun () ->
        let el =
            Ion.inputPasswordToggle {
                showIcon "test-value"
                ""
            }

        expect(el?getAttribute "show-icon").toBe "test-value"))
