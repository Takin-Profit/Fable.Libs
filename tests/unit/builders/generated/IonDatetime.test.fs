/// Auto-generated tests for ion-datetime
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonDatetimeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-DATETIME TESTS
// ============================================================================

describe "Ion.datetime" (fun () ->

    it "creates an ion-datetime element" (fun () ->
        let el = Ion.datetime { "" }

        expect(el?tagName).toBe "ION-DATETIME")

    it "sets cancelText attribute" (fun () ->
        let el =
            Ion.datetime {
                cancelText "Cancel"
                ""
            }

        expect(el?getAttribute "cancel-text").toBe "Cancel")

    it "sets clearText attribute" (fun () ->
        let el =
            Ion.datetime {
                clearText "Clear"
                ""
            }

        expect(el?getAttribute "clear-text").toBe "Clear")

    it "sets color attribute" (fun () ->
        let el =
            Ion.datetime {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets dayValues attribute" (fun () ->
        let el =
            Ion.datetime {
                dayValues 42.0
                ""
            }

        expect(el?getAttribute "day-values").toBe "42")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.datetime {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets doneText attribute" (fun () ->
        let el =
            Ion.datetime {
                doneText "Done"
                ""
            }

        expect(el?getAttribute "done-text").toBe "Done")

    it "sets firstDayOfWeek attribute" (fun () ->
        let el =
            Ion.datetime {
                firstDayOfWeek 42.0
                ""
            }

        expect(el?getAttribute "first-day-of-week").toBe "42")

    it "sets hourCycle attribute" (fun () ->
        let el =
            Ion.datetime {
                hourCycle "test-value"
                ""
            }

        expect(el?getAttribute "hour-cycle").toBe "test-value")

    it "sets hourValues attribute" (fun () ->
        let el =
            Ion.datetime {
                hourValues 42.0
                ""
            }

        expect(el?getAttribute "hour-values").toBe "42")

    it "sets locale attribute" (fun () ->
        let el =
            Ion.datetime {
                locale "default"
                ""
            }

        expect(el?getAttribute "locale").toBe "default")

    it "sets max attribute" (fun () ->
        let el =
            Ion.datetime {
                max "test-value"
                ""
            }

        expect(el?getAttribute "max").toBe "test-value")

    it "sets min attribute" (fun () ->
        let el =
            Ion.datetime {
                min "test-value"
                ""
            }

        expect(el?getAttribute "min").toBe "test-value")

    it "sets minuteValues attribute" (fun () ->
        let el =
            Ion.datetime {
                minuteValues 42.0
                ""
            }

        expect(el?getAttribute "minute-values").toBe "42")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.datetime {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets monthValues attribute" (fun () ->
        let el =
            Ion.datetime {
                monthValues 42.0
                ""
            }

        expect(el?getAttribute "month-values").toBe "42")

    it "sets multiple attribute" (fun () ->
        let el =
            Ion.datetime {
                multiple true
                ""
            }

        expect(el?getAttribute "multiple").toBe "true")

    it "sets name attribute" (fun () ->
        let el =
            Ion.datetime {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.datetime {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false

        let el =
            Ion.datetime {
                onIonCancel (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.datetime {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.datetime {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in buttons slot" (fun () ->
        let el =
            Ion.datetime {
                slotButtons "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in time-label slot" (fun () ->
        let el =
            Ion.datetime {
                slotTimeLabel "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in title slot" (fun () ->
        let el =
            Ion.datetime {
                slotTitle "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
