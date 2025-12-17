// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-tab-button>
/// 
type IonTabButtonBuilder() =
    inherit IonBuilderBase("ion-tab-button")

    /// If `true`, the user cannot interact with the tab button.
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

    /// Contains a URL or a URL fragment that the hyperlink points to. If this property 
    [<CustomOperation("href")>]
    member _.Href(state: BuilderState, value: string) =
        state.Attrs.Add("href", box value)
        state

    /// Set the layout of the text and icon in the tab bar. It defaults to `"icon-top"`.
    [<CustomOperation("layout")>]
    member _.Layout(state: BuilderState, value: string) =
        state.Attrs.Add("layout", box value)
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

    /// The selected tab component
    [<CustomOperation("selected")>]
    member _.Selected(state: BuilderState, value: bool) =
        state.Attrs.Add("selected", box value)
        state

    [<CustomOperation("selected'")>]
    member _.SelectedReactive(state: BuilderState, accessor: unit -> bool) =
        state.Attrs.Add("selected", box accessor)
        state

    /// A tab id must be provided for each `ion-tab`. It's used internally to reference 
    [<CustomOperation("tab")>]
    member _.Tab(state: BuilderState, value: string) =
        state.Attrs.Add("tab", box value)
        state

    /// Specifies where to display the linked URL. Only applies when an `href` is provid
    [<CustomOperation("target")>]
    member _.Target(state: BuilderState, value: string) =
        state.Attrs.Add("target", box value)
        state
