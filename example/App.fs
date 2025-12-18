module App

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open Browser.Types
open TakinProfit.Solid
open TakinProfit.Solid.Ionic

// ============================================================================
// SAMPLE DATA FOR TESTING
// ============================================================================

type TodoItem = { Id: int; Text: string; Done: bool }

// ============================================================================
// APP COMPONENT - Using Solid control flow for reactivity
// ============================================================================

[<JSX.Component>]
let App () =
    // Basic signals for counter
    let count, setCount = Solid.createSignal 0
    
    // Boolean signals for Show demo
    let isHighlighted, setHighlighted = Solid.createSignal false
    let showDropdown, setShowDropdown = Solid.createSignal false
    
    // Array signal for For/Index demo
    let items, setItems = Solid.createSignal [|
        { Id = 1; Text = "Learn F#"; Done = true }
        { Id = 2; Text = "Build Ionic app"; Done = false }
        { Id = 3; Text = "Deploy to production"; Done = false }
    |]
    
    // Status signal for Switch/Match demo
    let status, setStatus = Solid.createSignal "idle"
    
    Ion.app () {
        Ion.header () {
            Ion.toolbar (color = IonColor.Primary) {
                Ion.title () { "Ionic + Fable + Solid" }
            }
        }
        
        Ion.content (class' = "ion-padding") {
            // ================================================================
            // COUNTER DEMO - Basic signal reactivity
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Counter Demo" }
                    Ion.cardSubtitle () { "Basic signal reactivity" }
                }
                
                Ion.cardContent () {
                    Ion.item () {
                        Ion.label () { "Count: " }
                        // Reactive count display - yields accessor function
                        count
                    }
                    
                    Ion.button (color = IonColor.Primary, onClick = (fun _ -> setCount (count () + 1))) {
                        "Increment"
                    }
                    
                    Ion.button (color = IonColor.Danger, onClick = (fun _ -> setCount (count () - 1))) {
                        "Decrement"
                    }
                    
                    Ion.button (color = IonColor.Medium, onClick = (fun _ -> setCount 0)) {
                        "Reset"
                    }
                }
            }
            
            // ================================================================
            // SHOW DEMO - Conditional rendering
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Solid.Show Demo" }
                    Ion.cardSubtitle () { "Conditional rendering with fallback" }
                }
                
                Ion.cardContent () {
                    Ion.item () {
                        Ion.label () { "Toggle state: " }
                        Ion.button (color = IonColor.Primary, onClick = (fun _ -> setHighlighted (not (isHighlighted())))) {
                            "Toggle"
                        }
                    }
                    
                    // Use Solid.Show with accessor (NOT the result!)
                    // IMPORTANT: Pass isHighlighted, not isHighlighted()
                    Solid.Show(
                        ``when`` = isHighlighted,
                        fallback = Ion.item () {
                            Ion.label (color = IonColor.Medium) { "State is OFF" }
                        }
                    ) {
                        Ion.item () {
                            Ion.label (color = IonColor.Success) { "State is ON!" }
                        }
                    }
                }
            }
            
            // ================================================================
            // FOR DEMO - Array iteration
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Solid.For Demo" }
                    Ion.cardSubtitle () { "Iterate over reactive array" }
                }
                
                Ion.cardContent () {
                    Ion.item () {
                        Ion.button (
                            color = IonColor.Success,
                            onClick = (fun _ -> 
                                let newId = (items() |> Array.length) + 1
                                setItems (Array.append (items()) [| { Id = newId; Text = $"New item {newId}"; Done = false } |])
                            )
                        ) {
                            "Add Item"
                        }
                        Ion.button (
                            color = IonColor.Danger,
                            onClick = (fun _ -> 
                                if items().Length > 0 then
                                    setItems (items() |> Array.take (items().Length - 1))
                            )
                        ) {
                            "Remove Last"
                        }
                    }
                    
                    Ion.list () {
                        // Use Solid.For with accessor (NOT the result!)
                        // IMPORTANT: Pass items, not items()
                        Solid.For(
                            items,
                            (fun item getIndex ->
                                Ion.item () {
                                    Ion.label () { $"{getIndex()}: {item.Text}" }
                                    Ion.note (slot = "end") { 
                                        if item.Done then "Done" else "Pending"
                                    }
                                }
                            ),
                            fallback = Ion.item () { Ion.label () { "No items" } }
                        )
                    }
                }
            }
            
            // ================================================================
            // SWITCH/MATCH DEMO - Multi-branch conditionals
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Solid.Switch/Match Demo" }
                    Ion.cardSubtitle () { "Multi-branch conditionals" }
                }
                
                Ion.cardContent () {
                    Ion.item () {
                        Ion.button (
                            color = IonColor.Medium,
                            onClick = (fun _ -> setStatus "idle")
                        ) { "Idle" }
                        Ion.button (
                            color = IonColor.Warning,
                            onClick = (fun _ -> setStatus "loading")
                        ) { "Loading" }
                        Ion.button (
                            color = IonColor.Success,
                            onClick = (fun _ -> setStatus "success")
                        ) { "Success" }
                        Ion.button (
                            color = IonColor.Danger,
                            onClick = (fun _ -> setStatus "error")
                        ) { "Error" }
                    }
                    
                    Ion.item () {
                        Ion.label () { $"Current status: {status()}" }
                    }
                    
                    // Use Solid.Switch with Match
                    // Each Match receives an accessor function for the condition
                    Solid.Switch(
                        fallback = Ion.item () {
                            Ion.label (color = IonColor.Medium) { "Unknown state" }
                        }
                    ) {
                        Solid.Match(``when`` = (fun () -> status() = "idle")) {
                            Ion.item () {
                                Ion.label (color = IonColor.Medium) { "System is idle. Click a button above." }
                            }
                        }
                        Solid.Match(``when`` = (fun () -> status() = "loading")) {
                            Ion.item () {
                                Ion.label (color = IonColor.Warning) { "Loading..." }
                            }
                        }
                        Solid.Match(``when`` = (fun () -> status() = "success")) {
                            Ion.item () {
                                Ion.label (color = IonColor.Success) { "Operation completed successfully!" }
                            }
                        }
                        Solid.Match(``when`` = (fun () -> status() = "error")) {
                            Ion.item () {
                                Ion.label (color = IonColor.Danger) { "An error occurred!" }
                            }
                        }
                    }
                }
            }
            
            // ================================================================
            // DROPDOWN DEMO - Another Show example
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Dropdown Demo" }
                    Ion.cardSubtitle () { "Another Solid.Show example" }
                }
                
                Ion.cardContent () {
                    Ion.item () {
                        Ion.label () { "Click to toggle dropdown" }
                        Ion.button (
                            color = IonColor.Success,
                            onClick = (fun _ -> setShowDropdown (not (showDropdown())))
                        ) {
                            "Toggle Dropdown"
                        }
                    }
                    
                    // Use Solid.Show with accessor
                    Solid.Show(
                        ``when`` = showDropdown,
                        fallback = Ion.item () {
                            Ion.label (color = IonColor.Light) { "Dropdown is CLOSED" }
                        }
                    ) {
                        Ion.item () {
                            Ion.label (color = IonColor.Warning) { "Dropdown is OPEN!" }
                        }
                    }
                }
            }
            
            // ================================================================
            // BUTTON STYLES DEMO - Non-reactive showcase
            // ================================================================
            Ion.card () {
                Ion.cardHeader () {
                    Ion.cardTitle () { "Button Styles" }
                }
                
                Ion.cardContent () {
                    Ion.button (fill = ButtonFill.Solid, color = IonColor.Primary) { "Solid Primary" }
                    Ion.button (fill = ButtonFill.Outline, color = IonColor.Secondary) { "Outline Secondary" }
                    Ion.button (fill = ButtonFill.Clear, color = IonColor.Tertiary) { "Clear Tertiary" }
                }
            }
        }
    }

let main () =
    if document.readyState = "loading" then
        document.addEventListener("DOMContentLoaded", fun _ ->
            match document.getElementById "app" with
            | null -> 
                console.error "Could not find element with id 'app'"
                failwith "Missing #app element"
            | root -> 
                Core.startApp root App
        )
    else
        match document.getElementById "app" with
        | null -> 
            console.error "Could not find element with id 'app'"
            failwith "Missing #app element"
        | root -> 
            Core.startApp root App

main ()
