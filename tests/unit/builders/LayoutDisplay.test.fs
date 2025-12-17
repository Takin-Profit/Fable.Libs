/// Tests for Ion layout and display builders (grid, row, col, badge, chip, spinner, progress, avatar, thumbnail)
module TakinProfit.Fable.Solid.Ionic.Tests.LayoutDisplayTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-GRID TESTS
// ============================================================================

describe "Ion.grid" (fun () ->

    it "creates an ion-grid element" (fun () ->
        let el = Ion.grid { "" }

        expect(el?tagName).toBe "ION-GRID")

    it "sets fixed attribute" (fun () ->
        let el = Ion.grid { fixed' true }

        expect(el?getAttribute "fixed").toBeTruthy ()))

// ============================================================================
// ION-ROW TESTS
// ============================================================================

describe "Ion.row" (fun () ->

    it "creates an ion-row element" (fun () ->
        let el = Ion.row { "" }

        expect(el?tagName).toBe "ION-ROW"))

// ============================================================================
// ION-COL TESTS
// ============================================================================

describe "Ion.col" (fun () ->

    it "creates an ion-col element" (fun () ->
        let el = Ion.col { "" }

        expect(el?tagName).toBe "ION-COL")

    it "sets size attribute" (fun () ->
        let el = Ion.col { size "6" }

        expect(el?getAttribute "size").toBe "6")

    it "sets sizeSm attribute" (fun () ->
        let el = Ion.col { sizeSm "4" }

        expect(el?getAttribute "size-sm").toBe "4")

    it "sets sizeMd attribute" (fun () ->
        let el = Ion.col { sizeMd "3" }

        expect(el?getAttribute "size-md").toBe "3")

    it "sets sizeLg attribute" (fun () ->
        let el = Ion.col { sizeLg "2" }

        expect(el?getAttribute "size-lg").toBe "2")

    it "sets sizeXl attribute" (fun () ->
        let el = Ion.col { sizeXl "1" }

        expect(el?getAttribute "size-xl").toBe "1")

    it "sets offset attribute" (fun () ->
        let el = Ion.col { offset "2" }

        expect(el?getAttribute "offset").toBe "2")

    it "sets push attribute" (fun () ->
        let el = Ion.col { push "1" }

        expect(el?getAttribute "push").toBe "1")

    it "sets pull attribute" (fun () ->
        let el = Ion.col { pull "1" }

        expect(el?getAttribute "pull").toBe "1"))

// ============================================================================
// ION-BADGE TESTS
// ============================================================================

describe "Ion.badge" (fun () ->

    it "creates an ion-badge element" (fun () ->
        let el = Ion.badge { "5" }

        expect(el?tagName).toBe "ION-BADGE")

    it "renders text content" (fun () ->
        let el = Ion.badge { "99+" }

        expect(el?textContent).toBe "99+")

    it "sets color attribute" (fun () ->
        let el =
            Ion.badge {
                color "danger"
                "3"
            }

        expect(el?getAttribute "color").toBe "danger"))

// ============================================================================
// ION-CHIP TESTS
// ============================================================================

describe "Ion.chip" (fun () ->

    it "creates an ion-chip element" (fun () ->
        let el = Ion.chip { "Tag" }

        expect(el?tagName).toBe "ION-CHIP")

    it "renders text content" (fun () ->
        let el = Ion.chip { "Label" }

        expect(el?textContent).toBe "Label")

    it "sets color attribute" (fun () ->
        let el =
            Ion.chip {
                color "tertiary"
                "Chip"
            }

        expect(el?getAttribute "color").toBe "tertiary")

    it "sets outline attribute" (fun () ->
        let el =
            Ion.chip {
                outline true
                "Outlined"
            }

        expect(el?getAttribute "outline").toBe "true")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.chip {
                disabled true
                "Disabled"
            }

        expect(el?getAttribute "disabled").toBe "true"))

// ============================================================================
// ION-SPINNER TESTS
// ============================================================================

