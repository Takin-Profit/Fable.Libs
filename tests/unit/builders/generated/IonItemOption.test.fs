/// Auto-generated tests for ion-item-option
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemOptionTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-OPTION TESTS
// ============================================================================

describe "Ion.itemOption" (fun () ->

    it "creates an ion-item-option element" (fun () ->
        let el = Ion.itemOption { "" }

        expect(el?tagName).toBe "ION-ITEM-OPTION")

    it "sets color attribute" (fun () ->
        let el =
            Ion.itemOption {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.itemOption {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.itemOption {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets expandable attribute" (fun () ->
        let el =
            Ion.itemOption {
                expandable true
                ""
            }

        expect(el?getAttribute "expandable").toBe "true")

    it "sets href attribute" (fun () ->
        let el =
            Ion.itemOption {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.itemOption {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.itemOption {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets target attribute" (fun () ->
        let el =
            Ion.itemOption {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "sets type attribute" (fun () ->
        let el =
            Ion.itemOption {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button")

    it "accepts content in bottom slot" (fun () ->
        let el =
            Ion.itemOption {
                slotBottom "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.itemOption {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in icon-only slot" (fun () ->
        let el =
            Ion.itemOption {
                slotIconOnly "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.itemOption {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in top slot" (fun () ->
        let el =
            Ion.itemOption {
                slotTop "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
