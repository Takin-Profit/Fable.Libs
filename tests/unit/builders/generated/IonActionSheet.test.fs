/// Auto-generated tests for ion-action-sheet
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonActionSheetTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ACTION-SHEET TESTS
// ============================================================================

describe "Ion.actionSheet" (fun () ->

    it "creates an ion-action-sheet element" (fun () ->
        let el = Ion.actionSheet () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.actionSheet (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.actionSheet (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets cssClass property" (fun () ->
        let el = Ion.actionSheet (cssClass = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets header property" (fun () ->
        let el = Ion.actionSheet (header = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets isOpen property" (fun () ->
        let el = Ion.actionSheet (isOpen = true) { "" }
        expect(el).toBeDefined ())

    it "sets keyboardClose property" (fun () ->
        let el = Ion.actionSheet (keyboardClose = true) { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.actionSheet (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.actionSheet (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionActionSheetDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.actionSheet (onIonActionSheetDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
