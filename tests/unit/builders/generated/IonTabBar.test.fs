/// Auto-generated tests for ion-tab-bar
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTabBarTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TAB-BAR TESTS
// ============================================================================

describe "Ion.tabBar" (fun () ->

    it "creates an ion-tab-bar element" (fun () ->
        let el = Ion.tabBar { "" }

        expect(el?tagName).toBe "ION-TAB-BAR")

    it "sets color attribute" (fun () ->
        let el =
            Ion.tabBar {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.tabBar {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets selectedTab attribute" (fun () ->
        let el =
            Ion.tabBar {
                selectedTab "test-value"
                ""
            }

        expect(el?getAttribute "selected-tab").toBe "test-value")

    it "sets translucent attribute" (fun () ->
        let el =
            Ion.tabBar {
                translucent true
                ""
            }

        expect(el?getAttribute "translucent").toBe "true"))
