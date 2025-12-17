module TakinProfit.Fable.Solid.Ionic.Tests.RouterIntegrationTests

open Fable.Core.JsInterop
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Testing

describe "Router Integration" (fun () ->

    it "creates router with nested routes" (fun () ->
        let el =
            Ion.router {
                root "/"
                Ion.route {
                    url "/home"
                    component' "home-page"
                }
                Ion.route {
                    url "/about"
                    component' "about-page"
                }
                Ion.route {
                    url "/settings"
                    component' "settings-page"
                }
            }

        expect(el?tagName).toBe "ION-ROUTER"
        expect(el?getAttribute "root").toBe "/"
        // Router should have route children
        expect(el?children?length).toBe 3
        expect(el?children?(0)?tagName).toBe "ION-ROUTE"
        expect(el?children?(0)?getAttribute "url").toBe "/home")

    it "creates router with route redirect" (fun () ->
        let el =
            Ion.router {
                Ion.routeRedirect {
                    from "/"
                    to' "/home"
                }
                Ion.route {
                    url "/home"
                    component' "home-page"
                }
            }

        expect(el?tagName).toBe "ION-ROUTER"
        expect(el?children?(0)?tagName).toBe "ION-ROUTE-REDIRECT"
        expect(el?children?(0)?getAttribute "from").toBe "/"
        expect(el?children?(0)?getAttribute "to").toBe "/home")

    it "creates router outlet with animated attribute" (fun () ->
        let el =
            Ion.routerOutlet {
                animated true
            }

        expect(el?tagName).toBe "ION-ROUTER-OUTLET"
        expect(el?getAttribute "animated").toBe "true")

    it "creates nav with nested nav-link" (fun () ->
        let el =
            Ion.nav {
                animated true
                swipeGesture true
            }

        expect(el?tagName).toBe "ION-NAV"
        expect(el?getAttribute "animated").toBe "true"
        expect(el?getAttribute "swipe-gesture").toBe "true")

    it "creates router link with all attributes" (fun () ->
        let el =
            Ion.routerLink {
                href "/about"
                routerDirection RouterDirection.Forward
                "Go to About"
            }

        expect(el?tagName).toBe "ION-ROUTER-LINK"
        expect(el?getAttribute "href").toBe "/about"
        expect(el?getAttribute "router-direction").toBe "forward"
        expect(el?textContent).toBe "Go to About")

    it "creates button with router attributes" (fun () ->
        let el =
            Ion.button {
                href "/settings"
                routerDirection RouterDirection.Forward
                "Settings"
            }

        expect(el?tagName).toBe "ION-BUTTON"
        expect(el?getAttribute "href").toBe "/settings"
        expect(el?getAttribute "router-direction").toBe "forward"))
