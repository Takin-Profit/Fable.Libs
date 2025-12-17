/// Auto-generated tests for ion-segment
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonSegmentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-SEGMENT TESTS
// ============================================================================

describe "Ion.segment" (fun () ->

    it "creates an ion-segment element" (fun () ->
        let el = Ion.segment { "" }

        expect(el?tagName).toBe "ION-SEGMENT")

    it "sets color attribute" (fun () ->
        let el =
            Ion.segment {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.segment {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.segment {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets scrollable attribute" (fun () ->
        let el =
            Ion.segment {
                scrollable true
                ""
            }

        expect(el?getAttribute "scrollable").toBe "true")

    it "sets selectOnFocus attribute" (fun () ->
        let el =
            Ion.segment {
                selectOnFocus true
                ""
            }

        expect(el?getAttribute "select-on-focus").toBe "true")

    it "sets swipeGesture attribute" (fun () ->
        let el =
            Ion.segment {
                swipeGesture true
                ""
            }

        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.segment {
                value 42.0
                ""
            }

        expect(el?getAttribute "value").toBe "42")

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.segment {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ()))
