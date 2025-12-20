/// Solid.js props utilities - combining and filtering component props
///
/// Bindings for @solid-primitives/props
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/props
namespace TakinProfit.Solid.Primitives.Props

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid

// =============================================================================
// Style Types
// =============================================================================

/// CSS properties object (JSX.CSSProperties equivalent)
/// Use inline record syntax: {| margin = "24px"; padding = "16px" |}
type CSSProperties = obj

/// Style can be either a string or CSS properties object
type StyleValue = U2<string, CSSProperties>

module StyleValue =
    /// Create from string
    let inline fromString (s: string) : StyleValue = U2.Case1 s
    /// Create from object
    let inline fromObject (o: CSSProperties) : StyleValue = U2.Case2 o

// =============================================================================
// combineProps Options
// =============================================================================

/// Options for combineProps
type CombinePropsOptions =
    { /// If true, event handlers are called right-to-left instead of left-to-right
      reverseEventHandlers: bool option }

module CombinePropsOptions =
    /// Default options
    let empty: CombinePropsOptions = { reverseEventHandlers = None }

    /// Reverse event handler execution order
    let reverseHandlers: CombinePropsOptions =
        { reverseEventHandlers = Some true }

// =============================================================================
// stringStyleToObject
// =============================================================================

[<AutoOpen>]
module StringStyleToObject =

    /// Converts inline string styles to object form.
    ///
    /// @param style - CSS string like "margin: 24px; border: 1px solid #121212"
    /// @returns Object like { margin: "24px", border: "1px solid #121212" }
    ///
    /// Usage:
    ///   let styles = stringStyleToObject "margin: 24px; border: 1px solid #121212"
    ///   // styles = {| margin = "24px"; border = "1px solid #121212" |}
    [<Import("stringStyleToObject", "@solid-primitives/props")>]
    let stringStyleToObject (style: string) : CSSProperties = jsNative

// =============================================================================
// combineStyle
// =============================================================================

[<AutoOpen>]
module CombineStyle =

    /// Combines two style strings together.
    [<Import("combineStyle", "@solid-primitives/props")>]
    let combineStyleString (a: string) (b: string) : string = jsNative

    /// Combines two style objects together. Later values override earlier ones.
    [<Import("combineStyle", "@solid-primitives/props")>]
    let combineStyleObject (a: CSSProperties) (b: CSSProperties) : CSSProperties = jsNative

    /// Combines a string style and object style together.
    [<Import("combineStyle", "@solid-primitives/props")>]
    let combineStyleMixed (a: StyleValue) (b: StyleValue) : CSSProperties = jsNative

    /// Combines two styles together (any combination of string/object).
    ///
    /// Usage:
    ///   let styles = combineStyle "margin: 24px; border: 1px solid #121212" {| margin = "2rem"; padding = "16px" |}
    ///   // Result: {| margin = "2rem"; border = "1px solid #121212"; padding = "16px" |}
    let inline combineStyle (a: StyleValue) (b: StyleValue) : CSSProperties =
        combineStyleMixed a b

// =============================================================================
// combineProps
// =============================================================================

[<AutoOpen>]
module CombineProps =

    /// Reactively merges multiple props objects together while smartly combining
    /// Solid's JSX/DOM attributes.
    ///
    /// - Event handlers (onClick, etc.) and refs are chained
    /// - class, className, classList and style are combined
    /// - Other props: last object overrides previous ones
    ///
    /// @param sources - Props objects to combine
    /// @returns Combined props object
    ///
    /// Usage:
    ///   let combined = combineProps2 props buttonProps
    ///   Html.button (combined = combined) { ... }
    [<Import("combineProps", "@solid-primitives/props")>]
    let combineProps2<'A, 'B> (a: 'A) (b: 'B) : obj = jsNative

    /// Combine 3 props objects
    [<Import("combineProps", "@solid-primitives/props")>]
    let combineProps3<'A, 'B, 'C> (a: 'A) (b: 'B) (c: 'C) : obj = jsNative

    /// Combine 4 props objects
    [<Import("combineProps", "@solid-primitives/props")>]
    let combineProps4<'A, 'B, 'C, 'D> (a: 'A) (b: 'B) (c: 'C) (d: 'D) : obj = jsNative

    /// Combine array of props objects
    [<Import("combineProps", "@solid-primitives/props")>]
    let combinePropsArray (sources: obj array) : obj = jsNative

    /// Combine array of props with options
    [<Import("combineProps", "@solid-primitives/props")>]
    let combinePropsWithOptions (sources: obj array) (options: CombinePropsOptions) : obj = jsNative

    /// Convenience function to combine props with reversed event handler order
    let inline combinePropsReversed (sources: obj array) : obj =
        combinePropsWithOptions sources CombinePropsOptions.reverseHandlers

// =============================================================================
// filterProps
// =============================================================================

[<AutoOpen>]
module FilterProps =

    /// Creates a new props object with only the property names that match the predicate.
    ///
    /// An alternative to Solid's splitProps that filters props eagerly.
    /// The predicate is run lazily for every property read - any signal accessed
    /// within the predicate will be tracked and re-executed if changed.
    ///
    /// @param props - The props object to filter
    /// @param predicate - Function that returns true if property should be included
    /// @returns New props object with only matching properties
    ///
    /// Usage:
    ///   let dataProps = filterProps props (fun key -> key.StartsWith("data-"))
    ///   Html.div (props = dataProps) { ... }
    [<Import("filterProps", "@solid-primitives/props")>]
    let filterProps<'T> (props: 'T) (predicate: string -> bool) : 'T = jsNative

// =============================================================================
// createPropsPredicate
// =============================================================================

[<AutoOpen>]
module CreatePropsPredicate =

    /// Creates a cached predicate function that can be used to filter props dynamically.
    ///
    /// The predicate is wrapped with a cache layer to prevent unnecessary re-evaluation.
    /// If one property is requested multiple times, the predicate will only be evaluated once.
    /// The cache is cleared when the keys of the props object change.
    ///
    /// @param props - The props object to filter
    /// @param predicate - Function that returns true if property should be included
    /// @returns Cached predicate function
    ///
    /// Usage:
    ///   let predicate = createPropsPredicate props (fun key -> key.StartsWith("data-"))
    ///   let dataProps = filterProps props predicate
    [<Import("createPropsPredicate", "@solid-primitives/props")>]
    let createPropsPredicate<'T> (props: 'T) (predicate: string -> bool) : (string -> bool) = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module PropsHelpers =

    /// Filter props to only include data-* attributes
    let inline filterDataProps<'T> (props: 'T) : 'T =
        filterProps props (fun key -> key.StartsWith("data-"))

    /// Filter props to only include aria-* attributes
    let inline filterAriaProps<'T> (props: 'T) : 'T =
        filterProps props (fun key -> key.StartsWith("aria-"))

    /// Filter props to only include event handlers (on* properties)
    let inline filterEventProps<'T> (props: 'T) : 'T =
        filterProps props (fun key -> key.StartsWith("on"))

    /// Filter props to exclude certain keys
    let inline filterPropsExcluding<'T> (props: 'T) (excludeKeys: string array) : 'T =
        filterProps props (fun key -> not (Array.contains key excludeKeys))

    /// Filter props to include only certain keys
    let inline filterPropsIncluding<'T> (props: 'T) (includeKeys: string array) : 'T =
        filterProps props (fun key -> Array.contains key includeKeys)
