// Auto-generated from @ionic/core docs.json
// Do not edit manually - run: dotnet fsi scripts/GenerateComponentsFull.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-img>
/// 
type IonImgBuilder() =
    inherit IonBuilderBase("ion-img")

    /// This attribute defines the alternative text describing the image. Users will see
    [<CustomOperation("alt")>]
    member _.Alt(state: BuilderState, value: string) =
        state.Attrs.Add("alt", box value)
        state

    /// The image URL. This attribute is mandatory for the `<img>` element.
    [<CustomOperation("src")>]
    member _.Src(state: BuilderState, value: string) =
        state.Attrs.Add("src", box value)
        state

    /// Emitted when the img fails to load
    [<CustomOperation("onIonError")>]
    member _.OnIonError(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonError", box handler)
        state

    /// Emitted when the image has finished loading
    [<CustomOperation("onIonImgDidLoad")>]
    member _.OnIonImgDidLoad(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonImgDidLoad", box handler)
        state

    /// Emitted when the img src has been set
    [<CustomOperation("onIonImgWillLoad")>]
    member _.OnIonImgWillLoad(state: BuilderState, handler: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonImgWillLoad", box handler)
        state
