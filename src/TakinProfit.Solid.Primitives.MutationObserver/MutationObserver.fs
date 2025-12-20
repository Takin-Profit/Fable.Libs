/// Solid.js MutationObserver primitives - watch for DOM tree changes
///
/// Bindings for @solid-primitives/mutation-observer
/// See: https://github.com/solidjs-community/solid-primitives/tree/main/packages/mutation-observer
namespace TakinProfit.Solid.Primitives.MutationObserver

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// Browser Types - MutationObserver API
// =============================================================================

/// NodeList - a collection of nodes
[<AllowNullLiteral>]
type NodeList =
    /// Number of nodes in the list
    abstract length: int with get
    /// Get a node by index (returns null if out of bounds)
    abstract item: index: int -> Node

/// MutationRecord - represents an individual DOM mutation
[<AllowNullLiteral>]
type MutationRecord =
    /// Type of mutation: "attributes", "characterData", or "childList"
    abstract ``type``: string with get
    /// The node the mutation affected
    abstract target: Node with get
    /// Nodes added by the mutation
    abstract addedNodes: NodeList with get
    /// Nodes removed by the mutation
    abstract removedNodes: NodeList with get
    /// Previous sibling of added/removed nodes
    abstract previousSibling: Node option with get
    /// Next sibling of added/removed nodes
    abstract nextSibling: Node option with get
    /// Name of the changed attribute (for attribute mutations)
    abstract attributeName: string option with get
    /// Namespace of the changed attribute
    abstract attributeNamespace: string option with get
    /// Old value before the change
    abstract oldValue: string option with get

/// MutationObserver - watches for DOM mutations
[<AllowNullLiteral>]
type MutationObserver =
    /// Stop receiving notifications
    abstract disconnect: unit -> unit
    /// Start observing a node with given options
    abstract observe: target: Node * options: obj -> unit
    /// Get pending notifications
    abstract takeRecords: unit -> MutationRecord array

// =============================================================================
// MutationObserverInit Options
// =============================================================================

/// Options for MutationObserver (mirrors browser's MutationObserverInit)
type MutationObserverOptions =
    { /// Watch for changes to attributes
      attributes: bool option
      /// Record old attribute values
      attributeOldValue: bool option
      /// List of attribute names to observe
      attributeFilter: string array option
      /// Watch for child node additions/removals
      childList: bool option
      /// Watch for text content changes
      characterData: bool option
      /// Record old character data values
      characterDataOldValue: bool option
      /// Watch the entire subtree
      subtree: bool option }

module MutationObserverOptions =
    /// Default empty options
    let empty: MutationObserverOptions =
        { attributes = None
          attributeOldValue = None
          attributeFilter = None
          childList = None
          characterData = None
          characterDataOldValue = None
          subtree = None }

    /// Watch for attribute changes
    let attributes: MutationObserverOptions =
        { empty with attributes = Some true }

    /// Watch for attribute changes in subtree
    let attributesSubtree: MutationObserverOptions =
        { empty with attributes = Some true; subtree = Some true }

    /// Watch for child list changes
    let childList: MutationObserverOptions =
        { empty with childList = Some true }

    /// Watch for child list changes in subtree
    let childListSubtree: MutationObserverOptions =
        { empty with childList = Some true; subtree = Some true }

    /// Watch for text content changes
    let characterData: MutationObserverOptions =
        { empty with characterData = Some true }

    /// Watch for all types of changes
    let all: MutationObserverOptions =
        { attributes = Some true
          attributeOldValue = None
          attributeFilter = None
          childList = Some true
          characterData = Some true
          characterDataOldValue = None
          subtree = Some true }

    /// Convert to JS object
    let toJsObj (opts: MutationObserverOptions) : obj =
        createObj [
            if opts.attributes.IsSome then "attributes" ==> opts.attributes.Value
            if opts.attributeOldValue.IsSome then "attributeOldValue" ==> opts.attributeOldValue.Value
            if opts.attributeFilter.IsSome then "attributeFilter" ==> opts.attributeFilter.Value
            if opts.childList.IsSome then "childList" ==> opts.childList.Value
            if opts.characterData.IsSome then "characterData" ==> opts.characterData.Value
            if opts.characterDataOldValue.IsSome then "characterDataOldValue" ==> opts.characterDataOldValue.Value
            if opts.subtree.IsSome then "subtree" ==> opts.subtree.Value
        ]

// =============================================================================
// MutationObserverReturn - Return type from createMutationObserver
// =============================================================================

/// Result from createMutationObserver
type MutationObserverResult =
    { /// Add a node to observe with optional options
      add: Node -> MutationObserverOptions option -> unit
      /// Start observing
      start: unit -> unit
      /// Stop observing (disconnect)
      stop: unit -> unit
      /// The underlying MutationObserver instance
      instance: MutationObserver
      /// Whether MutationObserver is supported
      isSupported: bool }

// =============================================================================
// createMutationObserver
// =============================================================================

