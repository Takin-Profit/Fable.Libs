# TakinProfit.Solid.Primitives.Clipboard

Fable bindings for [@solid-primitives/clipboard](https://github.com/solidjs-community/solid-primitives/tree/main/packages/clipboard) - reactive clipboard access for SolidJS.

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Clipboard
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Clipboard

// Copy text to clipboard
copyText "Hello, World!" |> ignore

// React to clipboard changes
let clipboard, refresh, write = createClipboardReadOnly()
```

## API

### Simple Copy/Read

```fsharp
// Write text to clipboard
writeText "Hello" |> ignore

// Write custom clipboard items
let item = newTextItem "Custom text"
writeItems [| item |] |> ignore

// Read from clipboard
let items = readClipboard() |> Async.AwaitPromise
```

### createClipboard

Reactive clipboard management:

```fsharp
// Read-only mode
let clipboard, refresh, write = createClipboardReadOnly()

// Reactive write - automatically copies when signal changes
let data, setData = Solid.createSignal "Hello"
let clipboard, refresh, write = createClipboardWithText data

setData "foobar"  // writes "foobar" to clipboard
refresh()         // reads and refreshes the resource
```

### newClipboardItem

Create clipboard items for different MIME types:

```fsharp
// Text item
let textItem = newTextItem "Hello"

// Blob item (e.g., image)
let blobItem = newBlobItem "image/png" myBlob
```

### Check Support

```fsharp
if isSupported "image/png" then
    // Can copy PNG images
```

## License

MIT
