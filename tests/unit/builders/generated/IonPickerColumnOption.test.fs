/// Auto-generated tests for ion-picker-column-option
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPickerColumnOptionTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER-COLUMN-OPTION TESTS
// ============================================================================

describe "Ion.pickerColumnOption" (fun () ->

    it "creates an ion-picker-column-option element" (fun () ->
        let el = Ion.pickerColumnOption { "" }

        expect(el?tagName).toBe "ION-PICKER-COLUMN-OPTION")

    it "sets color attribute" (fun () ->
        let el =
            Ion.pickerColumnOption {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.pickerColumnOption {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.pickerColumnOption {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value"))
