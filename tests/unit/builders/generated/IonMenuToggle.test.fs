/// Auto-generated tests for ion-menu-toggle
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonMenuToggleTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-MENU-TOGGLE TESTS
// ============================================================================

describe "Ion.menuToggle" (fun () ->

    it "creates an ion-menu-toggle element" (fun () ->
        let el = Ion.menuToggle () { "" }
        expect(el).toBeDefined ())

    it "sets autoHide property" (fun () ->
        let el = Ion.menuToggle (autoHide = true) { "" }
        expect(el).toBeDefined ())

    it "sets menu property" (fun () ->
        let el = Ion.menuToggle (menu = "test-value") { "" }
        expect(el).toBeDefined ()))
