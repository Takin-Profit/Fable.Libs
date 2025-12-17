/// Auto-generated tests for ion-menu-toggle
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
        let el = Ion.menuToggle { "" }

        expect(el?tagName).toBe "ION-MENU-TOGGLE")

    it "sets autoHide attribute" (fun () ->
        let el =
            Ion.menuToggle {
                autoHide true
                ""
            }

        expect(el?getAttribute "auto-hide").toBe "true")

    it "sets menu attribute" (fun () ->
        let el =
            Ion.menuToggle {
                menu "test-value"
                ""
            }

        expect(el?getAttribute "menu").toBe "test-value"))
