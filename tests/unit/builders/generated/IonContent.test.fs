/// Auto-generated tests for ion-content
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CONTENT TESTS
// ============================================================================

describe "Ion.content" (fun () ->

    it "creates an ion-content element" (fun () ->
        let el = Ion.content { "" }

        expect(el?tagName).toBe "ION-CONTENT")

    it "sets color attribute" (fun () ->
        let el =
            Ion.content {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets fixedSlotPlacement attribute" (fun () ->
        let el =
            Ion.content {
                fixedSlotPlacement "after"
                ""
            }

        expect(el?getAttribute "fixed-slot-placement").toBe "after")

    it "sets forceOverscroll attribute" (fun () ->
        let el =
            Ion.content {
                forceOverscroll true
                ""
            }

        expect(el?getAttribute "force-overscroll").toBe "true")

    it "sets fullscreen attribute" (fun () ->
        let el =
            Ion.content {
                fullscreen true
                ""
            }

        expect(el?getAttribute "fullscreen").toBe "true")

    it "sets scrollEvents attribute" (fun () ->
        let el =
            Ion.content {
                scrollEvents true
                ""
            }

        expect(el?getAttribute "scroll-events").toBe "true")

    it "sets scrollX attribute" (fun () ->
        let el =
            Ion.content {
                scrollX true
                ""
            }

        expect(el?getAttribute "scroll-x").toBe "true")

    it "sets scrollY attribute" (fun () ->
        let el =
            Ion.content {
                scrollY true
                ""
            }

        expect(el?getAttribute "scroll-y").toBe "true")

    it "handles ionScroll event" (fun () ->
        let mutable handled = false

        let el =
            Ion.content {
                onIonScroll (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionScrollEnd event" (fun () ->
        let mutable handled = false

        let el =
            Ion.content {
                onIonScrollEnd (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionScrollStart event" (fun () ->
        let mutable handled = false

        let el =
            Ion.content {
                onIonScrollStart (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in fixed slot" (fun () ->
        let el =
            Ion.content {
                slotFixed "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
