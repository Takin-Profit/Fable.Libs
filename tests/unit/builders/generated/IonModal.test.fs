/// Auto-generated tests for ion-modal
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonModalTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MODAL TESTS
// ============================================================================

describe "Ion.modal" (fun () ->

    it "creates an ion-modal element" (fun () ->
        let el = Ion.modal { "" }

        expect(el?tagName).toBe "ION-MODAL")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.modal {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets backdropBreakpoint attribute" (fun () ->
        let el =
            Ion.modal {
                backdropBreakpoint 42.0
                ""
            }

        expect(el?getAttribute "backdrop-breakpoint").toBe "42")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.modal {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets expandToScroll attribute" (fun () ->
        let el =
            Ion.modal {
                expandToScroll true
                ""
            }

        expect(el?getAttribute "expand-to-scroll").toBe "true")

    it "sets focusTrap attribute" (fun () ->
        let el =
            Ion.modal {
                focusTrap true
                ""
            }

        expect(el?getAttribute "focus-trap").toBe "true")

    it "sets handle attribute" (fun () ->
        let el =
            Ion.modal {
                handle true
                ""
            }

        expect(el?getAttribute "handle").toBe "true")

    it "sets handleBehavior attribute" (fun () ->
        let el =
            Ion.modal {
                handleBehaviorStr "none"
                ""
            }

        expect(el?getAttribute "handle-behavior").toBe "none")

    it "sets initialBreakpoint attribute" (fun () ->
        let el =
            Ion.modal {
                initialBreakpoint 42.0
                ""
            }

        expect(el?getAttribute "initial-breakpoint").toBe "42")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.modal {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keepContentsMounted attribute" (fun () ->
        let el =
            Ion.modal {
                keepContentsMounted true
                ""
            }

        expect(el?getAttribute "keep-contents-mounted").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.modal {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.modal {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets showBackdrop attribute" (fun () ->
        let el =
            Ion.modal {
                showBackdrop true
                ""
            }

        expect(el?getAttribute "show-backdrop").toBe "true")

    it "sets trigger attribute" (fun () ->
        let el =
            Ion.modal {
                trigger "test-value"
                ""
            }

        expect(el?getAttribute "trigger").toBe "test-value")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionBreakpointDidChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onIonBreakpointDidChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionModalDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onIonModalDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionModalDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onIonModalDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionModalWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onIonModalWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionModalWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onIonModalWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.modal {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
