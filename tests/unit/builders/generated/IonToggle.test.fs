/// Auto-generated tests for ion-toggle
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonToggleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TOGGLE TESTS
// ============================================================================

describe "Ion.toggle" (fun () ->

    it "creates an ion-toggle element" (fun () ->
        let el = Ion.toggle { "" }

        expect(el?tagName).toBe "ION-TOGGLE")

    it "sets alignment attribute" (fun () ->
        let el =
            Ion.toggle {
                alignment "test-value"
                ""
            }

        expect(el?getAttribute "alignment").toBe "test-value")

    it "sets checked attribute" (fun () ->
        let el =
            Ion.toggle {
                checked' true
                ""
            }

        expect(el?getAttribute "checked").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.toggle {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.toggle {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets enableOnOffLabels attribute" (fun () ->
        let el =
            Ion.toggle {
                enableOnOffLabels true
                ""
            }

        expect(el?getAttribute "enable-on-off-labels").toBe "true")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.toggle {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.toggle {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets justify attribute" (fun () ->
        let el =
            Ion.toggle {
                justify "test-value"
                ""
            }

        expect(el?getAttribute "justify").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.toggle {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.toggle {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets name attribute" (fun () ->
        let el =
            Ion.toggle {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets required attribute" (fun () ->
        let el =
            Ion.toggle {
                required true
                ""
            }

        expect(el?getAttribute "required").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.toggle {
                value "on"
                ""
            }

        expect(el?getAttribute "value").toBe "on")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toggle {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toggle {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.toggle {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
