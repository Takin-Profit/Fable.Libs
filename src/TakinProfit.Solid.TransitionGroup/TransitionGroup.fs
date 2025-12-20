/// Solid.js Transition Group - enter/leave animations for elements
///
/// Bindings for solid-transition-group
/// See: https://github.com/solidjs-community/solid-transition-group
namespace TakinProfit.Solid.TransitionGroup

open Fable.Core
open Fable.Core.JsInterop
open Browser.Types
open TakinProfit.Solid

// =============================================================================
// TransitionMode
// =============================================================================

/// Controls the timing sequence of leaving/entering transitions
[<RequireQualifiedAccess; StringEnum>]
type TransitionMode =
    /// Wait for entering element to finish before exiting
    | [<CompiledName("inout")>] InOut
    /// Wait for exiting element to finish before entering
    | [<CompiledName("outin")>] OutIn

// =============================================================================
// Transition Props Types
// =============================================================================

/// Props for the Transition component
type TransitionProps =
    { /// Used to automatically generate CSS class names (e.g., "fade" -> .fade-enter, .fade-exit)
      name: string option
      /// CSS class for entering element during entire enter transition
      enterActiveClass: string option
      /// CSS class applied at start of enter transition, removed frame after
      enterClass: string option
      /// CSS class applied after enter transition starts
      enterToClass: string option
      /// CSS class for exiting element during entire exit transition
      exitActiveClass: string option
      /// CSS class applied at start of exit transition, removed frame after
      exitClass: string option
      /// CSS class applied after exit transition starts
      exitToClass: string option
      /// Whether to apply transition on initial render
      appear: bool option
      /// Controls timing: "inout" or "outin"
      mode: string option
      /// Called before enter transition starts
      onBeforeEnter: (Element -> unit) option
      /// Called when enter transition starts (call done to end)
      onEnter: (Element -> (unit -> unit) -> unit) option
      /// Called after enter transition ends
      onAfterEnter: (Element -> unit) option
      /// Called before exit transition starts
      onBeforeExit: (Element -> unit) option
      /// Called when exit transition starts (call done to end)
      onExit: (Element -> (unit -> unit) -> unit) option
      /// Called after exit transition ends
      onAfterExit: (Element -> unit) option }

module TransitionProps =
    /// Default/empty props
    let empty: TransitionProps =
        { name = None
          enterActiveClass = None
          enterClass = None
          enterToClass = None
          exitActiveClass = None
          exitClass = None
          exitToClass = None
          appear = None
          mode = None
          onBeforeEnter = None
          onEnter = None
          onAfterEnter = None
          onBeforeExit = None
          onExit = None
          onAfterExit = None }

    /// Create props with just a name
    let withName (name: string) : TransitionProps =
        { empty with name = Some name }

    /// Create props for fade transition
    let fade: TransitionProps = withName "fade"

    /// Create props for slide transition
    let slide: TransitionProps = withName "slide"

    /// Create props with appear enabled
    let withAppear (props: TransitionProps) : TransitionProps =
        { props with appear = Some true }

    /// Create props with inout mode
    let withModeInOut (props: TransitionProps) : TransitionProps =
        { props with mode = Some "inout" }

    /// Create props with outin mode
    let withModeOutIn (props: TransitionProps) : TransitionProps =
        { props with mode = Some "outin" }

    /// Convert to JS object
    let toJsObj (props: TransitionProps) : obj =
        createObj [
            if props.name.IsSome then "name" ==> props.name.Value
            if props.enterActiveClass.IsSome then "enterActiveClass" ==> props.enterActiveClass.Value
            if props.enterClass.IsSome then "enterClass" ==> props.enterClass.Value
            if props.enterToClass.IsSome then "enterToClass" ==> props.enterToClass.Value
            if props.exitActiveClass.IsSome then "exitActiveClass" ==> props.exitActiveClass.Value
            if props.exitClass.IsSome then "exitClass" ==> props.exitClass.Value
            if props.exitToClass.IsSome then "exitToClass" ==> props.exitToClass.Value
            if props.appear.IsSome then "appear" ==> props.appear.Value
            if props.mode.IsSome then "mode" ==> props.mode.Value
            if props.onBeforeEnter.IsSome then "onBeforeEnter" ==> props.onBeforeEnter.Value
            if props.onEnter.IsSome then "onEnter" ==> props.onEnter.Value
            if props.onAfterEnter.IsSome then "onAfterEnter" ==> props.onAfterEnter.Value
            if props.onBeforeExit.IsSome then "onBeforeExit" ==> props.onBeforeExit.Value
            if props.onExit.IsSome then "onExit" ==> props.onExit.Value
            if props.onAfterExit.IsSome then "onAfterExit" ==> props.onAfterExit.Value
        ]

