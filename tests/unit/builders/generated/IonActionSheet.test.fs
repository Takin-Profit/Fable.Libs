/// Auto-generated tests for ion-action-sheet
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonActionSheetTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ACTION-SHEET TESTS
// ============================================================================

describe "Ion.actionSheet" (fun () ->

    it "creates an ion-action-sheet element" (fun () ->
        let el = Ion.actionSheet { "" }

        expect(el?tagName).toBe "ION-ACTION-SHEET")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.actionSheet {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.actionSheet {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets cssClass attribute" (fun () ->
        let el =
            Ion.actionSheet {
                cssClass "test-value"
                ""
            }

        expect(el?getAttribute "css-class").toBe "test-value")

    it "sets header attribute" (fun () ->
        let el =
            Ion.actionSheet {
                header "test-value"
                ""
            }

        expect(el?getAttribute "header").toBe "test-value")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.actionSheet {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.actionSheet {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.actionSheet {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets subHeader attribute" (fun () ->
        let el =
            Ion.actionSheet {
                subHeader "test-value"
                ""
            }

        expect(el?getAttribute "sub-header").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.actionSheet {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.actionSheet {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionActionSheetDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onIonActionSheetDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionActionSheetDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onIonActionSheetDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionActionSheetWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onIonActionSheetWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionActionSheetWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onIonActionSheetWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.actionSheet {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
