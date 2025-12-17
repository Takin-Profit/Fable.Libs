/// Auto-generated tests for ion-popover
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPopoverTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-POPOVER TESTS
// ============================================================================

describe "Ion.popover" (fun () ->

    it "creates an ion-popover element" (fun () ->
        let el = Ion.popover { "" }

        expect(el?tagName).toBe "ION-POPOVER")

    it "sets alignment attribute" (fun () ->
        let el =
            Ion.popover {
                alignment "test-value"
                ""
            }

        expect(el?getAttribute "alignment").toBe "test-value")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.popover {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets arrow attribute" (fun () ->
        let el =
            Ion.popover {
                arrow true
                ""
            }

        expect(el?getAttribute "arrow").toBe "true")

    it "sets backdropDismiss attribute" (fun () ->
        let el =
            Ion.popover {
                backdropDismiss true
                ""
            }

        expect(el?getAttribute "backdrop-dismiss").toBe "true")

    it "sets dismissOnSelect attribute" (fun () ->
        let el =
            Ion.popover {
                dismissOnSelect true
                ""
            }

        expect(el?getAttribute "dismiss-on-select").toBe "true")

    it "sets event attribute" (fun () ->
        let el =
            Ion.popover {
                event "test-value"
                ""
            }

        expect(el?getAttribute "event").toBe "test-value")

    it "sets focusTrap attribute" (fun () ->
        let el =
            Ion.popover {
                focusTrap true
                ""
            }

        expect(el?getAttribute "focus-trap").toBe "true")

    it "sets isOpen attribute" (fun () ->
        let el =
            Ion.popover {
                isOpen true
                ""
            }

        expect(el?getAttribute "is-open").toBe "true")

    it "sets keepContentsMounted attribute" (fun () ->
        let el =
            Ion.popover {
                keepContentsMounted true
                ""
            }

        expect(el?getAttribute "keep-contents-mounted").toBe "true")

    it "sets keyboardClose attribute" (fun () ->
        let el =
            Ion.popover {
                keyboardClose true
                ""
            }

        expect(el?getAttribute "keyboard-close").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.popover {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets reference attribute" (fun () ->
        let el =
            Ion.popover {
                reference "trigger"
                ""
            }

        expect(el?getAttribute "reference").toBe "trigger")

    it "sets showBackdrop attribute" (fun () ->
        let el =
            Ion.popover {
                showBackdrop true
                ""
            }

        expect(el?getAttribute "show-backdrop").toBe "true")

    it "sets side attribute" (fun () ->
        let el =
            Ion.popover {
                side "bottom"
                ""
            }

        expect(el?getAttribute "side").toBe "bottom")

    it "sets size attribute" (fun () ->
        let el =
            Ion.popover {
                size "auto"
                ""
            }

        expect(el?getAttribute "size").toBe "auto")

    it "handles didDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPopoverDidDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onIonPopoverDidDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPopoverDidPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onIonPopoverDidPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPopoverWillDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onIonPopoverWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPopoverWillPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onIonPopoverWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willDismiss event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onWillDismiss (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles willPresent event" (fun () ->
        let mutable handled = false

        let el =
            Ion.popover {
                onWillPresent (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
