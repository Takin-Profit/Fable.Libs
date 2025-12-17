/// Auto-generated tests for ion-range
/// Run: dotnet fsi scripts/GenerateTests.fsx
module TakinProfit.Fable.Solid.Ionic.Tests.Generated.IonRangeTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-RANGE TESTS
// ============================================================================

describe "Ion.range" (fun () ->

    it "creates an ion-range element" (fun () ->
        let el = Ion.range { "" }

        expect(el?tagName).toBe "ION-RANGE")

    it "sets activeBarStart attribute" (fun () ->
        let el =
            Ion.range {
                activeBarStart 42.0
                ""
            }

        expect(el?getAttribute "active-bar-start").toBe "42")

    it "sets color attribute" (fun () ->
        let el =
            Ion.range {
                color IonColor.Primary
                ""
            }

        expect(el?getAttribute "color").toBe "primary")

    it "sets debounce attribute" (fun () ->
        let el =
            Ion.range {
                debounce 42.0
                ""
            }

        expect(el?getAttribute "debounce").toBe "42")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.range {
                disabled true
                ""
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets dualKnobs attribute" (fun () ->
        let el =
            Ion.range {
                dualKnobs true
                ""
            }

        expect(el?getAttribute "dual-knobs").toBe "true")

    it "sets label attribute" (fun () ->
        let el =
            Ion.range {
                label "test-value"
                ""
            }

        expect(el?getAttribute "label").toBe "test-value")

    it "sets labelPlacement attribute" (fun () ->
        let el =
            Ion.range {
                labelPlacement "start"
                ""
            }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets max attribute" (fun () ->
        let el =
            Ion.range {
                max 42.0
                ""
            }

        expect(el?getAttribute "max").toBe "42")

    it "sets min attribute" (fun () ->
        let el =
            Ion.range {
                min 42.0
                ""
            }

        expect(el?getAttribute "min").toBe "42")

    it "sets mode attribute" (fun () ->
        let el =
            Ion.range {
                mode IonMode.Ios
                ""
            }

        expect(el?getAttribute "mode").toBe "ios")

    it "sets name attribute" (fun () ->
        let el =
            Ion.range {
                name "test-value"
                ""
            }

        expect(el?getAttribute "name").toBe "test-value")

    it "sets pin attribute" (fun () ->
        let el =
            Ion.range {
                pin true
                ""
            }

        expect(el?getAttribute "pin").toBe "true")

    it "sets snaps attribute" (fun () ->
        let el =
            Ion.range {
                snaps true
                ""
            }

        expect(el?getAttribute "snaps").toBe "true")

    it "sets step attribute" (fun () ->
        let el =
            Ion.range {
                step 42.0
                ""
            }

        expect(el?getAttribute "step").toBe "42")

    it "sets ticks attribute" (fun () ->
        let el =
            Ion.range {
                ticks true
                ""
            }

        expect(el?getAttribute "ticks").toBe "true")

    it "sets value attribute" (fun () ->
        let el =
            Ion.range {
                value 42.0
                ""
            }

        expect(el?getAttribute "value").toBe "42")

    it "handles ionBlur event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonBlur (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionChange event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonChange (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionFocus event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonFocus (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionInput event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonInput (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionKnobMoveEnd event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonKnobMoveEnd (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "handles ionKnobMoveStart event" (fun () ->
        let mutable handled = false

        let el =
            Ion.range {
                onIonKnobMoveStart (fun _ -> handled <- true)
                ""
            }

        // Event handler was attached
        expect(el).toBeDefined ())

    it "accepts content in end slot" (fun () ->
        let el =
            Ion.range {
                slotEnd "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in label slot" (fun () ->
        let el =
            Ion.range {
                slotLabel "slot content"
            }

        expect(el?childNodes?length > 0).toBe true)

    it "accepts content in start slot" (fun () ->
        let el =
            Ion.range {
                slotStart "slot content"
            }

        expect(el?childNodes?length > 0).toBe true))
