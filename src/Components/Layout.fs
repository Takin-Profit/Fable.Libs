/// Layout components - Grid, Row, Col
namespace TakinProfit.Fable.Solid.Ionic

open Fable.Core
open Fable.Core.JsInterop

// ============================================================================
// ION.GRID BUILDER
// ============================================================================

/// Builder for ion-grid component (flexbox grid container)
type IonGridBuilder() =
    inherit IonBuilder<IonGridBuilder>("ion-grid")

    /// Use fixed-width grid based on screen size
    [<CustomOperation("fixed")>]
    member _.Fixed(state: BuilderState, value: bool) =
        BuilderState.addAttr "fixed" value state

// ============================================================================
// ION.ROW BUILDER
// ============================================================================

/// Builder for ion-row component (horizontal group of columns)
type IonRowBuilder() =
    inherit IonBuilder<IonRowBuilder>("ion-row")

// ============================================================================
// ION.COL BUILDER
// ============================================================================

/// Column size type - can be number 1-12, "auto", or undefined
type ColSize =
    | Cols of int
    | Auto

    member this.ToAttrValue() =
        match this with
        | Cols n -> box n
        | Auto -> box "auto"

/// Builder for ion-col component (grid column)
type IonColBuilder() =
    inherit IonBuilder<IonColBuilder>("ion-col")

    // ========================================================================
    // Size properties (default breakpoint)
    // ========================================================================

    /// Set column size (1-12 or "auto")
    [<CustomOperation("size")>]
    member _.Size(state: BuilderState, value: ColSize) =
        BuilderState.addAttr "size" (value.ToAttrValue()) state

    /// Set column size as integer
    [<CustomOperation("sizeInt")>]
    member _.SizeInt(state: BuilderState, value: int) = BuilderState.addAttr "size" value state

    /// Set column offset
    [<CustomOperation("offset")>]
    member _.Offset(state: BuilderState, value: int) =
        BuilderState.addAttr "offset" value state

    /// Push column to the right
    [<CustomOperation("push")>]
    member _.Push(state: BuilderState, value: int) = BuilderState.addAttr "push" value state

    /// Pull column to the left
    [<CustomOperation("pull")>]
    member _.Pull(state: BuilderState, value: int) = BuilderState.addAttr "pull" value state

    // ========================================================================
    // Small breakpoint (≥576px)
    // ========================================================================

    /// Set column size for small screens
    [<CustomOperation("sizeSm")>]
    member _.SizeSm(state: BuilderState, value: ColSize) =
        BuilderState.addAttr "size-sm" (value.ToAttrValue()) state

    /// Set column size for small screens as integer
    [<CustomOperation("sizeSmInt")>]
    member _.SizeSmInt(state: BuilderState, value: int) =
        BuilderState.addAttr "size-sm" value state

    /// Set column offset for small screens
    [<CustomOperation("offsetSm")>]
    member _.OffsetSm(state: BuilderState, value: int) =
        BuilderState.addAttr "offset-sm" value state

    /// Push column for small screens
    [<CustomOperation("pushSm")>]
    member _.PushSm(state: BuilderState, value: int) =
        BuilderState.addAttr "push-sm" value state

    /// Pull column for small screens
    [<CustomOperation("pullSm")>]
    member _.PullSm(state: BuilderState, value: int) =
        BuilderState.addAttr "pull-sm" value state

    // ========================================================================
    // Medium breakpoint (≥768px)
    // ========================================================================

    /// Set column size for medium screens
    [<CustomOperation("sizeMd")>]
    member _.SizeMd(state: BuilderState, value: ColSize) =
        BuilderState.addAttr "size-md" (value.ToAttrValue()) state

    /// Set column size for medium screens as integer
    [<CustomOperation("sizeMdInt")>]
    member _.SizeMdInt(state: BuilderState, value: int) =
        BuilderState.addAttr "size-md" value state

    /// Set column offset for medium screens
    [<CustomOperation("offsetMd")>]
    member _.OffsetMd(state: BuilderState, value: int) =
        BuilderState.addAttr "offset-md" value state

    /// Push column for medium screens
    [<CustomOperation("pushMd")>]
    member _.PushMd(state: BuilderState, value: int) =
        BuilderState.addAttr "push-md" value state

    /// Pull column for medium screens
    [<CustomOperation("pullMd")>]
    member _.PullMd(state: BuilderState, value: int) =
        BuilderState.addAttr "pull-md" value state

    // ========================================================================
    // Large breakpoint (≥992px)
    // ========================================================================

    /// Set column size for large screens
    [<CustomOperation("sizeLg")>]
    member _.SizeLg(state: BuilderState, value: ColSize) =
        BuilderState.addAttr "size-lg" (value.ToAttrValue()) state

    /// Set column size for large screens as integer
    [<CustomOperation("sizeLgInt")>]
    member _.SizeLgInt(state: BuilderState, value: int) =
        BuilderState.addAttr "size-lg" value state

    /// Set column offset for large screens
    [<CustomOperation("offsetLg")>]
    member _.OffsetLg(state: BuilderState, value: int) =
        BuilderState.addAttr "offset-lg" value state

    /// Push column for large screens
    [<CustomOperation("pushLg")>]
    member _.PushLg(state: BuilderState, value: int) =
        BuilderState.addAttr "push-lg" value state

    /// Pull column for large screens
    [<CustomOperation("pullLg")>]
    member _.PullLg(state: BuilderState, value: int) =
        BuilderState.addAttr "pull-lg" value state

    // ========================================================================
    // Extra-large breakpoint (≥1200px)
    // ========================================================================

    /// Set column size for extra-large screens
    [<CustomOperation("sizeXl")>]
    member _.SizeXl(state: BuilderState, value: ColSize) =
        BuilderState.addAttr "size-xl" (value.ToAttrValue()) state

    /// Set column size for extra-large screens as integer
    [<CustomOperation("sizeXlInt")>]
    member _.SizeXlInt(state: BuilderState, value: int) =
        BuilderState.addAttr "size-xl" value state

    /// Set column offset for extra-large screens
    [<CustomOperation("offsetXl")>]
    member _.OffsetXl(state: BuilderState, value: int) =
        BuilderState.addAttr "offset-xl" value state

    /// Push column for extra-large screens
    [<CustomOperation("pushXl")>]
    member _.PushXl(state: BuilderState, value: int) =
        BuilderState.addAttr "push-xl" value state

    /// Pull column for extra-large screens
    [<CustomOperation("pullXl")>]
    member _.PullXl(state: BuilderState, value: int) =
        BuilderState.addAttr "pull-xl" value state
