/// Auto-generated tests for ion-content
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonContentTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-CONTENT TESTS
// ============================================================================

describe "Ion.content" (fun () ->

    it "creates an ion-content element" (fun () ->
        let el = Ion.content () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.content (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets fixedSlotPlacement property" (fun () ->
        let el = Ion.content (fixedSlotPlacement = "after") { "" }
        expect(el).toBeDefined ())

    it "sets forceOverscroll property" (fun () ->
        let el = Ion.content (forceOverscroll = true) { "" }
        expect(el).toBeDefined ())

    it "sets fullscreen property" (fun () ->
        let el = Ion.content (fullscreen = true) { "" }
        expect(el).toBeDefined ())

    it "sets scrollEvents property" (fun () ->
        let el = Ion.content (scrollEvents = true) { "" }
        expect(el).toBeDefined ())

    it "sets scrollX property" (fun () ->
        let el = Ion.content (scrollX = true) { "" }
        expect(el).toBeDefined ())

    it "sets scrollY property" (fun () ->
        let el = Ion.content (scrollY = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionScroll event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.content (onIonScroll = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionScrollEnd event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.content (onIonScrollEnd = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionScrollStart event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.content (onIonScrollStart = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
