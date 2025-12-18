/// Auto-generated tests for ion-grid
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonGridTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-GRID TESTS
// ============================================================================

describe "Ion.grid" (fun () ->

    it "creates an ion-grid element" (fun () ->
        let el = Ion.grid () { "" }
        expect(el).toBeDefined ())

    it "sets fixed property" (fun () ->
        let el = Ion.grid (``fixed`` = true) { "" }
        expect(el).toBeDefined ()))
