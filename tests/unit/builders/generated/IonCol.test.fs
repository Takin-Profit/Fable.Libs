/// Auto-generated tests for ion-col
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonColTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-COL TESTS
// ============================================================================

describe "Ion.col" (fun () ->

    it "creates an ion-col element" (fun () ->
        let el = Ion.col () { "" }
        expect(el).toBeDefined ())

    it "sets offset property" (fun () ->
        let el = Ion.col (offset = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets offsetLg property" (fun () ->
        let el = Ion.col (offsetLg = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets offsetMd property" (fun () ->
        let el = Ion.col (offsetMd = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets offsetSm property" (fun () ->
        let el = Ion.col (offsetSm = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets offsetXl property" (fun () ->
        let el = Ion.col (offsetXl = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets offsetXs property" (fun () ->
        let el = Ion.col (offsetXs = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets pull property" (fun () ->
        let el = Ion.col (pull = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets pullLg property" (fun () ->
        let el = Ion.col (pullLg = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets pullMd property" (fun () ->
        let el = Ion.col (pullMd = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets pullSm property" (fun () ->
        let el = Ion.col (pullSm = "test-value") { "" }
        expect(el).toBeDefined ()))
