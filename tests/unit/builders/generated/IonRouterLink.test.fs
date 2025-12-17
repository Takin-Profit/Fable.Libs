/// Auto-generated tests for ion-router-link
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRouterLinkTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER-LINK TESTS
// ============================================================================

describe "Ion.routerLink" (fun () ->

    it "creates an ion-router-link element" (fun () ->
        let el = Ion.routerLink { "" }

        expect(el?tagName).toBe "ION-ROUTER-LINK")

    it "sets color attribute" (fun () ->
        let el =
            Ion.routerLink {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets href attribute" (fun () ->
        let el =
            Ion.routerLink {
                href "test-value"
                ""
            }

        expect(el?getAttribute "href").toBe "test-value")

    it "sets rel attribute" (fun () ->
        let el =
            Ion.routerLink {
                rel "test-value"
                ""
            }

        expect(el?getAttribute "rel").toBe "test-value")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.routerLink {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets target attribute" (fun () ->
        let el =
            Ion.routerLink {
                target "test-value"
                ""
            }

        expect(el?getAttribute "target").toBe "test-value"))
