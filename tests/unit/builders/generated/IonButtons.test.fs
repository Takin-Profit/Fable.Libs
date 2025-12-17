/// Auto-generated tests for ion-buttons
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonButtonsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-BUTTONS TESTS
// ============================================================================

describe "Ion.buttons" (fun () ->

    it "creates an ion-buttons element" (fun () ->
        let el = Ion.buttons { "" }

        expect(el?tagName).toBe "ION-BUTTONS")

    it "sets collapse attribute" (fun () ->
        let el =
            Ion.buttons {
                collapse true
                ""
            }

        expect(el?getAttribute "collapse").toBe "true"))
