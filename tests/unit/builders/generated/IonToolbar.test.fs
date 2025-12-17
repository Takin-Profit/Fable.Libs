/// Auto-generated tests for ion-toolbar
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonToolbarTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TOOLBAR TESTS
// ============================================================================

describe "Ion.toolbar" (fun () ->

    it "creates an ion-toolbar element" (fun () ->
        let el = Ion.toolbar { "" }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "sets color attribute" (fun () ->
        let el =
            Ion.toolbar {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.toolbar {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.toolbar {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in primary slot" (fun () ->
        let el =
            Ion.toolbar {
                slotPrimary "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in secondary slot" (fun () ->
        let el =
            Ion.toolbar {
                slotSecondary "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.toolbar {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
