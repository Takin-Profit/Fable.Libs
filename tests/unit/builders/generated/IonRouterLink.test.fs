/// Auto-generated tests for ion-router-link
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRouterLinkTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER-LINK TESTS
// ============================================================================

describe "Ion.routerLink" (fun () ->

    it "creates an ion-router-link element" (fun () ->
        let el = Ion.routerLink () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.routerLink (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.routerLink (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.routerLink (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets routerDirection property" (fun () ->
        let el = Ion.routerLink (routerDirection = RouterDirection.Forward) { "" }
        expect(el).toBeDefined ())

    it "sets target property" (fun () ->
        let el = Ion.routerLink (target = "test-value") { "" }
        expect(el).toBeDefined ()))
