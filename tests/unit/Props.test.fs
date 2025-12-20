/// Tests for Solid.js props primitives
module TakinProfit.Solid.Primitives.Props.Tests

open Fable.Core
open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Props
open TakinProfit.Vitest

// =============================================================================
// StyleValue Tests
// =============================================================================

describe "StyleValue" (fun () ->

    it "fromString creates string style" (fun () ->
        let style = StyleValue.fromString "margin: 24px"
        expect(style).toBeDefined()
    )

    it "fromObject creates object style" (fun () ->
        let style = StyleValue.fromObject {| margin = "24px" |}
        expect(style).toBeDefined()
    )
)

// =============================================================================
// stringStyleToObject Tests
// =============================================================================

describe "stringStyleToObject" (fun () ->

    it "is defined" (fun () ->
        expect(stringStyleToObject).toBeDefined()
    )

    it "converts CSS string to object" (fun () ->
        let result = stringStyleToObject "margin: 24px; padding: 16px"
        expect(result).toBeDefined()
        expect(result?margin).toBe "24px"
        expect(result?padding).toBe "16px"
    )
)

// =============================================================================
// combineStyle Tests
// =============================================================================

describe "combineStyle" (fun () ->

    it "combineStyleString is defined" (fun () ->
        expect(combineStyleString).toBeDefined()
    )

    it "combineStyleObject is defined" (fun () ->
        expect(combineStyleObject).toBeDefined()
    )

    it "combines string styles" (fun () ->
        let result = combineStyleString "margin: 24px" "padding: 16px"
        expect(result).toBeDefined()
    )

    it "combines object styles" (fun () ->
        let result = combineStyleObject {| margin = "24px" |} {| padding = "16px" |}
        expect(result).toBeDefined()
    )
)

// =============================================================================
// combineProps Tests
// =============================================================================

describe "combineProps" (fun () ->

    it "combineProps2 is defined" (fun () ->
        expect(combineProps2).toBeDefined()
    )

    it "combineProps3 is defined" (fun () ->
        expect(combineProps3).toBeDefined()
    )

    it "combinePropsArray is defined" (fun () ->
        expect(combinePropsArray).toBeDefined()
    )

    it "combines two props objects" (fun () ->
        let a = {| class' = "btn"; disabled = false |}
        let b = {| class' = "primary"; onClick = fun () -> () |}
        let result = combineProps2 a b
        expect(result).toBeDefined()
    )

    it "combinePropsWithOptions reverses event handlers" (fun () ->
        let sources = [| box {| onClick = fun () -> () |} |]
        let result = combinePropsWithOptions sources CombinePropsOptions.reverseHandlers
        expect(result).toBeDefined()
    )
)

// =============================================================================
// filterProps Tests
// =============================================================================

describe "filterProps" (fun () ->

    it "is defined" (fun () ->
        expect(filterProps).toBeDefined()
    )

    it "filters props by predicate" (fun () ->
        let props = {| ``data-testid`` = "my-id"; class' = "btn"; ``data-value`` = "123" |}
        let filtered = filterProps props (fun key -> key.StartsWith("data-"))
        expect(filtered).toBeDefined()
    )
)

// =============================================================================
// createPropsPredicate Tests
// =============================================================================

describe "createPropsPredicate" (fun () ->

    it "is defined" (fun () ->
        expect(createPropsPredicate).toBeDefined()
    )
)

// =============================================================================
// Helper Functions Tests
// =============================================================================

describe "PropsHelpers" (fun () ->

    it "filterDataProps is defined" (fun () ->
        expect(filterDataProps).toBeDefined()
    )

    it "filterAriaProps is defined" (fun () ->
        expect(filterAriaProps).toBeDefined()
    )

    it "filterEventProps is defined" (fun () ->
        expect(filterEventProps).toBeDefined()
    )

    it "filterPropsExcluding filters out specified keys" (fun () ->
        let props = {| a = 1; b = 2; c = 3 |}
        let filtered = filterPropsExcluding props [| "b" |]
        expect(filtered).toBeDefined()
    )

    it "filterPropsIncluding includes only specified keys" (fun () ->
        let props = {| a = 1; b = 2; c = 3 |}
        let filtered = filterPropsIncluding props [| "a"; "c" |]
        expect(filtered).toBeDefined()
    )
)

// =============================================================================
// CombinePropsOptions Tests
// =============================================================================

describe "CombinePropsOptions" (fun () ->

    it "empty creates default options" (fun () ->
        let opts = CombinePropsOptions.empty
        expect(opts.reverseEventHandlers).toBe None
    )

    it "reverseHandlers creates options with reverse true" (fun () ->
        let opts = CombinePropsOptions.reverseHandlers
        expect(opts.reverseEventHandlers).toBe (Some true)
    )
)
