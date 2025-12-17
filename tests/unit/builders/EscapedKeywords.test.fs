module TakinProfit.Fable.Solid.Ionic.Tests.EscapedKeywordTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Escaped Keyword Props" (fun () ->

    // fixed' - IonGrid
    it "sets fixed attribute on grid using fixed'" (fun () ->
        let el = Ion.grid { fixed' true }
        expect(el?getAttribute "fixed").toBe "true")

    // checked' - IonCheckbox
    it "sets checked attribute on checkbox using checked'" (fun () ->
        let el = Ion.checkbox { checked' true }
        expect(el?getAttribute "checked").toBe "true")

    // checked' - IonToggle
    it "sets checked attribute on toggle using checked'" (fun () ->
        let el = Ion.toggle { checked' true }
        expect(el?getAttribute "checked").toBe "true")

    // type' - IonButton
    it "sets type attribute on button using type'" (fun () ->
        let el = Ion.button { type' "submit"; "" }
        expect(el?getAttribute "type").toBe "submit")

    // type' - IonInput
    it "sets type attribute on input using type'" (fun () ->
        let el = Ion.input { type' "email" }
        expect(el?getAttribute "type").toBe "email")

    // component' - IonRoute
    it "sets component attribute on route using component'" (fun () ->
        let el = Ion.route { component' "my-page"; url "/test" }
        expect(el?getAttribute "component").toBe "my-page")

    // interface' - IonSelect
    it "sets interface attribute on select using interface'" (fun () ->
        let el = Ion.select { interface' "action-sheet" }
        expect(el?getAttribute "interface").toBe "action-sheet"))
