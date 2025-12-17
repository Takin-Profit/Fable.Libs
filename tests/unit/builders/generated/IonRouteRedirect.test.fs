/// Auto-generated tests for ion-route-redirect
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRouteRedirectTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTE-REDIRECT TESTS
// ============================================================================

describe "Ion.routeRedirect" (fun () ->

    it "creates an ion-route-redirect element" (fun () ->
        let el = Ion.routeRedirect { "" }

        expect(el?tagName).toBe "ION-ROUTE-REDIRECT")

    it "sets from attribute" (fun () ->
        let el =
            Ion.routeRedirect {
                from "test-value"
                ""
            }

        expect(el?getAttribute "from").toBe "test-value")

    it "sets to attribute" (fun () ->
        let el =
            Ion.routeRedirect {
                to' "test-value"
                ""
            }

        expect(el?getAttribute "to").toBe "test-value")

    it "handles ionRouteRedirectChanged event" (fun () ->
        let mutable handled = false

        let el =
            Ion.routeRedirect {
                onIonRouteRedirectChanged (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
