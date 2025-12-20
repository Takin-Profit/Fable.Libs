/// Tests for Solid.js TransitionGroup components
module TakinProfit.Solid.TransitionGroup.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.TransitionGroup
open TakinProfit.Vitest

// =============================================================================
// TransitionMode Tests
// =============================================================================

describe "TransitionMode" (fun () ->

    it "InOut compiles to inout" (fun () ->
        let mode = TransitionMode.InOut
        expect(mode).toBeDefined()
    )

    it "OutIn compiles to outin" (fun () ->
        let mode = TransitionMode.OutIn
        expect(mode).toBeDefined()
    )
)

// =============================================================================
// TransitionProps Tests
// =============================================================================

describe "TransitionProps" (fun () ->

    it "empty creates default props" (fun () ->
        let props = TransitionProps.empty
        expect(props.name).toBe None
        expect(props.appear).toBe None
        expect(props.mode).toBe None
    )

    it "withName creates props with name" (fun () ->
        let props = TransitionProps.withName "fade"
        expect(props.name).toBe (Some "fade")
    )

    it "fade preset has name fade" (fun () ->
        let props = TransitionProps.fade
        expect(props.name).toBe (Some "fade")
    )

    it "slide preset has name slide" (fun () ->
        let props = TransitionProps.slide
        expect(props.name).toBe (Some "slide")
    )

    it "withAppear enables appear" (fun () ->
        let props = TransitionProps.withName "fade" |> TransitionProps.withAppear
        expect(props.appear).toBe (Some true)
    )

    it "withModeInOut sets mode to inout" (fun () ->
        let props = TransitionProps.withName "fade" |> TransitionProps.withModeInOut
        expect(props.mode).toBe (Some "inout")
    )

    it "withModeOutIn sets mode to outin" (fun () ->
        let props = TransitionProps.withName "fade" |> TransitionProps.withModeOutIn
        expect(props.mode).toBe (Some "outin")
    )

    it "toJsObj converts to JavaScript object" (fun () ->
        let props = TransitionProps.withName "slide"
        let jsObj = TransitionProps.toJsObj props
        expect(jsObj?name).toBe "slide"
    )

    it "toJsObj includes appear when set" (fun () ->
        let props = { TransitionProps.empty with name = Some "fade"; appear = Some true }
        let jsObj = TransitionProps.toJsObj props
        expect(jsObj?appear).toBe true
    )
)

// =============================================================================
// TransitionGroupProps Tests
// =============================================================================

describe "TransitionGroupProps" (fun () ->

    it "empty creates default props" (fun () ->
        let props = TransitionGroupProps.empty
        expect(props.name).toBe None
        expect(props.moveClass).toBe None
    )

    it "withName creates props with name" (fun () ->
        let props = TransitionGroupProps.withName "list"
        expect(props.name).toBe (Some "list")
    )

    it "withAppear enables appear" (fun () ->
        let props = TransitionGroupProps.withName "list" |> TransitionGroupProps.withAppear
        expect(props.appear).toBe (Some true)
    )

    it "toJsObj converts to JavaScript object" (fun () ->
        let props = TransitionGroupProps.withName "slide"
        let jsObj = TransitionGroupProps.toJsObj props
        expect(jsObj?name).toBe "slide"
    )
)

// =============================================================================
// Transition Component Tests
// =============================================================================

describe "Transition" (fun () ->

    it "is defined" (fun () ->
        expect(Transition).toBeDefined()
    )

    it "TransitionNamed is defined" (fun () ->
        expect(TransitionNamed).toBeDefined()
    )
)

// =============================================================================
// TransitionGroup Component Tests
// =============================================================================

describe "TransitionGroup" (fun () ->

    it "is defined" (fun () ->
        expect(TransitionGroup).toBeDefined()
    )

    it "TransitionGroupNamed is defined" (fun () ->
        expect(TransitionGroupNamed).toBeDefined()
    )
)

// =============================================================================
// Animation Helpers Tests
// =============================================================================

describe "TransitionHelpers" (fun () ->

    it "fadeInKeyframes is defined" (fun () ->
        expect(fadeInKeyframes).toBeDefined()
    )

    it "fadeOutKeyframes is defined" (fun () ->
        expect(fadeOutKeyframes).toBeDefined()
    )

    it "slideInFromLeftKeyframes is defined" (fun () ->
        expect(slideInFromLeftKeyframes).toBeDefined()
    )

    it "slideOutToLeftKeyframes is defined" (fun () ->
        expect(slideOutToLeftKeyframes).toBeDefined()
    )

    it "slideInFromRightKeyframes is defined" (fun () ->
        expect(slideInFromRightKeyframes).toBeDefined()
    )

    it "slideOutToRightKeyframes is defined" (fun () ->
        expect(slideOutToRightKeyframes).toBeDefined()
    )

    it "scaleInKeyframes is defined" (fun () ->
        expect(scaleInKeyframes).toBeDefined()
    )

    it "scaleOutKeyframes is defined" (fun () ->
        expect(scaleOutKeyframes).toBeDefined()
    )

    it "createAnimatedTransitionProps is defined" (fun () ->
        expect(createAnimatedTransitionProps).toBeDefined()
    )

    it "fadeTransitionProps is defined" (fun () ->
        expect(fadeTransitionProps).toBeDefined()
    )

    it "slideLeftTransitionProps is defined" (fun () ->
        expect(slideLeftTransitionProps).toBeDefined()
    )

    it "slideRightTransitionProps is defined" (fun () ->
        expect(slideRightTransitionProps).toBeDefined()
    )

    it "scaleTransitionProps is defined" (fun () ->
        expect(scaleTransitionProps).toBeDefined()
    )

    it "fadeTransitionProps creates valid props" (fun () ->
        let props = fadeTransitionProps 300
        expect(props.onEnter.IsSome).toBe true
        expect(props.onExit.IsSome).toBe true
    )
)
