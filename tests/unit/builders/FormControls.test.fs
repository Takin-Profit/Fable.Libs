/// Tests for Ion form control builders (checkbox, toggle, searchbar, textarea, range, select, radio)
module TakinProfit.Fable.Solid.Ionic.Tests.FormControlsTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-CHECKBOX TESTS
// ============================================================================

describe "Ion.checkbox" (fun () ->

    it "creates an ion-checkbox element" (fun () ->
        let el = Ion.checkbox { "" }

        expect(el?tagName).toBe "ION-CHECKBOX")

    it "sets checked attribute" (fun () ->
        let el = Ion.checkbox { checked' true }

        expect(el?getAttribute "checked").toBeTruthy ())

    it "sets disabled attribute" (fun () ->
        let el = Ion.checkbox { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets name attribute" (fun () ->
        let el = Ion.checkbox { name "terms" }

        expect(el?getAttribute "name").toBe "terms")

    it "sets value attribute" (fun () ->
        let el = Ion.checkbox { value "accepted" }

        expect(el?getAttribute "value").toBe "accepted")

    it "sets color attribute" (fun () ->
        let el = Ion.checkbox { color "success" }

        expect(el?getAttribute "color").toBe "success")

    it "sets labelPlacement attribute" (fun () ->
        let el = Ion.checkbox { labelPlacement "end" }

        expect(el?getAttribute "label-placement").toBe "end")

    it "sets justify attribute" (fun () ->
        let el = Ion.checkbox { justify "space-between" }

        expect(el?getAttribute "justify").toBe "space-between")

    it "sets indeterminate attribute" (fun () ->
        let el = Ion.checkbox { indeterminate true }

        expect(el?getAttribute "indeterminate").toBe "true")

    it "renders text content as label" (fun () ->
        let el = Ion.checkbox { "Accept Terms" }

        expect(el?textContent).toBe "Accept Terms"))

// ============================================================================
// ION-TOGGLE TESTS
// ============================================================================

describe "Ion.toggle" (fun () ->

    it "creates an ion-toggle element" (fun () ->
        let el = Ion.toggle { "" }

        expect(el?tagName).toBe "ION-TOGGLE")

    it "sets checked attribute" (fun () ->
        let el = Ion.toggle { checked' true }

        expect(el?getAttribute "checked").toBeTruthy ())

    it "sets disabled attribute" (fun () ->
        let el = Ion.toggle { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets name attribute" (fun () ->
        let el = Ion.toggle { name "notifications" }

        expect(el?getAttribute "name").toBe "notifications")

    it "sets color attribute" (fun () ->
        let el = Ion.toggle { color "warning" }

        expect(el?getAttribute "color").toBe "warning")

    it "sets labelPlacement attribute" (fun () ->
        let el = Ion.toggle { labelPlacement "start" }

        expect(el?getAttribute "label-placement").toBe "start")

    it "sets enableOnOffLabels attribute" (fun () ->
        let el = Ion.toggle { enableOnOffLabels true }

        expect(el?getAttribute "enable-on-off-labels").toBe "true")

    it "renders text content as label" (fun () ->
        let el = Ion.toggle { "Enable notifications" }

        expect(el?textContent).toBe "Enable notifications"))

// ============================================================================
// ION-SEARCHBAR TESTS
// ============================================================================

describe "Ion.searchbar" (fun () ->

    it "creates an ion-searchbar element" (fun () ->
        let el = Ion.searchbar { () }

        expect(el?tagName).toBe "ION-SEARCHBAR")

    it "sets placeholder attribute" (fun () ->
        let el = Ion.searchbar { placeholder "Search items..." }

        expect(el?getAttribute "placeholder").toBe "Search items...")

    it "sets value attribute" (fun () ->
        let el = Ion.searchbar { value "test query" }

        expect(el?getAttribute "value").toBe "test query")

    it "sets disabled attribute" (fun () ->
        let el = Ion.searchbar { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets animated attribute" (fun () ->
        let el = Ion.searchbar { animated true }

        expect(el?getAttribute "animated").toBe "true")

    it "sets showCancelButton attribute" (fun () ->
        let el = Ion.searchbar { showCancelButton "focus" }

        expect(el?getAttribute "show-cancel-button").toBe "focus")

    it "sets debounce attribute" (fun () ->
        let el = Ion.searchbar { debounce 300.0 }

        expect(el?getAttribute "debounce").toBe "300")

    it "sets color attribute" (fun () ->
        let el = Ion.searchbar { color "dark" }

        expect(el?getAttribute "color").toBe "dark")

    it "sets inputmode attribute" (fun () ->
        let el = Ion.searchbar { inputmode "search" }

        expect(el?getAttribute "inputmode").toBe "search")

    it "sets autocomplete attribute" (fun () ->
        let el = Ion.searchbar { autocomplete "off" }

        expect(el?getAttribute "autocomplete").toBe "off"))

// ============================================================================
// ION-TEXTAREA TESTS
// ============================================================================

describe "Ion.textarea" (fun () ->

    it "creates an ion-textarea element" (fun () ->
        let el = Ion.textarea { () }

        expect(el?tagName).toBe "ION-TEXTAREA")

    it "sets placeholder attribute" (fun () ->
        let el = Ion.textarea { placeholder "Enter description..." }

        expect(el?getAttribute "placeholder").toBe "Enter description...")

    it "sets value attribute" (fun () ->
        let el = Ion.textarea { value "Initial text" }

        expect(el?getAttribute "value").toBe "Initial text")

    it "sets disabled attribute" (fun () ->
        let el = Ion.textarea { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets rows attribute" (fun () ->
        let el = Ion.textarea { rows 5.0 }

        expect(el?getAttribute "rows").toBe "5")

    it "sets cols attribute" (fun () ->
        let el = Ion.textarea { cols 40.0 }

        expect(el?getAttribute "cols").toBe "40")

    it "sets maxlength attribute" (fun () ->
        let el = Ion.textarea { maxlength 500.0 }

        expect(el?getAttribute "maxlength").toBe "500")

    it "sets autoGrow attribute" (fun () ->
        let el = Ion.textarea { autoGrow true }

        expect(el?getAttribute "auto-grow").toBe "true")

    it "sets label attribute" (fun () ->
        let el = Ion.textarea { label "Description" }

        expect(el?getAttribute "label").toBe "Description")

    it "sets labelPlacement attribute" (fun () ->
        let el = Ion.textarea { labelPlacement "floating" }

        expect(el?getAttribute "label-placement").toBe "floating")

    it "sets readonly attribute" (fun () ->
        let el = Ion.textarea { readonly true }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets counter attribute" (fun () ->
        let el = Ion.textarea { counter true }

        expect(el?getAttribute "counter").toBe "true"))

// ============================================================================
// ION-RANGE TESTS
// ============================================================================

describe "Ion.range" (fun () ->

    it "creates an ion-range element" (fun () ->
        let el = Ion.range { () }

        expect(el?tagName).toBe "ION-RANGE")

    it "sets min attribute" (fun () ->
        let el = Ion.range { min 0.0 }

        expect(el?getAttribute "min").toBe "0")

    it "sets max attribute" (fun () ->
        let el = Ion.range { max 100.0 }

        expect(el?getAttribute "max").toBe "100")

    it "sets value attribute" (fun () ->
        let el = Ion.range { value 50.0 }

        expect(el?getAttribute "value").toBe "50")

    it "sets step attribute" (fun () ->
        let el = Ion.range { step 5.0 }

        expect(el?getAttribute "step").toBe "5")

    it "sets disabled attribute" (fun () ->
        let el = Ion.range { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets pin attribute" (fun () ->
        let el = Ion.range { pin true }

        expect(el?getAttribute "pin").toBe "true")

    it "sets snaps attribute" (fun () ->
        let el = Ion.range { snaps true }

        expect(el?getAttribute "snaps").toBe "true")

    it "sets ticks attribute" (fun () ->
        let el = Ion.range { ticks true }

        expect(el?getAttribute "ticks").toBe "true")

    it "sets dualKnobs attribute" (fun () ->
        let el = Ion.range { dualKnobs true }

        expect(el?getAttribute "dual-knobs").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.range { color "danger" }

        expect(el?getAttribute "color").toBe "danger")

    it "sets label attribute" (fun () ->
        let el = Ion.range { label "Volume" }

        expect(el?getAttribute "label").toBe "Volume"))

// ============================================================================
// ION-SELECT TESTS
// ============================================================================

describe "Ion.select" (fun () ->

    it "creates an ion-select element" (fun () ->
        let el = Ion.select { () }

        expect(el?tagName).toBe "ION-SELECT")

    it "sets placeholder attribute" (fun () ->
        let el = Ion.select { placeholder "Choose one" }

        expect(el?getAttribute "placeholder").toBe "Choose one")

    it "sets disabled attribute" (fun () ->
        let el = Ion.select { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets interface attribute" (fun () ->
        let el = Ion.select { interface' "action-sheet" }

        expect(el?getAttribute "interface").toBe "action-sheet")

    it "sets multiple attribute" (fun () ->
        let el = Ion.select { multiple true }

        expect(el?getAttribute "multiple").toBe "true")

    it "sets label attribute" (fun () ->
        let el = Ion.select { label "Category" }

        expect(el?getAttribute "label").toBe "Category")

    it "sets labelPlacement attribute" (fun () ->
        let el = Ion.select { labelPlacement "stacked" }

        expect(el?getAttribute "label-placement").toBe "stacked")

    it "sets okText attribute" (fun () ->
        let el = Ion.select { okText "Confirm" }

        expect(el?getAttribute "ok-text").toBe "Confirm")

    it "sets cancelText attribute" (fun () ->
        let el = Ion.select { cancelText "Cancel" }

        expect(el?getAttribute "cancel-text").toBe "Cancel"))

// ============================================================================
// ION-SELECT-OPTION TESTS
// ============================================================================

describe "Ion.selectOption" (fun () ->

    it "creates an ion-select-option element" (fun () ->
        let el = Ion.selectOption { "Option" }

        expect(el?tagName).toBe "ION-SELECT-OPTION")

    it "sets value attribute" (fun () ->
        let el =
            Ion.selectOption {
                value "opt1"
                "Option 1"
            }

        expect(el?getAttribute "value").toBe "opt1")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.selectOption {
                disabled true
                "Disabled Option"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "renders text content" (fun () ->
        let el = Ion.selectOption { "My Option" }

        expect(el?textContent).toBe "My Option"))

// ============================================================================
// ION-RADIO TESTS
// ============================================================================

describe "Ion.radio" (fun () ->

    it "creates an ion-radio element" (fun () ->
        let el = Ion.radio { "" }

        expect(el?tagName).toBe "ION-RADIO")

    it "sets value attribute" (fun () ->
        let el = Ion.radio { value "option1" }

        expect(el?getAttribute "value").toBe "option1")

    it "sets disabled attribute" (fun () ->
        let el = Ion.radio { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.radio { color "tertiary" }

        expect(el?getAttribute "color").toBe "tertiary")

    it "sets labelPlacement attribute" (fun () ->
        let el = Ion.radio { labelPlacement "end" }

        expect(el?getAttribute "label-placement").toBe "end")

    it "sets justify attribute" (fun () ->
        let el = Ion.radio { justify "start" }

        expect(el?getAttribute "justify").toBe "start")

    it "renders text content as label" (fun () ->
        let el = Ion.radio { "Option Label" }

        expect(el?textContent).toBe "Option Label"))

// ============================================================================
// ION-RADIO-GROUP TESTS
// ============================================================================

describe "Ion.radioGroup" (fun () ->

    it "creates an ion-radio-group element" (fun () ->
        let el = Ion.radioGroup { "" }

        expect(el?tagName).toBe "ION-RADIO-GROUP")

    it "sets value attribute" (fun () ->
        let el = Ion.radioGroup { value "selected-option" }

        expect(el?getAttribute "value").toBe "selected-option")

    it "sets name attribute" (fun () ->
        let el = Ion.radioGroup { name "options" }

        expect(el?getAttribute "name").toBe "options")

    it "sets allowEmptySelection attribute" (fun () ->
        let el = Ion.radioGroup { allowEmptySelection true }

        expect(el?getAttribute "allow-empty-selection").toBe "true"))
