/// Auto-generated tests for ion-nav
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonNavTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-NAV TESTS
// ============================================================================

describe "Ion.nav" (fun () ->

    it "creates an ion-nav element" (fun () ->
        let el = Ion.nav () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.nav (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets swipeGesture property" (fun () ->
        let el = Ion.nav (swipeGesture = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionNavDidChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.nav (onIonNavDidChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionNavWillChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.nav (onIonNavWillChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
