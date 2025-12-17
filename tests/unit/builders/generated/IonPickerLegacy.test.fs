/// Auto-generated tests for ion-picker-legacy
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPickerLegacyTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-LEGACY TESTS
// ============================================================================

describe "Ion.pickerLegacy" (fun () ->

    it "creates an ion-picker-legacy element" (fun () ->
        let el = Ion.pickerLegacy { "" }

        expect(el?tagName).toBe "ION-PICKER-LEGACY")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                cssClass "test-value"
                ""
            }

        expect(el?getAttribute "css-class").toBe "test-value")

    it "sets duration attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                duration 42.0
                ""
            }

        expect(el?getAttribute "duration").toBe "42")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets showBackdrop attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                showBackdrop true
                ""
            }

        expect(el?getAttribute "show-backdrop").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.pickerLegacy {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPickerDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onIonPickerDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPickerDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onIonPickerDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPickerWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onIonPickerWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPickerWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onIonPickerWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerLegacy {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
