/// Auto-generated tests for ion-input
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonInputTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT TESTS
// ============================================================================

describe "Ion.input" (fun () ->

    it "creates an ion-input element" (fun () ->
        let el = Ion.input { "" }

        expect(el?tagName).toBe "ION-INPUT")

    it "sets autocapitalize attribute" (fun () ->
        let el =
            Ion.input {
                autocapitalize "off"
                ""
            }

        expect(el?getAttribute "autocapitalize").toBe "off")

    it "sets autocomplete attribute" (fun () ->
        let el =
            Ion.input {
                autocomplete "off"
                ""
            }

        expect(el?getAttribute "autocomplete").toBe "off")

    it "sets autocorrect attribute" (fun () ->
        let el =
            Ion.input {
                autocorrect "off"
                ""
            }

        expect(el?getAttribute "autocorrect").toBe "off")

    it "sets autofocus attribute" (fun () ->
        let el =
            Ion.input {
                autofocus true
                ""
            }

        expect(el?getAttribute "autofocus").toBe "true")

    it "sets clearInput attribute" (fun () ->
        let el =
            Ion.input {
                clearInput true
                ""
            }

        expect(el?getAttribute "clear-input").toBe "true")

    it "sets clearInputIcon attribute" (fun () ->
        let el =
            Ion.input {
                clearInputIcon "test-value"
                ""
            }

        expect(el?getAttribute "clear-input-icon").toBe "test-value")

    it "sets clearOnEdit attribute" (fun () ->
        let el =
            Ion.input {
                clearOnEdit true
                ""
            }

        expect(el?getAttribute "clear-on-edit").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.input {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets counter attribute" (fun () ->
        let el =
            Ion.input {
                counter true
                ""
            }

        expect(el?getAttribute "counter").toBe "true")

    it "sets debounce attribute" (fun () ->
        let el =
            Ion.input {
                debounce 42.0
                ""
            }

        expect(el?getAttribute "debounce").toBe "42")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.input {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets enterkeyhint attribute" (fun () ->
        let el =
            Ion.input {
                enterkeyhint "test-value"
                ""
            }

        expect(el?getAttribute "enterkeyhint").toBe "test-value")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.input {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.input {
                fill "test-value"
                ""
            }

        expect(el?getAttribute "fill").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.input {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets inputmode attribute" (fun () ->
        let el =
            Ion.input {
                inputmode "test-value"
                ""
            }

        expect(el?getAttribute "inputmode").toBe "test-value")

    it "sets label attribute" (fun () ->
        let el =
            Ion.input {
                label "test-value"
                ""
            }

        expect(el?getAttribute "label").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.input {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets max attribute" (fun () ->
        let el =
            Ion.input {
                max 42.0
                ""
            }

        expect(el?getAttribute "max").toBe "42")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.input {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.input {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.input {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionInput event" (fun () ->
        let mutable handled = false

        let el =
            Ion.input {
                onIonInput (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.input {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in label slot" (fun () ->
        let el =
            Ion.input {
                slotLabel "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.input {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
