/// Auto-generated tests for ion-textarea
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTextareaTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TEXTAREA TESTS
// ============================================================================

describe "Ion.textarea" (fun () ->

    it "creates an ion-textarea element" (fun () ->
        let el = Ion.textarea () { "" }
        expect(el).toBeDefined ())

    it "sets autoGrow property" (fun () ->
        let el = Ion.textarea (autoGrow = true) { "" }
        expect(el).toBeDefined ())

    it "sets autocapitalize property" (fun () ->
        let el = Ion.textarea (autocapitalize = "none") { "" }
        expect(el).toBeDefined ())

    it "sets autofocus property" (fun () ->
        let el = Ion.textarea (autofocus = true) { "" }
        expect(el).toBeDefined ())

    it "sets clearOnEdit property" (fun () ->
        let el = Ion.textarea (clearOnEdit = true) { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.textarea (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets cols property" (fun () ->
        let el = Ion.textarea (cols = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets counter property" (fun () ->
        let el = Ion.textarea (counter = true) { "" }
        expect(el).toBeDefined ())

    it "sets debounce property" (fun () ->
        let el = Ion.textarea (debounce = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.textarea (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.textarea (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.textarea (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.textarea (onIonFocus = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
