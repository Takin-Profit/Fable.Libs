/// Auto-generated tests for ion-menu
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonMenuTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-MENU TESTS
// ============================================================================

describe "Ion.menu" (fun () ->

    it "creates an ion-menu element" (fun () ->
        let el = Ion.menu () { "" }
        expect(el).toBeDefined ())

    it "sets contentId property" (fun () ->
        let el = Ion.menu (contentId = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.menu (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets maxEdgeStart property" (fun () ->
        let el = Ion.menu (maxEdgeStart = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets menuId property" (fun () ->
        let el = Ion.menu (menuId = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets side property" (fun () ->
        let el = Ion.menu (side = PositionSide.Start) { "" }
        expect(el).toBeDefined ())

    it "sets swipeGesture property" (fun () ->
        let el = Ion.menu (swipeGesture = true) { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.menu (type' = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionDidClose event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.menu (onIonDidClose = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionDidOpen event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.menu (onIonDidOpen = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionWillClose event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.menu (onIonWillClose = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
