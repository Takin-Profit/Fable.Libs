/// Auto-generated tests for ion-text
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTextTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TEXT TESTS
// ============================================================================

describe "Ion.text" (fun () ->

    it "creates an ion-text element" (fun () ->
        let el = Ion.text { "" }

        expect(el?tagName).toBe "ION-TEXT")

    it "sets color attribute" (fun () ->
        let el =
            Ion.text {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.text {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
