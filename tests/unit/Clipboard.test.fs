/// Tests for Solid.js clipboard primitives
module TakinProfit.Solid.Primitives.Clipboard.Tests

open Browser.Dom
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Clipboard
open TakinProfit.Vitest

// =============================================================================
// PresentationStyle Tests
// =============================================================================

describe "PresentationStyle" (fun () ->

    it "has Unspecified value" (fun () ->
        let style = PresentationStyle.Unspecified
        expect(style).toBeDefined()
    )

    it "has Inline value" (fun () ->
        let style = PresentationStyle.Inline
        expect(style).toBeDefined()
    )

    it "has Attachment value" (fun () ->
        let style = PresentationStyle.Attachment
        expect(style).toBeDefined()
    )
)

// =============================================================================
// CopyToClipboardOptions Tests
// =============================================================================

describe "CopyToClipboardOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = CopyToClipboardOptions.empty
        expect(opts.value).toBeUndefined()
        expect(opts.setter).toBeUndefined()
        expect(opts.highlight).toBeUndefined()
    )

    it "withValue creates options with value" (fun () ->
        let opts = CopyToClipboardOptions.withValue "test"
        expect(opts.value.IsSome).toBe true
    )

    it "withHighlight creates options with value and highlight" (fun () ->
        let opts = CopyToClipboardOptions.withHighlight "test" (fun _ -> ())
        expect(opts.value.IsSome).toBe true
        expect(opts.highlight.IsSome).toBe true
    )
)

// =============================================================================
// ClipboardItemStatic Tests
// =============================================================================

describe "ClipboardItemStatic" (fun () ->

    it "create creates ClipboardItem" (fun () ->
        let item = ClipboardItemStatic.create (createObj [ "text/plain", box "test" ])
        expect(item).toBeDefined()
    )

    it "fromText creates text ClipboardItem" (fun () ->
        let item = ClipboardItemStatic.fromText "Hello World"
        expect(item).toBeDefined()
    )
)

// =============================================================================
// writeClipboard Tests
// =============================================================================

describe "writeClipboard" (fun () ->

    it "writeText is defined" (fun () ->
        expect(writeText).toBeDefined()
    )

    it "writeItems is defined" (fun () ->
        expect(writeItems).toBeDefined()
    )

    it "writeClipboard is defined" (fun () ->
        expect(writeClipboard).toBeDefined()
    )
)

// =============================================================================
// readClipboard Tests
// =============================================================================

describe "readClipboard" (fun () ->

    it "readClipboard is defined" (fun () ->
        expect(readClipboard).toBeDefined()
    )
)

// =============================================================================
// createClipboard Tests
// =============================================================================

describe "createClipboard" (fun () ->

    it "createClipboard is defined" (fun () ->
        expect(createClipboard).toBeDefined()
    )

    // Note: createClipboardReadOnly can't be tested in JSDOM
    // because navigator.clipboard.addEventListener is not available
)

// =============================================================================
// copyToClipboard Directive Tests
// =============================================================================

describe "copyToClipboard directive" (fun () ->

    it "copyToClipboard is defined" (fun () ->
        expect(copyToClipboard).toBeDefined()
    )
)

// =============================================================================
// Highlighters Tests
// =============================================================================

describe "Highlighters" (fun () ->

    it "elementHighlighter is defined" (fun () ->
        expect(elementHighlighter).toBeDefined()
    )

    it "elementHighlighterDefault is defined" (fun () ->
        expect(elementHighlighterDefault).toBeDefined()
    )

    it "inputHighlighter is defined" (fun () ->
        expect(inputHighlighter).toBeDefined()
    )

    it "inputHighlighterDefault is defined" (fun () ->
        expect(inputHighlighterDefault).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "ClipboardHelpers" (fun () ->

    it "newClipboardItem is defined" (fun () ->
        expect(newClipboardItem).toBeDefined()
    )

    it "newTextItem creates text item" (fun () ->
        let item = newTextItem "Hello"
        expect(item).toBeDefined()
    )

    it "copyText is defined" (fun () ->
        expect(copyText).toBeDefined()
    )

    // Note: isSupported can't be tested in JSDOM
    // because ClipboardItem.supports is not available
)
