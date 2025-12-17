/// Comprehensive tests for Ion.icon component builder
module TakinProfit.Fable.Solid.Ionic.Tests.IconTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-ICON TESTS
// ============================================================================

describe "Ion.icon" (fun () ->

    it "creates an ion-icon element" (fun () ->
        let el = Ion.icon { () }

        expect(el?tagName).toBe "ION-ICON")

    it "sets name attribute" (fun () ->
        let el = Ion.icon { name "home" }

        expect(el?getAttribute "name").toBe "home")

    it "sets src attribute" (fun () ->
        let el = Ion.icon { src "/assets/custom-icon.svg" }

        expect(el?getAttribute "src").toBe "/assets/custom-icon.svg")

    it "sets size attribute" (fun () ->
        let el = Ion.icon { sizeStr "large" }

        expect(el?getAttribute "size").toBe "large")

    it "sets color attribute" (fun () ->
        let el = Ion.icon { colorStr "primary" }

        expect(el?getAttribute "color").toBe "primary")

    it "sets slot attribute" (fun () ->
        let el = Ion.icon { slotStr "start" }

        expect(el?getAttribute "slot").toBe "start")

    it "sets ios attribute" (fun () ->
        let el = Ion.icon { ios "home-outline" }

        expect(el?getAttribute "ios").toBe "home-outline")

    it "sets md attribute" (fun () ->
        let el = Ion.icon { md "home-sharp" }

        expect(el?getAttribute "md").toBe "home-sharp")

    it "sets ariaLabel attribute" (fun () ->
        let el = Ion.icon { ariaLabel "Home icon" }

        expect(el?getAttribute "aria-label").toBe "Home icon")

    it "sets ariaHidden attribute" (fun () ->
        let el = Ion.icon { ariaHidden true }

        expect(el?getAttribute "aria-hidden").toBe "true"))
