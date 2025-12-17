/// Fable bindings for Bun's test API
namespace TakinProfit.Fable.Solid.Ionic.Testing

open Fable.Core
open Fable.Core.JsInterop
open System

/// Bun test runner bindings
[<AutoOpen>]
module BunTest =

    // Private imported functions with Func types (not curried)
    [<Import("describe", "bun:test")>]
    let private describeImpl: Func<string, Action, unit> = jsNative

    [<Import("it", "bun:test")>]
    let private itImpl: Func<string, Action, unit> = jsNative

    [<Import("test", "bun:test")>]
    let private testImpl: Func<string, Action, unit> = jsNative

    [<Import("beforeEach", "bun:test")>]
    let private beforeEachImpl: Func<Action, unit> = jsNative

    [<Import("beforeAll", "bun:test")>]
    let private beforeAllImpl: Func<Action, unit> = jsNative

    [<Import("afterEach", "bun:test")>]
    let private afterEachImpl: Func<Action, unit> = jsNative

    [<Import("afterAll", "bun:test")>]
    let private afterAllImpl: Func<Action, unit> = jsNative

    /// Describe a test suite
    let inline describe (name: string) (fn: unit -> unit) : unit = describeImpl.Invoke(name, Action fn)

    /// Define a test case
    let inline it (name: string) (fn: unit -> unit) : unit = itImpl.Invoke(name, Action fn)

    /// Define a test case (alias)
    let inline test (name: string) (fn: unit -> unit) : unit = testImpl.Invoke(name, Action fn)

    /// Setup before each test
    let inline beforeEach (fn: unit -> unit) : unit = beforeEachImpl.Invoke(Action fn)

    /// Setup before all tests
    let inline beforeAll (fn: unit -> unit) : unit = beforeAllImpl.Invoke(Action fn)

    /// Cleanup after each test
    let inline afterEach (fn: unit -> unit) : unit = afterEachImpl.Invoke(Action fn)

    /// Cleanup after all tests
    let inline afterAll (fn: unit -> unit) : unit = afterAllImpl.Invoke(Action fn)

/// Expect/assertion bindings
[<AutoOpen>]
module Expect =

    /// Expectation result type
    type IExpect<'T> =
        abstract not: IExpect<'T>
        abstract toBe: 'T -> unit
        abstract toEqual: 'T -> unit
        abstract toBeTruthy: unit -> unit
        abstract toBeFalsy: unit -> unit
        abstract toBeNull: unit -> unit
        abstract toBeUndefined: unit -> unit
        abstract toBeDefined: unit -> unit
        abstract toBeNaN: unit -> unit
        abstract toBeGreaterThan: 'T -> unit
        abstract toBeGreaterThanOrEqual: 'T -> unit
        abstract toBeLessThan: 'T -> unit
        abstract toBeLessThanOrEqual: 'T -> unit
        abstract toContain: obj -> unit
        abstract toHaveLength: int -> unit
        abstract toThrow: unit -> unit
        abstract toMatch: string -> unit
        abstract toMatchObject: obj -> unit
        abstract toHaveProperty: string -> unit

    /// String-specific expectations
    type IExpectString =
        inherit IExpect<string>
        abstract toContain: string -> unit
        abstract toMatch: System.Text.RegularExpressions.Regex -> unit
        abstract toStartWith: string -> unit
        abstract toEndWith: string -> unit

    /// Create an expectation (imported directly to avoid currying)
    [<Import("expect", "bun:test")>]
    let private _expect: obj -> IExpect<obj> = jsNative

    /// Create an expectation
    let inline expect (value: 'T) : IExpect<'T> = _expect (box value) |> unbox

    /// String expectation helper
    let expectString (value: string) : IExpectString = expect value |> unbox

/// DOM testing utilities
[<AutoOpen>]
module DomTest =

    /// Check if element has attribute
    let hasAttribute (attrName: string) (el: Browser.Types.Element) = el.hasAttribute attrName

    /// Get attribute value
    let getAttribute (attrName: string) (el: Browser.Types.Element) = el.getAttribute attrName

    /// Check tag name
    let hasTagName (expected: string) (el: Browser.Types.Element) =
        el.tagName.ToLowerInvariant() = expected.ToLowerInvariant()

    /// Get element's outer HTML
    let outerHTML (el: Browser.Types.Element) = el?outerHTML: string

    /// Get element's inner HTML
    let innerHTML (el: Browser.Types.Element) = el?innerHTML: string

    /// Get element's text content
    let textContent (el: Browser.Types.Element) = el.textContent

    /// Count children
    let childCount (el: Browser.Types.Element) = el?childElementCount: int
