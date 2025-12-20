/// Solid.js sharing primitives - social media and web share APIs
///
/// Bindings for @solid-primitives/share
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/share
namespace TakinProfit.Solid.Primitives.Share

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Network Type - String aliases for sharing networks
// =============================================================================

/// Network type for social sharing (string URL pattern with placeholders)
/// Placeholders: @u=URL, @t=title, @d=description, @q=quote, @h=hashtags, @m=media, @tu=twitterUser
type Network = string

// =============================================================================
// Network Constants - All supported social networks
// =============================================================================

[<AutoOpen>]
module Networks =
    [<Import("BAIDU", "@solid-primitives/share")>]
    let BAIDU: Network = jsNative

    [<Import("BUFFER", "@solid-primitives/share")>]
    let BUFFER: Network = jsNative

    [<Import("BLUESKY", "@solid-primitives/share")>]
    let BLUESKY: Network = jsNative

    [<Import("EMAIL", "@solid-primitives/share")>]
    let EMAIL: Network = jsNative

    [<Import("EVERNOTE", "@solid-primitives/share")>]
    let EVERNOTE: Network = jsNative

    [<Import("FACEBOOK", "@solid-primitives/share")>]
    let FACEBOOK: Network = jsNative

    [<Import("FLIPBOARD", "@solid-primitives/share")>]
    let FLIPBOARD: Network = jsNative

    [<Import("HACKERNEWS", "@solid-primitives/share")>]
    let HACKERNEWS: Network = jsNative

    [<Import("INSTAPAPER", "@solid-primitives/share")>]
    let INSTAPAPER: Network = jsNative

    [<Import("LINE", "@solid-primitives/share")>]
    let LINE: Network = jsNative

    [<Import("LINKEDIN", "@solid-primitives/share")>]
    let LINKEDIN: Network = jsNative

    [<Import("MESSANGER", "@solid-primitives/share")>]
    let MESSANGER: Network = jsNative

    [<Import("ODNOKLASSNIKI", "@solid-primitives/share")>]
    let ODNOKLASSNIKI: Network = jsNative

    [<Import("PINTEREST", "@solid-primitives/share")>]
    let PINTEREST: Network = jsNative

    [<Import("POCKET", "@solid-primitives/share")>]
    let POCKET: Network = jsNative

    [<Import("QUORA", "@solid-primitives/share")>]
    let QUORA: Network = jsNative

    [<Import("REDDIT", "@solid-primitives/share")>]
    let REDDIT: Network = jsNative

    [<Import("SKYPE", "@solid-primitives/share")>]
    let SKYPE: Network = jsNative

    [<Import("SMS", "@solid-primitives/share")>]
    let SMS: Network = jsNative

    [<Import("STUMBLEUPON", "@solid-primitives/share")>]
    let STUMBLEUPON: Network = jsNative

    [<Import("TELEGRAM", "@solid-primitives/share")>]
    let TELEGRAM: Network = jsNative

    [<Import("TUMBLR", "@solid-primitives/share")>]
    let TUMBLR: Network = jsNative

    [<Import("TWITTER", "@solid-primitives/share")>]
    let TWITTER: Network = jsNative

    [<Import("X", "@solid-primitives/share")>]
    let X: Network = jsNative

    [<Import("VIBER", "@solid-primitives/share")>]
    let VIBER: Network = jsNative

    [<Import("VK", "@solid-primitives/share")>]
    let VK: Network = jsNative

    [<Import("WEIBO", "@solid-primitives/share")>]
    let WEIBO: Network = jsNative

    [<Import("WHATSAPP", "@solid-primitives/share")>]
    let WHATSAPP: Network = jsNative

    [<Import("WORDPRESS", "@solid-primitives/share")>]
    let WORDPRESS: Network = jsNative

    [<Import("XING", "@solid-primitives/share")>]
    let XING: Network = jsNative

    [<Import("YAMMER", "@solid-primitives/share")>]
    let YAMMER: Network = jsNative

// =============================================================================
// SharePopupOptions - Popup window configuration
// =============================================================================

/// Options for the sharing popup window
type SharePopupOptions =
    { height: int option
      width: int option
      popupLeft: int option
      popupTop: int option }

module SharePopupOptions =
    /// Default popup options
    let empty: SharePopupOptions =
        { height = None; width = None; popupLeft = None; popupTop = None }

    /// Create popup options with size
    let withSize (width: int) (height: int) : SharePopupOptions =
        { height = Some height; width = Some width; popupLeft = None; popupTop = None }

