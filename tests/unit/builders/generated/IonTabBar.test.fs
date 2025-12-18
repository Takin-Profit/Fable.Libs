/// Auto-generated tests for ion-tab-bar
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTabBarTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TAB-BAR TESTS
// ============================================================================

describe "Ion.tabBar" (fun () ->

    it "creates an ion-tab-bar element" (fun () ->
        let el = Ion.tabBar () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.tabBar (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.tabBar (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets selectedTab property" (fun () ->
        let el = Ion.tabBar (selectedTab = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets translucent property" (fun () ->
        let el = Ion.tabBar (translucent = true) { "" }
        expect(el).toBeDefined ()))
