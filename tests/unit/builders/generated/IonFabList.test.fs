/// Auto-generated tests for ion-fab-list
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonFabListTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-FAB-LIST TESTS
// ============================================================================

describe "Ion.fabList" (fun () ->

    it "creates an ion-fab-list element" (fun () ->
        let el = Ion.fabList { "" }

        expect(el?tagName).toBe "ION-FAB-LIST")

    it "sets activated attribute" (fun () ->
        let el =
            Ion.fabList {
                activated true
                ""
            }

        expect(el?getAttribute "activated").toBe "true")

    it "sets side attribute" (fun () ->
        let el =
            Ion.fabList {
                side "bottom"
                ""
            }

        expect(el?getAttribute "side").toBe "bottom"))