/// Props for the TransitionGroup component
type TransitionGroupProps =
    { /// Used to automatically generate CSS class names
      name: string option
      /// CSS class for entering element during entire enter transition
      enterActiveClass: string option
      /// CSS class applied at start of enter transition
      enterClass: string option
      /// CSS class applied after enter transition starts
      enterToClass: string option
      /// CSS class for exiting element during entire exit transition
      exitActiveClass: string option
      /// CSS class applied at start of exit transition
      exitClass: string option
      /// CSS class applied after exit transition starts
      exitToClass: string option
      /// CSS class applied to moving elements during move transition
      moveClass: string option
      /// Whether to apply transition on initial render
      appear: bool option
      /// Called before enter transition starts
      onBeforeEnter: (Element -> unit) option
      /// Called when enter transition starts (call done to end)
      onEnter: (Element -> (unit -> unit) -> unit) option
      /// Called after enter transition ends
      onAfterEnter: (Element -> unit) option
      /// Called before exit transition starts
      onBeforeExit: (Element -> unit) option
      /// Called when exit transition starts (call done to end)
      onExit: (Element -> (unit -> unit) -> unit) option
      /// Called after exit transition ends
      onAfterExit: (Element -> unit) option }

module TransitionGroupProps =
    /// Default/empty props
    let empty: TransitionGroupProps =
        { name = None
          enterActiveClass = None
          enterClass = None
          enterToClass = None
          exitActiveClass = None
          exitClass = None
          exitToClass = None
          moveClass = None
          appear = None
          onBeforeEnter = None
          onEnter = None
          onAfterEnter = None
          onBeforeExit = None
          onExit = None
          onAfterExit = None }

    /// Create props with just a name
    let withName (name: string) : TransitionGroupProps =
        { empty with name = Some name }

    /// Create props with appear enabled
    let withAppear (props: TransitionGroupProps) : TransitionGroupProps =
        { props with appear = Some true }

    /// Convert to JS object
    let toJsObj (props: TransitionGroupProps) : obj =
        createObj [
            if props.name.IsSome then "name" ==> props.name.Value
            if props.enterActiveClass.IsSome then "enterActiveClass" ==> props.enterActiveClass.Value
            if props.enterClass.IsSome then "enterClass" ==> props.enterClass.Value
            if props.enterToClass.IsSome then "enterToClass" ==> props.enterToClass.Value
            if props.exitActiveClass.IsSome then "exitActiveClass" ==> props.exitActiveClass.Value
            if props.exitClass.IsSome then "exitClass" ==> props.exitClass.Value
            if props.exitToClass.IsSome then "exitToClass" ==> props.exitToClass.Value
            if props.moveClass.IsSome then "moveClass" ==> props.moveClass.Value
            if props.appear.IsSome then "appear" ==> props.appear.Value
            if props.onBeforeEnter.IsSome then "onBeforeEnter" ==> props.onBeforeEnter.Value
            if props.onEnter.IsSome then "onEnter" ==> props.onEnter.Value
            if props.onAfterEnter.IsSome then "onAfterEnter" ==> props.onAfterEnter.Value
            if props.onBeforeExit.IsSome then "onBeforeExit" ==> props.onBeforeExit.Value
            if props.onExit.IsSome then "onExit" ==> props.onExit.Value
            if props.onAfterExit.IsSome then "onAfterExit" ==> props.onAfterExit.Value
        ]

// =============================================================================
// Component Imports
// =============================================================================

[<AutoOpen>]
module private TransitionImports =
    [<Import("Transition", "solid-transition-group")>]
    let transitionComponent: obj = jsNative

    [<Import("TransitionGroup", "solid-transition-group")>]
    let transitionGroupComponent: obj = jsNative

// =============================================================================
// Transition Component
// =============================================================================

