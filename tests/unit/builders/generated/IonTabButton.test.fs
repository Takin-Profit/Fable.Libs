/// Auto-generated tests for ion-tab-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTabButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TAB-BUTTON TESTS
// ============================================================================

describe "Ion.tabButton" (fun () ->

    it "creates an ion-tab-button element" (fun () ->
        let el = Ion.tabButton { "" }

        expect(el?tagName).toBe "ION-TAB-BUTTON")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.tabButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.tabButton {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.tabButton {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets layout attribute" (fun () ->
        let el =
            Ion.tabButton {
                layout "test-value"
                ""
            }

        expect(el?getAttribute "layout").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.tabButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.tabButton {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets selected attribute" (fun () ->
        let el =
            Ion.tabButton {
                selected true
                ""
            }

        expect(el?getAttribute "selected").toBe "true")

    it "sets tab attribute" (fun () ->
        let el =
            Ion.tabButton {
                tab "test-value"
                ""
            }

        expect(el?getAttribute "tab").toBe "test-value")

    it "sets target attribute" (fun () ->
        let el =
            Ion.tabButton {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value"))
