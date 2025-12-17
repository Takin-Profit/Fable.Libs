/// Auto-generated tests for ion-list-header
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonListHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-LIST-HEADER TESTS
// ============================================================================

describe "Ion.listHeader" (fun () ->

    it "creates an ion-list-header element" (fun () ->
        let el = Ion.listHeader { "" }

        expect(el?tagName).toBe "ION-LIST-HEADER")

    it "sets color attribute" (fun () ->
        let el =
            Ion.listHeader {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets lines attribute" (fun () ->
        let el =
            Ion.listHeader {
                lines "test-value"
                ""
            }

        expect(el?getAttribute "lines").toBe "test-value")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.listHeader {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