[<AutoOpen>]
module TransitionComponents =

    /// Transition component for single element enter/leave animations.
    ///
    /// CSS Usage:
    ///   Transition (TransitionProps.withName "slide-fade") {
    ///       Show (fun () -> isVisible()) {
    ///           Html.div () { "Hello" }
    ///       }
    ///   }
    ///
    /// With corresponding CSS:
    ///   .slide-fade-enter-active, .slide-fade-exit-active { transition: opacity 0.3s; }
    ///   .slide-fade-enter, .slide-fade-exit-to { opacity: 0; }
    let Transition (props: TransitionProps) : ElementBuilder =
        ElementBuilder(fun state ->
            let children = frag state.Children
            let jsProps = TransitionProps.toJsObj props
            emitJsExpr (transitionComponent, jsProps, children) "<$0 {...$1}>{$2}</$0>"
        )

    /// Transition with just a name (convenience function)
    let TransitionNamed (name: string) : ElementBuilder =
        Transition (TransitionProps.withName name)

    /// TransitionGroup component for multiple elements with enter/leave/move animations.
    /// Supports FLIP animations for moving elements.
    ///
    /// Usage:
    ///   TransitionGroup (TransitionGroupProps.withName "slide") {
    ///       For (fun () -> items()) (fun item _ ->
    ///           Html.li () { item.text }
    ///       )
    ///   }
    let TransitionGroup (props: TransitionGroupProps) : ElementBuilder =
        ElementBuilder(fun state ->
            let children = frag state.Children
            let jsProps = TransitionGroupProps.toJsObj props
            emitJsExpr (transitionGroupComponent, jsProps, children) "<$0 {...$1}>{$2}</$0>"
        )

    /// TransitionGroup with just a name (convenience function)
    let TransitionGroupNamed (name: string) : ElementBuilder =
        TransitionGroup (TransitionGroupProps.withName name)

// =============================================================================
// JavaScript Animation Helpers
// =============================================================================

[<AutoOpen>]
module TransitionHelpers =

    /// Create transition props with JavaScript Web Animations API
    let createAnimatedTransitionProps
        (enterKeyframes: obj array)
        (exitKeyframes: obj array)
        (duration: int)
        (easing: string)
        : TransitionProps =
        let opts = createObj [ "duration" ==> duration; "easing" ==> easing ]
        { TransitionProps.empty with
            onEnter = Some (fun el done' ->
                let animation: obj = emitJsExpr (el, enterKeyframes, opts) "$0.animate($1, $2)"
                emitJsExpr (animation, done') "$0.finished.then($1)"
            )
            onExit = Some (fun el done' ->
                let animation: obj = emitJsExpr (el, exitKeyframes, opts) "$0.animate($1, $2)"
                emitJsExpr (animation, done') "$0.finished.then($1)"
            ) }

    /// Common fade animation keyframes
    let fadeInKeyframes: obj array =
        [| createObj [ "opacity" ==> 0 ]; createObj [ "opacity" ==> 1 ] |]
    let fadeOutKeyframes: obj array =
        [| createObj [ "opacity" ==> 1 ]; createObj [ "opacity" ==> 0 ] |]

    /// Common slide animation keyframes
    let slideInFromLeftKeyframes: obj array =
        [| createObj [ "opacity" ==> 0; "transform" ==> "translateX(-20px)" ]
           createObj [ "opacity" ==> 1; "transform" ==> "translateX(0)" ] |]
    let slideOutToLeftKeyframes: obj array =
        [| createObj [ "opacity" ==> 1; "transform" ==> "translateX(0)" ]
           createObj [ "opacity" ==> 0; "transform" ==> "translateX(-20px)" ] |]

    let slideInFromRightKeyframes: obj array =
        [| createObj [ "opacity" ==> 0; "transform" ==> "translateX(20px)" ]
           createObj [ "opacity" ==> 1; "transform" ==> "translateX(0)" ] |]
    let slideOutToRightKeyframes: obj array =
        [| createObj [ "opacity" ==> 1; "transform" ==> "translateX(0)" ]
           createObj [ "opacity" ==> 0; "transform" ==> "translateX(20px)" ] |]

    /// Scale animation keyframes
    let scaleInKeyframes: obj array =
        [| createObj [ "opacity" ==> 0; "transform" ==> "scale(0.9)" ]
           createObj [ "opacity" ==> 1; "transform" ==> "scale(1)" ] |]
    let scaleOutKeyframes: obj array =
        [| createObj [ "opacity" ==> 1; "transform" ==> "scale(1)" ]
           createObj [ "opacity" ==> 0; "transform" ==> "scale(0.9)" ] |]

    /// Create fade transition props (JS animation)
    let fadeTransitionProps (duration: int) : TransitionProps =
        createAnimatedTransitionProps fadeInKeyframes fadeOutKeyframes duration "ease"

    /// Create slide-left transition props (JS animation)
    let slideLeftTransitionProps (duration: int) : TransitionProps =
        createAnimatedTransitionProps slideInFromLeftKeyframes slideOutToLeftKeyframes duration "ease"

    /// Create slide-right transition props (JS animation)
    let slideRightTransitionProps (duration: int) : TransitionProps =
        createAnimatedTransitionProps slideInFromRightKeyframes slideOutToRightKeyframes duration "ease"

    /// Create scale transition props (JS animation)
    let scaleTransitionProps (duration: int) : TransitionProps =
        createAnimatedTransitionProps scaleInKeyframes scaleOutKeyframes duration "ease"
