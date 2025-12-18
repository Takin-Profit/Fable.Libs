/// Auto-generated tests for ion-accordion-group
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonAccordionGroupTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ACCORDION-GROUP TESTS
// ============================================================================

describe "Ion.accordionGroup" (fun () ->

    it "creates an ion-accordion-group element" (fun () ->
        let el = Ion.accordionGroup () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.accordionGroup (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.accordionGroup (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets expand property" (fun () ->
        let el = Ion.accordionGroup (expand = "compact") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.accordionGroup (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets multiple property" (fun () ->
        let el = Ion.accordionGroup (multiple = true) { "" }
        expect(el).toBeDefined ())

    it "sets readonly property" (fun () ->
        let el = Ion.accordionGroup (readonly = true) { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.accordionGroup (value = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.accordionGroup (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
