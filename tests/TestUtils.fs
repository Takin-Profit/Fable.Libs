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

/// Render a Solid.js element and return the container
/// The dispose function is stored for cleanup
let renderElement (element: JSX.Element) : HTMLElement * (unit -> unit) =
    let container = createContainer ()
    let dispose: unit -> unit = !!Solid.render ((fun () -> element), container)
    container, dispose

/// Render and get the first child element (using dynamic access for firstElementChild)
let renderAndGetElement (element: JSX.Element) : Element * (unit -> unit) =
    let container, dispose = renderElement element
    let el: Element = container?firstElementChild
    el, dispose

/// Test helper: render, run assertions, cleanup
let testRender (element: JSX.Element) (assertions: Element -> unit) : unit =
    let container, dispose = renderElement element

    try
        let el: Element = container?firstElementChild
        assertions el
    finally
        dispose ()
        cleanupContainer container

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
