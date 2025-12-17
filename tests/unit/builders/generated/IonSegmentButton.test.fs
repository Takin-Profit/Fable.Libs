/// Auto-generated tests for ion-segment-button
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSegmentButtonTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT-BUTTON TESTS
// ============================================================================

describe "Ion.segmentButton" (fun () ->

    it "creates an ion-segment-button element" (fun () ->
        let el = Ion.segmentButton { "" }

        expect(el?tagName).toBe "ION-SEGMENT-BUTTON")

    it "sets contentId attribute" (fun () ->
        let el =
            Ion.segmentButton {
                contentId "test-value"
                ""
            }

        expect(el?getAttribute "content-id").toBe "test-value")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.segmentButton {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets layout attribute" (fun () ->
        let el =
            Ion.segmentButton {
                layout "icon-top"
                ""
            }

        expect(el?getAttribute "layout").toBe "icon-top")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.segmentButton {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets type attribute" (fun () ->
        let el =
            Ion.segmentButton {
                type' "button"
                ""
            }

        expect(el?getAttribute "type").toBe "button")

    it "sets value attribute" (fun () ->
        let el =
            Ion.segmentButton {
                value 42.0
                ""
            }

        expect(el?getAttribute "value").toBe "42"))
