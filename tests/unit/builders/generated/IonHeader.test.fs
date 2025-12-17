/// Auto-generated tests for ion-header
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-HEADER TESTS
// ============================================================================

describe "Ion.header" (fun () ->

    it "creates an ion-header element" (fun () ->
        let el = Ion.header { "" }

        expect(el?tagName).toBe "ION-HEADER")

    it "sets collapse attribute" (fun () ->
        let el =
            Ion.header {
                collapse "test-value"
                ""
            }

        expect(el?getAttribute "collapse").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.header {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.header {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true"))
