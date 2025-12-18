/// Auto-generated tests for ion-note
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonNoteTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-NOTE TESTS
// ============================================================================

describe "Ion.note" (fun () ->

    it "creates an ion-note element" (fun () ->
        let el = Ion.note () { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.note (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets mode property" (fun () ->
        let el = Ion.note (mode = IonMode.Ios) { "" }
        expect(el).toBeDefined ()))
