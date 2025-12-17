/// Auto-generated tests for ion-accordion
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonAccordionTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ACCORDION TESTS
// ============================================================================

describe "Ion.accordion" (fun () ->

    it "creates an ion-accordion element" (fun () ->
        let el = Ion.accordion { "" }

        expect(el?tagName).toBe "ION-ACCORDION")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.accordion {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.accordion {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets readonly attribute" (fun () ->
        let el =
            Ion.accordion {
                readonly true
                ""
            }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets toggleIcon attribute" (fun () ->
        let el =
            Ion.accordion {
                toggleIcon "test-value"
                ""
            }

        expect(el?getAttribute "toggle-icon").toBe "test-value")

    it "sets toggleIconSlot attribute" (fun () ->
        let el =
            Ion.accordion {
                toggleIconSlot "end"
                ""
            }

        expect(el?getAttribute "toggle-icon-slot").toBe "end")

    it "sets value attribute" (fun () ->
        let el =
            Ion.accordion {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value")

    it "accepts content in content slot" (fun () ->
        let el =
            Ion.accordion {
                slotContent "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in header slot" (fun () ->
        let el =
            Ion.accordion {
                slotHeader "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
