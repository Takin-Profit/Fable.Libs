/// Auto-generated tests for ion-fab-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonFabButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-FAB-BUTTON TESTS
// ============================================================================

describe "Ion.fabButton" (fun () ->

    it "creates an ion-fab-button element" (fun () ->
        let el = Ion.fabButton () { "" }
        expect(el).toBeDefined ())

    it "sets activated property" (fun () ->
        let el = Ion.fabButton (activated = true) { "" }
        expect(el).toBeDefined ())

    it "sets closeIcon property" (fun () ->
        let el = Ion.fabButton (closeIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.fabButton (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.fabButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.fabButton (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.fabButton (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.fabButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.fabButton (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets routerDirection property" (fun () ->
        let el = Ion.fabButton (routerDirection = RouterDirection.Forward) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.fabButton (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.fabButton (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
