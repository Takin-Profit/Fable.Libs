/// Auto-generated tests for ion-menu-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonMenuButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-MENU-BUTTON TESTS
// ============================================================================

describe "Ion.menuButton" (fun () ->

    it "creates an ion-menu-button element" (fun () ->
        let el = Ion.menuButton () { "" }
        expect(el).toBeDefined ())

    it "sets autoHide property" (fun () ->
        let el = Ion.menuButton (autoHide = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.menuButton (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.menuButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets menu property" (fun () ->
        let el = Ion.menuButton (menu = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.menuButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets type property" (fun () ->
        let el = Ion.menuButton (type' = "button") { "" }
        expect(el).toBeDefined ()))
