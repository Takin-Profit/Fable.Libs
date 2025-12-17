/// Auto-generated tests for ion-nav-link
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonNavLinkTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-NAV-LINK TESTS
// ============================================================================

describe "Ion.navLink" (fun () ->

    it "creates an ion-nav-link element" (fun () ->
        let el = Ion.navLink { "" }

        expect(el?tagName).toBe "ION-NAV-LINK")

    it "sets routerDirection attribute" (fun () ->
        let el =
            Ion.navLink {
                routerDirection RouterDirection.Forward
                ""
            }

        expect(el?getAttribute "router-direction").toBe "forward"))
