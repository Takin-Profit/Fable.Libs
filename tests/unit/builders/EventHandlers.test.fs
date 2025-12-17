module TakinProfit.Fable.Solid.Ionic.Tests.EventHandlerTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Event Handlers" (fun () ->

    it "attaches onClick to button" (fun () ->
        let mutable called = false
        let el =
            Ion.button {
                onClick (fun _ -> called <- true)
                "Click me"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        // Trigger click
        el?click()
        expect(called).toBe true)

    it "attaches onIonChange to checkbox" (fun () ->
        let el =
            Ion.checkbox {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-CHECKBOX"
        expect(el).toBeDefined ())

    it "attaches onIonChange to input" (fun () ->
        let el =
            Ion.input {
                onIonChange (fun _ -> ())
                onIonInput (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-INPUT"
        expect(el).toBeDefined ())

    it "attaches onIonChange to select" (fun () ->
        let el =
            Ion.select {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-SELECT"
        expect(el).toBeDefined ())

    it "attaches onIonChange to toggle" (fun () ->
        let el =
            Ion.toggle {
                onIonChange (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-TOGGLE"
        expect(el).toBeDefined ())

    it "attaches onIonRefresh to refresher" (fun () ->
        let el =
            Ion.refresher {
                onIonRefresh (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-REFRESHER"
        expect(el).toBeDefined ())

    it "attaches overlay events to modal" (fun () ->
        let el =
            Ion.modal {
                onDidDismiss (fun _ -> ())
                onDidPresent (fun _ -> ())
                onWillDismiss (fun _ -> ())
                onWillPresent (fun _ -> ())
                ""
            }

        expect(el?tagName).toBe "ION-MODAL"
        expect(el).toBeDefined ())

    it "attaches onIonInfinite to infinite scroll" (fun () ->
        let el =
            Ion.infiniteScroll {
                onIonInfinite (fun _ -> ())
            }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL"
        expect(el).toBeDefined ()))
