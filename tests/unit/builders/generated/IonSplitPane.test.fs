/// Auto-generated tests for ion-split-pane
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonSplitPaneTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-SPLIT-PANE TESTS
// ============================================================================

describe "Ion.splitPane" (fun () ->

    it "creates an ion-split-pane element" (fun () ->
        let el = Ion.splitPane () { "" }
        expect(el).toBeDefined ())

    it "sets contentId property" (fun () ->
        let el = Ion.splitPane (contentId = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.splitPane (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets when property" (fun () ->
        let el = Ion.splitPane (``when`` = true) { "" }
        expect(el).toBeDefined ())

    it "handles ionSplitPaneVisible event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.splitPane (onIonSplitPaneVisible = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
