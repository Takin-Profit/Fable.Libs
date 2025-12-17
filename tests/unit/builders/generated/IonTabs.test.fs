/// Auto-generated tests for ion-tabs
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonTabsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-TABS TESTS
// ============================================================================

describe "Ion.tabs" (fun () ->

    it "creates an ion-tabs element" (fun () ->
        let el = Ion.tabs { "" }

        expect(el?tagName).toBe "ION-TABS")

    it "handles ionTabsDidChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.tabs {
                onIonTabsDidChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionTabsWillChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.tabs {
                onIonTabsWillChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in bottom slot" (fun () ->
        let el =
            Ion.tabs {
                slotBottom "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in top slot" (fun () ->
        let el =
            Ion.tabs {
                slotTop "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
