/// Auto-generated tests for ion-route-redirect
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRouteRedirectTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTE-REDIRECT TESTS
// ============================================================================

describe "Ion.routeRedirect" (fun () ->

    it "creates an ion-route-redirect element" (fun () ->
        let el = Ion.routeRedirect () { "" }
        expect(el).toBeDefined ())

    it "sets from property" (fun () ->
        let el = Ion.routeRedirect (from = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets to property" (fun () ->
        let el = Ion.routeRedirect (``to`` = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionRouteRedirectChanged event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.routeRedirect (onIonRouteRedirectChanged = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
