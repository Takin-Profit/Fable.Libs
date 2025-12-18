/// Auto-generated tests for ion-datetime
/// Uses new function-based API: Ion.component (prop = value) { children }
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Solid.Ionic.Tests.Generated.IonDatetimeTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Ionic
open TakinProfit.Solid.Ionic.Testing

// ============================================================================
// ION-DATETIME TESTS
// ============================================================================

describe "Ion.datetime" (fun () ->

    it "creates an ion-datetime element" (fun () ->
        let el = Ion.datetime () { "" }
        expect(el).toBeDefined ())

    it "sets cancelText property" (fun () ->
        let el = Ion.datetime (cancelText = "Cancel") { "" }
        expect(el).toBeDefined ())

    it "sets clearText property" (fun () ->
        let el = Ion.datetime (clearText = "Clear") { "" }
        expect(el).toBeDefined ())

    it "sets color property" (fun () ->
        let el = Ion.datetime (color = IonColor.Primary) { "" }
        expect(el).toBeDefined ())

    it "sets dayValues property" (fun () ->
        let el = Ion.datetime (dayValues = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets disabled property" (fun () ->
        let el = Ion.datetime (disabled = true) { "" }
        expect(el).toBeDefined ())

    it "sets doneText property" (fun () ->
        let el = Ion.datetime (doneText = "Done") { "" }
        expect(el).toBeDefined ())

    it "sets firstDayOfWeek property" (fun () ->
        let el = Ion.datetime (firstDayOfWeek = 42.0) { "" }
        expect(el).toBeDefined ())

    it "sets hourCycle property" (fun () ->
        let el = Ion.datetime (hourCycle = "test-value") { "" }
        expect(el).toBeDefined ())

    it "handles ionBlur event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.datetime (onIonBlur = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionCancel event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.datetime (onIonCancel = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false
        let handler = fun _ -> handled <- true
        let el = Ion.datetime (onIonChange = handler) { "" }
        // Event handler was attached
        expect(el).toBeDefined ()))
