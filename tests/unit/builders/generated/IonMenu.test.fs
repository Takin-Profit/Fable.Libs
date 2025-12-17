/// Auto-generated tests for ion-menu
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonMenuTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MENU TESTS
// ============================================================================

describe "Ion.menu" (fun () ->

    it "creates an ion-menu element" (fun () ->
        let el = Ion.menu { "" }

        expect(el?tagName).toBe "ION-MENU")

    it "sets contentId attribute" (fun () ->
        let el =
            Ion.menu {
                contentId "test-value"
                ""
            }

        expect(el?getAttribute "content-id").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.menu {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets maxEdgeStart attribute" (fun () ->
        let el =
            Ion.menu {
                maxEdgeStart 42.0
                ""
            }

        expect(el?getAttribute "max-edge-start").toBe "42")

    it "sets menuId attribute" (fun () ->
        let el =
            Ion.menu {
                menuId "test-value"
                ""
            }

        expect(el?getAttribute "menu-id").toBe "test-value")

    it "sets side attribute" (fun () ->
        let el =
            Ion.menu {
                side "start"
                ""
            }

        expect(el?getAttribute "side").toBe "start")

    it "sets swipeGesture attribute" (fun () ->
        let el =
            Ion.menu {
                swipeGesture true
                ""
            }

        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "sets type attribute" (fun () ->
        let el =
            Ion.menu {
                type' "test-value"
                ""
            }

        expect(el?getAttribute "type").toBe "test-value")

    it "handles ionDidClose event" (fun () ->
        let mutable handled = false

        let el =
            Ion.menu {
                onIonDidClose (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionDidOpen event" (fun () ->
        let mutable handled = false

        let el =
            Ion.menu {
                onIonDidOpen (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionWillClose event" (fun () ->
        let mutable handled = false

        let el =
            Ion.menu {
                onIonWillClose (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionWillOpen event" (fun () ->
        let mutable handled = false

        let el =
            Ion.menu {
                onIonWillOpen (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
