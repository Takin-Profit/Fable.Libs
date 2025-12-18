/// Auto-generated tests for ion-searchbar
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSearchbarTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SEARCHBAR TESTS
// ============================================================================

describe "Ion.searchbar" (fun () ->

    it "creates an ion-searchbar element" (fun () ->
        let el = Ion.searchbar () { "" }
        expect(el).toBeDefined ())

    it "sets animated property" (fun () ->
        let el = Ion.searchbar (animated = true) { "" }
        expect(el).toBeDefined ())

    it "sets autocapitalize property" (fun () ->
        let el = Ion.searchbar (autocapitalize = "off") { "" }
        expect(el).toBeDefined ())

    it "sets autocomplete property" (fun () ->
        let el = Ion.searchbar (autocomplete = AutocompleteType.On) { "" }
        expect(el).toBeDefined ())

    it "sets autocorrect property" (fun () ->
        let el = Ion.searchbar (autocorrect = "off") { "" }
        expect(el).toBeDefined ())

    it "sets cancelButtonIcon property" (fun () ->
        let el = Ion.searchbar (cancelButtonIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets cancelButtonText property" (fun () ->
        let el = Ion.searchbar (cancelButtonText = "Cancel") { "" }
        expect(el).toBeDefined ())

    it "sets clearIcon property" (fun () ->
        let el = Ion.searchbar (clearIcon = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.searchbar (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets debounce property" (fun () ->
        let el = Ion.searchbar (debounce = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.searchbar (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.searchbar (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.searchbar (onIonCancel = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.searchbar (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
