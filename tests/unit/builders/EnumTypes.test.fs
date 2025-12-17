module TakinProfit.Fable.Solid.Ionic.Tests.EnumTypeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Enum Types" (fun () ->

    // IonMode tests
    it "sets mode with IonMode.Ios enum" (fun () ->
        let el = Ion.button { mode IonMode.Ios; "" }
        expect(el?getAttribute "mode").toBe "ios")

    it "sets mode with IonMode.Md enum" (fun () ->
        let el = Ion.button { mode IonMode.Md; "" }
        expect(el?getAttribute "mode").toBe "md")

    it "sets mode with modeStr string" (fun () ->
        let el = Ion.button { modeStr "ios"; "" }
        expect(el?getAttribute "mode").toBe "ios")

    // IonColor tests
    it "sets color with IonColor.Primary" (fun () ->
        let el = Ion.button { color IonColor.Primary; "" }
        expect(el?getAttribute "color").toBe "primary")

    it "sets color with IonColor.Secondary" (fun () ->
        let el = Ion.button { color IonColor.Secondary; "" }
        expect(el?getAttribute "color").toBe "secondary")

    it "sets color with IonColor.Tertiary" (fun () ->
        let el = Ion.button { color IonColor.Tertiary; "" }
        expect(el?getAttribute "color").toBe "tertiary")

    it "sets color with IonColor.Success" (fun () ->
        let el = Ion.button { color IonColor.Success; "" }
        expect(el?getAttribute "color").toBe "success")

    it "sets color with IonColor.Warning" (fun () ->
        let el = Ion.button { color IonColor.Warning; "" }
        expect(el?getAttribute "color").toBe "warning")

    it "sets color with IonColor.Danger" (fun () ->
        let el = Ion.button { color IonColor.Danger; "" }
        expect(el?getAttribute "color").toBe "danger")

    it "sets color with IonColor.Light" (fun () ->
        let el = Ion.button { color IonColor.Light; "" }
        expect(el?getAttribute "color").toBe "light")

    it "sets color with IonColor.Medium" (fun () ->
        let el = Ion.button { color IonColor.Medium; "" }
        expect(el?getAttribute "color").toBe "medium")

    it "sets color with IonColor.Dark" (fun () ->
        let el = Ion.button { color IonColor.Dark; "" }
        expect(el?getAttribute "color").toBe "dark")

    // RouterDirection tests
    it "sets routerDirection with Forward" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Forward; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "forward")

    it "sets routerDirection with Back" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Back; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "back")

    it "sets routerDirection with Root" (fun () ->
        let el = Ion.button { routerDirection RouterDirection.Root; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "root")

    it "sets routerDirection with routerDirectionStr" (fun () ->
        let el = Ion.button { routerDirectionStr "forward"; href "/test"; "" }
        expect(el?getAttribute "router-direction").toBe "forward")

    // ButtonShape tests
    it "sets shape with ButtonShape.Round" (fun () ->
        let el = Ion.button { shape ButtonShape.Round; "" }
        expect(el?getAttribute "shape").toBe "round")

    it "sets shape with shapeStr" (fun () ->
        let el = Ion.button { shapeStr "round"; "" }
        expect(el?getAttribute "shape").toBe "round")

    // HandleBehavior tests (for modal)
    it "sets handleBehavior with HandleBehavior.Cycle" (fun () ->
        let el = Ion.modal { handleBehavior HandleBehavior.Cycle; "" }
        expect(el?getAttribute "handle-behavior").toBe "cycle")

    it "sets handleBehavior with HandleBehavior.None" (fun () ->
        let el = Ion.modal { handleBehavior HandleBehavior.None; "" }
        expect(el?getAttribute "handle-behavior").toBe "none"))
