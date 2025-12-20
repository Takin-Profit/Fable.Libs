/// Solid.js clipboard primitives
///
/// Bindings for @solid-primitives/clipboard
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/clipboard
namespace TakinProfit.Solid.Primitives.Clipboard

open Browser.Types
open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// ClipboardItem Types (Web API)
// =============================================================================

/// Presentation style for ClipboardItem
[<RequireQualifiedAccess; StringEnum>]
type PresentationStyle =
    | [<CompiledName("unspecified")>] Unspecified
    | [<CompiledName("inline")>] Inline
    | [<CompiledName("attachment")>] Attachment

/// ClipboardItem from the Web Clipboard API
/// Represents a single item format when reading/writing clipboard data
[<AllowNullLiteral>]
type ClipboardItem =
    /// Returns an array of MIME types available within the ClipboardItem
    abstract types: string array with get
    /// Returns the presentation style: "unspecified", "inline", or "attachment"
    abstract presentationStyle: PresentationStyle with get
    /// Returns a Promise that resolves with a Blob of the requested MIME type
    abstract getType: mimeType: string -> JS.Promise<Blob>

/// Static methods for ClipboardItem
module ClipboardItemStatic =
    /// Check if a MIME type is supported by the clipboard
    [<Emit("ClipboardItem.supports($0)")>]
    let supports (mimeType: string) : bool = jsNative

    /// Create a new ClipboardItem with MIME type -> data mapping
    [<Emit("new ClipboardItem($0)")>]
    let create (data: obj) : ClipboardItem = jsNative

    /// Create a ClipboardItem from a string
    let inline fromText (text: string) : ClipboardItem =
        create (createObj [ "text/plain", box text ])

    /// Create a ClipboardItem from a Blob
    let inline fromBlob (mimeType: string) (blob: Blob) : ClipboardItem =
        create (createObj [ mimeType, box blob ])

// =============================================================================
// Resource Item Type
// =============================================================================

/// Clipboard resource item returned by createClipboard
[<AllowNullLiteral>]
type ClipboardResourceItem =
    /// MIME type of the item
    abstract ``type``: string with get
    /// Text content (if type is text/plain)
    abstract text: string option with get
    /// Blob data
    abstract blob: Blob with get

// =============================================================================
// Option Types
// =============================================================================

/// Type for highlight modifier functions
type HighlightModifier = obj -> unit

/// Options for copyToClipboard directive
type CopyToClipboardOptions =
    { value: obj option
      setter: (U2<string, ClipboardItem array> -> JS.Promise<unit>) option
      highlight: HighlightModifier option }

module CopyToClipboardOptions =
    /// Create empty options
    let empty : CopyToClipboardOptions =
        { value = None; setter = None; highlight = None }

    /// Create options with just a value
    let withValue (value: obj) : CopyToClipboardOptions =
        { value = Some value; setter = None; highlight = None }

    /// Create options with value and highlight
    let withHighlight (value: obj) (highlight: HighlightModifier) : CopyToClipboardOptions =
        { value = Some value; setter = None; highlight = Some highlight }

// =============================================================================
// Non-Reactive Primitives
// =============================================================================

[<AutoOpen>]
module ClipboardPrimitives =

    /// Async write to the clipboard
    /// @param data - Data to write - either a string or ClipboardItem array
    [<Import("writeClipboard", "@solid-primitives/clipboard")>]
    let writeClipboard (data: U2<string, ClipboardItem array>) : JS.Promise<unit> = jsNative

    /// Write a string to the clipboard
    let inline writeText (text: string) : JS.Promise<unit> =
        writeClipboard (U2.Case1 text)

    /// Write ClipboardItems to the clipboard
    let inline writeItems (items: ClipboardItem array) : JS.Promise<unit> =
        writeClipboard (U2.Case2 items)

    /// Async read from the clipboard
    /// @returns Promise of ClipboardItem array
    [<Import("readClipboard", "@solid-primitives/clipboard")>]
    let readClipboard () : JS.Promise<ClipboardItem array> = jsNative

// =============================================================================
// Reactive Primitive
// =============================================================================

