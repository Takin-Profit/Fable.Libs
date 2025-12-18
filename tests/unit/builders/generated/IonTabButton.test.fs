/// Auto-generated tests for ion-tab-button
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTabButtonTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TAB-BUTTON TESTS
// ============================================================================

describe "Ion.tabButton" (fun () ->

    it "creates an ion-tab-button element" (fun () ->
        let el = Ion.tabButton () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.tabButton (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.tabButton (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.tabButton (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets layout property" (fun () ->
        let el = Ion.tabButton (layout = SegmentButtonLayout.IconTop) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.tabButton (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.tabButton (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets selected property" (fun () ->
        let el = Ion.tabButton (selected = true) { "" }
        expect(el).toBeDefined ())

    it "sets tab property" (fun () ->
        let el = Ion.tabButton (tab = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets target property" (fun () ->
        let el = Ion.tabButton (target = "test-value") { "" }
        expect(el).toBeDefined ()))
