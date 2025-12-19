/// Fable bindings for Vitest testing framework
namespace TakinProfit.Vitest

open Fable.Core
open Fable.Core.JsInterop
open System

// =============================================================================
// Core Test Functions
// =============================================================================

/// Vitest test runner bindings
[<AutoOpen>]
module Test =

    /// Test function type (sync)
    type TestFn = unit -> unit

    /// Test function type (async)
    type AsyncTestFn = unit -> JS.Promise<unit>

    // -------------------------------------------------------------------------
    // describe
    // -------------------------------------------------------------------------

    /// Describe a test suite
    [<Import("describe", "vitest"); Emit("$0($1, $2)")>]
    let describe (name: string) (fn: unit -> unit) : unit = jsNative

    [<Import("describe", "vitest")>]
    let describeModifiers: obj = jsNative

    /// Describe module with modifiers
    [<RequireQualifiedAccess>]
    module Describe =
        /// Skip this test suite
        [<Emit("describe.skip($0, $1)")>]
        let skip (name: string) (fn: unit -> unit) : unit = jsNative

        /// Only run this test suite
        [<Emit("describe.only($0, $1)")>]
        let only (name: string) (fn: unit -> unit) : unit = jsNative

        /// Mark test suite as todo
        [<Emit("describe.todo($0)")>]
        let todo (name: string) : unit = jsNative

        /// Run all inner tests concurrently
        [<Emit("describe.concurrent($0, $1)")>]
        let concurrent (name: string) (fn: unit -> unit) : unit = jsNative

        /// Run tests sequentially
        [<Emit("describe.sequential($0, $1)")>]
        let sequential (name: string) (fn: unit -> unit) : unit = jsNative

        /// Skip if condition is true
        [<Emit("describe.skipIf($0)($1, $2)")>]
        let skipIf (condition: bool) (name: string) (fn: unit -> unit) : unit = jsNative

        /// Run only if condition is true
        [<Emit("describe.runIf($0)($1, $2)")>]
        let runIf (condition: bool) (name: string) (fn: unit -> unit) : unit = jsNative

    // -------------------------------------------------------------------------
    // it / test
    // -------------------------------------------------------------------------

    [<Import("it", "vitest")>]
    let itModifiers: obj = jsNative

    /// Define a test case (sync)
    [<Import("it", "vitest"); Emit("$0($1, $2)")>]
    let it (name: string) (fn: unit -> unit) : unit = jsNative

    /// Define a test case (async)
    [<Import("it", "vitest"); Emit("$0($1, $2)")>]
    let itAsync (name: string) (fn: unit -> JS.Promise<unit>) : unit = jsNative

    /// Define a test case (sync) - alias for it
    [<Import("test", "vitest"); Emit("$0($1, $2)")>]
    let test (name: string) (fn: unit -> unit) : unit = jsNative

    /// Define a test case (async) - alias for itAsync
    [<Import("test", "vitest"); Emit("$0($1, $2)")>]
    let testAsync (name: string) (fn: unit -> JS.Promise<unit>) : unit = jsNative

    /// Test modifiers
    [<RequireQualifiedAccess>]
    module It =
        /// Skip this test
        [<Emit("it.skip($0, $1)")>]
        let skip (name: string) (fn: unit -> unit) : unit = jsNative

        /// Only run this test
        [<Emit("it.only($0, $1)")>]
        let only (name: string) (fn: unit -> unit) : unit = jsNative

        /// Mark test as todo
        [<Emit("it.todo($0)")>]
        let todo (name: string) : unit = jsNative

        /// Run test concurrently
        [<Emit("it.concurrent($0, $1)")>]
        let concurrent (name: string) (fn: unit -> unit) : unit = jsNative

        /// Run test concurrently (async)
        [<Emit("it.concurrent($0, $1)")>]
        let concurrentAsync (name: string) (fn: unit -> JS.Promise<unit>) : unit = jsNative

        /// Run test sequentially
        [<Emit("it.sequential($0, $1)")>]
        let sequential (name: string) (fn: unit -> unit) : unit = jsNative

        /// Skip if condition is true
        [<Emit("it.skipIf($0)($1, $2)")>]
        let skipIf (condition: bool) (name: string) (fn: unit -> unit) : unit = jsNative

        /// Run only if condition is true
        [<Emit("it.runIf($0)($1, $2)")>]
        let runIf (condition: bool) (name: string) (fn: unit -> unit) : unit = jsNative

        /// Expect test to fail
        [<Emit("it.fails($0, $1)")>]
        let fails (name: string) (fn: unit -> unit) : unit = jsNative

    // -------------------------------------------------------------------------
    // Lifecycle hooks
    // -------------------------------------------------------------------------

    /// Setup before each test (sync)
    [<Import("beforeEach", "vitest"); Emit("$0($1)")>]
    let beforeEach (fn: unit -> unit) : unit = jsNative

    /// Setup before each test (async)
    [<Import("beforeEach", "vitest"); Emit("$0($1)")>]
    let beforeEachAsync (fn: unit -> JS.Promise<unit>) : unit = jsNative

    /// Setup before all tests (sync)
    [<Import("beforeAll", "vitest"); Emit("$0($1)")>]
    let beforeAll (fn: unit -> unit) : unit = jsNative

    /// Setup before all tests (async)
    [<Import("beforeAll", "vitest"); Emit("$0($1)")>]
    let beforeAllAsync (fn: unit -> JS.Promise<unit>) : unit = jsNative

    /// Cleanup after each test (sync)
    [<Import("afterEach", "vitest"); Emit("$0($1)")>]
    let afterEach (fn: unit -> unit) : unit = jsNative

    /// Cleanup after each test (async)
    [<Import("afterEach", "vitest"); Emit("$0($1)")>]
    let afterEachAsync (fn: unit -> JS.Promise<unit>) : unit = jsNative

    /// Cleanup after all tests (sync)
    [<Import("afterAll", "vitest"); Emit("$0($1)")>]
    let afterAll (fn: unit -> unit) : unit = jsNative

    /// Cleanup after all tests (async)
    [<Import("afterAll", "vitest"); Emit("$0($1)")>]
    let afterAllAsync (fn: unit -> JS.Promise<unit>) : unit = jsNative

