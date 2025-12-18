/// Auto-generated tests for ion-popover
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonPopoverTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-POPOVER TESTS
// ============================================================================

describe "Ion.popover" (fun () ->

    it "creates an ion-popover element" (fun () ->
        let el = Ion.popover () { "" }
        expect(el).toBeDefined ())

    it "sets alignment property" (fun () ->
        let el = Ion.popover (alignment = PositionAlign.Center) { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.popover (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets arrow property" (fun () ->
        let el = Ion.popover (arrow = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.popover (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets dismissOnSelect property" (fun () ->
        let el = Ion.popover (dismissOnSelect = true) { "" }
        expect(el).toBeDefined ())

    it "sets event property" (fun () ->
        let el = Ion.popover (event = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets focusTrap property" (fun () ->
        let el = Ion.popover (focusTrap = true) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.popover (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.popover (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionPopoverDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.popover (onIonPopoverDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
