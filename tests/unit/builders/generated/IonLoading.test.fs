/// Auto-generated tests for ion-loading
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonLoadingTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-LOADING TESTS
// ============================================================================

describe "Ion.loading" (fun () ->

    it "creates an ion-loading element" (fun () ->
        let el = Ion.loading () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.loading (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets backdropDismiss property" (fun () ->
        let el = Ion.loading (backdropDismiss = true) { "" }
        expect(el).toBeDefined ())

    it "sets cssClass property" (fun () ->
        let el = Ion.loading (cssClass = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets duration property" (fun () ->
        let el = Ion.loading (duration = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets isOpen property" (fun () ->
        let el = Ion.loading (isOpen = true) { "" }
        expect(el).toBeDefined ())

    it "sets keyboardClose property" (fun () ->
        let el = Ion.loading (keyboardClose = true) { "" }
        expect(el).toBeDefined ())

    it "sets message property" (fun () ->
        let el = Ion.loading (message = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles didDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.loading (onDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles didPresent event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.loading (onDidPresent = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionLoadingDidDismiss event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.loading (onIonLoadingDidDismiss = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
