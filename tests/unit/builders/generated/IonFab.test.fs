/// Auto-generated tests for ion-fab
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonFabTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-FAB TESTS
// ============================================================================

describe "Ion.fab" (fun () ->

    it "creates an ion-fab element" (fun () ->
        let el = Ion.fab () { "" }
        expect(el).toBeDefined ())

    it "sets activated property" (fun () ->
        let el = Ion.fab (activated = true) { "" }
        expect(el).toBeDefined ())

    it "sets edge property" (fun () ->
        let el = Ion.fab (edge = true) { "" }
        expect(el).toBeDefined ())

    it "sets horizontal property" (fun () ->
        let el = Ion.fab (horizontal = HorizontalPosition.Start) { "" }
        expect(el).toBeDefined ())

    it "sets vertical property" (fun () ->
        let el = Ion.fab (vertical = VerticalPosition.Top) { "" }
        expect(el).toBeDefined ()))
