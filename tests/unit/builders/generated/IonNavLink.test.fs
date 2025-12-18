/// Auto-generated tests for ion-nav-link
/// Uses new function-based API: Ion.component (prop = value) { children }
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
        let el = Ion.navLink () { "" }
        expect(el).toBeDefined ())

    it "sets routerDirection property" (fun () ->
        let el = Ion.navLink (routerDirection = RouterDirection.Forward) { "" }
        expect(el).toBeDefined ()))
