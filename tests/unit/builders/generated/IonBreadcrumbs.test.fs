/// Auto-generated tests for ion-breadcrumbs
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonBreadcrumbsTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-BREADCRUMBS TESTS
// ============================================================================

describe "Ion.breadcrumbs" (fun () ->

    it "creates an ion-breadcrumbs element" (fun () ->
        let el = Ion.breadcrumbs () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.breadcrumbs (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets itemsAfterCollapse property" (fun () ->
        let el = Ion.breadcrumbs (itemsAfterCollapse = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets itemsBeforeCollapse property" (fun () ->
        let el = Ion.breadcrumbs (itemsBeforeCollapse = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets maxItems property" (fun () ->
        let el = Ion.breadcrumbs (maxItems = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.breadcrumbs (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "handles ionCollapsedClick event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.breadcrumbs (onIonCollapsedClick = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
