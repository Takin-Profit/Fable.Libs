/// Auto-generated tests for ion-fab-list
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonFabListTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-FAB-LIST TESTS
// ============================================================================

describe "Ion.fabList" (fun () ->

    it "creates an ion-fab-list element" (fun () ->
        let el = Ion.fabList () { "" }
        expect(el).toBeDefined ())

    it "sets activated property" (fun () ->
        let el = Ion.fabList (activated = true) { "" }
        expect(el).toBeDefined ())

    it "sets side property" (fun () ->
        let el = Ion.fabList (side = PositionSide.Start) { "" }
        expect(el).toBeDefined ()))
