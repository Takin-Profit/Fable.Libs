/// Tests for Ion picker component builders
module TakinProfit.Fable.Solid.Ionic.Tests.PickersTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-PICKER TESTS
// ============================================================================

describe "Ion.picker" (fun () ->

    it "creates an ion-picker element" (fun () ->
        let el = Ion.picker { () }

        expect(el?tagName).toBe "ION-PICKER")

    it "sets mode attribute" (fun () ->
        let el = Ion.picker { modeStr "ios" }

        expect(el?getAttribute "mode").toBe "ios"))

// ============================================================================
// ION-PICKER-COLUMN TESTS
// ============================================================================

describe "Ion.pickerColumn" (fun () ->

    it "creates an ion-picker-column element" (fun () ->
        let el = Ion.pickerColumn { () }

        expect(el?tagName).toBe "ION-PICKER-COLUMN")

    it "sets value attribute" (fun () ->
        let el = Ion.pickerColumn { value 1.0 }

        expect(el?getAttribute "value").toBe "1")

    it "sets color attribute" (fun () ->
        let el = Ion.pickerColumn { color "primary" }

        expect(el?getAttribute "color").toBe "primary")

    it "sets disabled attribute" (fun () ->
        let el = Ion.pickerColumn { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets mode attribute" (fun () ->
        let el = Ion.pickerColumn { modeStr "md" }

        expect(el?getAttribute "mode").toBe "md"))

// ============================================================================
// ION-PICKER-COLUMN-OPTION TESTS
// ============================================================================

describe "Ion.pickerColumnOption" (fun () ->

    it "creates an ion-picker-column-option element" (fun () ->
        let el = Ion.pickerColumnOption { () }

        expect(el?tagName).toBe "ION-PICKER-COLUMN-OPTION")

    it "sets value attribute" (fun () ->
        let el = Ion.pickerColumnOption { value "option1" }

        expect(el?getAttribute "value").toBe "option1")

    it "sets disabled attribute" (fun () ->
        let el = Ion.pickerColumnOption { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.pickerColumnOption { color "success" }

        expect(el?getAttribute "color").toBe "success")

    it "renders text content" (fun () ->
        let el = Ion.pickerColumnOption { "Option 1" }

        expect(el?textContent).toBe "Option 1"))

// ============================================================================
// ION-PICKER-LEGACY TESTS
// ============================================================================

describe "Ion.pickerLegacy" (fun () ->

    it "creates an ion-picker-legacy element" (fun () ->
        let el = Ion.pickerLegacy { () }

        expect(el?tagName).toBe "ION-PICKER-LEGACY")

    it "sets animated attribute" (fun () ->
        let el = Ion.pickerLegacy { animated false }

        expect(el?getAttribute "animated").toBe "false")

    it "sets backdropDismiss attribute" (fun () ->
        let el = Ion.pickerLegacy { backdropDismiss false }

        expect(el?getAttribute "backdrop-dismiss").toBe "false")

    it "sets keyboardClose attribute" (fun () ->
        let el = Ion.pickerLegacy { keyboardClose false }

        expect(el?getAttribute "keyboard-close").toBe "false")

    it "sets showBackdrop attribute" (fun () ->
        let el = Ion.pickerLegacy { showBackdrop false }

        expect(el?getAttribute "show-backdrop").toBe "false")

    it "sets duration attribute" (fun () ->
        let el = Ion.pickerLegacy { duration 500.0 }

        expect(el?getAttribute "duration").toBe "500"))

// ============================================================================
// ION-SEGMENT-CONTENT TESTS (minimal - no exposed attributes)
// ============================================================================

describe "Ion.segmentContent" (fun () ->

    it "creates an ion-segment-content element" (fun () ->
        let el = Ion.segmentContent { () }

        expect(el?tagName).toBe "ION-SEGMENT-CONTENT"))

// ============================================================================
// ION-SEGMENT-VIEW TESTS
// ============================================================================

describe "Ion.segmentView" (fun () ->

    it "creates an ion-segment-view element" (fun () ->
        let el = Ion.segmentView { () }

        expect(el?tagName).toBe "ION-SEGMENT-VIEW")

    it "sets disabled attribute" (fun () ->
        let el = Ion.segmentView { disabled true }

        expect(el?getAttribute "disabled").toBe "true"))