[<AutoOpen>]
module ReactiveClipboard =

    /// Creates a reactive primitive for managing the clipboard.
    /// Returns a resource representing clipboard elements, a refetch function, and write function.
    ///
    /// @param data - Optional data signal to write to the clipboard
    /// @param deferInitial - If true, defers initial write (default: false)
    /// @returns Tuple of (clipboardItems resource, refetch function, write function)
    ///
    /// Usage:
    ///   let data, setData = Solid.createSignal "Hello"
    ///   let clipboard, refresh, write = createClipboard (Some data) None
    ///
    ///   setData "foobar"  // writes "foobar" to clipboard
    ///   refresh()         // reads from clipboard and updates signal
    [<Import("createClipboard", "@solid-primitives/clipboard")>]
    let createClipboard
        (data: Accessor<U2<string, ClipboardItem array>> option)
        (deferInitial: bool option)
        : Resource<ClipboardResourceItem array> * (unit -> unit) * (U2<string, ClipboardItem array> -> JS.Promise<unit>) = jsNative

    /// createClipboard with a string accessor
    let inline createClipboardWithText
        (data: Accessor<string>)
        : Resource<ClipboardResourceItem array> * (unit -> unit) * (U2<string, ClipboardItem array> -> JS.Promise<unit>) =
        createClipboard (Some (fun () -> U2.Case1 (data()))) None

    /// createClipboard without initial data (read-only mode)
    let inline createClipboardReadOnly ()
        : Resource<ClipboardResourceItem array> * (unit -> unit) * (U2<string, ClipboardItem array> -> JS.Promise<unit>) =
        createClipboard None None

// =============================================================================
// Directive
// =============================================================================

[<AutoOpen>]
module ClipboardDirective =

    /// A directive that makes it easy to copy data to clipboard on click.
    /// Using it on input captures its value, on HTMLElement uses innerHTML.
    ///
    /// Usage:
    ///   Html.input () { Attr.custom ("use:copyToClipboard", true) }
    ///   Html.input () { Attr.custom ("use:copyToClipboard", CopyToClipboardOptions.withValue "custom") }
    [<Import("copyToClipboard", "@solid-primitives/clipboard")>]
    let copyToClipboard : obj = jsNative

// =============================================================================
// Highlighters
// =============================================================================

[<AutoOpen>]
module Highlighters =

    /// A modifier that highlights/selects a range on an HTML element.
    /// @param start - Starting point to highlight (default: 0)
    /// @param end - Ending point to highlight (default: 0)
    /// @returns A modifier function
    [<Import("element", "@solid-primitives/clipboard")>]
    let elementHighlighter (startPos: int) (endPos: int) : HighlightModifier = jsNative

    /// element highlighter with defaults
    [<Import("element", "@solid-primitives/clipboard")>]
    let elementHighlighterDefault () : HighlightModifier = jsNative

    /// A modifier that highlights/selects a range on an HTML input element.
    /// @param start - Starting point to highlight (default: 0)
    /// @param end - Ending point to highlight (default: input.value.length)
    /// @returns A modifier function
    [<Import("input", "@solid-primitives/clipboard")>]
    let inputHighlighter (startPos: int) (endPos: int) : HighlightModifier = jsNative

    /// input highlighter with defaults (selects all)
    [<Import("input", "@solid-primitives/clipboard")>]
    let inputHighlighterDefault () : HighlightModifier = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module ClipboardHelpers =

    /// Create a new ClipboardItem with the given MIME type and data
    /// @param mimeType - The MIME type (e.g., "text/plain", "image/png")
    /// @param data - The data as string or Blob
    /// @returns A new ClipboardItem
    [<Import("newClipboardItem", "@solid-primitives/clipboard")>]
    let newClipboardItem (mimeType: string) (data: U2<string, Blob>) : ClipboardItem = jsNative

    /// Create a text clipboard item
    let inline newTextItem (text: string) : ClipboardItem =
        newClipboardItem "text/plain" (U2.Case1 text)

    /// Create a clipboard item from a Blob
    let inline newBlobItem (mimeType: string) (blob: Blob) : ClipboardItem =
        newClipboardItem mimeType (U2.Case2 blob)

    /// Copy text to clipboard (simple helper)
    let inline copyText (text: string) : JS.Promise<unit> =
        writeText text

    /// Check if a MIME type is supported
    let inline isSupported (mimeType: string) : bool =
        ClipboardItemStatic.supports mimeType
