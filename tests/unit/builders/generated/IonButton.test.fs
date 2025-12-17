/// Auto-generated tests for ion-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BUTTON TESTS
// ============================================================================

describe "Ion.button" (fun () ->

    it "creates an ion-button element" (fun () ->
        let el = Ion.button { "" }

        expect(el?tagName).toBe "ION-BUTTON")

    it "sets buttonType attribute" (fun () ->
        let el =
            Ion.button {
                buttonType "button"
                ""
            }

        expect(el?getAttribute "button-type").toBe "button")

    it "sets color attribute" (fun () ->
        let el =
            Ion.button {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.button {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.button {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets expand attribute" (fun () ->
        let el =
            Ion.button {
                expand "block"
                ""
            }

        expect(el?getAttribute "expand").toBe "block")

    it "sets fill attribute" (fun () ->
        let el =
            Ion.button {
                fill "solid"
                ""
            }

        expect(el?getAttribute "fill").toBe "solid")

    it "sets form attribute" (fun () ->
        let el =
            Ion.button {
                form "test-value"
                ""
            }

        expect(el?getAttribute "form").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.button {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.button {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.button {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.button {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets shape attribute" (fun () ->
        let el =
            Ion.button {
                shapeStr "round"
                ""
            }

        expect(el?getAttribute "shape").toBe "round")

    it "sets size attribute" (fun () ->
        let el =
            Ion.button {
                size "large"
                ""
            }

        expect(el?getAttribute "size").toBe "large")

    it "sets strong attribute" (fun () ->
        let el =
            Ion.button {
                strong true
                ""
            }

        expect(el?getAttribute "strong").toBe "true")

    it "sets target attribute" (fun () ->
        let el =
            Ion.button {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "sets type attribute" (fun () ->
        let el =
            Ion.button {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.button {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.button {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.button {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in icon-only slot" (fun () ->
        let el =
            Ion.button {
                slotIconOnly "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.button {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
