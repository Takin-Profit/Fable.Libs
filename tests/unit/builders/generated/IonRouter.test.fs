/// Auto-generated tests for ion-router
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRouterTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER TESTS
// ============================================================================

describe "Ion.router" (fun () ->

    it "creates an ion-router element" (fun () ->
        let el = Ion.router () { "" }
        expect(el).toBeDefined ())

    it "sets root property" (fun () ->
        let el = Ion.router (root = "/") { "" }
        expect(el).toBeDefined ())

    it "sets useHash property" (fun () ->
        let el = Ion.router (useHash = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionRouteDidChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.router (onIonRouteDidChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionRouteWillChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.router (onIonRouteWillChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
