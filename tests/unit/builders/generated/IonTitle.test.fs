/// Auto-generated tests for ion-title
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTitleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TITLE TESTS
// ============================================================================

describe "Ion.title" (fun () ->

    it "creates an ion-title element" (fun () ->
        let el = Ion.title { "" }

        expect(el?tagName).toBe "ION-TITLE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.title {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets size attribute" (fun () ->
        let el =
            Ion.title {
                size "large"
                ""
            }

        expect(el?getAttribute "size").toBe "large"))
