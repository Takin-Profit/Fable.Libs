<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Clipboard" alt="Solid Primitives Clipboard">
</p>

# @solid-primitives/clipboard

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/clipboard?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/clipboard)
[![size](https://img.shields.io/npm/v/@solid-primitives/clipboard?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/clipboard)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitive to make reading and writing to [Clipboard API](https://developer.mozilla.org/en-US/docs/Web/API/Clipboard_API) easy. Comes with convenient directive to write to clipboard.

- [`readClipboard`](#readclipboard) - Non-reactive primitive for reading clipboard
- [`writeClipboard`](#writeclipboard) - Non-reactive primitive for writing clipboard
- [`createClipboard`](#createclipboard) - Reactive primitive with full facilities for reading and writing
- [`copyToClipboard`](#copytoclipboard) - Convenient directive for copying to clipboard
- [`newClipboardItem`](#newclipboarditem) - Helper for creating ClipboardItem types

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Clipboard
femto --resolve
```

## Working with Promises in Fable

Since clipboard operations are asynchronous, you'll use Fable's Promise computation expression:

```fsharp
open Fable.Promise

// Use promise { ... } CE for async operations
promise {
    let! result = someAsyncFunction()
    // Use result
}

// Use do! for side effects
promise {
    do! someAsyncVoidFunction()
}
```

## Types

### ClipboardItem

```fsharp
type ClipboardItem =
    abstract types: string array
    abstract presentationStyle: PresentationStyle
    abstract getType: mimeType: string -> JS.Promise<Blob>
```

### PresentationStyle

```fsharp
[<RequireQualifiedAccess>]
type PresentationStyle =
    | Unspecified
    | Inline
    | Attachment
```

### ClipboardResourceItem

```fsharp
type ClipboardResourceItem =
    abstract ``type``: string
    abstract text: string option
    abstract blob: Blob
```

### CopyToClipboardOptions

```fsharp
type CopyToClipboardOptions = {
    value: obj option
    setter: (U2<string, ClipboardItem array> -> JS.Promise<unit>) option
    highlight: HighlightModifier option
}
```

## Non-Reactive Primitives

### readClipboard

```fsharp
open Fable.Promise
open TakinProfit.Solid.Primitives.Clipboard

promise {
    let! clipboard = readClipboard()
    for item in clipboard do
        if item.``type`` = "text/plain" then
            printfn "Text: %s" item.text.Value
}
```

### writeClipboard

```fsharp
open Fable.Promise
open TakinProfit.Solid.Primitives.Clipboard

// Write text
promise {
    do! writeText "Hello World"
}

// Write ClipboardItems
promise {
    let blob = Blob.Create([|"Hello World"|], {| ``type`` = "text/plain" |})
    let items = [| ClipboardItemStatic.fromText "Hello World" |]
    do! writeItems items
}
```

## Reactive Primitive

### createClipboard

```fsharp
open Fable.Promise
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Clipboard

let clipboard, refresh, write = createClipboardReadOnly()

Solid.createEffect (fun () ->
    match clipboard.state with
    | ResourceState.Ready ->
        for item in clipboard.latest do
            printfn "Item type: %s" item.``type``
    | _ -> ()
)

// Read from clipboard
refresh()
```

With reactive data:

```fsharp
let data, setData = Solid.createSignal "Hello"
let clipboard, refresh, write = createClipboardWithText data

// Write manually
promise {
    do! write (U2.Case1 "manual write")
}
```

## Directive

### copyToClipboard

```fsharp
Html.input (
    type' = "text",
    value = "Copy me"
) {
    use' "copyToClipboard" CopyToClipboardOptions.empty
}

// Custom value
Html.input (
    type' = "text",
    value = "Original"
) {
    use' "copyToClipboard" (CopyToClipboardOptions.withValue "Custom value")
}
```

## Helper Functions

```fsharp
// Create from text
let textItem = newTextItem "Hello World"

// From Blob
promise {
    let! blob = getImageBlob()
    let imageItem = newBlobItem "image/png" blob
    do! writeItems [| imageItem |]
}

// Copy text helper
promise {
    do! copyText "Hello World"
}
```

## Real-World Example

### Copy Button Component

```fsharp
open Fable.Promise
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Clipboard

type CopyButtonProps = {
    text: string
    class': string option
}

let CopyButton (props: CopyButtonProps) =
    let copied, setCopied = Solid.createSignal false
    let timer, setTimer = Solid.createSignal None

    let handleCopy _ =
        promise {
            do! copyText props.text
            setCopied true
            setTimer (Some (Browser.Dom.window.setTimeout(fun () ->
                setCopied false
            , 2000))
        }

    Solid.onCleanup (fun () ->
        match timer() with
        | Some t -> Browser.Dom.window.clearTimeout t
        | None -> ()
    )

    Html.button (
        class' = match props.class' with
                   | Some c -> c
                   | None -> "copy-button",
        onClick = handleCopy
    ) {
        Html.text (if copied() then "Copied!" else props.text)
        Html.i (class' = if copied() then "icon-check" else "icon-copy") {}
    }
```

## Demo

https://primitives.solidjs.community/playground/clipboard/

## License

MIT
