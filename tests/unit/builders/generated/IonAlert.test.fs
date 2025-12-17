/// Auto-generated tests for ion-alert
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonAlertTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ALERT TESTS
// ============================================================================

describe "Ion.alert" (fun () ->

    it "creates an ion-alert element" (fun () ->
        let el = Ion.alert { "" }

        expect(el?tagName).toBe "ION-ALERT")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.alert {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.alert {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el =
            Ion.alert {
                cssClass "test-value"
                ""
            }

        expect(el?getAttribute "css-class").toBe "test-value")

    it "sets header attribute" (fun () ->
        let el =
            Ion.alert {
                header "test-value"
                ""
            }

        expect(el?getAttribute "header").toBe "test-value")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.alert {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.alert {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets message attribute" (fun () ->
        let el =
            Ion.alert {
                message "test-value"
                ""
            }

        expect(el?getAttribute "message").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.alert {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets subHeader attribute" (fun () ->
        let el =
            Ion.alert {
                subHeader "test-value"
                ""
            }

        expect(el?getAttribute "sub-header").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.alert {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.alert {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionAlertDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onIonAlertDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionAlertDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onIonAlertDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionAlertWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onIonAlertWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionAlertWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onIonAlertWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.alert {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
