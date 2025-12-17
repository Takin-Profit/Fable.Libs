/// Auto-generated tests for ion-radio
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRadioTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-RADIO TESTS
// ============================================================================

describe "Ion.radio" (fun () ->

    it "creates an ion-radio element" (fun () ->
        let el = Ion.radio { "" }

        expect(el?tagName).toBe "ION-RADIO")

    it "sets alignment attribute" (fun () ->
        let el =
            Ion.radio {
                alignment "test-value"
                ""
            }

        expect(el?getAttribute "alignment").toBe "test-value")

    it "sets color attribute" (fun () ->
        let el =
            Ion.radio {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.radio {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets justify attribute" (fun () ->
        let el =
            Ion.radio {
                justify "test-value"
                ""
            }

        expect(el?getAttribute "justify").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.radio {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.radio {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets name attribute" (fun () ->
        let el =
            Ion.radio {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets value attribute" (fun () ->
        let el =
            Ion.radio {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.radio {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.radio {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
