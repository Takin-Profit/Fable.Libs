/// Auto-generated tests for ion-list
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonListTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-LIST TESTS
// ============================================================================

describe "Ion.list" (fun () ->

    it "creates an ion-list element" (fun () ->
        let el = Ion.list { "" }

        expect(el?tagName).toBe "ION-LIST")

    it "sets inset attribute" (fun () ->
        let el =
            Ion.list {
                inset true
                ""
            }

        expect(el?getAttribute "inset").toBe "true")

    it "sets lines attribute" (fun () ->
        let el =
            Ion.list {
                lines "test-value"
                ""
            }

        expect(el?getAttribute "lines").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.list {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
