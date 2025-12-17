/// Tests for Ion scroll, gesture, and router component builders
module TakinProfit.Fable.Solid.Ionic.Tests.ScrollRouterTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

// ============================================================================
// ION-REFRESHER TESTS
// ============================================================================

describe "Ion.refresher" (fun () ->

    it "creates an ion-refresher element" (fun () ->
        let el = Ion.refresher { () }

        expect(el?tagName).toBe "ION-REFRESHER")

    it "sets disabled attribute" (fun () ->
        let el = Ion.refresher { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets pullMin attribute" (fun () ->
        let el = Ion.refresher { pullMin 60.0 }

        expect(el?getAttribute "pull-min").toBe "60")

    it "sets pullMax attribute" (fun () ->
        let el = Ion.refresher { pullMax 200.0 }

        expect(el?getAttribute "pull-max").toBe "200")

    it "sets pullFactor attribute" (fun () ->
        let el = Ion.refresher { pullFactor 0.5 }

        expect(el?getAttribute "pull-factor").toBe "0.5")

    it "sets closeDuration attribute" (fun () ->
        let el = Ion.refresher { closeDuration "280ms" }

        expect(el?getAttribute "close-duration").toBe "280ms")

    it "sets snapbackDuration attribute" (fun () ->
        let el = Ion.refresher { snapbackDuration "280ms" }

        expect(el?getAttribute "snapback-duration").toBe "280ms"))

// ============================================================================
// ION-REFRESHER-CONTENT TESTS
// ============================================================================

describe "Ion.refresherContent" (fun () ->

    it "creates an ion-refresher-content element" (fun () ->
        let el = Ion.refresherContent { () }

        expect(el?tagName).toBe "ION-REFRESHER-CONTENT")

    it "sets pullingIcon attribute" (fun () ->
        let el = Ion.refresherContent { pullingIcon "arrow-down" }

        expect(el?getAttribute "pulling-icon").toBe "arrow-down")

    it "sets pullingText attribute" (fun () ->
        let el = Ion.refresherContent { pullingText "Pull to refresh" }

        expect(el?getAttribute "pulling-text").toBe "Pull to refresh")

    it "sets refreshingSpinner attribute" (fun () ->
        let el = Ion.refresherContent { refreshingSpinner "crescent" }

        expect(el?getAttribute "refreshing-spinner").toBe "crescent")

    it "sets refreshingText attribute" (fun () ->
        let el = Ion.refresherContent { refreshingText "Refreshing..." }

        expect(el?getAttribute "refreshing-text").toBe "Refreshing..."))

// ============================================================================
// ION-INFINITE-SCROLL TESTS
// ============================================================================

describe "Ion.infiniteScroll" (fun () ->

    it "creates an ion-infinite-scroll element" (fun () ->
        let el = Ion.infiniteScroll { () }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL")

    it "sets disabled attribute" (fun () ->
        let el = Ion.infiniteScroll { disabled true }

        expect(el?getAttribute "disabled").toBe "true")

    it "sets position attribute" (fun () ->
        let el = Ion.infiniteScroll { position "top" }

        expect(el?getAttribute "position").toBe "top")

    it "sets threshold attribute" (fun () ->
        let el = Ion.infiniteScroll { threshold "15%" }

        expect(el?getAttribute "threshold").toBe "15%"))

// ============================================================================
// ION-INFINITE-SCROLL-CONTENT TESTS
// ============================================================================

describe "Ion.infiniteScrollContent" (fun () ->

    it "creates an ion-infinite-scroll-content element" (fun () ->
        let el = Ion.infiniteScrollContent { () }

        expect(el?tagName).toBe "ION-INFINITE-SCROLL-CONTENT")

    it "sets loadingSpinner attribute" (fun () ->
        let el = Ion.infiniteScrollContent { loadingSpinner "dots" }

        expect(el?getAttribute "loading-spinner").toBe "dots")

    it "sets loadingText attribute" (fun () ->
        let el = Ion.infiniteScrollContent { loadingText "Loading more..." }

        expect(el?getAttribute "loading-text").toBe "Loading more..."))

// ============================================================================
// ION-ROUTER TESTS
// ============================================================================

describe "Ion.router" (fun () ->

    it "creates an ion-router element" (fun () ->
        let el = Ion.router { "" }

        expect(el?tagName).toBe "ION-ROUTER")

    it "sets root attribute" (fun () ->
        let el = Ion.router { root "/app" }

        expect(el?getAttribute "root").toBe "/app")

    it "sets useHash attribute" (fun () ->
        let el = Ion.router { useHash true }

        expect(el?getAttribute "use-hash").toBe "true"))

// ============================================================================
// ION-ROUTE TESTS
// ============================================================================

describe "Ion.route" (fun () ->

    it "creates an ion-route element" (fun () ->
        let el = Ion.route { () }

        expect(el?tagName).toBe "ION-ROUTE")

    it "sets url attribute" (fun () ->
        let el = Ion.route { url "/home" }

        expect(el?getAttribute "url").toBe "/home"))

// ============================================================================
// ION-ROUTE-REDIRECT TESTS
// ============================================================================

describe "Ion.routeRedirect" (fun () ->

    it "creates an ion-route-redirect element" (fun () ->
        let el = Ion.routeRedirect { () }

        expect(el?tagName).toBe "ION-ROUTE-REDIRECT")

    it "sets from attribute" (fun () ->
        let el = Ion.routeRedirect { from "/" }

        expect(el?getAttribute "from").toBe "/")

    it "sets to attribute" (fun () ->
        let el = Ion.routeRedirect { to' "/home" }

        expect(el?getAttribute "to").toBe "/home"))

// ============================================================================
// ION-ROUTER-OUTLET TESTS
// ============================================================================

describe "Ion.routerOutlet" (fun () ->

    it "creates an ion-router-outlet element" (fun () ->
        let el = Ion.routerOutlet { () }

        expect(el?tagName).toBe "ION-ROUTER-OUTLET")

    it "sets animated attribute" (fun () ->
        let el = Ion.routerOutlet { animated false }

        expect(el?getAttribute "animated").toBe "false"))

// ============================================================================
// ION-ROUTER-LINK TESTS
// ============================================================================

describe "Ion.routerLink" (fun () ->

    it "creates an ion-router-link element" (fun () ->
        let el = Ion.routerLink { "" }

        expect(el?tagName).toBe "ION-ROUTER-LINK")

    it "sets href attribute" (fun () ->
        let el = Ion.routerLink { href "/about" }

        expect(el?getAttribute "href").toBe "/about")

    it "sets routerDirection attribute" (fun () ->
        let el = Ion.routerLink { routerDirectionStr "forward" }

        expect(el?getAttribute "router-direction").toBe "forward")

    it "renders text content" (fun () ->
        let el = Ion.routerLink { "About" }

        expect(el?textContent).toBe "About"))

// ============================================================================
// ION-NAV TESTS
// ============================================================================

describe "Ion.nav" (fun () ->

    it "creates an ion-nav element" (fun () ->
        let el = Ion.nav { () }

        expect(el?tagName).toBe "ION-NAV")

    it "sets animated attribute" (fun () ->
        let el = Ion.nav { animated false }

        expect(el?getAttribute "animated").toBe "false")

    it "sets swipeGesture attribute" (fun () ->
        let el = Ion.nav { swipeGesture true }

        expect(el?getAttribute "swipe-gesture").toBe "true"))

// ============================================================================
// ION-NAV-LINK TESTS
// ============================================================================

describe "Ion.navLink" (fun () ->

    it "creates an ion-nav-link element" (fun () ->
        let el = Ion.navLink { "" }

        expect(el?tagName).toBe "ION-NAV-LINK")

    it "sets routerDirection attribute" (fun () ->
        let el = Ion.navLink { routerDirectionStr "forward" }

        expect(el?getAttribute "router-direction").toBe "forward"))

// ============================================================================
// ION-RIPPLE-EFFECT TESTS
// ============================================================================

describe "Ion.rippleEffect" (fun () ->

    it "creates an ion-ripple-effect element" (fun () ->
        let el = Ion.rippleEffect { () }

        expect(el?tagName).toBe "ION-RIPPLE-EFFECT")

    it "sets type attribute" (fun () ->
        let el = Ion.rippleEffect { type' "bounded" }

        expect(el?getAttribute "type").toBe "bounded"))
