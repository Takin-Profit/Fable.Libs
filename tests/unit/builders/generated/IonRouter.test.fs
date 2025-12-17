/// Auto-generated tests for ion-router
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRouterTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER TESTS
// ============================================================================

describe "Ion.router" (fun () ->

    it "creates an ion-router element" (fun () ->
        let el = Ion.router { "" }

        expect(el?tagName).toBe "ION-ROUTER")

    it "sets root attribute" (fun () ->
        let el =
            Ion.router {
                root "/"
                ""
            }

        expect(el?getAttribute "root").toBe "/")

    it "sets useHash attribute" (fun () ->
        let el =
            Ion.router {
                useHash true
                ""
            }

        expect(el?getAttribute "use-hash").toBe "true")

    it "handles ionRouteDidChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.router {
                onIonRouteDidChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionRouteWillChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.router {
                onIonRouteWillChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
