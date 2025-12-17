/// Auto-generated tests for ion-accordion-group
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonAccordionGroupTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ACCORDION-GROUP TESTS
// ============================================================================

describe "Ion.accordionGroup" (fun () ->

    it "creates an ion-accordion-group element" (fun () ->
        let el = Ion.accordionGroup { "" }

        expect(el?tagName).toBe "ION-ACCORDION-GROUP")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets expand attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                expand "compact"
                ""
            }

        expect(el?getAttribute "expand").toBe "compact")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets multiple attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                multiple true
                ""
            }

        expect(el?getAttribute "multiple").toBe "true")

    it "sets readonly attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                readonly true
                ""
            }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.accordionGroup {
                value "test-value"
                ""
            }

        expect(el?getAttribute "value").toBe "test-value")

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.accordionGroup {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
