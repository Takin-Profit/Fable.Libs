/// Auto-generated tests for ion-item-divider
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonItemDividerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ITEM-DIVIDER TESTS
// ============================================================================

describe "Ion.itemDivider" (fun () ->

    it "creates an ion-item-divider element" (fun () ->
        let el = Ion.itemDivider { "" }

        expect(el?tagName).toBe "ION-ITEM-DIVIDER")

    it "sets color attribute" (fun () ->
        let el =
            Ion.itemDivider {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.itemDivider {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets sticky attribute" (fun () ->
        let el =
            Ion.itemDivider {
                sticky true
                ""
            }

        expect(el?getAttribute "sticky").toBe "true")

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.itemDivider {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.itemDivider {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
