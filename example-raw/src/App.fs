module App

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open Browser.Types

// Import Ionic initialization from /components (CE build)
[<Import("initialize", "@ionic/core/components")>]
let initializeIonic: obj -> unit = jsNative

// Import and define Ionic custom elements
[<Import("defineCustomElement", "@ionic/core/components/ion-app")>]
let defineIonApp: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-content")>]
let defineIonContent: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-button")>]
let defineIonButton: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-badge")>]
let defineIonBadge: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-header")>]
let defineIonHeader: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-toolbar")>]
let defineIonToolbar: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-title")>]
let defineIonTitle: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-card")>]
let defineIonCard: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-card-header")>]
let defineIonCardHeader: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-card-title")>]
let defineIonCardTitle: unit -> unit = jsNative

[<Import("defineCustomElement", "@ionic/core/components/ion-card-content")>]
let defineIonCardContent: unit -> unit = jsNative

// Setup function
let setupIonic () =
    initializeIonic (createObj [])
    defineIonApp ()
    defineIonContent ()
    defineIonButton ()
    defineIonBadge ()
    defineIonHeader ()
    defineIonToolbar ()
    defineIonTitle ()
    defineIonCard ()
    defineIonCardHeader ()
    defineIonCardTitle ()
    defineIonCardContent ()

// =============================================================================
// NEW APPROACH: Element builder pattern (like Partas)
// Using static members on a type for optional params
// =============================================================================

/// A builder that accumulates children and produces JSX
type ElementBuilder(render: JSX.Element list -> JSX.Element) =
    member _.Zero() : JSX.Element list = []
    member _.Yield(x: JSX.Element) : JSX.Element list = [x]
    member _.Yield(x: string) : JSX.Element list = [unbox<JSX.Element> x]
    // Reactive accessor: unit -> 'a for signals
    member _.Yield(accessor: unit -> int) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.Yield(accessor: unit -> string) : JSX.Element list = [unbox<JSX.Element> accessor]
    member _.YieldFrom(xs: JSX.Element list) : JSX.Element list = xs
    member _.Combine(a: JSX.Element list, b: unit -> JSX.Element list) : JSX.Element list = a @ b()
    member _.Delay(f: unit -> JSX.Element list) = f
    member _.Run(f: unit -> JSX.Element list) : JSX.Element = render (f())

/// Wrap children in a fragment - convert to array for JavaScript interop
let inline private frag (items: JSX.Element list) : JSX.Element =
    let arr = items |> List.toArray
    match arr with
    | [||] -> JSX.html $"""<></>"""
    | [| single |] -> single
    | many -> JSX.html $"""<>{many}</>"""

// =============================================================================
// ION COMPONENTS - Using a type with static members for optional params
// =============================================================================

type Ion =
    /// ion-app component
    static member app = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-app>{c}</ion-app>""")

    /// ion-header component
    static member header = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-header>{c}</ion-header>""")

    /// ion-toolbar component
    static member toolbar (?color: string) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-toolbar prop:color={color}>{c}</ion-toolbar>""")

    /// ion-title component
    static member title = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-title>{c}</ion-title>""")

    /// ion-content component
    static member content (?class': string) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-content class={class'}>{c}</ion-content>""")

    /// ion-card component
    static member card (?button: bool, ?disabled: bool) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-card prop:button={button} prop:disabled={disabled}>{c}</ion-card>""")

    /// ion-card-header component
    static member cardHeader (?translucent: bool) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-card-header prop:translucent={translucent}>{c}</ion-card-header>""")

    /// ion-card-title component
    static member cardTitle = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-card-title>{c}</ion-card-title>""")

    /// ion-card-content component
    static member cardContent = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-card-content>{c}</ion-card-content>""")

    /// ion-button component
    static member button
        (?color: string,
         ?disabled: bool,
         ?expand: string,
         ?fill: string,
         ?size: string,
         ?onClick: MouseEvent -> unit) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""
            <ion-button
                prop:color={color}
                prop:disabled={disabled}
                prop:expand={expand}
                prop:fill={fill}
                prop:size={size}
                on:click={onClick}>
                {c}
            </ion-button>
        """)

    /// ion-badge component
    static member badge (?color: string) = ElementBuilder(fun children ->
        let c = frag children
        JSX.html $"""<ion-badge prop:color={color}>{c}</ion-badge>""")

// =============================================================================
// APP COMPONENT
// =============================================================================

[<JSX.Component>]
let App () =
    let count, setCount = Solid.createSignal 0

    Ion.app {
        Ion.header {
            Ion.toolbar () {
                Ion.title { "Counter Demo" }
            }
        }

        Ion.content (class' = "ion-padding") {
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle { "Ionic + Solid + Fable" }
                }

                Ion.cardContent {
                    // Pass the accessor directly for reactivity
                    count

                    Ion.badge (color = "primary") {
                        count
                    }

                    Ion.button (color = "primary", onClick = fun _ -> setCount (count () + 1)) {
                        "Increment"
                    }

                    Ion.button (color = "danger", onClick = fun _ -> setCount (count () - 1)) {
                        "Decrement"
                    }

                    Ion.button (color = "medium", onClick = fun _ -> setCount 0) {
                        "Reset"
                    }
                }
            }
        }
    }

// App entry point
let main () =
    setupIonic ()
    let root = document.getElementById "app"
    Solid.render (App, root)

// Start
main ()

