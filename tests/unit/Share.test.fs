/// Tests for Solid.js share primitives
module TakinProfit.Solid.Primitives.Share.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Share
open TakinProfit.Vitest

// =============================================================================
// Network Constants Tests
// =============================================================================

describe "Networks" (fun () ->

    it "BLUESKY is defined" (fun () ->
        expect(BLUESKY).toBeDefined()
    )

    it "TWITTER is defined" (fun () ->
        expect(TWITTER).toBeDefined()
    )

    it "X is defined" (fun () ->
        expect(X).toBeDefined()
    )

    it "FACEBOOK is defined" (fun () ->
        expect(FACEBOOK).toBeDefined()
    )

    it "LINKEDIN is defined" (fun () ->
        expect(LINKEDIN).toBeDefined()
    )

    it "REDDIT is defined" (fun () ->
        expect(REDDIT).toBeDefined()
    )

    it "WHATSAPP is defined" (fun () ->
        expect(WHATSAPP).toBeDefined()
    )

    it "TELEGRAM is defined" (fun () ->
        expect(TELEGRAM).toBeDefined()
    )

    it "EMAIL is defined" (fun () ->
        expect(EMAIL).toBeDefined()
    )

    it "SMS is defined" (fun () ->
        expect(SMS).toBeDefined()
    )
)

// =============================================================================
// SocialShareOptions Tests
// =============================================================================

describe "SocialShareOptions" (fun () ->

    it "create builds minimal options" (fun () ->
        let opts = SocialShareOptions.create "https://test.com" "Title" "Description"
        expect(opts.url).toBe "https://test.com"
        expect(opts.title).toBe "Title"
        expect(opts.description).toBe "Description"
    )

    it "withHashtags adds hashtags" (fun () ->
        let opts =
            SocialShareOptions.create "https://test.com" "Title" "Desc"
            |> SocialShareOptions.withHashtags "solid,fable"
        expect(opts.hashtags).toBe (Some "solid,fable")
    )

    it "withTwitterUser adds user mention" (fun () ->
        let opts =
            SocialShareOptions.create "https://test.com" "Title" "Desc"
            |> SocialShareOptions.withTwitterUser "@solidjs"
        expect(opts.twitterUser).toBe (Some "@solidjs")
    )

    it "withMedia adds media URL" (fun () ->
        let opts =
            SocialShareOptions.create "https://test.com" "Title" "Desc"
            |> SocialShareOptions.withMedia "https://example.com/image.png"
        expect(opts.media).toBe (Some "https://example.com/image.png")
    )
)

// =============================================================================
// SharePopupOptions Tests
// =============================================================================

describe "SharePopupOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = SharePopupOptions.empty
        expect(opts.height).toBe None
        expect(opts.width).toBe None
    )

    it "withSize creates sized options" (fun () ->
        let opts = SharePopupOptions.withSize 500 600
        expect(opts.width).toBe (Some 500)
        expect(opts.height).toBe (Some 600)
    )
)

// =============================================================================
// createSocialShare Tests
// =============================================================================

describe "createSocialShare" (fun () ->

    it "is defined" (fun () ->
        expect(createSocialShare).toBeDefined()
    )

    it "returns share result with share function" (fun () ->
        let result = createSocialShare (fun () ->
            SocialShareOptions.create "https://test.com" "Test" "Description"
        )
        expect(result.share).toBeDefined()
        expect(result.close).toBeDefined()
        expect(result.isSharing).toBeDefined()
    )
)

// =============================================================================
// ShareData Tests
// =============================================================================

describe "ShareData" (fun () ->

    it "fromUrl creates data with URL" (fun () ->
        let data = ShareData.fromUrl "https://test.com"
        expect(data.url).toBe (Some "https://test.com")
    )

    it "fromUrlAndTitle creates data with URL and title" (fun () ->
        let data = ShareData.fromUrlAndTitle "https://test.com" "My Title"
        expect(data.url).toBe (Some "https://test.com")
        expect(data.title).toBe (Some "My Title")
    )

    it "create builds custom data" (fun () ->
        let data = ShareData.create (Some "url") (Some "title") (Some "text")
        expect(data.url).toBe (Some "url")
        expect(data.title).toBe (Some "title")
        expect(data.text).toBe (Some "text")
    )
)

// =============================================================================
// makeWebShare / createWebShare Tests
// =============================================================================

describe "makeWebShare" (fun () ->

    it "is defined" (fun () ->
        expect(makeWebShare).toBeDefined()
    )
)

describe "createWebShare" (fun () ->

    it "is defined" (fun () ->
        expect(createWebShare).toBeDefined()
    )

    it "createWebShareDeferred is defined" (fun () ->
        expect(createWebShareDeferred).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "ShareHelpers" (fun () ->

    it "shareToNetwork is defined" (fun () ->
        expect(shareToNetwork).toBeDefined()
    )

    it "shareToTwitter is defined" (fun () ->
        expect(shareToTwitter).toBeDefined()
    )

    it "shareToBluesky is defined" (fun () ->
        expect(shareToBluesky).toBeDefined()
    )

    it "shareToLinkedIn is defined" (fun () ->
        expect(shareToLinkedIn).toBeDefined()
    )

    it "shareViaEmail is defined" (fun () ->
        expect(shareViaEmail).toBeDefined()
    )

    it "shareToWhatsApp is defined" (fun () ->
        expect(shareToWhatsApp).toBeDefined()
    )
)
