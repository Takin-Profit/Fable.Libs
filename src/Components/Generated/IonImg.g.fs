// Auto-generated from TypeScript API definitions
// Do not edit manually - run: dotnet fsi scripts/GenerateComponents.fsx

namespace TakinProfit.Fable.Solid.Ionic.Components

open Browser.Types
open TakinProfit.Fable.Solid.Ionic

/// Builder for <ion-img>
type IonImgBuilder() =
    inherit IonBuilderBase("ion-img")

    [<CustomOperation("alt")>]
    member _.Alt(state: BuilderState, value: string) =
        state.Attrs.Add("alt", box value)
        state

    [<CustomOperation("onIonError")>]
    member _.OnIonError(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonError", box value)
        state

    [<CustomOperation("onIonImgDidLoad")>]
    member _.OnIonImgDidLoad(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonImgDidLoad", box value)
        state

    [<CustomOperation("onIonImgWillLoad")>]
    member _.OnIonImgWillLoad(state: BuilderState, value: (Browser.Types.Event -> unit)) =
        state.Attrs.Add("onIonImgWillLoad", box value)
        state

    [<CustomOperation("src")>]
    member _.Src(state: BuilderState, value: string) =
        state.Attrs.Add("src", box value)
        state
