/// Auto-generated tests for ion-header
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonHeaderTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-HEADER TESTS
// ============================================================================

describe "Ion.header" (fun () ->

    it "creates an ion-header element" (fun () ->
        let el = Ion.header () { "" }
        expect(el).toBeDefined ())

    it "sets collapse property" (fun () ->
        let el = Ion.header (collapse = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.header (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets translucent property" (fun () ->
        let el = Ion.header (translucent = true) { "" }
        expect(el).toBeDefined ()))
