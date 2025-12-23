/// Type definitions for Solid Router bindings
/// Based on @solidjs/router API
namespace TakinProfit.Solid.Router

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types

// ============================================================================
// CORE TYPES
// ============================================================================

/// Reactive location object returned by useLocation
type Location =
    abstract pathname: string
    abstract search: string
    abstract hash: string
    abstract state: obj option
    abstract key: string

/// Options for programmatic navigation
[<AllowNullLiteral>]
type NavigateOptions =
    abstract replace: bool option
    abstract scroll: bool option
    abstract state: obj option

/// Navigation options builder
[<RequireQualifiedAccess>]
module NavigateOptions =
    /// Create default navigate options
    type Factory =
        static member inline create (?replace: bool, ?scroll: bool, ?state: obj) : NavigateOptions =
            !!{|
                replace = replace
                scroll = scroll
                state = state
            |}

/// Type alias for the navigation function
type NavigateFunction = string -> NavigateOptions option -> unit

/// Route match information
type Match =
    abstract path: string
    abstract parameters: obj

/// Route definition properties
[<AllowNullLiteral>]
type RouteProps =
    abstract path: string
    abstract comp: JSX.ElementType option
    abstract children: JSX.Element option

/// Before leave event arguments for navigation guards
type BeforeLeaveEventArgs =
    abstract from: Location
    abstract ``to``: Location
    abstract retry: (bool -> unit)

// ============================================================================
// ACTION/SUBMISSION TYPES (for form handling)
// ============================================================================

/// Represents a server action
type Action<'T, 'R> =
    interface end

/// Represents the state of a form submission
type Submission<'T, 'R> =
    abstract input: 'T
    abstract result: 'R option
    abstract pending: bool
    abstract clear: unit -> unit
    abstract retry: unit -> unit

// ============================================================================
// RESPONSE TYPES
// ============================================================================

/// Reload options for the reload helper
[<AllowNullLiteral>]
type ReloadOptions =
    abstract revalidate: bool option

/// Response options for the json helper
[<AllowNullLiteral>]
type ResponseOptions =
    abstract status: int option
    abstract headers: obj option

/// Router response type returned by redirect, reload, json helpers
type RouterResponse = interface end

// ============================================================================
// ROUTER PROPS
// ============================================================================

/// Base router props
[<AllowNullLiteral>]
type RouterProps =
    abstract children: JSX.Element

/// Memory router props for testing
[<AllowNullLiteral>]
type MemoryRouterProps =
    abstract children: JSX.Element
    abstract initialPath: string option

/// Link (A) component props
[<AllowNullLiteral>]
type AProps =
    abstract href: string
    abstract replace: bool option
    abstract noScroll: bool option
    abstract activeClass: string option
    abstract inactiveClass: string option
    abstract ``end``: bool option
    abstract children: JSX.Element

/// Navigate component props
[<AllowNullLiteral>]
type NavigateProps =
    abstract href: string
    abstract state: obj option
