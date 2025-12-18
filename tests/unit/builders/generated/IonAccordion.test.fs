/// Auto-generated tests for ion-accordion
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonAccordionTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-ACCORDION TESTS
// ============================================================================

describe "Ion.accordion" (fun () ->

    it "creates an ion-accordion element" (fun () ->
        let el = Ion.accordion () { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.accordion (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.accordion (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets readonly property" (fun () ->
        let el = Ion.accordion (readonly = true) { "" }
        expect(el).toBeDefined ())

    it "sets toggleIcon property" (fun () ->
        let el = Ion.accordion (toggleIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets toggleIconSlot property" (fun () ->
        let el = Ion.accordion (toggleIconSlot = "end") { "" }
        expect(el).toBeDefined ())

    it "sets value property" (fun () ->
        let el = Ion.accordion (value = "test-value") { "" }
        expect(el).toBeDefined ()))
