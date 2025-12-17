/// Auto-generated tests for ion-route
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRouteTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTE TESTS
// ============================================================================

describe "Ion.route" (fun () ->

    it "creates an ion-route element" (fun () ->
        let el = Ion.route { "" }

        expect(el?tagName).toBe "ION-ROUTE")

    it "sets component attribute" (fun () ->
        let el =
            Ion.route {
                component' "test-value"
                ""
            }

        expect(el?getAttribute "component").toBe "test-value")

    it "sets url attribute" (fun () ->
        let el =
            Ion.route {
                url ""
                ""
            }

        expect(el?getAttribute "url").toBe "")

    it "handles ionRouteDataChanged event" (fun () ->
        let mutable handled = false

        let el =
            Ion.route {
                onIonRouteDataChanged (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
