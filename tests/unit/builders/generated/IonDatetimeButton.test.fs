/// Auto-generated tests for ion-datetime-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonDatetimeButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-DATETIME-BUTTON TESTS
// ============================================================================

describe "Ion.datetimeButton" (fun () ->

    it "creates an ion-datetime-button element" (fun () ->
        let el = Ion.datetimeButton { "" }

        expect(el?tagName).toBe "ION-DATETIME-BUTTON")

    it "sets color attribute" (fun () ->
        let el =
            Ion.datetimeButton {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets datetime attribute" (fun () ->
        let el =
            Ion.datetimeButton {
                datetime "test-value"
                ""
            }

        expect(el?getAttribute "datetime").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.datetimeButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.datetimeButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "accepts content in date-target slot" (fun () ->
        let el =
            Ion.datetimeButton {
                slotDateTarget "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in time-target slot" (fun () ->
        let el =
            Ion.datetimeButton {
                slotTimeTarget "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
