module TakinProfit.Fable.Solid.Ionic.Tests.AppStructureTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "App Structure" (fun () ->

    it "creates complete page structure" (fun () ->
        let el =
            Ion.page {
                Ion.header {
                    Ion.toolbar {
                        Ion.title { "My App" }
                    }
                }
                Ion.content {
                    "Page content"
                }
                Ion.footer {
                    Ion.toolbar {
                        Ion.title { "Footer" }
                    }
                }
            }

        expect(el?tagName).toBe "ION-PAGE"
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-HEADER"
        expect(el?children?(1)?tagName).toBe "ION-CONTENT"
        expect(el?children?(2)?tagName).toBe "ION-FOOTER")

    it "creates split pane layout" (fun () ->
        let el =
            Ion.splitPane {
                contentId "main-content"
                Ion.menu {
                    contentId "main-content"
                    Ion.content {
                        Ion.list {
                            Ion.item { "Menu Item 1" }
                            Ion.item { "Menu Item 2" }
                        }
                    }
                }
            }

        expect(el?tagName).toBe "ION-SPLIT-PANE"
        expect(el?getAttribute "content-id").toBe "main-content")

    it "creates grid layout" (fun () ->
        let el =
            Ion.grid {
                Ion.row {
                    Ion.col { "Column 1" }
                    Ion.col { "Column 2" }
                    Ion.col { "Column 3" }
                }
            }

        expect(el?tagName).toBe "ION-GRID"
        expect(el?children?(0)?tagName).toBe "ION-ROW"
        expect(el?children?(0)?children?length).toBe 3))
