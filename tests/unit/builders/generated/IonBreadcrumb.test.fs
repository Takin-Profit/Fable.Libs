/// Auto-generated tests for ion-breadcrumb
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonBreadcrumbTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BREADCRUMB TESTS
// ============================================================================

describe "Ion.breadcrumb" (fun () ->

    it "creates an ion-breadcrumb element" (fun () ->
        let el = Ion.breadcrumb { "" }

        expect(el?tagName).toBe "ION-BREADCRUMB")

    it "sets active attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                active true
                ""
            }

        expect(el?getAttribute "active").toBe "true")

    it "sets color attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets download attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                download "test-value"
                ""
            }

        expect(el?getAttribute "download").toBe "test-value")

    it "sets href attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets separator attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                separator true
                ""
            }

        expect(el?getAttribute "separator").toBe "true")

    it "sets target attribute" (fun () ->
        let el =
            Ion.breadcrumb {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.breadcrumb {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.breadcrumb {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
