module TakinProfit.Fable.Solid.Ionic.Tests.NestingTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Component Nesting" (fun () ->

    it "nests card header inside card" (fun () ->
        let el =
            Ion.card {
                Ion.cardHeader {
                    Ion.cardTitle { "My Title" }
                }
            }

        // Verify card was created
        expect(el?tagName).toBe "ION-CARD"
        // Verify card has a child
        expect(el?children?length > 0).toBe true
        // Verify first child is card-header
        expect(el?children?(0)?tagName).toBe "ION-CARD-HEADER")

    it "nests items inside list" (fun () ->
        let el =
            Ion.list {
                Ion.item { "Item 1" }
                Ion.item { "Item 2" }
                Ion.item { "Item 3" }
            }

        expect(el?tagName).toBe "ION-LIST"
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-ITEM"
        expect(el?children?(1)?tagName).toBe "ION-ITEM"
        expect(el?children?(2)?tagName).toBe "ION-ITEM")

    it "nests icon in button start slot" (fun () ->
        let el =
            Ion.button {
                slotStart (Ion.icon { name "home" })
                "Home"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?children?length > 0).toBe true)

    it "nests buttons inside toolbar" (fun () ->
        let el =
            Ion.toolbar {
                Ion.buttons {
                    Ion.button { "Back" }
                    Ion.button { "Forward" }
                }
                Ion.title { "Page Title" }
            }

        expect(el?tagName).toBe "ION-TOOLBAR"
        expect(el?children?length >= 2).toBe true)

    it "creates complete tabs structure" (fun () ->
        let el =
            Ion.tabs {
                Ion.tabBar {
                    Ion.tabButton {
                        tab "home"
                        Ion.icon { name "home" }
                        Ion.label { "Home" }
                    }
                    Ion.tabButton {
                        tab "settings"
                        Ion.icon { name "settings" }
                        Ion.label { "Settings" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-TABS"
        expect(el?children?length > 0).toBe true)

    it "nests header and content inside modal" (fun () ->
        let el =
            Ion.modal {
                Ion.header {
                    Ion.toolbar {
                        Ion.title { "Modal Title" }
                    }
                }
                Ion.content {
                    Ion.list {
                        Ion.item { "Item in modal" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-MODAL"
        expect(el?children?length >= 2).toBe true)

    it "nests checkbox inside item" (fun () ->
        let el =
            Ion.item {
                Ion.checkbox {
                    checked' true
                }
                Ion.label { "Accept terms" }
            }

        expect(el?tagName).toBe "ION-ITEM"
        expect(el?children?length >= 2).toBe true)

    it "creates accordion group with accordions" (fun () ->
        let el =
            Ion.accordionGroup {
                Ion.accordion {
                    value "first"
                    Ion.item {
                        Ion.label { "Section 1" }
                    }
                }
                Ion.accordion {
                    value "second"
                    Ion.item {
                        Ion.label { "Section 2" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-ACCORDION-GROUP"
        expect(el?children?length).toBe 2))
