<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=Share" alt="Solid Primitives Share">
</p>

# @solid-primitives/share

[![size](https://img.shields.io/bundlephobia/minzip/@solid-primitives/share?style=for-the-badge)](https://bundlephobia.com/package/@solid-primitives/share)
[![version](https://img.shields.io/npm/v/@solid-primitives/share?style=for-the-badge)](https://www.npmjs.com/package/@solid-primitives/share)
[![stage](https://img.shields.io/endpoint?style=for-the-badge&url=https%3A%2F%2Fraw.githubusercontent.com%2Fsolidjs-community%2Fsolid-primitives%2Fmain%2Fassets%2Fbadges%2Fstage-3.json)](https://github.com/solidjs-community/solid-primitives#contribution-process)

Primitives for supporting sharing of resources on social media and beyond.

- [`createSocialShare`](#createsocialshare) - A primitive for sharing on social media
- [`makeWebShare`](#makewebshare) - Non-reactive WebShare primitive
- [`createWebShare`](#createwebshare) - Reactive WebShare status

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Share
femto --resolve
```

## Types

### Network

Network type for social sharing (string URL pattern with placeholders).

**Placeholders:**
- `@u` - URL
- `@t` - Title
- `@d` - Description
- `@q` - Quote
- `@h` - Hashtags
- `@m` - Media
- `@tu` - Twitter/X user

### SharePopupOptions

Options for sharing popup window.

```fsharp
type SharePopupOptions = {
    height: int option
    width: int option
    popupLeft: int option
    popupTop: int option
}
```

### SocialShareOptions

Options for social sharing.

```fsharp
type SocialShareOptions = {
    network: Network option
    url: string
    title: string
    description: string
    quote: string option
    hashtags: string option
    twitterUser: string option
    media: string option
    tag: string option
    popup: SharePopupOptions option
}
```

### SocialShareResult

Return type for createSocialShare.

```fsharp
type SocialShareResult = {
    share: Network option -> unit
    close: unit -> unit
    isSharing: Accessor<bool>
}
```

### ShareData

Data for Web Share API.

```fsharp
type ShareData = {
    url: string option
    title: string option
    text: string option
    files: Browser.Types.File array option
}
```

### ShareStatus

Share status returned by createWebShare.

```fsharp
type ShareStatus = {
    abstract status: bool option
    abstract message: string option
}
```

## API

### Network Constants

Supported social network share URLs:

```fsharp
module Networks =
    let BAIDU: Network
    let BUFFER: Network
    let BLUESKY: Network
    let EMAIL: Network
    let EVERNOTE: Network
    let FACEBOOK: Network
    let FLIPBOARD: Network
    let HACKERNEWS: Network
    let INSTAPAPER: Network
    let LINE: Network
    let LINKEDIN: Network
    let MESSANGER: Network
    let ODNOKLASSNIKI: Network
    let PINTEREST: Network
    let POCKET: Network
    let QUORA: Network
    let REDDIT: Network
    let SKYPE: Network
    let SMS: Network
    let STUMBLEUPON: Network
    let TELEGRAM: Network
    let TUMBLR: Network
    let TWITTER: Network
    let X: Network
    let VIBER: Network
    let VK: Network
    let WEIBO: Network
    let WHATSAPP: Network
    let WORDPRESS: Network
    let XING: Network
    let YAMMER: Network
```

### createSocialShare

Primitive for sharing on social media and beyond.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let share, close, isSharing = createSocialShare (fun () ->
    SocialShareOptions.create "https://solidjs.com" "SolidJS" "Simple reactivity!"
)

share (Some Networks.BLUESKY)
```

**Type signature:**
```fsharp
let createSocialShare (options: unit -> SocialShareOptions) : SocialShareResult
```

### makeWebShare

Generates a simple non-reactive WebShare primitive. Uses browser's WebShare API.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let share = makeWebShare ()

promise {
    try
        do! share (ShareData.fromUrl "https://solidjs.com")
    with ex ->
        printfn "Share failed: %A" ex
}
|> Promise.start
```

**Type signature:**
```fsharp
let makeWebShare () : ShareData -> JS.Promise<unit>
```

### createWebShare

Creates a reactive status about web share. Automatically shares when data signal changes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let data, setData = Solid.createSignal (ShareData.fromUrl "")

let shareStatus = createWebShare data

Solid.createEffect (fun () ->
    printfn "Status: %A, Message: %A" shareStatus.status shareStatus.message
)

setData (ShareData.fromUrl "https://solidjs.com")
```

**Type signatures:**
```fsharp
let createWebShare (data: Accessor<ShareData>) : ShareStatus
let createWebShareDeferred (data: Accessor<ShareData>) : ShareStatus
```

## Helper Functions

### SocialShareOptions

Create and configure share options.

```fsharp
// Basic options
let opts = SocialShareOptions.create "https://example.com" "Title" "Description"

// Add hashtags
let opts = SocialShareOptions.withHashtags "tag1,tag2" opts

// Add Twitter user
let opts = SocialShareOptions.withTwitterUser "@username" opts

// Add media (for Pinterest, VK, Weibo, WordPress)
let opts = SocialShareOptions.withMedia "https://example.com/image.jpg" opts

// Add quote (for Facebook)
let opts = SocialShareOptions.withQuote "My quote" opts
```

**Type signatures:**
```fsharp
let SocialShareOptions.create (url: string) (title: string) (description: string) : SocialShareOptions
let SocialShareOptions.withHashtags (hashtags: string) (opts: SocialShareOptions) : SocialShareOptions
let SocialShareOptions.withTwitterUser (user: string) (opts: SocialShareOptions) : SocialShareOptions
let SocialShareOptions.withMedia (mediaUrl: string) (opts: SocialShareOptions) : SocialShareOptions
let SocialShareOptions.withQuote (quote: string) (opts: SocialShareOptions) : SocialShareOptions
```

### SharePopupOptions

Configure popup window options.

```fsharp
// Empty options
let opts = SharePopupOptions.empty

// With size
let opts = SharePopupOptions.withSize 600 400
```

**Type signatures:**
```fsharp
let SharePopupOptions.empty : SharePopupOptions
let SharePopupOptions.withSize (width: int) (height: int) : SharePopupOptions
```

### ShareData

Create share data for Web Share API.

```fsharp
// From URL
let data = ShareData.fromUrl "https://example.com"

// From URL and title
let data = ShareData.fromUrlAndTitle "https://example.com" "Title"

// Create with all fields
let data = ShareData.create (Some "https://example.com") (Some "Title") (Some "Text")
```

**Type signatures:**
```fsharp
let ShareData.fromUrl (url: string) : ShareData
let ShareData.fromUrlAndTitle (url: string) (title: string) : ShareData
let ShareData.create (url: string option) (title: string option) (text: string option) : ShareData
```

### Quick Share Helpers

Share to specific networks quickly.

```fsharp
// Share to network
shareToNetwork Networks.FACEBOOK "https://example.com" "Title" "Description"

// Share to Twitter/X
shareToTwitter "https://example.com" "Title" (Some "tag1,tag2")

// Share to Bluesky
shareToBluesky "https://example.com" "Title" "Description"

// Share to LinkedIn
shareToLinkedIn "https://example.com"

// Share via Email
shareViaEmail "https://example.com" "Subject" "Body text"

// Share to WhatsApp
shareToWhatsApp "https://example.com" "Title" "Description"
```

**Type signatures:**
```fsharp
let shareToNetwork (network: Network) (url: string) (title: string) (description: string) : unit
let shareToTwitter (url: string) (title: string) (hashtags: string option) : unit
let shareToBluesky (url: string) (title: string) (description: string) : unit
let shareToLinkedIn (url: string) : unit
let shareViaEmail (url: string) (subject: string) (body: string) : unit
let shareToWhatsApp (url: string) (title: string) (description: string) : unit
```

## Real-World Examples

### Basic Social Share

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let BasicSocialShareExample () =
    let share, close, isSharing = createSocialShare (fun () ->
        SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple and well-behaved reactivity!"
    )

    Html.div () {
        Html.button (onClick = fun _ -> share (Some Networks.TWITTER)) {
            "Share on Twitter"
        }

        Html.button (onClick = fun _ -> share (Some Networks.FACEBOOK)) {
            "Share on Facebook"
        }

        Html.button (onClick = fun _ -> share (Some Networks.LINKEDIN)) {
            "Share on LinkedIn"
        }

        Html.button (onClick = fun _ -> share (Some Networks.WHATSAPP)) {
            "Share on WhatsApp"
        }

        Html.p () {
            sprintf "Sharing: %b" isSharing()
        }
    }
}
```

### Share with Hashtags

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let ShareWithHashtagsExample () =
    let hashtags, setHashtags = Solid.createSignal "solidjs,fable,reactive")

    let share, close, isSharing = createSocialShare (fun () ->
        let opts = SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple reactivity!"
        SocialShareOptions.withHashtags hashtags() opts
    )

    Html.div () {
        Html.input (
            value = hashtags(),
            onChange = fun e -> setHashtags ((e.target :?> HTMLInputElement).value),
            placeholder = "Hashtags (comma separated)"
        ) {}

        Html.button (onClick = fun _ -> share (Some Networks.TWITTER)) {
            "Share on Twitter"
        }

        Html.button (onClick = fun _ -> share (Some Networks.BLUESKY)) {
            "Share on Bluesky"
        }
    }
}
```

### Share to Multiple Networks

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let ShareToMultipleExample () =
    let share, close, isSharing = createSocialShare (fun () ->
        SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple reactivity!"
    )

    let networks = [|
        ("Twitter", Networks.TWITTER)
        ("Facebook", Networks.FACEBOOK)
        ("LinkedIn", Networks.LINKEDIN)
        ("WhatsApp", Networks.WHATSAPP)
        ("Reddit", Networks.REDDIT)
    |]

    Html.div () {
        Solid.For (each = networks, children = fun (name, net) _ ->
            Html.button (
                onClick = fun _ -> share (Some net)
            ) {
                sprintf "Share on %s" name
            }
        )
    }
}
```

### Popup Share Window

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let PopupShareWindowExample () =
    let share, close, isSharing = createSocialShare (fun () ->
        let opts = SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple reactivity!"
        { opts with popup = Some (SharePopupOptions.withSize 600 400) }
    )

    Html.div () {
        Html.button (onClick = fun _ -> share (Some Networks.FACEBOOK)) {
            "Share with Popup"
        }

        Html.button (onClick = fun _ -> close ()) {
            "Close Popup"
        }
    }
}
```

### Web Share API

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let WebShareExample () =
    let share = makeWebShare ()

    let handleShare url title text =
        promise {
            try
                let data = ShareData.create (Some url) (Some title) (Some text)
                do! share data
                printfn "Share successful!"
            with ex ->
                printfn "Share failed: %A" ex
        }
        |> Promise.start

    Html.div () {
        Html.button (onClick = fun _ ->
            handleShare "https://solidjs.com" "SolidJS" "Simple reactivity!"
        ) {
            "Share via Web Share API"
        }
    }
}
```

### Reactive Web Share

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let ReactiveWebShareExample () =
    let data, setData = Solid.createSignal (ShareData.fromUrl "")

    let shareStatus = createWebShare data

    let triggerShare () =
        setData (ShareData.create
            (Some "https://solidjs.com")
            (Some "SolidJS")
            (Some "Simple reactivity!")
        )

    Html.div () {
        Html.button (onClick = fun _ -> triggerShare ()) {
            "Share"
        }

        Solid.Show (``when`` = (fun () -> shareStatus.status.IsSome)) {
            match shareStatus.status with
            | Some true ->
                Html.p (class' = "success") {
                    "Share successful!"
                }
            | Some false ->
                Html.p (class' = "error") {
                    sprintf "Share failed: %s" (shareStatus.message |> Option.defaultValue "Unknown error")
                }
            | None -> ()
        }
    }
}
```

### Share with Media

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let ShareWithMediaExample () =
    let share, close, isSharing = createSocialShare (fun () ->
        let opts = SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple reactivity!"
        SocialShareOptions.withMedia "https://solidjs.com/assets/logo.png" opts
    )

    Html.div () {
        Html.button (onClick = fun _ -> share (Some Networks.PINTEREST)) {
            "Share to Pinterest"
        }

        Html.button (onClick = fun _ -> share (Some Networks.VK)) {
            "Share to VK"
        }

        Html.button (onClick = fun _ -> share (Some Networks.WEIBO)) {
            "Share to Weibo"
        }

        Html.button (onClick = fun _ -> share (Some Networks.WORDPRESS)) {
            "Share to WordPress"
        }
    }
}
```

### Custom Network Share

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let CustomNetworkShareExample () =
    let customNetwork: Network =
        "https://custom-share.com/?url=@u&title=@t&desc=@d"

    let share, close, isSharing = createSocialShare (fun () ->
        SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple reactivity!"
    )

    Html.div () {
        Html.button (onClick = fun _ -> share (Some customNetwork)) {
            "Share to Custom Network"
        }
    }
}
```

### Share from Form

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

type ShareFormData = {
    url: string
    title: string
    description: string
}

let ShareFromFormExample () =
    let url, setUrl = Solid.createSignal ""
    let title, setTitle = Solid.createSignal ""
    let description, setDescription = Solid.createSignal ""

    let share, close, isSharing = createSocialShare (fun () ->
        SocialShareOptions.create url() title() description()
    )

    Html.div () {
        Html.input (
            value = url(),
            onChange = fun e -> setUrl ((e.target :?> HTMLInputElement).value),
            placeholder = "URL"
        ) {}

        Html.input (
            value = title(),
            onChange = fun e -> setTitle ((e.target :?> HTMLInputElement).value),
            placeholder = "Title"
        ) {}

        Html.textarea (
            value = description(),
            onChange = fun e -> setDescription ((e.target :?> HTMLTextAreaElement).value),
            placeholder = "Description"
        ) {}

        Html.button (
            onClick = fun _ -> share (Some Networks.FACEBOOK),
            disabled = url() = "" || title() = ""
        ) {
            "Share on Facebook"
        }
    }
}
```

### Deferred Web Share

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let DeferredWebShareExample () =
    let data, setData = Solid.createSignal (ShareData.fromUrl "")

    let shareStatus = createWebShareDeferred data

    let manualShare () =
        setData (ShareData.fromUrl "https://solidjs.com")
        setData (ShareData.fromUrl "")  // Reset to prevent immediate share

    Html.div () {
        Html.button (onClick = fun _ -> manualShare ()) {
            "Trigger Manual Share"
        }

        Solid.Show (``when`` = (fun () -> shareStatus.status.IsSome)) {
            match shareStatus.status with
            | Some true ->
                Html.p (class' = "success") {
                    "Shared successfully!"
                }
            | Some false ->
                Html.p (class' = "error") {
                    sprintf "Share failed: %A" shareStatus.message
                }
            | None -> ()
        }
    }
}
```

### Email Share

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let EmailShareExample () =
    let url, setUrl = Solid.createSignal "https://solidjs.com"
    let subject, setSubject = Solid.createSignal "Check this out!"
    let body, setBody = Solid.createSignal "I found this awesome JavaScript framework."

    Html.div () {
        Html.input (
            value = subject(),
            onChange = fun e -> setSubject ((e.target :?> HTMLInputElement).value),
            placeholder = "Subject"
        ) {}

        Html.textarea (
            value = body(),
            onChange = fun e -> setBody ((e.target :?> HTMLTextAreaElement).value),
            placeholder = "Body"
        ) {}

        Html.button (onClick = fun _ ->
            shareViaEmail url() subject() body()
        ) {
            "Share via Email"
        }
    }
}
```

### Twitter/X Share with User Mention

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let TwitterShareExample () =
    let tweet, setTweet = Solid.createSignal "Check out SolidJS!"
    let url, setUrl = Solid.createSignal "https://solidjs.com"
    let hashtags, setHashtags = Solid.createSignal "solidjs,fable,reactive")

    let share, close, isSharing = createSocialShare (fun () ->
        let opts = SocialShareOptions.create url() tweet() ""
        let opts = SocialShareOptions.withHashtags hashtags() opts
        SocialShareOptions.withTwitterUser "@solid_js" opts
    )

    Html.div () {
        Html.textarea (
            value = tweet(),
            onChange = fun e -> setTweet ((e.target :?> HTMLTextAreaElement).value),
            placeholder = "Tweet"
        ) {}

        Html.input (
            value = hashtags(),
            onChange = fun e -> setHashtags ((e.target :?> HTMLInputElement).value),
            placeholder = "Hashtags"
        ) {}

        Html.button (onClick = fun _ -> share (Some Networks.X)) {
            sprintf "Share on X"
        }
    }
}
```

### Facebook Share with Quote

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let FacebookShareExample () =
    let quote, setQuote = Solid.createSignal "SolidJS makes reactive programming simple!"
    let share, close, isSharing = createSocialShare (fun () ->
        let opts = SocialShareOptions.create
            "https://solidjs.com"
            "SolidJS"
            "Simple and well-behaved reactivity!"
        SocialShareOptions.withQuote quote() opts
    )

    Html.div () {
        Html.textarea (
            value = quote(),
            onChange = fun e -> setQuote ((e.target :?> HTMLTextAreaElement).value),
            placeholder = "Quote for Facebook"
        ) {}

        Html.button (onClick = fun _ -> share (Some Networks.FACEBOOK)) {
            "Share on Facebook"
        }
    }
}
```

### Share Status Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let ShareStatusExample () =
    let data, setData = Solid.createSignal (ShareData.fromUrl "")
    let shareStatus = createWebShare data

    let triggerShare () =
        setData (ShareData.fromUrl "https://solidjs.com")

    Html.div () {
        Html.button (onClick = fun _ -> triggerShare ()) {
            "Share"
        }

        match shareStatus.status with
        | Some true ->
            Html.div (class' = "status success") {
                Html.p () { "✓ Share successful!" }
            }
        | Some false ->
            Html.div (class' = "status error") {
                Html.p () {
                    sprintf "✗ Share failed: %s"
                        (shareStatus.message |> Option.defaultValue "Unknown error")
                }
            }
        | None ->
            Html.div (class' = "status pending") {
                Html.p () { "Waiting to share..." }
            }
    }
}
```

### Quick Share Buttons

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share

let QuickShareButtonsExample () =
    let url = "https://solidjs.com"
    let title = "SolidJS"
    let description = "Simple reactivity!"

    Html.div () {
        Html.h3 () { "Quick Share" }

        Html.button (onClick = fun _ -> shareToTwitter url title (Some "solidjs,fable"))) {
            "Twitter"
        }

        Html.button (onClick = fun _ -> shareToBluesky url title description)) {
            "Bluesky"
        }

        Html.button (onClick = fun _ -> shareToLinkedIn url)) {
            "LinkedIn"
        }

        Html.button (onClick = fun _ -> shareToWhatsApp url title description)) {
            "WhatsApp"
        }

        Html.button (onClick = fun _ -> shareViaEmail url "Check this out!" description)) {
            "Email"
        }
    }
}
```

## API Reference

### Network Constants

| Constant | Type |
|-----------|-------|
| `Networks.BAIDU` | `Network` |
| `Networks.BUFFER` | `Network` |
| `Networks.BLUESKY` | `Network` |
| `Networks.EMAIL` | `Network` |
| `Networks.EVERNOTE` | `Network` |
| `Networks.FACEBOOK` | `Network` |
| `Networks.FLIPBOARD` | `Network` |
| `Networks.HACKERNEWS` | `Network` |
| `Networks.INSTAPAPER` | `Network` |
| `Networks.LINE` | `Network` |
| `Networks.LINKEDIN` | `Network` |
| `Networks.MESSANGER` | `Network` |
| `Networks.ODNOKLASSNIKI` | `Network` |
| `Networks.PINTEREST` | `Network` |
| `Networks.POCKET` | `Network` |
| `Networks.QUORA` | `Network` |
| `Networks.REDDIT` | `Network` |
| `Networks.SKYPE` | `Network` |
| `Networks.SMS` | `Network` |
| `Networks.STUMBLEUPON` | `Network` |
| `Networks.TELEGRAM` | `Network` |
| `Networks.TUMBLR` | `Network` |
| `Networks.TWITTER` | `Network` |
| `Networks.X` | `Network` |
| `Networks.VIBER` | `Network` |
| `Networks.VK` | `Network` |
| `Networks.WEIBO` | `Network` |
| `Networks.WHATSAPP` | `Network` |
| `Networks.WORDPRESS` | `Network` |
| `Networks.XING` | `Network` |
| `Networks.YAMMER` | `Network` |

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `createSocialShare` | `(unit -> SocialShareOptions) -> SocialShareResult` |
| `makeWebShare` | `unit -> ShareData -> JS.Promise<unit>` |
| `createWebShare` | `Accessor<ShareData> -> ShareStatus` |
| `createWebShareDeferred` | `Accessor<ShareData> -> ShareStatus` |

### Helper Functions - SocialShareOptions

| Function | Type Signature |
|----------|---------------|
| `SocialShareOptions.create` | `string -> string -> string -> SocialShareOptions` |
| `SocialShareOptions.withHashtags` | `string -> SocialShareOptions -> SocialShareOptions` |
| `SocialShareOptions.withTwitterUser` | `string -> SocialShareOptions -> SocialShareOptions` |
| `SocialShareOptions.withMedia` | `string -> SocialShareOptions -> SocialShareOptions` |
| `SocialShareOptions.withQuote` | `string -> SocialShareOptions -> SocialShareOptions` |

### Helper Functions - SharePopupOptions

| Function | Type Signature |
|----------|---------------|
| `SharePopupOptions.empty` | `SharePopupOptions` |
| `SharePopupOptions.withSize` | `int -> int -> SharePopupOptions` |

### Helper Functions - ShareData

| Function | Type Signature |
|----------|---------------|
| `ShareData.fromUrl` | `string -> ShareData` |
| `ShareData.fromUrlAndTitle` | `string -> string -> ShareData` |
| `ShareData.create` | `string option -> string option -> string option -> ShareData` |

### Helper Functions - Quick Share

| Function | Type Signature |
|----------|---------------|
| `shareToNetwork` | `Network -> string -> string -> string -> unit` |
| `shareToTwitter` | `string -> string -> string option -> unit` |
| `shareToBluesky` | `string -> string -> string -> unit` |
| `shareToLinkedIn` | `string -> unit` |
| `shareViaEmail` | `string -> string -> string -> unit` |
| `shareToWhatsApp` | `string -> string -> string -> unit` |

## Important Notes

### Web Share API Support

- `makeWebShare` and `createWebShare` use browser's Web Share API
- Not supported in all browsers (check `navigator.canShare` first)
- May fail on non-secure contexts (HTTP vs HTTPS)

### Network Placeholders

- Custom networks can use placeholders: `@u`, `@t`, `@d`, `@q`, `@h`, `@m`, `@tu`
- These are replaced with actual values when sharing

### Social Share Popup

- Popup options control the share window size and position
- Use `SharePopupOptions.withSize` for common sizes
- Call `close()` to manually close popup

### Reactive Sharing

- `createSocialShare` provides reactive `isSharing` accessor
- `createWebShare` automatically shares when data changes
- `createWebShareDeferred` doesn't share on initial value

## Demo

https://stackblitz.com/edit/vitejs-vite-vz1yr8?file=src/App.tsx

## Changelog

See [CHANGELOG.md](./CHANGELOG.md)

## License

MIT
