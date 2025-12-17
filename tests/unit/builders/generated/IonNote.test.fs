/// Auto-generated tests for ion-note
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
        let el = Ion.note { "" }

        expect(el?tagName).toBe "ION-NOTE")

    it "sets color attribute" (fun () ->
        let el =
            Ion.note {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.note {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios"))
