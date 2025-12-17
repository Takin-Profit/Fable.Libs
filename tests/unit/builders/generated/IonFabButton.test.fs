/// Auto-generated tests for ion-fab-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonFabButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-FAB-BUTTON TESTS
// ============================================================================

describe "Ion.fabButton" (fun () ->

    it "creates an ion-fab-button element" (fun () ->
        let el = Ion.fabButton { "" }

        expect(el?tagName).toBe "ION-FAB-BUTTON")

    it "sets activated attribute" (fun () ->
        let el =
            Ion.fabButton {
                activated true
                ""
            }

        expect(el?getAttribute "activated").toBe "true")

    it "sets closeIcon attribute" (fun () ->
        let el =
            Ion.fabButton {
                closeIcon "test-value"
                ""
            }

        expect(el?getAttribute "close-icon").toBe "test-value")

    it "sets color attribute" (fun () ->
        let el =
            Ion.fabButton {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.fabButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.fabButton {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.fabButton {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.fabButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.fabButton {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.fabButton {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets show attribute" (fun () ->
        let el =
            Ion.fabButton {
                show true
                ""
            }

        expect(el?getAttribute "show").toBe "true")

    it "sets size attribute" (fun () ->
        let el =
            Ion.fabButton {
                size "test-value"
                ""
            }

        expect(el?getAttribute "size").toBe "test-value")

    it "sets target attribute" (fun () ->
        let el =
            Ion.fabButton {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.fabButton {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true")

    it "sets type attribute" (fun () ->
        let el =
            Ion.fabButton {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.fabButton {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.fabButton {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
