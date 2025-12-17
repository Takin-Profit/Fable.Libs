/// Auto-generated tests for ion-picker
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonPickerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER TESTS
// ============================================================================

describe "Ion.picker" (fun () ->

    it "creates an ion-picker element" (fun () ->
        let el = Ion.picker { "" }

        expect(el?tagName).toBe "ION-PICKER")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.picker {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
