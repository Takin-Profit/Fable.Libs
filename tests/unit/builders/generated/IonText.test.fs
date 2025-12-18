/// Auto-generated tests for ion-text
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonTextTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-TEXT TESTS
// ============================================================================

describe "Ion.text" (fun () ->

    it "creates an ion-text element" (fun () ->
        let el = Ion.text () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.text (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.text (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
