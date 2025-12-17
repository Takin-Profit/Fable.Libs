/// Auto-generated tests for ion-reorder
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonReorderTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-REORDER TESTS
// ============================================================================

describe "Ion.reorder" (fun () ->

    it "creates an ion-reorder element" (fun () ->
        let el = Ion.reorder { "" }

        expect(el?tagName).toBe "ION-REORDER")

)
