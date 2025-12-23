/// Solid.js test rendering utilities for Vitest
/// Provides helpers for rendering and testing Solid components
module TakinProfit.Solid.Tests.TestUtils

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// Test Container Management
// =============================================================================

/// Create a test container div
let createContainer () : HTMLElement =
    let doc = Browser.Dom.document
    let container = doc.createElement "div"
    container.id <- "test-container"
    doc.body.appendChild container |> ignore
    container :?> HTMLElement

/// Clean up test container
let cleanupContainer (container: HTMLElement) : unit = container.remove ()

/// Render a Solid.js element and return the container with dispose function
/// Uses JS emit to capture the dispose function returned by Solid's render
[<Emit("""(() => {
    const _container = $0;
    const _element = $1;
    const _render = $2;
    console.log('DEBUG renderElement - element type:', typeof _element);
    console.log('DEBUG renderElement - element:', _element);
    const dispose = _render((function() { return _element; }), _container);
    console.log('DEBUG renderElement - after render, container.innerHTML:', _container.innerHTML);
    return [_container, dispose];
})()""")>]
let renderElementImpl (container: HTMLElement) (element: JSX.Element) (render: obj) : HTMLElement * (unit -> unit) = jsNative

[<Import("render", "solid-js/web")>]
let solidRender: obj = jsNative

let renderElement (element: JSX.Element) : HTMLElement * (unit -> unit) =
    let container = createContainer ()
    renderElementImpl container element solidRender

/// Render and get the first child element (using dynamic access for firstElementChild)
let renderAndGetElement (element: JSX.Element) : Element * (unit -> unit) =
    let container, dispose = renderElement element
    let el: Element = container?firstElementChild
    el, dispose

/// Test helper: render, run assertions, cleanup
/// NOTE: assertions receive firstElementChild - for Router tests use testRenderAsync instead
let testRender (element: JSX.Element) (assertions: Element -> unit) : unit =
    let container, dispose = renderElement element

    try
        let el: Element = container?firstElementChild
        assertions el
    finally
        dispose ()
        cleanupContainer container

/// Test helper: render, run assertions, cleanup (with async support for Router)
/// Waits for multiple microtasks to complete Router's lazy route matching
[<Emit("""
(async () => {
    const _container = $0;
    const _dispose = $1;
    const _assertions = $2;

    // Wait for Router to complete route matching (needs multiple event loop ticks)
    await new Promise(r => setTimeout(r, 10));

    console.log('DEBUG testRenderAsync - container.innerHTML after wait:', _container.innerHTML);
    console.log('DEBUG testRenderAsync - firstElementChild:', _container.firstElementChild);
    console.log('DEBUG testRenderAsync - childElementCount:', _container.childElementCount);

    try {
        // Pass the container so assertions can query within it
        // The rendered content may be the direct firstElementChild itself
        _assertions(_container);
    } finally {
        _dispose();
        _container.remove();
    }
})()
""")>]
let testRenderAsyncImpl (container: HTMLElement) (dispose: unit -> unit) (assertions: Element -> unit) : JS.Promise<unit> = jsNative

/// Test helper: render, run assertions, cleanup (with async support for Router)
/// Waits for a microtask to complete Router's lazy route matching
/// NOTE: assertions receive the container element - use querySelector to find elements within
let testRenderAsync (element: JSX.Element) (assertions: Element -> unit) : JS.Promise<unit> =
    let container, dispose = renderElement element
    testRenderAsyncImpl container dispose assertions

// =============================================================================
// DOM Testing Utilities
// =============================================================================

/// Check if element has attribute
let hasAttribute (attrName: string) (el: Element) = el.hasAttribute attrName

/// Get attribute value
let getAttribute (attrName: string) (el: Element) = el.getAttribute attrName

/// Check tag name (case-insensitive)
let hasTagName (expected: string) (el: Element) =
    el.tagName.ToLowerInvariant() = expected.ToLowerInvariant()

/// Get element's outer HTML
let outerHTML (el: Element) = el?outerHTML: string

/// Get element's inner HTML
let innerHTML (el: Element) = el?innerHTML: string

/// Get element's text content
let textContent (el: Element) = el.textContent

/// Count children
let childCount (el: Element) = el?childElementCount: int

/// Query selector
let querySelector (selector: string) (el: Element) = el.querySelector selector

/// Query selector all
let querySelectorAll (selector: string) (el: Element) = el.querySelectorAll selector

/// Check if element has a CSS class
let hasClass (className: string) (el: Element) = el.classList.contains className

/// Get computed style property
let getStyle (prop: string) (el: Element) =
    let win = Browser.Dom.window
    let style = win?getComputedStyle (el)
    style?(prop): string