// =============================================================================
// SocialShareOptions - Options for createSocialShare
// =============================================================================

/// Options for social sharing
type SocialShareOptions =
    { /// Target network (optional, can be specified in share call)
      network: Network option
      /// URL to share
      url: string
      /// Title of the content
      title: string
      /// Description of the content
      description: string
      /// Quote for Facebook sharing
      quote: string option
      /// Comma-separated hashtags
      hashtags: string option
      /// Twitter/X user to mention
      twitterUser: string option
      /// Media URL (for Pinterest, VK, Weibo, Wordpress)
      media: string option
      /// Tag to associate with share
      tag: string option
      /// Popup window options
      popup: SharePopupOptions option }

module SocialShareOptions =
    /// Create minimal options with required fields
    let create (url: string) (title: string) (description: string) : SocialShareOptions =
        { network = None
          url = url
          title = title
          description = description
          quote = None
          hashtags = None
          twitterUser = None
          media = None
          tag = None
          popup = None }

    /// Add hashtags to options
    let withHashtags (hashtags: string) (opts: SocialShareOptions) : SocialShareOptions =
        { opts with hashtags = Some hashtags }

    /// Add Twitter/X user mention
    let withTwitterUser (user: string) (opts: SocialShareOptions) : SocialShareOptions =
        { opts with twitterUser = Some user }

    /// Add media URL
    let withMedia (mediaUrl: string) (opts: SocialShareOptions) : SocialShareOptions =
        { opts with media = Some mediaUrl }

    /// Add quote (for Facebook)
    let withQuote (quote: string) (opts: SocialShareOptions) : SocialShareOptions =
        { opts with quote = Some quote }

// =============================================================================
// SocialShareResult - Return type for createSocialShare
// =============================================================================

/// Result tuple from createSocialShare: (share, close, isSharing)
type SocialShareResult =
    { /// Share to a network
      share: Network option -> unit
      /// Close the share popup
      close: unit -> unit
      /// Is sharing in progress
      isSharing: Accessor<bool> }

// =============================================================================
// createSocialShare
// =============================================================================

[<AutoOpen>]
module SocialShare =

    /// Internal helper to convert F# options to JS object
    let private toJsOptions (opts: SocialShareOptions) : obj =
        createObj [
            "url" ==> opts.url
            "title" ==> opts.title
            "description" ==> opts.description
            if opts.network.IsSome then "network" ==> opts.network.Value
            if opts.quote.IsSome then "quote" ==> opts.quote.Value
            if opts.hashtags.IsSome then "hashtags" ==> opts.hashtags.Value
            if opts.twitterUser.IsSome then "twitterUser" ==> opts.twitterUser.Value
            if opts.media.IsSome then "media" ==> opts.media.Value
            if opts.tag.IsSome then "tag" ==> opts.tag.Value
            if opts.popup.IsSome then
                "popup" ==> createObj [
                    if opts.popup.Value.height.IsSome then "height" ==> opts.popup.Value.height.Value
                    if opts.popup.Value.width.IsSome then "width" ==> opts.popup.Value.width.Value
                    if opts.popup.Value.popupLeft.IsSome then "popupLeft" ==> opts.popup.Value.popupLeft.Value
                    if opts.popup.Value.popupTop.IsSome then "popupTop" ==> opts.popup.Value.popupTop.Value
                ]
        ]

    [<Import("createSocialShare", "@solid-primitives/share")>]
    let private createSocialShareJs (options: unit -> obj) : (Network option -> unit) * (unit -> unit) * Accessor<bool> = jsNative

    /// A primitive for sharing on social media and beyond.
    ///
    /// @param options - Accessor returning share options
    /// @returns SocialShareResult with share, close, and isSharing
    ///
    /// Usage:
    ///   let result = createSocialShare (fun () ->
    ///       SocialShareOptions.create "https://solidjs.com" "SolidJS" "Simple reactivity!"
    ///   )
    ///   result.share (Some BLUESKY)
    let createSocialShare (options: unit -> SocialShareOptions) : SocialShareResult =
        let share, close, isSharing = createSocialShareJs (fun () -> toJsOptions (options()))
        { share = share; close = close; isSharing = isSharing }

// =============================================================================
// ShareData - Web Share API data type
// =============================================================================

