/// Auto-generated tests for ion-select-option
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSelectOptionTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SELECT-OPTION TESTS
// ============================================================================

describe "Ion.selectOption" (fun () ->

    it "creates an ion-select-option element" (fun () ->
        let el = Ion.selectOption { "" }

        expect(el?tagName).toBe "ION-SELECT-OPTION")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.selectOption {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.selectOption {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value"))
