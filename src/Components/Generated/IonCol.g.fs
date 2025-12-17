// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-col>
/// 
type IonColBuilder() =
    inherit IonBuilderBase("ion-col")

    /// The amount to offset the column, in terms of how many columns it should shift to
    [<CustomOperation("offset")>]
    member _.Offset(state: BuilderState, value: string) =
        state.Attrs.Add("offset", box value)
        state

    /// The amount to offset the column for lg screens, in terms of how many columns it 
    [<CustomOperation("offsetLg")>]
    member _.OffsetLg(state: BuilderState, value: string) =
        state.Attrs.Add("offset-lg", box value)
        state

    /// The amount to offset the column for md screens, in terms of how many columns it 
    [<CustomOperation("offsetMd")>]
    member _.OffsetMd(state: BuilderState, value: string) =
        state.Attrs.Add("offset-md", box value)
        state

    /// The amount to offset the column for sm screens, in terms of how many columns it 
    [<CustomOperation("offsetSm")>]
    member _.OffsetSm(state: BuilderState, value: string) =
        state.Attrs.Add("offset-sm", box value)
        state

    /// The amount to offset the column for xl screens, in terms of how many columns it 
    [<CustomOperation("offsetXl")>]
    member _.OffsetXl(state: BuilderState, value: string) =
        state.Attrs.Add("offset-xl", box value)
        state

    /// The amount to offset the column for xs screens, in terms of how many columns it 
    [<CustomOperation("offsetXs")>]
    member _.OffsetXs(state: BuilderState, value: string) =
        state.Attrs.Add("offset-xs", box value)
        state

    /// The amount to pull the column, in terms of how many columns it should shift to t
    [<CustomOperation("pull")>]
    member _.Pull(state: BuilderState, value: string) =
        state.Attrs.Add("pull", box value)
        state

    /// The amount to pull the column for lg screens, in terms of how many columns it sh
    [<CustomOperation("pullLg")>]
    member _.PullLg(state: BuilderState, value: string) =
        state.Attrs.Add("pull-lg", box value)
        state

    /// The amount to pull the column for md screens, in terms of how many columns it sh
    [<CustomOperation("pullMd")>]
    member _.PullMd(state: BuilderState, value: string) =
        state.Attrs.Add("pull-md", box value)
        state

    /// The amount to pull the column for sm screens, in terms of how many columns it sh
    [<CustomOperation("pullSm")>]
    member _.PullSm(state: BuilderState, value: string) =
        state.Attrs.Add("pull-sm", box value)
        state

    /// The amount to pull the column for xl screens, in terms of how many columns it sh
    [<CustomOperation("pullXl")>]
    member _.PullXl(state: BuilderState, value: string) =
        state.Attrs.Add("pull-xl", box value)
        state

    /// The amount to pull the column for xs screens, in terms of how many columns it sh
    [<CustomOperation("pullXs")>]
    member _.PullXs(state: BuilderState, value: string) =
        state.Attrs.Add("pull-xs", box value)
        state

    /// The amount to push the column, in terms of how many columns it should shift to t
    [<CustomOperation("push")>]
    member _.Push(state: BuilderState, value: string) =
        state.Attrs.Add("push", box value)
        state

    /// The amount to push the column for lg screens, in terms of how many columns it sh
    [<CustomOperation("pushLg")>]
    member _.PushLg(state: BuilderState, value: string) =
        state.Attrs.Add("push-lg", box value)
        state

    /// The amount to push the column for md screens, in terms of how many columns it sh
    [<CustomOperation("pushMd")>]
    member _.PushMd(state: BuilderState, value: string) =
        state.Attrs.Add("push-md", box value)
        state

    /// The amount to push the column for sm screens, in terms of how many columns it sh
    [<CustomOperation("pushSm")>]
    member _.PushSm(state: BuilderState, value: string) =
        state.Attrs.Add("push-sm", box value)
        state

    /// The amount to push the column for xl screens, in terms of how many columns it sh
    [<CustomOperation("pushXl")>]
    member _.PushXl(state: BuilderState, value: string) =
        state.Attrs.Add("push-xl", box value)
        state

    /// The amount to push the column for xs screens, in terms of how many columns it sh
    [<CustomOperation("pushXs")>]
    member _.PushXs(state: BuilderState, value: string) =
        state.Attrs.Add("push-xs", box value)
        state

    /// The size of the column, in terms of how many columns it should take up out of th
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: string) =
        state.Attrs.Add("size", box value)
        state

    /// The size of the column for lg screens, in terms of how many columns it should ta
    [<CustomOperation("sizeLg")>]
    member _.SizeLg(state: BuilderState, value: string) =
        state.Attrs.Add("size-lg", box value)
        state

    /// The size of the column for md screens, in terms of how many columns it should ta
    [<CustomOperation("sizeMd")>]
    member _.SizeMd(state: BuilderState, value: string) =
        state.Attrs.Add("size-md", box value)
        state

    /// The size of the column for sm screens, in terms of how many columns it should ta
    [<CustomOperation("sizeSm")>]
    member _.SizeSm(state: BuilderState, value: string) =
        state.Attrs.Add("size-sm", box value)
        state

    /// The size of the column for xl screens, in terms of how many columns it should ta
    [<CustomOperation("sizeXl")>]
    member _.SizeXl(state: BuilderState, value: string) =
        state.Attrs.Add("size-xl", box value)
        state

    /// The size of the column for xs screens, in terms of how many columns it should ta
    [<CustomOperation("sizeXs")>]
    member _.SizeXs(state: BuilderState, value: string) =
        state.Attrs.Add("size-xs", box value)
        state
