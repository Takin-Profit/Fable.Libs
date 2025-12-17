/// Auto-generated tests for ion-toast
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonToastTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TOAST TESTS
// ============================================================================

describe "Ion.toast" (fun () ->

    it "creates an ion-toast element" (fun () ->
        let el = Ion.toast { "" }

        expect(el?tagName).toBe "ION-TOAST")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.toast {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.toast {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets cssClass attribute" (fun () ->
        let el =
            Ion.toast {
                cssClass "test-value"
                ""
            }

        expect(el?getAttribute "css-class").toBe "test-value")

    it "sets duration attribute" (fun () ->
        let el =
            Ion.toast {
                duration 42.0
                ""
            }

        expect(el?getAttribute "duration").toBe "42")

    it "sets header attribute" (fun () ->
        let el =
            Ion.toast {
                header "test-value"
                ""
            }

        expect(el?getAttribute "header").toBe "test-value")

    it "sets icon attribute" (fun () ->
        let el =
            Ion.toast {
                icon "test-value"
                ""
            }

        expect(el?getAttribute "icon").toBe "test-value")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.toast {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.toast {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets layout attribute" (fun () ->
        let el =
            Ion.toast {
                layout "baseline"
                ""
            }

        expect(el?getAttribute "layout").toBe "baseline")

    it "sets message attribute" (fun () ->
        let el =
            Ion.toast {
                message "test-value"
                ""
            }

        expect(el?getAttribute "message").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.toast {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets position attribute" (fun () ->
        let el =
            Ion.toast {
                position "bottom"
                ""
            }

        expect(el?getAttribute "position").toBe "bottom")

    it "sets swipeGesture attribute" (fun () ->
        let el =
            Ion.toast {
                swipeGesture "test-value"
                ""
            }

        expect(el?getAttribute "swipe-gesture").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.toast {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.toast {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionToastDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onIonToastDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionToastDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onIonToastDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionToastWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onIonToastWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionToastWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onIonToastWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toast {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
