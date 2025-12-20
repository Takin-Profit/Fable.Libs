/// Solid.js refs primitives - manage element references
///
/// Bindings for @solid-primitives/refs
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/refs
namespace TakinProfit.Solid.Primitives.Refs

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// Ref Type
// =============================================================================

/// Type for the ref prop - can be element, setter function, or undefined
type Ref<'T> = U3<'T, ('T -> unit), unit>

module Ref =
    /// Create a ref from an element
    let inline element (el: 'T) : Ref<'T> = U3.Case1 el

    /// Create a ref from a setter function
    let inline setter (fn: 'T -> unit) : Ref<'T> = U3.Case2 fn

    /// Empty ref
    let inline empty<'T> : Ref<'T> = U3.Case3 ()

// =============================================================================
// ResolveChildrenReturn Type
// =============================================================================

/// Return type from resolveElements - accessor with toArray method
[<AllowNullLiteral>]
type ResolveChildrenReturn<'T> =
    /// Get the resolved element(s)
    [<Emit("$0()")>]
    abstract Invoke: unit -> U2<'T, 'T array> option
    /// Convert to array
    abstract toArray: unit -> 'T array

// =============================================================================
// mergeRefs
// =============================================================================

[<AutoOpen>]
module RefsPrimitives =

    [<Import("mergeRefs", "@solid-primitives/refs")>]
    let private mergeRefsJs (refs: obj array) : (obj -> unit) = jsNative

    [<Import("resolveElements", "@solid-primitives/refs")>]
    let private resolveElementsJs (fn: unit -> JSX.Element) : ResolveChildrenReturn<Element> = jsNative

    [<Import("resolveFirst", "@solid-primitives/refs")>]
    let private resolveFirstJs (fn: unit -> JSX.Element) : unit -> Element option = jsNative

    [<Import("defaultElementPredicate", "@solid-primitives/refs")>]
    let defaultElementPredicate: obj -> bool = jsNative

    /// Utility for chaining multiple ref assignments with props.ref forwarding.
    ///
    /// Usage:
    ///   let ref = mergeRefs [| props.ref; (fun el -> localRef <- el) |]
    ///   Html.button () { ref' ref }
    let mergeRefs<'T> (refs: Ref<'T> array) : 'T -> unit =
        let jsRefs = refs |> Array.map (fun r -> r :> obj)
        fun el -> (mergeRefsJs jsRefs) (el :> obj)

    /// Merge two refs
    let mergeRefs2<'T> (ref1: Ref<'T>) (ref2: 'T -> unit) : 'T -> unit =
        mergeRefs [| ref1; Ref.setter ref2 |]

    /// Utility for resolving recursively nested JSX children to elements.
    /// Returns an accessor with a toArray method.
    ///
    /// Usage:
    ///   let children = resolveElements (fun () -> props.children)
    ///   For (fun () -> children.toArray()) (fun child _ ->
    ///       Html.div () { child.localName }
    ///   )
    let resolveElements (fn: unit -> JSX.Element) : ResolveChildrenReturn<Element> =
        resolveElementsJs fn

    /// Utility for resolving recursively nested JSX children.
    /// Returns only the first element that matches.
    ///
    /// Usage:
    ///   let child = resolveFirst (fun () -> props.children)
    ///   Html.div () { child() }
    let resolveFirst (fn: unit -> JSX.Element) : unit -> Element option =
        resolveFirstJs fn

// =============================================================================
// Ref and Refs Components
// =============================================================================

[<AutoOpen>]
module RefComponents =

    [<Import("Ref", "@solid-primitives/refs")>]
    let private refComponentJs: obj = jsNative

    [<Import("Refs", "@solid-primitives/refs")>]
    let private refsComponentJs: obj = jsNative

    /// Get up-to-date reference to a single child element.
    ///
    /// Usage:
    ///   let ref, setRef = createSignal<Element option> None
    ///   RefComponent setRef {
    ///       props.children
    ///   }
    let RefComponent (setRef: Element option -> unit) : ElementBuilder =
        ElementBuilder(fun state ->
            let children = frag state.Children
            emitJsExpr (refComponentJs, setRef, children) "<$0 ref={$1}>{$2}</$0>"
        )

    /// Get up-to-date references of multiple children elements.
    ///
    /// Usage:
    ///   let refs, setRefs = createSignal<Element array> [||]
    ///   RefsComponent setRefs {
    ///       For (fun () -> items()) (fun item _ ->
    ///           Html.div () { item.text }
    ///       )
    ///   }
    let RefsComponent (setRefs: Element array -> unit) : ElementBuilder =
        ElementBuilder(fun state ->
            let children = frag state.Children
            emitJsExpr (refsComponentJs, setRefs, children) "<$0 ref={$1}>{$2}</$0>"
        )

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module RefsHelpers =

    /// Check if an item is an Element (client-side)
    let inline isElement (item: obj) : bool =
        emitJsExpr item "$0 instanceof Element"

    /// Get resolved children as array
    let inline getChildrenArray (resolved: ResolveChildrenReturn<Element>) : Element array =
        resolved.toArray()

    /// Get first resolved child
    let inline getFirstChild (resolved: ResolveChildrenReturn<Element>) : Element option =
        let result = resolved.Invoke()
        match result with
        | Some (U2.Case1 el) -> Some el
        | Some (U2.Case2 arr) -> if arr.Length > 0 then Some arr.[0] else None
        | None -> None

    /// Create a local ref setter that stores to a mutable variable
    let inline createLocalRef<'T> () : 'T option ref * ('T -> unit) =
        let refVar = ref None
        let setter = fun el -> refVar.Value <- Some el
        (refVar, setter)

    /// Filter elements by tag name
    let filterByTagName (tagName: string) (elements: Element array) : Element array =
        elements |> Array.filter (fun el -> el.tagName.ToLower() = tagName.ToLower())

    /// Find element by id
    let findById (id: string) (elements: Element array) : Element option =
        elements |> Array.tryFind (fun el -> el.id = id)

    /// Find element by class name
    let findByClassName (className: string) (elements: Element array) : Element option =
        elements |> Array.tryFind (fun el -> el.classList.contains className)
