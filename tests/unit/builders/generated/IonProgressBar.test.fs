/// Auto-generated tests for ion-progress-bar
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonProgressBarTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PROGRESS-BAR TESTS
// ============================================================================

describe "Ion.progressBar" (fun () ->

    it "creates an ion-progress-bar element" (fun () ->
        let el = Ion.progressBar { "" }

        expect(el?tagName).toBe "ION-PROGRESS-BAR")

    it "sets buffer attribute" (fun () ->
        let el =
            Ion.progressBar {
                buffer 42.0
                ""
            }

        expect(el?getAttribute "buffer").toBe "42")

    it "sets color attribute" (fun () ->
        let el =
            Ion.progressBar {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.progressBar {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets reversed attribute" (fun () ->
        let el =
            Ion.progressBar {
                reversed true
                ""
            }

        expect(el?getAttribute "reversed").toBe "true")

    it "sets type attribute" (fun () ->
        let el =
            Ion.progressBar {
                type' "determinate"
                ""
            }

        expect(el?getAttribute "type").toBe "determinate")

    it "sets value attribute" (fun () ->
        let el =
            Ion.progressBar {
                value 42.0
                ""
            }

        expect(el?getAttribute "value").toBe "42"))
