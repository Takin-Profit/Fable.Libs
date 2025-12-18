/// Auto-generated tests for ion-reorder
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonReorderTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-REORDER TESTS
// ============================================================================

describe "Ion.reorder" (fun () ->

    it "creates an ion-reorder element" (fun () ->
        let el = Ion.reorder () { "" }
        expect(el).toBeDefined ())

)
