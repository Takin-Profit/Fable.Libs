/// Auto-generated tests for ion-item
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM TESTS
// ============================================================================

describe "Ion.item" (fun () ->

    it "creates an ion-item element" (fun () ->
        let el = Ion.item { "" }

        expect(el?tagName).toBe "ION-ITEM")

    it "sets button attribute" (fun () ->
        let el =
            Ion.item {
                button true
                ""
            }

        expect(el?getAttribute "button").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.item {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets detail attribute" (fun () ->
        let el =
            Ion.item {
                detail true
                ""
            }

        expect(el?getAttribute "detail").toBe "true")

    it "sets detailIcon attribute" (fun () ->
        let el =
            Ion.item {
                detailIcon "test-value"
                ""
            }

        expect(el?getAttribute "detail-icon").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.item {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.item {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.item {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets lines attribute" (fun () ->
        let el =
            Ion.item {
                lines "test-value"
                ""
            }

        expect(el?getAttribute "lines").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.item {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.item {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.item {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets target attribute" (fun () ->
        let el =
            Ion.item {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "sets type attribute" (fun () ->
        let el =
            Ion.item {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button")

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.item {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.item {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
