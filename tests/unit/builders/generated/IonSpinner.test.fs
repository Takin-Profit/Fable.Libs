/// Auto-generated tests for ion-spinner
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSpinnerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SPINNER TESTS
// ============================================================================

describe "Ion.spinner" (fun () ->

    it "creates an ion-spinner element" (fun () ->
        let el = Ion.spinner { "" }

        expect(el?tagName).toBe "ION-SPINNER")

    it "sets color attribute" (fun () ->
        let el =
            Ion.spinner {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets duration attribute" (fun () ->
        let el =
            Ion.spinner {
                duration 42.0
                ""
            }

        expect(el?getAttribute "duration").toBe "42")

    it "sets name attribute" (fun () ->
        let el =
            Ion.spinner {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets paused attribute" (fun () ->
        let el =
            Ion.spinner {
                paused true
                ""
            }

        expect(el?getAttribute "paused").toBe "true"))
