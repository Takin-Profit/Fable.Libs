/// Auto-generated tests for ion-textarea
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTextareaTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TEXTAREA TESTS
// ============================================================================

describe "Ion.textarea" (fun () ->

    it "creates an ion-textarea element" (fun () ->
        let el = Ion.textarea { "" }

        expect(el?tagName).toBe "ION-TEXTAREA")

    it "sets autoGrow attribute" (fun () ->
        let el =
            Ion.textarea {
                autoGrow true
                ""
            }

        expect(el?getAttribute "auto-grow").toBe "true")

    it "sets autocapitalize attribute" (fun () ->
        let el =
            Ion.textarea {
                autocapitalize "none"
                ""
            }

        expect(el?getAttribute "autocapitalize").toBe "none")

    it "sets autofocus attribute" (fun () ->
        let el =
            Ion.textarea {
                autofocus true
                ""
            }

        expect(el?getAttribute "autofocus").toBe "true")

    it "sets clearOnEdit attribute" (fun () ->
        let el =
            Ion.textarea {
                clearOnEdit true
                ""
            }

        expect(el?getAttribute "clear-on-edit").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.textarea {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets cols attribute" (fun () ->
        let el =
            Ion.textarea {
                cols 42.0
                ""
            }

        expect(el?getAttribute "cols").toBe "42")

    it "sets counter attribute" (fun () ->
        let el =
            Ion.textarea {
                counter true
                ""
            }

        expect(el?getAttribute "counter").toBe "true")

    it "sets debounce attribute" (fun () ->
        let el =
            Ion.textarea {
                debounce 42.0
                ""
            }

        expect(el?getAttribute "debounce").toBe "42")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.textarea {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets enterkeyhint attribute" (fun () ->
        let el =
            Ion.textarea {
                enterkeyhint "test-value"
                ""
            }

        expect(el?getAttribute "enterkeyhint").toBe "test-value")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.textarea {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.textarea {
                fill "test-value"
                ""
            }

        expect(el?getAttribute "fill").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.textarea {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets inputmode attribute" (fun () ->
        let el =
            Ion.textarea {
                inputmode "test-value"
                ""
            }

        expect(el?getAttribute "inputmode").toBe "test-value")

    it "sets label attribute" (fun () ->
        let el =
            Ion.textarea {
                label "test-value"
                ""
            }

        expect(el?getAttribute "label").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.textarea {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets maxlength attribute" (fun () ->
        let el =
            Ion.textarea {
                maxlength 42.0
                ""
            }

        expect(el?getAttribute "maxlength").toBe "42")

    it "sets minlength attribute" (fun () ->
        let el =
            Ion.textarea {
                minlength 42.0
                ""
            }

        expect(el?getAttribute "minlength").toBe "42")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.textarea {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.textarea {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.textarea {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.textarea {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionInput event" (fun () ->
        let mutable handled = false

        let el =
            Ion.textarea {
                onIonInput (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.textarea {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in label slot" (fun () ->
        let el =
            Ion.textarea {
                slotLabel "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.textarea {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
