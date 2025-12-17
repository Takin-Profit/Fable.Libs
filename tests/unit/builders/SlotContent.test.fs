module TakinProfit.Fable.Solid.Ionic.Tests.SlotContentTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Slot Content" (fun () ->

    it "adds content to button start slot" (fun () ->
        let el =
            Ion.button {
                slotStart (Ion.icon { name "arrow-back" })
                "Back"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to button end slot" (fun () ->
        let el =
            Ion.button {
                "Next"
                slotEnd (Ion.icon { name "arrow-forward" })
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to button icon-only slot" (fun () ->
        let el =
            Ion.button {
                slotIconOnly (Ion.icon { name "heart" })
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?childNodes?length > 0).toBe true)

    it "adds content to item start slot" (fun () ->
        let el =
            Ion.item {
                slotStart (Ion.icon { name "star" })
                "Starred Item"
            }

        expect(el?tagName).toBe "ION-ITEM"
        expect(el?childNodes?length >= 2).toBe true)

    it "adds content to item end slot" (fun () ->
        let el =
            Ion.item {
                "Item with badge"
                slotEnd (Ion.badge { "5" })
            }

        expect(el?tagName).toBe "ION-ITEM")

    it "adds content to toolbar start slot" (fun () ->
        let el =
            Ion.toolbar {
                slotStart (Ion.buttons { Ion.backButton { () } })
                Ion.title { "Page" }
            }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "adds content to toolbar end slot" (fun () ->
        let el =
            Ion.toolbar {
                Ion.title { "Page" }
                slotEnd (Ion.buttons { Ion.button { "Edit" } })
            }

        expect(el?tagName).toBe "ION-TOOLBAR")

    it "adds content to range start and end slots" (fun () ->
        let el =
            Ion.range {
                slotStart (Ion.icon { name "sunny" })
                slotEnd (Ion.icon { name "sunny-outline" })
            }

        expect(el?tagName).toBe "ION-RANGE"
        expect(el?childNodes?length >= 2).toBe true))
