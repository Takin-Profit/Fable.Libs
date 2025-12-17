// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tabs>
/// 
type IonTabsBuilder() =
    inherit IonBuilderBase("ion-tabs")

    /// Emitted when the navigation has finished transitioning to a new component.
    [<CustomOperation("onIonTabsDidChange")>]
    member _.OnIonTabsDidChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonTabsDidChange", box handler)
        state

    /// Emitted when the navigation is about to transition to a new component.
    [<CustomOperation("onIonTabsWillChange")>]
    member _.OnIonTabsWillChange(state: BuilderState, handler: (CustomEvent<obj> -> unit)) =
        state.Attrs.Add("onIonTabsWillChange", box handler)
        state

    /// Slot: bottom - Content is placed at the bottom of the screen.
    /// Usage: Add slot="bottom" attribute to child element
    [<CustomOperation("slotBottom")>]
    member _.SlotBottom(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="bottom" to the child
        state.Children.Add(content)
        state

    /// Slot: top - Content is placed at the top of the screen.
    /// Usage: Add slot="top" attribute to child element
    [<CustomOperation("slotTop")>]
    member _.SlotTop(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="top" to the child
        state.Children.Add(content)
        state