[<AutoOpen>]
module MutationObserverPrimitives =

    [<Import("createMutationObserver", "@solid-primitives/mutation-observer")>]
    let private createMutationObserverJs
        (initial: unit -> Node)
        (options: obj)
        (callback: MutationRecord array -> MutationObserver -> unit)
        : (Node -> obj -> unit) * obj = jsNative

    [<Import("createMutationObserver", "@solid-primitives/mutation-observer")>]
    let private createMutationObserverArrayJs
        (initial: unit -> Node array)
        (options: obj)
        (callback: MutationRecord array -> MutationObserver -> unit)
        : (Node -> obj -> unit) * obj = jsNative

    [<Import("createMutationObserver", "@solid-primitives/mutation-observer")>]
    let private createMutationObserverEmptyJs
        (initial: obj array)
        (callback: MutationRecord array -> MutationObserver -> unit)
        : (Node -> obj -> unit) * obj = jsNative

    /// Create a MutationObserver for a single node.
    ///
    /// @param node - Accessor returning the node to observe
    /// @param options - MutationObserver options
    /// @param callback - Called when mutations are observed
    /// @returns MutationObserverResult with add, start, stop, instance, isSupported
    ///
    /// Usage:
    ///   let mutable ref: HTMLElement option = None
    ///   let result = createMutationObserver
    ///       (fun () -> ref.Value :> Node)
    ///       MutationObserverOptions.attributes
    ///       (fun records _ -> printfn "Mutations: %A" records)
    let createMutationObserver
        (node: unit -> Node)
        (options: MutationObserverOptions)
        (callback: MutationRecord array -> MutationObserver -> unit)
        : MutationObserverResult =
        let add, rest = createMutationObserverJs node (MutationObserverOptions.toJsObj options) callback
        { add = fun n opts ->
              match opts with
              | Some o -> add n (MutationObserverOptions.toJsObj o)
              | None -> add n (createObj [])
          start = rest?start
          stop = rest?stop
          instance = rest?instance
          isSupported = rest?isSupported }

    /// Create a MutationObserver for multiple nodes.
    ///
    /// @param nodes - Accessor returning array of nodes to observe
    /// @param options - MutationObserver options (shared for all nodes)
    /// @param callback - Called when mutations are observed
    let createMutationObserverMany
        (nodes: unit -> Node array)
        (options: MutationObserverOptions)
        (callback: MutationRecord array -> MutationObserver -> unit)
        : MutationObserverResult =
        let add, rest = createMutationObserverArrayJs nodes (MutationObserverOptions.toJsObj options) callback
        { add = fun n opts ->
              match opts with
              | Some o -> add n (MutationObserverOptions.toJsObj o)
              | None -> add n (createObj [])
          start = rest?start
          stop = rest?stop
          instance = rest?instance
          isSupported = rest?isSupported }

    /// Create a MutationObserver without initial nodes (for use as directive).
    /// Use the returned `add` function to observe nodes.
    ///
    /// @param callback - Called when mutations are observed
    /// @returns MutationObserverResult - use add() to start observing nodes
    let createMutationObserverEmpty
        (callback: MutationRecord array -> MutationObserver -> unit)
        : MutationObserverResult =
        let add, rest = createMutationObserverEmptyJs [||] callback
        { add = fun n opts ->
              match opts with
              | Some o -> add n (MutationObserverOptions.toJsObj o)
              | None -> add n (createObj [])
          start = rest?start
          stop = rest?stop
          instance = rest?instance
          isSupported = rest?isSupported }

// =============================================================================
// Directive
// =============================================================================

[<AutoOpen>]
module MutationObserverDirective =

    /// Standalone mutationObserver directive for use with use: syntax.
    ///
    /// Usage (in JSX context):
    ///   use:mutationObserver={| options = MutationObserverOptions.childList; callback = fun records _ -> ... |}
    [<Import("mutationObserver", "@solid-primitives/mutation-observer")>]
    let mutationObserver: Element -> (unit -> obj * (MutationRecord array -> MutationObserver -> unit)) -> unit = jsNative

// =============================================================================
// Helper Functions
// =============================================================================

[<AutoOpen>]
module MutationObserverHelpers =

    /// Create a simple mutation observer that only observes attribute changes
    let inline observeAttributes
        (node: unit -> Node)
        (callback: MutationRecord array -> unit)
        : MutationObserverResult =
        createMutationObserver node MutationObserverOptions.attributes (fun r _ -> callback r)

    /// Create a simple mutation observer that only observes child list changes
    let inline observeChildList
        (node: unit -> Node)
        (callback: MutationRecord array -> unit)
        : MutationObserverResult =
        createMutationObserver node MutationObserverOptions.childList (fun r _ -> callback r)

    /// Create a simple mutation observer that observes all changes in subtree
    let inline observeSubtree
        (node: unit -> Node)
        (callback: MutationRecord array -> unit)
        : MutationObserverResult =
        createMutationObserver node MutationObserverOptions.all (fun r _ -> callback r)

    /// Convert NodeList to F# array
    let inline nodeListToArray (nodeList: NodeList) : Node array =
        [| for i in 0 .. nodeList.length - 1 -> nodeList.item(i) |]

    /// Get added nodes from mutation records
    let inline getAddedNodes (records: MutationRecord array) : Node array =
        records |> Array.collect (fun r -> nodeListToArray r.addedNodes)

    /// Get removed nodes from mutation records
    let inline getRemovedNodes (records: MutationRecord array) : Node array =
        records |> Array.collect (fun r -> nodeListToArray r.removedNodes)

    /// Get attribute mutations from mutation records
    let inline getAttributeMutations (records: MutationRecord array) : MutationRecord array =
        records |> Array.filter (fun r -> r.``type`` = "attributes")

    /// Get child list mutations from mutation records
    let inline getChildListMutations (records: MutationRecord array) : MutationRecord array =
        records |> Array.filter (fun r -> r.``type`` = "childList")

    /// Get character data mutations from mutation records
    let inline getCharacterDataMutations (records: MutationRecord array) : MutationRecord array =
        records |> Array.filter (fun r -> r.``type`` = "characterData")
