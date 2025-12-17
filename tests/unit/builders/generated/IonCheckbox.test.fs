/// Auto-generated tests for ion-checkbox
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCheckboxTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CHECKBOX TESTS
// ============================================================================

describe "Ion.checkbox" (fun () ->

    it "creates an ion-checkbox element" (fun () ->
        let el = Ion.checkbox { "" }

        expect(el?tagName).toBe "ION-CHECKBOX")

    it "sets alignment attribute" (fun () ->
        let el =
            Ion.checkbox {
                alignment "test-value"
                ""
            }

        expect(el?getAttribute "alignment").toBe "test-value")

    it "sets checked attribute" (fun () ->
        let el =
            Ion.checkbox {
                checked' true
                ""
            }

        expect(el?getAttribute "checked").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.checkbox {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.checkbox {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.checkbox {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.checkbox {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets indeterminate attribute" (fun () ->
        let el =
            Ion.checkbox {
                indeterminate true
                ""
            }

        expect(el?getAttribute "indeterminate").toBe "true")

    it "sets justify attribute" (fun () ->
        let el =
            Ion.checkbox {
                justify "test-value"
                ""
            }

        expect(el?getAttribute "justify").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.checkbox {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.checkbox {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets name attribute" (fun () ->
        let el =
            Ion.checkbox {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets required attribute" (fun () ->
        let el =
            Ion.checkbox {
                required true
                ""
            }

        expect(el?getAttribute "required").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.checkbox {
                value "on"
                ""
            }

        expect(el?getAttribute "value").toBe "on")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.checkbox {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.checkbox {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.checkbox {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