/// Data for Web Share API (same as browser's ShareData)
type ShareData =
    { /// URL to share
      url: string option
      /// Title of the content
      title: string option
      /// Text content
      text: string option
      /// Files to share (requires browser support)
      files: Browser.Types.File array option }

module ShareData =
    /// Create ShareData with URL
    let fromUrl (url: string) : ShareData =
        { url = Some url; title = None; text = None; files = None }

    /// Create ShareData with URL and title
    let fromUrlAndTitle (url: string) (title: string) : ShareData =
        { url = Some url; title = Some title; text = None; files = None }

    /// Create ShareData with all text fields
    let create (url: string option) (title: string option) (text: string option) : ShareData =
        { url = url; title = title; text = text; files = None }

// =============================================================================
// ShareStatus - Status from createWebShare
// =============================================================================

/// Share status returned by createWebShare
type ShareStatus =
    /// Status: true = success, false = failed, None = pending
    abstract status: bool option
    /// Error message if sharing failed
    abstract message: string option

// =============================================================================
// makeWebShare / createWebShare
// =============================================================================

[<AutoOpen>]
module WebShare =

    /// Internal helper to convert F# ShareData to JS object
    let private toJsShareData (data: ShareData) : obj =
        createObj [
            if data.url.IsSome then "url" ==> data.url.Value
            if data.title.IsSome then "title" ==> data.title.Value
            if data.text.IsSome then "text" ==> data.text.Value
            if data.files.IsSome then "files" ==> data.files.Value
        ]

    [<Import("makeWebShare", "@solid-primitives/share")>]
    let private makeWebShareJs () : obj -> JS.Promise<unit> = jsNative

    /// Generates a simple non-reactive WebShare primitive.
    /// Uses the browser's WebShare API.
    ///
    /// @returns Function to trigger sharing
    ///
    /// Usage:
    ///   let share = makeWebShare()
    ///   share (ShareData.fromUrl "https://solidjs.com") |> Promise.start
    let makeWebShare () : ShareData -> JS.Promise<unit> =
        let shareFn = makeWebShareJs()
        fun data -> shareFn (toJsShareData data)

    [<Import("createWebShare", "@solid-primitives/share")>]
    let private createWebShareJs (data: Accessor<obj>) : ShareStatus = jsNative

    [<Import("createWebShare", "@solid-primitives/share")>]
    let private createWebShareDeferJs (data: Accessor<obj>) (defer: bool) : ShareStatus = jsNative

    /// Creates a reactive status about web share.
    /// Automatically shares when data signal changes.
    ///
    /// @param data - Accessor returning ShareData
    /// @param deferInitial - If true, don't share on initial value (default: false)
    /// @returns ShareStatus with status and message properties
    ///
    /// Usage:
    ///   let data, setData = Solid.createSignal (ShareData.fromUrl "")
    ///   let status = createWebShare data
    ///   // Change data to trigger share
    ///   setData (ShareData.fromUrl "https://solidjs.com")
    let createWebShare (data: Accessor<ShareData>) : ShareStatus =
        createWebShareJs (fun () -> toJsShareData (data()))

    /// Creates a reactive status about web share with deferred initial value.
    let createWebShareDeferred (data: Accessor<ShareData>) : ShareStatus =
        createWebShareDeferJs (fun () -> toJsShareData (data())) true

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module ShareHelpers =

    /// Quick share to a specific network
    let inline shareToNetwork (network: Network) (url: string) (title: string) (description: string) : unit =
        let result = createSocialShare (fun () ->
            SocialShareOptions.create url title description
        )
        result.share (Some network)

    /// Quick share to Twitter/X
    let inline shareToTwitter (url: string) (title: string) (hashtags: string option) : unit =
        let result = createSocialShare (fun () ->
            let opts = SocialShareOptions.create url title ""
            match hashtags with
            | Some h -> SocialShareOptions.withHashtags h opts
            | None -> opts
        )
        result.share (Some X)

    /// Quick share to Bluesky
    let inline shareToBluesky (url: string) (title: string) (description: string) : unit =
        shareToNetwork BLUESKY url title description

    /// Quick share to LinkedIn
    let inline shareToLinkedIn (url: string) : unit =
        shareToNetwork LINKEDIN url "" ""

    /// Quick share via Email
    let inline shareViaEmail (url: string) (subject: string) (body: string) : unit =
        shareToNetwork EMAIL url subject body

    /// Quick share to WhatsApp
    let inline shareToWhatsApp (url: string) (title: string) (description: string) : unit =
        shareToNetwork WHATSAPP url title description