// =============================================================================
// Expect / Assertions
// =============================================================================

/// Expect/assertion bindings
[<AutoOpen>]
module Expect =

    /// Expectation result type
    type IExpect<'T> =
        /// Negate the expectation
        abstract not: IExpect<'T>
        /// Check reference equality
        abstract toBe: 'T -> unit
        /// Check deep equality
        abstract toEqual: 'T -> unit
        /// Check value is truthy
        abstract toBeTruthy: unit -> unit
        /// Check value is falsy
        abstract toBeFalsy: unit -> unit
        /// Check value is null
        abstract toBeNull: unit -> unit
        /// Check value is undefined
        abstract toBeUndefined: unit -> unit
        /// Check value is defined (not undefined)
        abstract toBeDefined: unit -> unit
        /// Check value is NaN
        abstract toBeNaN: unit -> unit
        /// Check value is greater than
        abstract toBeGreaterThan: 'T -> unit
        /// Check value is greater than or equal
        abstract toBeGreaterThanOrEqual: 'T -> unit
        /// Check value is less than
        abstract toBeLessThan: 'T -> unit
        /// Check value is less than or equal
        abstract toBeLessThanOrEqual: 'T -> unit
        /// Check array/string contains item
        abstract toContain: obj -> unit
        /// Check array/string length
        abstract toHaveLength: int -> unit
        /// Check function throws
        abstract toThrow: unit -> unit
        /// Check function throws specific error
        abstract toThrowError: string -> unit
        /// Check string matches regex pattern
        abstract toMatch: string -> unit
        /// Check object matches subset
        abstract toMatchObject: obj -> unit
        /// Check object has property
        abstract toHaveProperty: string -> unit
        /// Check object has property with value
        abstract toHaveProperty: string * obj -> unit
        /// Check value is instance of type
        abstract toBeInstanceOf: obj -> unit
        /// Check value is close to number (for floats)
        abstract toBeCloseTo: float -> unit
        /// Check value is close to number with precision
        abstract toBeCloseTo: float * int -> unit
        /// Snapshot testing
        abstract toMatchSnapshot: unit -> unit
        /// Inline snapshot testing
        abstract toMatchInlineSnapshot: string -> unit

    /// String-specific expectations
    type IExpectString =
        inherit IExpect<string>
        /// Check string contains substring
        abstract toContain: string -> unit
        /// Check string matches regex
        abstract toMatch: System.Text.RegularExpressions.Regex -> unit

    /// Promise expectations
    type IExpectPromise<'T> =
        /// Expect promise to resolve
        abstract resolves: IExpect<'T>
        /// Expect promise to reject
        abstract rejects: IExpect<obj>

    /// Create an expectation (internal)
    [<Import("expect", "vitest")>]
    let expectImpl: obj -> IExpect<obj> = jsNative

    /// Expect object with modifiers
    [<Import("expect", "vitest")>]
    let expectModifiers: obj = jsNative

    /// Create an expectation
    let inline expect (value: 'T) : IExpect<'T> = expectImpl (box value) |> unbox

    /// String expectation helper
    let inline expectString (value: string) : IExpectString = expect value |> unbox

    /// Promise expectation helper
    let inline expectPromise (value: JS.Promise<'T>) : IExpectPromise<'T> =
        expect value |> unbox

    /// Soft expect - continues test even if assertion fails
    let inline expectSoft (value: 'T) : IExpect<'T> =
        !!expectModifiers?soft (box value) |> unbox

// =============================================================================
// vi - Mock utilities
// =============================================================================

/// Vitest mock utilities (vi object)
[<RequireQualifiedAccess>]
module Vi =

    [<Import("vi", "vitest")>]
    let vi: obj = jsNative

    /// Mock function type
    type IMockFn<'T> =
        /// The mock function itself (callable)
        [<Emit("$0(...$1)")>]
        abstract Invoke: args: obj[] -> 'T
        /// Mock metadata
        abstract mock: IMockMeta
        /// Set implementation
        abstract mockImplementation: ('T) -> IMockFn<'T>
        /// Set implementation once
        abstract mockImplementationOnce: ('T) -> IMockFn<'T>
        /// Set return value
        abstract mockReturnValue: 'T -> IMockFn<'T>
        /// Set return value once
        abstract mockReturnValueOnce: 'T -> IMockFn<'T>
        /// Set resolved value (for async)
        abstract mockResolvedValue: 'T -> IMockFn<'T>
        /// Set resolved value once
        abstract mockResolvedValueOnce: 'T -> IMockFn<'T>
        /// Set rejected value (for async)
        abstract mockRejectedValue: obj -> IMockFn<'T>
        /// Set rejected value once
        abstract mockRejectedValueOnce: obj -> IMockFn<'T>
        /// Reset mock
        abstract mockReset: unit -> IMockFn<'T>
        /// Clear mock
        abstract mockClear: unit -> IMockFn<'T>
        /// Restore mock
        abstract mockRestore: unit -> unit
        /// Get mock name
        abstract getMockName: unit -> string
        /// Set mock name
        abstract mockName: string -> IMockFn<'T>

    /// Mock metadata
    and IMockMeta =
        /// All calls made to the mock
        abstract calls: obj[] []
        /// All results from the mock
        abstract results: {| ``type``: string; value: obj |} []
        /// All instances created (for constructor mocks)
        abstract instances: obj[]
        /// Last call arguments
        abstract lastCall: obj[] option

    /// Create a mock function
    let inline fn<'T> () : IMockFn<'T> = !!vi?fn ()

    /// Create a mock function with implementation
    let inline fnWith<'T> (impl: unit -> 'T) : IMockFn<'T> = !!vi?fn (impl)

    /// Spy on object method
    let inline spyOn (obj: 'T) (methodName: string) : IMockFn<obj> =
        !!vi?spyOn (obj, methodName)

    /// Mock a module
    let inline mock (modulePath: string) : unit = !!vi?mock (modulePath)

    /// Mock a module with factory
    let inline mockWith (modulePath: string) (factory: unit -> obj) : unit =
        !!vi?mock (modulePath, factory)

    /// Unmock a module
    let inline unmock (modulePath: string) : unit = !!vi?unmock (modulePath)

    /// Reset all mocks
    let inline resetAllMocks () : unit = !!vi?resetAllMocks ()

    /// Clear all mocks
    let inline clearAllMocks () : unit = !!vi?clearAllMocks ()

    /// Restore all mocks
    let inline restoreAllMocks () : unit = !!vi?restoreAllMocks ()

    /// Check if value is a mock function
    let inline isMockFunction (fn: obj) : bool = !!vi?isMockFunction (fn)

    /// Get mocked version of module
    let inline mocked<'T> (item: 'T) : 'T = !!vi?mocked (item)

    // -------------------------------------------------------------------------
    // Timers
    // -------------------------------------------------------------------------

    /// Use fake timers
    let inline useFakeTimers () : unit = !!vi?useFakeTimers ()

    /// Use real timers
    let inline useRealTimers () : unit = !!vi?useRealTimers ()

    /// Advance timers by time
    let inline advanceTimersByTime (ms: int) : unit = !!vi?advanceTimersByTime (ms)

    /// Advance timers by time (async)
    let inline advanceTimersByTimeAsync (ms: int) : JS.Promise<unit> =
        !!vi?advanceTimersByTimeAsync (ms)

    /// Run all timers
    let inline runAllTimers () : unit = !!vi?runAllTimers ()

    /// Run all timers (async)
    let inline runAllTimersAsync () : JS.Promise<unit> = !!vi?runAllTimersAsync ()

    /// Run only pending timers
    let inline runOnlyPendingTimers () : unit = !!vi?runOnlyPendingTimers ()

    /// Get timer count
    let inline getTimerCount () : int = !!vi?getTimerCount ()

    /// Set system time
    let inline setSystemTime (date: DateTime) : unit = !!vi?setSystemTime (date)

    /// Get mocked system time
    let inline getMockedSystemTime () : DateTime option = !!vi?getMockedSystemTime ()

    // -------------------------------------------------------------------------
    // Stubs
    // -------------------------------------------------------------------------

    /// Stub global value
    let inline stubGlobal (name: string) (value: obj) : unit = !!vi?stubGlobal (name, value)

    /// Unstub all globals
    let inline unstubAllGlobals () : unit = !!vi?unstubAllGlobals ()

    /// Stub environment variable
    let inline stubEnv (name: string) (value: string) : unit = !!vi?stubEnv (name, value)

    /// Unstub all environment variables
    let inline unstubAllEnvs () : unit = !!vi?unstubAllEnvs ()

// =============================================================================
// Mock Matchers (for expect)
// =============================================================================

/// Additional matchers for mock functions
[<AutoOpen>]
module MockMatchers =

    type IExpect<'T> with
        /// Check mock was called
        member inline this.toHaveBeenCalled() : unit = !!this?toHaveBeenCalled ()

        /// Check mock was called n times
        member inline this.toHaveBeenCalledTimes(n: int) : unit =
            !!this?toHaveBeenCalledTimes (n)

        /// Check mock was called with args
        member inline this.toHaveBeenCalledWith([<ParamArray>] args: obj[]) : unit =
            !!this?toHaveBeenCalledWith (args)

        /// Check mock was last called with args
        member inline this.toHaveBeenLastCalledWith([<ParamArray>] args: obj[]) : unit =
            !!this?toHaveBeenLastCalledWith (args)

        /// Check mock was nth called with args
        member inline this.toHaveBeenNthCalledWith(n: int, [<ParamArray>] args: obj[]) : unit =
            !!this?toHaveBeenNthCalledWith (n, args)

        /// Check mock returned value
        member inline this.toHaveReturned() : unit = !!this?toHaveReturned ()

        /// Check mock returned n times
        member inline this.toHaveReturnedTimes(n: int) : unit =
            !!this?toHaveReturnedTimes (n)

        /// Check mock returned with value
        member inline this.toHaveReturnedWith(value: obj) : unit =
            !!this?toHaveReturnedWith (value)

        /// Check mock last returned with value
        member inline this.toHaveLastReturnedWith(value: obj) : unit =
            !!this?toHaveLastReturnedWith (value)
