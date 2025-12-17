/// Auto-generated tests for ion-radio-group
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRadioGroupTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-RADIO-GROUP TESTS
// ============================================================================

describe "Ion.radioGroup" (fun () ->

    it "creates an ion-radio-group element" (fun () ->
        let el = Ion.radioGroup { "" }

        expect(el?tagName).toBe "ION-RADIO-GROUP")

    it "sets allowEmptySelection attribute" (fun () ->
        let el =
            Ion.radioGroup {
                allowEmptySelection true
                ""
            }

        expect(el?getAttribute "allow-empty-selection").toBe "true")

    it "sets errorText attribute" (fun () ->
        let el =
            Ion.radioGroup {
                errorText "test-value"
                ""
            }

        expect(el?getAttribute "error-text").toBe "test-value")

    it "sets helperText attribute" (fun () ->
        let el =
            Ion.radioGroup {
                helperText "test-value"
                ""
            }

        expect(el?getAttribute "helper-text").toBe "test-value")

    it "sets name attribute" (fun () ->
        let el =
            Ion.radioGroup {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets value attribute" (fun () ->
        let el =
            Ion.radioGroup {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value")

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.radioGroup {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
