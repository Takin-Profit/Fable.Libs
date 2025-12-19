/// Tests for HTML element builders
/// These tests verify that HTML elements render correctly with proper attributes
module TakinProfit.Solid.Tests.HtmlTests

open Fable.Core.JsInterop
open TakinProfit.Solid
open TakinProfit.Vitest
open TakinProfit.Solid.Tests.TestUtils

// ============================================================================
// BASIC ELEMENT TESTS
// ============================================================================

describe "Html.div" (fun () ->

    it "renders a div element" (fun () ->
        testRender (Html.div () { "Content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "div"
        ))

    it "renders with text content" (fun () ->
        testRender (Html.div () { "Hello World" }) (fun el ->
            expect(el.textContent).toBe "Hello World"
        ))

    it "applies class prop" (fun () ->
        testRender (Html.div (class' = "container") { "Content" }) (fun el ->
            expect(hasClass "container" el).toBe true
        ))

    it "applies id prop" (fun () ->
        testRender (Html.div (id = "main") { "Content" }) (fun el ->
            expect(el.id).toBe "main"
        ))

    it "applies style prop" (fun () ->
        testRender (Html.div (style = "color: red") { "Styled" }) (fun el ->
            expect(hasAttribute "style" el).toBe true
        ))

    it "supports nested elements" (fun () ->
        testRender (
            Html.div () {
                Html.span () { "Child 1" }
                Html.span () { "Child 2" }
            }
        ) (fun el ->
            expect(childCount el).toBe 2
        ))
)

describe "Html.span" (fun () ->

    it "renders a span element" (fun () ->
        testRender (Html.span () { "Text" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "span"
        ))

    it "renders inline with text" (fun () ->
        testRender (Html.span () { "Inline text" }) (fun el ->
            expect(el.textContent).toBe "Inline text"
        ))
)

describe "Html.p" (fun () ->

    it "renders a p element" (fun () ->
        testRender (Html.p () { "Paragraph" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "p"
        ))
)

// ============================================================================
// HEADING TESTS
// ============================================================================

describe "Html headings" (fun () ->

    it "renders h1 element" (fun () ->
        testRender (Html.h1 () { "Heading 1" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "h1"
            expect(el.textContent).toBe "Heading 1"
        ))

    it "renders h2 element" (fun () ->
        testRender (Html.h2 () { "Heading 2" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "h2"
        ))

    it "renders h3 element" (fun () ->
        testRender (Html.h3 () { "Heading 3" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "h3"
        ))
)

// ============================================================================
// FORM ELEMENT TESTS
// ============================================================================

describe "Html.input" (fun () ->

    it "renders an input element" (fun () ->
        testRender (Html.input (type' = "text") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "input"
        ))

    it "applies type attribute" (fun () ->
        testRender (Html.input (type' = "email") { () }) (fun el ->
            expect(getAttribute "type" el).toBe "email"
        ))

    it "applies placeholder attribute" (fun () ->
        testRender (Html.input (type' = "text", placeholder = "Enter name") { () }) (fun el ->
            expect(getAttribute "placeholder" el).toBe "Enter name"
        ))

    it "applies id and name attributes" (fun () ->
        testRender (Html.input (type' = "text", id = "email", name = "email") { () }) (fun el ->
            expect(el.id).toBe "email"
            expect(getAttribute "name" el).toBe "email"
        ))

    it "applies disabled attribute" (fun () ->
        testRender (Html.input (type' = "text", disabled = true) { () }) (fun el ->
            expect(hasAttribute "disabled" el).toBe true
        ))

    it "applies readonly attribute" (fun () ->
        testRender (Html.input (type' = "text", readonly = true) { () }) (fun el ->
            expect(hasAttribute "readonly" el).toBe true
        ))
)

describe "Html.button" (fun () ->

    it "renders a button element" (fun () ->
        testRender (Html.button () { "Click" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "button"
        ))

    it "renders with text content" (fun () ->
        testRender (Html.button () { "Submit" }) (fun el ->
            expect(el.textContent).toBe "Submit"
        ))

    it "applies type attribute" (fun () ->
        testRender (Html.button (type' = "submit") { "Submit" }) (fun el ->
            expect(getAttribute "type" el).toBe "submit"
        ))

    it "applies disabled attribute" (fun () ->
        testRender (Html.button (disabled = true) { "Disabled" }) (fun el ->
            expect(hasAttribute "disabled" el).toBe true
        ))
)

describe "Html.form" (fun () ->

    it "renders a form element" (fun () ->
        testRender (Html.form () { Html.input (type' = "text") { () } }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "form"
        ))

    it "applies action attribute" (fun () ->
        testRender (Html.form (action = "/submit") { Html.input (type' = "text") { () } }) (fun el ->
            expect(getAttribute "action" el).toBe "/submit"
        ))

    it "applies method attribute" (fun () ->
        testRender (Html.form (method = "post") { Html.input (type' = "text") { () } }) (fun el ->
            expect(getAttribute "method" el).toBe "post"
        ))
)

describe "Html.label" (fun () ->

    it "renders a label element" (fun () ->
        testRender (Html.label () { "Username" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "label"
        ))

    it "applies htmlFor attribute" (fun () ->
        testRender (Html.label (htmlFor = "username") { "Username" }) (fun el ->
            expect(getAttribute "for" el).toBe "username"
        ))
)

describe "Html.textarea" (fun () ->

    it "renders a textarea element" (fun () ->
        testRender (Html.textarea () { "Default text" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "textarea"
        ))

    it "applies rows and cols attributes" (fun () ->
        testRender (Html.textarea (rows = 5, cols = 40) { "" }) (fun el ->
            expect(getAttribute "rows" el).toBe "5"
            expect(getAttribute "cols" el).toBe "40"
        ))
)

describe "Html.select" (fun () ->

    it "renders a select element" (fun () ->
        testRender (
            Html.select () {
                Html.option () { "Option 1" }
                Html.option () { "Option 2" }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "select"
        ))

    it "renders options" (fun () ->
        testRender (
            Html.select () {
                Html.option (value = "1") { "One" }
                Html.option (value = "2") { "Two" }
            }
        ) (fun el ->
            let options = querySelectorAll "option" el
            expect(options.length).toBe 2
        ))
)

// ============================================================================
// LINK AND ANCHOR TESTS
// ============================================================================

describe "Html.a" (fun () ->

    it "renders an anchor element" (fun () ->
        testRender (Html.a (href = "https://example.com") { "Link" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "a"
        ))

    it "applies href attribute" (fun () ->
        testRender (Html.a (href = "https://solidjs.com") { "Solid" }) (fun el ->
            expect(getAttribute "href" el).toBe "https://solidjs.com"
        ))

    it "applies target attribute" (fun () ->
        testRender (Html.a (href = "/page", target = "_blank") { "Open" }) (fun el ->
            expect(getAttribute "target" el).toBe "_blank"
        ))

    it "applies rel attribute" (fun () ->
        testRender (Html.a (href = "/", rel = "noopener") { "Home" }) (fun el ->
            expect(getAttribute "rel" el).toBe "noopener"
        ))
)

// ============================================================================
// LIST TESTS
// ============================================================================

describe "Html lists" (fun () ->

    it "renders ul element" (fun () ->
        testRender (Html.ul () { Html.li () { "Item" } }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ul"
        ))

    it "renders ol element" (fun () ->
        testRender (Html.ol () { Html.li () { "Item" } }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "ol"
        ))

    it "renders li elements within list" (fun () ->
        testRender (
            Html.ul () {
                Html.li () { "First" }
                Html.li () { "Second" }
                Html.li () { "Third" }
            }
        ) (fun el ->
            let items = querySelectorAll "li" el
            expect(items.length).toBe 3
        ))
)

// ============================================================================
// TABLE TESTS
// ============================================================================

describe "Html tables" (fun () ->

    it "renders table element" (fun () ->
        testRender (
            Html.table () {
                Html.tr () { Html.td () { "Cell" } }
            }
        ) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "table"
        ))

    it "renders table with header and body" (fun () ->
        testRender (
            Html.table () {
                Html.thead () {
                    Html.tr () { Html.th () { "Name" }; Html.th () { "Age" } }
                }
                Html.tbody () {
                    Html.tr () { Html.td () { "John" }; Html.td () { "30" } }
                }
            }
        ) (fun el ->
            let theadEl = querySelector "thead" el
            let tbodyEl = querySelector "tbody" el
            expect(theadEl).toBeDefined ()
            expect(tbodyEl).toBeDefined ()
        ))
)

// ============================================================================
// SEMANTIC ELEMENT TESTS
// ============================================================================

describe "Html semantic elements" (fun () ->

    it "renders header element" (fun () ->
        testRender (Html.header () { "Header content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "header"
        ))

    it "renders footer element" (fun () ->
        testRender (Html.footer () { "Footer content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "footer"
        ))

    it "renders nav element" (fun () ->
        testRender (Html.nav () { "Navigation" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "nav"
        ))

    it "renders main element" (fun () ->
        testRender (Html.main () { "Main content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "main"
        ))

    it "renders section element" (fun () ->
        testRender (Html.section () { "Section content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "section"
        ))

    it "renders article element" (fun () ->
        testRender (Html.article () { "Article content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "article"
        ))

    it "renders aside element" (fun () ->
        testRender (Html.aside () { "Sidebar content" }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "aside"
        ))
)

// ============================================================================
// MEDIA ELEMENT TESTS
// ============================================================================

describe "Html.img" (fun () ->

    it "renders an img element" (fun () ->
        testRender (Html.img (src = "/image.png", alt = "Image") { () }) (fun el ->
            expect(el.tagName.ToLowerInvariant()).toBe "img"
        ))

    it "applies src attribute" (fun () ->
        testRender (Html.img (src = "/photo.jpg", alt = "Photo") { () }) (fun el ->
            expect(getAttribute "src" el).toBe "/photo.jpg"
        ))

    it "applies alt attribute" (fun () ->
        testRender (Html.img (src = "/x.png", alt = "Description") { () }) (fun el ->
            expect(getAttribute "alt" el).toBe "Description"
        ))
)

// ============================================================================
// CUSTOM OPERATION TESTS
// ============================================================================

describe "Html elements with custom operations" (fun () ->

    it "attr' adds data attribute" (fun () ->
        testRender (
            Html.div () {
                attr' "data-testid" "my-div"
                "Content"
            }
        ) (fun el ->
            expect(getAttribute "data-testid" el).toBe "my-div"
        ))

    it "classList' adds conditional classes" (fun () ->
        testRender (
            Html.div () {
                classList' {| active = true; hidden = false |}
                "Content"
            }
        ) (fun el ->
            expect(hasClass "active" el).toBe true
            expect(hasClass "hidden" el).toBe false
        ))

    it "bool' adds boolean attribute when true" (fun () ->
        testRender (
            Html.input (type' = "checkbox") {
                bool' "checked" true
            }
        ) (fun el ->
            expect(hasAttribute "checked" el).toBe true
        ))

    it "bool' omits boolean attribute when false" (fun () ->
        testRender (
            Html.div () {
                bool' "hidden" false
                "Visible"
            }
        ) (fun el ->
            expect(hasAttribute "hidden" el).toBe false
        ))
)

// ============================================================================
// VOID ELEMENT TESTS (self-closing)
// ============================================================================

describe "Html void elements" (fun () ->

    it "renders br element" (fun () ->
        testRender (Html.div () { "Line 1"; Html.br () { () }; "Line 2" }) (fun el ->
            let brEl = querySelector "br" el
            expect(brEl).toBeDefined ()
        ))

    it "renders hr element" (fun () ->
        testRender (Html.div () { Html.hr () { () } }) (fun el ->
            let hrEl = querySelector "hr" el
            expect(hrEl).toBeDefined ()
        ))
)
