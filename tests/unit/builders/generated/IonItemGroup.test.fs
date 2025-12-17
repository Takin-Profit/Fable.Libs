/// Auto-generated tests for ion-item-group
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemGroupTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-GROUP TESTS
// ============================================================================

describe "Ion.itemGroup" (fun () ->

    it "creates an ion-item-group element" (fun () ->
        let el = Ion.itemGroup { "" }

        expect(el?tagName).toBe "ION-ITEM-GROUP")

)
