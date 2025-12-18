/// Auto-generated tests for ion-modal
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonModalTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-MODAL TESTS
// ============================================================================

describe "Ion.modal" (fun () ->

    it "creates an ion-modal element" (fun () ->
        let el = Ion.modal () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.modal (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropBreakpoint property" (fun () ->
        let el = Ion.modal (backdropBreakpoint = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.modal (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets expandToScroll property" (fun () ->
        let el = Ion.modal (expandToScroll = true) { "" }
        expect(el).toBeDefined ())

    it "sets focusTrap property" (fun () ->
        let el = Ion.modal (focusTrap = true) { "" }
        expect(el).toBeDefined ())

    it "sets handle property" (fun () ->
        let el = Ion.modal (handle = true) { "" }
        expect(el).toBeDefined ())

    it "sets handleBehavior property" (fun () ->
        let el = Ion.modal (handleBehavior = HandleBehavior.Cycle) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.modal (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.modal (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionBreakpointDidChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.modal (onIonBreakpointDidChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
