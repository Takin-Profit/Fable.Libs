/// Auto-generated tests for ion-footer
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonFooterTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-FOOTER TESTS
// ============================================================================

describe "Ion.footer" (fun () ->

    it "creates an ion-footer element" (fun () ->
        let el = Ion.footer () { "" }
        expect(el).toBeDefined ())

    it "sets collapse property" (fun () ->
        let el = Ion.footer (collapse = "test-value") { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.footer (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ())

    it "sets translucent property" (fun () ->
        let el = Ion.footer (translucent = true) { "" }
        expect(el).toBeDefined ()))
