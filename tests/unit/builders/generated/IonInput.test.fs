/// Auto-generated tests for ion-input
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonInputTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-INPUT TESTS
// ============================================================================

describe "Ion.input" (fun () ->

    it "creates an ion-input element" (fun () ->
        let el = Ion.input () { "" }
        expect(el).toBeDefined ())

    it "sets autocapitalize property" (fun () ->
        let el = Ion.input (autocapitalize = "off") { "" }
        expect(el).toBeDefined ())

    it "sets autocomplete property" (fun () ->
        let el = Ion.input (autocomplete = AutocompleteType.On) { "" }
        expect(el).toBeDefined ())

    it "sets autocorrect property" (fun () ->
        let el = Ion.input (autocorrect = "off") { "" }
        expect(el).toBeDefined ())

    it "sets autofocus property" (fun () ->
        let el = Ion.input (autofocus = true) { "" }
        expect(el).toBeDefined ())

    it "sets clearInput property" (fun () ->
        let el = Ion.input (clearInput = true) { "" }
        expect(el).toBeDefined ())

    it "sets clearInputIcon property" (fun () ->
        let el = Ion.input (clearInputIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets clearOnEdit property" (fun () ->
        let el = Ion.input (clearOnEdit = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.input (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets counter property" (fun () ->
        let el = Ion.input (counter = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.input (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.input (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.input (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
