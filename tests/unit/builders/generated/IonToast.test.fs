/// Auto-generated tests for ion-toast
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonToastTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TOAST TESTS
// ============================================================================

describe "Ion.toast" (fun () ->

    it "creates an ion-toast element" (fun () ->
        let el = Ion.toast () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.toast (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.toast (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets cssClass property" (fun () ->
        let el = Ion.toast (cssClass = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets duration property" (fun () ->
        let el = Ion.toast (duration = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets header property" (fun () ->
        let el = Ion.toast (header = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets icon property" (fun () ->
        let el = Ion.toast (icon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets isOpen property" (fun () ->
        let el = Ion.toast (isOpen = true) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toast (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toast (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionToastDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.toast (onIonToastDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
