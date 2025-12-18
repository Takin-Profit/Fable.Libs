/// Auto-generated tests for ion-row
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonRowTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ROW TESTS
// ============================================================================

describe "Ion.row" (fun () ->

    it "creates an ion-row element" (fun () ->
        let el = Ion.row () { "" }
        expect(el).toBeDefined ())

)
