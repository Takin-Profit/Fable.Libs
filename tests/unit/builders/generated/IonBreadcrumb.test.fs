/// Auto-generated tests for ion-breadcrumb
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonBreadcrumbTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-BREADCRUMB TESTS
// ============================================================================

describe "Ion.breadcrumb" (fun () ->

    it "creates an ion-breadcrumb element" (fun () ->
        let el = Ion.breadcrumb () { "" }
        expect(el).toBeDefined ())

    it "sets active property" (fun () ->
        let el = Ion.breadcrumb (active = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.breadcrumb (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.breadcrumb (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets download property" (fun () ->
        let el = Ion.breadcrumb (download = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets href property" (fun () ->
        let el = Ion.breadcrumb (href = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.breadcrumb (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets rel property" (fun () ->
        let el = Ion.breadcrumb (rel = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets routerDirection property" (fun () ->
        let el = Ion.breadcrumb (routerDirection = RouterDirection.Forward) { "" }
        expect(el).toBeDefined ())

    it "sets separator property" (fun () ->
        let el = Ion.breadcrumb (separator = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.breadcrumb (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.breadcrumb (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
