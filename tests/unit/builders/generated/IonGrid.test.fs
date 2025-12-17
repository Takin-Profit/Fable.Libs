/// Auto-generated tests for ion-grid
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonGridTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-GRID TESTS
// ============================================================================

describe "Ion.grid" (fun () ->

    it "creates an ion-grid element" (fun () ->
        let el = Ion.grid { "" }

        expect(el?tagName).toBe "ION-GRID")

    it "sets fixed attribute" (fun () ->
        let el =
            Ion.grid {
                fixed' true
                ""
            }

        expect(el?getAttribute "fixed").toBe "true"))