describe "Ion.spinner" (fun () ->

    it "creates an ion-spinner element" (fun () ->
        let el = Ion.spinner { () }

        expect(el?tagName).toBe "ION-SPINNER")

    it "sets name attribute" (fun () ->
        let el = Ion.spinner { name "crescent" }

        expect(el?getAttribute "name").toBe "crescent")

    it "sets color attribute" (fun () ->
        let el = Ion.spinner { color "primary" }

        expect(el?getAttribute "color").toBe "primary")

    it "sets paused attribute" (fun () ->
        let el = Ion.spinner { paused true }

        expect(el?getAttribute "paused").toBe "true")

    it "sets duration attribute" (fun () ->
        let el = Ion.spinner { duration 1000.0 }

        expect(el?getAttribute "duration").toBe "1000"))

// ============================================================================
// ION-PROGRESS-BAR TESTS
// ============================================================================

describe "Ion.progressBar" (fun () ->

    it "creates an ion-progress-bar element" (fun () ->
        let el = Ion.progressBar { () }

        expect(el?tagName).toBe "ION-PROGRESS-BAR")

    it "sets value attribute" (fun () ->
        let el = Ion.progressBar { value 0.5 }

        expect(el?getAttribute "value").toBe "0.5")

    it "sets buffer attribute" (fun () ->
        let el = Ion.progressBar { buffer 0.7 }

        expect(el?getAttribute "buffer").toBe "0.7")

    it "sets type attribute" (fun () ->
        let el = Ion.progressBar { type' "indeterminate" }

        expect(el?getAttribute "type").toBe "indeterminate")

    it "sets color attribute" (fun () ->
        let el = Ion.progressBar { color "success" }

        expect(el?getAttribute "color").toBe "success")

    it "sets reversed attribute" (fun () ->
        let el = Ion.progressBar { reversed true }

        expect(el?getAttribute "reversed").toBe "true"))

// ============================================================================
// ION-SKELETON-TEXT TESTS
// ============================================================================

describe "Ion.skeletonText" (fun () ->

    it "creates an ion-skeleton-text element" (fun () ->
        let el = Ion.skeletonText { () }

        expect(el?tagName).toBe "ION-SKELETON-TEXT")

    it "sets animated attribute" (fun () ->
        let el = Ion.skeletonText { animated true }

        expect(el?getAttribute "animated").toBe "true"))

// ============================================================================
// ION-AVATAR TESTS
// ============================================================================

describe "Ion.avatar" (fun () ->

    it "creates an ion-avatar element" (fun () ->
        let el = Ion.avatar { "" }

        expect(el?tagName).toBe "ION-AVATAR"))

// ============================================================================
// ION-THUMBNAIL TESTS
// ============================================================================

describe "Ion.thumbnail" (fun () ->

    it "creates an ion-thumbnail element" (fun () ->
        let el = Ion.thumbnail { "" }

        expect(el?tagName).toBe "ION-THUMBNAIL"))

// ============================================================================
// ION-IMG TESTS
// ============================================================================

describe "Ion.img" (fun () ->

    it "creates an ion-img element" (fun () ->
        let el = Ion.img { () }

        expect(el?tagName).toBe "ION-IMG")

    it "sets src attribute" (fun () ->
        let el = Ion.img { src "/images/photo.jpg" }

        expect(el?getAttribute "src").toBe "/images/photo.jpg")

    it "sets alt attribute" (fun () ->
        let el = Ion.img { alt "Profile photo" }

        expect(el?getAttribute "alt").toBe "Profile photo"))

// ============================================================================
// ION-TEXT TESTS
// ============================================================================

describe "Ion.text" (fun () ->

    it "creates an ion-text element" (fun () ->
        let el = Ion.text { "Hello" }

        expect(el?tagName).toBe "ION-TEXT")

    it "renders text content" (fun () ->
        let el = Ion.text { "Sample text" }

        expect(el?textContent).toBe "Sample text")

    it "sets color attribute" (fun () ->
        let el =
            Ion.text {
                color "warning"
                "Warning message"
            }

        expect(el?getAttribute "color").toBe "warning"))

// ============================================================================
// ION-ACCORDION TESTS
// ============================================================================

describe "Ion.accordion" (fun () ->

    it "creates an ion-accordion element" (fun () ->
        let el = Ion.accordion { "" }

        expect(el?tagName).toBe "ION-ACCORDION")

    it "sets value attribute" (fun () ->
        let el = Ion.accordion { value "section1" }

        expect(el?getAttribute "value").toBe "section1")

    it "sets disabled attribute" (fun () ->
        let el = Ion.accordion { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets readonly attribute" (fun () ->
        let el = Ion.accordion { readonly true }

        expect(el?getAttribute "readonly").toBe "true")

    it "sets toggleIcon attribute" (fun () ->
        let el = Ion.accordion { toggleIcon "caret-down" }

        expect(el?getAttribute "toggle-icon").toBe "caret-down")

    it "sets toggleIconSlot attribute" (fun () ->
        let el = Ion.accordion { toggleIconSlot "start" }

        expect(el?getAttribute "toggle-icon-slot").toBe "start"))

// ============================================================================
// ION-ACCORDION-GROUP TESTS
// ============================================================================

describe "Ion.accordionGroup" (fun () ->

    it "creates an ion-accordion-group element" (fun () ->
        let el = Ion.accordionGroup { "" }

        expect(el?tagName).toBe "ION-ACCORDION-GROUP")

    it "sets value attribute" (fun () ->
        let el = Ion.accordionGroup { value "first" }

        expect(el?getAttribute "value").toBe "first")

    it "sets multiple attribute" (fun () ->
        let el = Ion.accordionGroup { multiple true }

        expect(el?getAttribute "multiple").toBe "true")

    it "sets animated attribute" (fun () ->
        let el = Ion.accordionGroup { animated false }

        expect(el?getAttribute "animated").toBe "false")

    it "sets expand attribute" (fun () ->
        let el = Ion.accordionGroup { expand "inset" }

        expect(el?getAttribute "expand").toBe "inset")

    it "sets disabled attribute" (fun () ->
        let el = Ion.accordionGroup { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets readonly attribute" (fun () ->
        let el = Ion.accordionGroup { readonly true }

        expect(el?getAttribute "readonly").toBe "true"))

// ============================================================================
// ION-SEGMENT TESTS
// ============================================================================

describe "Ion.segment" (fun () ->

    it "creates an ion-segment element" (fun () ->
        let el = Ion.segment { "" }

        expect(el?tagName).toBe "ION-SEGMENT")

    it "sets value attribute" (fun () ->
        let el = Ion.segment { value 1.0 }

        expect(el?getAttribute "value").toBe "1")

    it "sets disabled attribute" (fun () ->
        let el = Ion.segment { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets color attribute" (fun () ->
        let el = Ion.segment { color "secondary" }

        expect(el?getAttribute "color").toBe "secondary")

    it "sets scrollable attribute" (fun () ->
        let el = Ion.segment { scrollable true }

        expect(el?getAttribute "scrollable").toBe "true"))

// ============================================================================
// ION-SEGMENT-BUTTON TESTS
// ============================================================================

describe "Ion.segmentButton" (fun () ->

    it "creates an ion-segment-button element" (fun () ->
        let el = Ion.segmentButton { "Tab" }

        expect(el?tagName).toBe "ION-SEGMENT-BUTTON")

    it "sets value attribute" (fun () ->
        let el =
            Ion.segmentButton {
                value 1.0
                "Tab 1"
            }

        expect(el?getAttribute "value").toBe "1")

    it "sets disabled attribute" (fun () ->
        let el =
            Ion.segmentButton {
                disabled true
                "Disabled Tab"
            }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets layout attribute" (fun () ->
        let el =
            Ion.segmentButton {
                layout "icon-top"
                "Tab"
            }

        expect(el?getAttribute "layout").toBe "icon-top")

    it "renders text content" (fun () ->
        let el = Ion.segmentButton { "My Tab" }

        expect(el?textContent).toBe "My Tab"))
