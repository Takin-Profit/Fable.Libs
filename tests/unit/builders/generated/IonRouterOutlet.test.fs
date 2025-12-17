/// Auto-generated tests for ion-router-outlet
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRouterOutletTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER-OUTLET TESTS
// ============================================================================

describe "Ion.routerOutlet" (fun () ->

    it "creates an ion-router-outlet element" (fun () ->
        let el = Ion.routerOutlet { "" }

        expect(el?tagName).toBe "ION-ROUTER-OUTLET")

    it "sets animated attribute" (fun () ->
        let el =
            Ion.routerOutlet {
                animated true
                ""
            }

        expect(el?getAttribute "animated").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.routerOutlet {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
