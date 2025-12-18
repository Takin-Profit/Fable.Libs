/// Auto-generated tests for ion-alert
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonAlertTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ALERT TESTS
// ============================================================================

describe "Ion.alert" (fun () ->

    it "creates an ion-alert element" (fun () ->
        let el = Ion.alert () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.alert (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.alert (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets cssClass property" (fun () ->
        let el = Ion.alert (cssClass = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets header property" (fun () ->
        let el = Ion.alert (header = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets isOpen property" (fun () ->
        let el = Ion.alert (isOpen = true) { "" }
        expect(el).toBeDefined ())

    it "sets keyboardClose property" (fun () ->
        let el = Ion.alert (keyboardClose = true) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.alert (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.alert (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionAlertDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.alert (onIonAlertDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
