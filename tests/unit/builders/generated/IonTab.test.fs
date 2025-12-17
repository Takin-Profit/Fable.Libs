/// Auto-generated tests for ion-tab
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTabTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TAB TESTS
// ============================================================================

describe "Ion.tab" (fun () ->

    it "creates an ion-tab element" (fun () ->
        let el = Ion.tab { "" }

        expect(el?tagName).toBe "ION-TAB")

    it "sets tab attribute" (fun () ->
        let el =
            Ion.tab {
                tab "test-value"
                ""
            }

        expect(el?getAttribute "tab").toBe "test-value"))
