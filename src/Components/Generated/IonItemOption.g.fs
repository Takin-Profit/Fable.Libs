// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-item-option>
/// 
type IonItemOptionBuilder() =
    inherit IonBuilderBase("ion-item-option")

    /// The color to use from your application's color palette. Default options are: `"p
    [<CustomOperation("color")>]
    member _.Color(state: BuilderState, value: string) =
        state.Attrs.Add("color", box value)
        state

    /// If `true`, the user cannot interact with the item option.
    [<CustomOperation("disabled")>]
    member _.Disabled(state: BuilderState, value: bool) =
        state.Attrs.Add("disabled", box value)
        state

    [<CustomOperation("disabled'")>]
    member _.DisabledReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("disabled", box accessor)
        state

    /// This attribute instructs browsers to download a URL instead of navigating to it,
    [<CustomOperation("download")>]
    member _.Download(state: BuilderState, value: string) =
        state.Attrs.Add("download", box value)
        state

    /// If `true`, the option will expand to take up the available width and cover any o
    [<CustomOperation("expandable")>]
    member _.Expandable(state: BuilderState, value: bool) =
        state.Attrs.Add("expandable", box value)
        state

    [<CustomOperation("expandable'")>]
    member _.ExpandableReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("expandable", box accessor)
        state

    /// Contains a URL or a URL fragment that the hyperlink points to. If this property 
    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) =
        state.Attrs.Add("href", box value)
        state

    /// The mode determines which platform styles to use.
    [<CustomOperation("mode")>]
    member _.Mode(state: BuilderState, value: IonMode) =
        state.Attrs.Add("mode", box value)
        state

    [<CustomOperation("modeStr")>]
    member _.ModeStr(state: BuilderState, value: string) =
        state.Attrs.Add("mode", box value)
        state

    /// Specifies the relationship of the target object to the link object. The value is
    [<CustomOperation("rel")>]
    member _.Rel(state: BuilderState, value: string) =
        state.Attrs.Add("rel", box value)
        state

    /// Specifies where to display the linked URL. Only applies when an `href` is provid
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state

    /// The type of the button.
    [<CustomOperation("type'")>]
    member _.Type(state: BuilderState, value: string) =
        state.Attrs.Add("type", box value)
        state

    /// Slot: bottom - Content is placed below the option text.
    /// Usage: Add slot="bottom" attribute to child element
    [<CustomOperation("slotBottom")>]
    member _.SlotBottom(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="bottom" to the child
        state.Children.Add(content)
        state

    /// Slot: end - Content is placed to the right of the option text in LTR, and to the left in RTL.
    /// Usage: Add slot="end" attribute to child element
    [<CustomOperation("slotEnd")>]
    member _.SlotEnd(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="end" to the child
        state.Children.Add(content)
        state

    /// Slot: icon-only - Should be used on an icon in an option that has no text.
    /// Usage: Add slot="icon-only" attribute to child element
    [<CustomOperation("slotIconOnly")>]
    member _.SlotIconOnly(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="icon-only" to the child
        state.Children.Add(content)
        state

    /// Slot: start - Content is placed to the left of the option text in LTR, and to the right in RTL.
    /// Usage: Add slot="start" attribute to child element
    [<CustomOperation("slotStart")>]
    member _.SlotStart(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="start" to the child
        state.Children.Add(content)
        state

    /// Slot: top - Content is placed above the option text.
    /// Usage: Add slot="top" attribute to child element
    [<CustomOperation("slotTop")>]
    member _.SlotTop(state: BuilderState, content: obj) =
        // Add content to children - user should add slot="top" to the child
        state.Children.Add(content)
        state
