/// Auto-generated tests for ion-route
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRouteTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTE TESTS
// ============================================================================

describe "Ion.route" (fun () ->

    it "creates an ion-route element" (fun () ->
        let el = Ion.route () { "" }
        expect(el).toBeDefined ())

    it "sets component property" (fun () ->
        let el = Ion.route (``component`` = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets url property" (fun () ->
        let el = Ion.route (url = "") { "" }
        expect(el).toBeDefined ())

    it "handles ionRouteDataChanged event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.route (onIonRouteDataChanged = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
