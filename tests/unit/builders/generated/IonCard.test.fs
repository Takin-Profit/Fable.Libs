/// Auto-generated tests for ion-card
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonCardTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CARD TESTS
// ============================================================================

describe "Ion.card" (fun () ->

    it "creates an ion-card element" (fun () ->
        let el = Ion.card { "" }

        expect(el?tagName).toBe "ION-CARD")

    it "sets button attribute" (fun () ->
        let el =
            Ion.card {
                button true
                ""
            }

        expect(el?getAttribute "button").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.card {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.card {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.card {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.card {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.card {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.card {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.card {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets target attribute" (fun () ->
        let el =
            Ion.card {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "sets type attribute" (fun () ->
        let el =
            Ion.card {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button"))
