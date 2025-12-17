/// Auto-generated tests for ion-fab
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonFabTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-FAB TESTS
// ============================================================================

describe "Ion.fab" (fun () ->

    it "creates an ion-fab element" (fun () ->
        let el = Ion.fab { "" }

        expect(el?tagName).toBe "ION-FAB")

    it "sets activated attribute" (fun () ->
        let el =
            Ion.fab {
                activated true
                ""
            }

        expect(el?getAttribute "activated").toBe "true")

    it "sets edge attribute" (fun () ->
        let el =
            Ion.fab {
                edge true
                ""
            }

        expect(el?getAttribute "edge").toBe "true")

    it "sets horizontal attribute" (fun () ->
        let el =
            Ion.fab {
                horizontal "test-value"
                ""
            }

        expect(el?getAttribute "horizontal").toBe "test-value")

    it "sets vertical attribute" (fun () ->
        let el =
            Ion.fab {
                vertical "test-value"
                ""
            }

        expect(el?getAttribute "vertical").toBe "test-value"))
