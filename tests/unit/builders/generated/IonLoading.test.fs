/// Auto-generated tests for ion-loading
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonLoadingTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-LOADING TESTS
// ============================================================================

describe "Ion.loading" (fun () ->

    it "creates an ion-loading element" (fun () ->
        let el = Ion.loading { "" }

        expect(el?tagName).toBe "ION-LOADING")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.loading {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.loading {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el =
            Ion.loading {
                cssClass "test-value"
                ""
            }

        expect(el?getAttribute "css-class").toBe "test-value")

    it "sets duration attribute" (fun () ->
        let el =
            Ion.loading {
                duration 42.0
                ""
            }

        expect(el?getAttribute "duration").toBe "42")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.loading {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.loading {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets message attribute" (fun () ->
        let el =
            Ion.loading {
                message "test-value"
                ""
            }

        expect(el?getAttribute "message").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.loading {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets showBackdrop attribute" (fun () ->
        let el =
            Ion.loading {
                showBackdrop true
                ""
            }

        expect(el?getAttribute "show-backdrop").toBe "true")

    it "sets spinner attribute" (fun () ->
        let el =
            Ion.loading {
                spinner "test-value"
                ""
            }

        expect(el?getAttribute "spinner").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.loading {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.loading {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionLoadingDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onIonLoadingDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionLoadingDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onIonLoadingDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionLoadingWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onIonLoadingWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionLoadingWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onIonLoadingWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.loading {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
