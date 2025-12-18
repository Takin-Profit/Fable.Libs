/// Minimal Working Example for TakinProfit.Fable.Solid.Ionic
module App

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open TakinProfit.Fable.Solid.Ionic
open TakinProfit.Fable.Solid.Ionic.Types

// Simple Counter Component
[<JSX.Component>]
let Counter () =
    let count, setCount = Solid.createSignal 0

    Ion.card () {
        Ion.cardHeader () {
            Ion.cardTitle { "Counter Example" }
        }

        Ion.cardContent () {
            Ion.badge (color = "primary") {
                count
            }

            Ion.button (color = "primary", onClick = (fun _ -> setCount (count () + 1))) {
                "+"
            }

            Ion.button (color = "danger", onClick = (fun _ -> setCount (count () - 1))) {
                "-"
            }

            Ion.button (color = "medium", onClick = (fun _ -> setCount 0)) {
                "Reset"
            }
        }
    }

// Main App Component
[<JSX.Component>]
let App () =
    Ion.app () {
        Ion.header () {
            Ion.toolbar (color = "primary") {
                Ion.title { "Ionic + SolidJS + Fable" }
            }
        }

        Ion.content (class' = "ion-padding") {
            Counter ()
        }
    }

// App Entry Point
let main () =
    let root = document.getElementById "app"
    Core.startApp root App

main ()
