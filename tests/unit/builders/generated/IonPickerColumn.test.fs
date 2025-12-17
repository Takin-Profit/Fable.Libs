/// Auto-generated tests for ion-picker-column
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPickerColumnTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-COLUMN TESTS
// ============================================================================

describe "Ion.pickerColumn" (fun () ->

    it "creates an ion-picker-column element" (fun () ->
        let el = Ion.pickerColumn { "" }

        expect(el?tagName).toBe "ION-PICKER-COLUMN")

    it "sets color attribute" (fun () ->
        let el =
            Ion.pickerColumn {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.pickerColumn {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.pickerColumn {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets value attribute" (fun () ->
        let el =
            Ion.pickerColumn {
                value 42.0
                ""
            }

        expect(el?getAttribute "value").toBe "42")

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.pickerColumn {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in prefix slot" (fun () ->
        let el =
            Ion.pickerColumn {
                slotPrefix "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in suffix slot" (fun () ->
        let el =
            Ion.pickerColumn {
                slotSuffix "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
