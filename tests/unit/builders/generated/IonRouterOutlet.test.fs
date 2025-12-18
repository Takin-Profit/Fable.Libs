/// Auto-generated tests for ion-router-outlet
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRouterOutletTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROUTER-OUTLET TESTS
// ============================================================================

describe "Ion.routerOutlet" (fun () ->

    it "creates an ion-router-outlet element" (fun () ->
        let el = Ion.routerOutlet () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.routerOutlet (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.routerOutlet (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
