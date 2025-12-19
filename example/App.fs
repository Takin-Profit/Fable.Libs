module App

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open Browser.Types
open TakinProfit.Solid
open TakinProfit.Solid.Ionic

// ============================================================================
// SAMPLE DATA TYPES
// ============================================================================

type TodoItem = { Id: int; Text: string; Done: bool }
type User = { Id: int; Name: string; Email: string }

// ============================================================================
// NAVIGATION STATE
// ============================================================================

type Page =
    | Home
    | HtmlElements
    | SolidApi
    | Forms
    | Modals
    | DataDisplay

// ============================================================================
// HOME PAGE - Overview and navigation
// ============================================================================

[<JSX.Component>]
let HomePage (navigate: Page -> unit) =
    Ion.content (class' = "ion-padding") {
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Welcome to Ionic + Fable + Solid" }
                Ion.cardSubtitle () { "F# bindings for building cross-platform apps" }
            }
            Ion.cardContent () {
                Html.p () { 
                    "This example app demonstrates how to use TakinProfit.Solid and TakinProfit.Solid.Ionic to build reactive applications with F#."
                }
            }
        }

        Ion.list () {
            Ion.listHeader () { 
                Ion.label () { "Examples" }
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate HtmlElements) {
                Ionicon.codeSlash (slot = "start", color = IonColor.Primary)
                Ion.label () { 
                    Html.h3 () { "Raw HTML Elements" }
                    Html.p () { "Forms, tables, semantic HTML" }
                }
                Ionicon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate SolidApi) {
                Ionicon.flash (slot = "start", color = IonColor.Warning)
                Ion.label () {
                    Html.h3 () { "Solid.js API" }
                    Html.p () { "Signals, effects, memos, For, Show, Switch" }
                }
                Ionicon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate Forms) {
                Ionicon.clipboard (slot = "start", color = IonColor.Success)
                Ion.label () {
                    Html.h3 () { "Form Handling" }
                    Html.p () { "Validation, two-way binding" }
                }
                Ionicon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate Modals) {
                Ionicon.layersOutline (slot = "start", color = IonColor.Tertiary)
                Ion.label () {
                    Html.h3 () { "Modals & Overlays" }
                    Html.p () { "Modal, popover, action sheet, toast" }
                }
                Ionicon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate DataDisplay) {
                Ionicon.gridOutline (slot = "start", color = IonColor.Secondary)
                Ion.label () {
                    Html.h3 () { "Data Display" }
                    Html.p () { "Lists, cards, search filtering" }
                }
                Ionicon.chevronForward (slot = "end")
            }
        }
    }

// ============================================================================
// HTML ELEMENTS PAGE - Raw HTML with no Ionic
// ============================================================================

[<JSX.Component>]
let HtmlElementsPage () =
    let formData, setFormData = Solid.createSignal {| name = ""; email = "" |}
    let tableData = [|
        {| id = 1; product = "Laptop"; price = 999.99; inStock = true |}
        {| id = 2; product = "Mouse"; price = 29.99; inStock = true |}
        {| id = 3; product = "Keyboard"; price = 79.99; inStock = false |}
        {| id = 4; product = "Monitor"; price = 349.99; inStock = true |}
    |]
    
    Ion.content (class' = "ion-padding") {
        // Semantic HTML Section
        Html.article () {
            Html.header () {
                Html.h2 () { "Semantic HTML Elements" }
                Html.p () { "Using proper semantic elements for accessibility and SEO." }
            }
            
            Html.section () {
                Html.h3 () { "Text Formatting" }
                Html.p () {
                    "This is a paragraph with "
                    Html.strong () { "bold text" }
                    ", "
                    Html.em () { "italic text" }
                    ", and "
                    Html.code () { "inline code" }
                    "."
                }
                
                Html.blockquote () {
                    Html.p () { "This is a blockquote. Perfect for highlighting important quotes or testimonials." }
                    Html.footer () { "- A Famous Person" }
                }
            }
            
            Html.section () {
                Html.h3 () { "Lists" }
                Html.div (style = "display: flex; gap: 2rem; flex-wrap: wrap;") {
                    Html.div () {
                        Html.h4 () { "Unordered List" }
                        Html.ul () {
                            Html.li () { "First item" }
                            Html.li () { "Second item" }
                            Html.li () { 
                                "Nested list:"
                                Html.ul () {
                                    Html.li () { "Nested item 1" }
                                    Html.li () { "Nested item 2" }
                                }
                            }
                        }
                    }
                    Html.div () {
                        Html.h4 () { "Ordered List" }
                        Html.ol () {
                            Html.li () { "Step one" }
                            Html.li () { "Step two" }
                            Html.li () { "Step three" }
                        }
                    }
                    Html.div () {
                        Html.h4 () { "Definition List" }
                        Html.dl () {
                            Html.dt () { "F#" }
                            Html.dd () { "A functional-first programming language" }
                            Html.dt () { "Fable" }
                            Html.dd () { "F# to JavaScript compiler" }
                        }
                    }
                }
            }
        }
        
        // Table Section
        Html.section () {
            Html.h3 () { "HTML Table" }
            Html.table (style = "width: 100%; border-collapse: collapse;") {
                Html.thead () {
                    Html.tr () {
                        Html.th (style = "border: 1px solid #ddd; padding: 8px; text-align: left;") { "ID" }
                        Html.th (style = "border: 1px solid #ddd; padding: 8px; text-align: left;") { "Product" }
                        Html.th (style = "border: 1px solid #ddd; padding: 8px; text-align: right;") { "Price" }
                        Html.th (style = "border: 1px solid #ddd; padding: 8px; text-align: center;") { "In Stock" }
                    }
                }
                Html.tbody () {
                    Solid.For(
                        (fun () -> tableData),
                        (fun item _ ->
                            Html.tr () {
                                Html.td (style = "border: 1px solid #ddd; padding: 8px;") { string item.id }
                                Html.td (style = "border: 1px solid #ddd; padding: 8px;") { item.product }
                                Html.td (style = "border: 1px solid #ddd; padding: 8px; text-align: right;") { $"${item.price}" }
                                Html.td (style = "border: 1px solid #ddd; padding: 8px; text-align: center;") { 
                                    if item.inStock then "Yes" else "No"
                                }
                            }
                        )
                    )
                }
                Html.tfoot () {
                    Html.tr () {
                        Html.td (style = "border: 1px solid #ddd; padding: 8px;") { () }
                        Html.td (style = "border: 1px solid #ddd; padding: 8px; font-weight: bold;") { "Total" }
                        Html.td (style = "border: 1px solid #ddd; padding: 8px; text-align: right; font-weight: bold;") { 
                            $"${tableData |> Array.sumBy (fun x -> x.price)}"
                        }
                        Html.td (style = "border: 1px solid #ddd; padding: 8px;") { () }
                    }
                }
            }
        }
        
        // Raw HTML Form (non-Ionic)
        Html.section () {
            Html.h3 () { "Raw HTML Form" }
            Html.form (onSubmit = fun e -> e.preventDefault()) {
                Html.fieldset () {
                    Html.legend () { "Contact Information" }
                    
                    Html.div (style = "margin-bottom: 1rem;") {
                        Html.label (htmlFor = "name") { "Name: " }
                        Html.input (
                            type' = "text",
                            id = "name",
                            placeholder = "Enter your name",
                            onInput = fun e -> 
                                let target = e.target :?> HTMLInputElement
                                setFormData {| formData() with name = target.value |}
                        ) { () }
                    }
                    
                    Html.div (style = "margin-bottom: 1rem;") {
                        Html.label (htmlFor = "email") { "Email: " }
                        Html.input (
                            type' = "email",
                            id = "email",
                            placeholder = "Enter your email",
                            onInput = fun e ->
                                let target = e.target :?> HTMLInputElement
                                setFormData {| formData() with email = target.value |}
                        ) { () }
                    }
                    
                    Html.div (style = "margin-bottom: 1rem;") {
                        Html.label (htmlFor = "message") { "Message: " }
                        Html.br () { () }
                        Html.textarea (id = "message", rows = 4, cols = 50, placeholder = "Enter your message") { () }
                    }
                    
                    Html.button (type' = "submit") { "Submit" }
                }
            }
            
            Html.div (style = "margin-top: 1rem; padding: 1rem; background: #f0f0f0; border-radius: 4px;") {
                Html.h4 () { "Form State (reactive):" }
                Html.pre () {
                    Html.code () {
                        $"Name: {formData().name}\nEmail: {formData().email}"
                    }
                }
            }
        }
        
        // Media Elements
        Html.section () {
            Html.h3 () { "Media Elements" }
            Html.figure () {
                Html.img (
                    src = "https://via.placeholder.com/300x150",
                    alt = "Placeholder image",
                    style = "border-radius: 8px;"
                ) { () }
                Html.figcaption () { "A placeholder image demonstrating the figure element" }
            }
        }
    }

// ============================================================================
// SOLID API PAGE - Advanced Solid.js features
// ============================================================================

[<JSX.Component>]
let SolidApiPage () =
    // createSignal - basic reactivity
    let count, setCount = Solid.createSignal 0
    
    // createMemo - derived/computed values
    let doubled = Solid.createMemo (fun () -> count() * 2)
    let squared = Solid.createMemo (fun () -> count() * count())
    let isEven = Solid.createMemo (fun () -> count() % 2 = 0)
    
    // Effect tracking demo
    let effectLog, setEffectLog = Solid.createSignal [| "Effect initialized" |]
    
    // createEffect - side effects
    Solid.createEffect (fun () ->
        let currentCount = count()
        let newLog = Array.append (effectLog()) [| $"Count changed to: {currentCount}" |]
        // Keep only last 5 entries
        let trimmedLog = 
            if newLog.Length > 5 then Array.skip (newLog.Length - 5) newLog 
            else newLog
        setEffectLog trimmedLog
    )
    
    // Array signal for For demo
    let items, setItems = Solid.createSignal [|
        { Id = 1; Text = "Learn Solid.js"; Done = true }
        { Id = 2; Text = "Build with F#"; Done = false }
        { Id = 3; Text = "Deploy app"; Done = false }
    |]
    
    // Batch updates demo
    let batchCount, setBatchCount = Solid.createSignal 0
    let batchValue, setBatchValue = Solid.createSignal "initial"
    
    Ion.content (class' = "ion-padding") {
        // createSignal demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "createSignal" }
                Ion.cardSubtitle () { "Basic reactive state" }
            }
            Ion.cardContent () {
                Ion.item () {
                    Ion.label () { $"Count: {count()}" }
                }
                Ion.buttons () {
                    Ion.button (color = IonColor.Primary, onClick = fun _ -> setCount (count() + 1)) {
                        Ionicon.add ()
                    }
                    Ion.button (color = IonColor.Danger, onClick = fun _ -> setCount (count() - 1)) {
                        Ionicon.remove ()
                    }
                    Ion.button (color = IonColor.Medium, onClick = fun _ -> setCount 0) {
                        Ionicon.refreshOutline ()
                        " Reset"
                    }
                }
            }
        }
        
        // createMemo demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "createMemo" }
                Ion.cardSubtitle () { "Derived/computed values that auto-track dependencies" }
            }
            Ion.cardContent () {
                Ion.list () {
                    Ion.item () {
                        Ion.label () { "Original" }
                        Ion.note (slot = "end") { $"{count()}" }
                    }
                    Ion.item () {
                        Ion.label () { "Doubled" }
                        Ion.note (slot = "end") { $"{doubled()}" }
                    }
                    Ion.item () {
                        Ion.label () { "Squared" }
                        Ion.note (slot = "end") { $"{squared()}" }
                    }
                    Ion.item () {
                        Ion.label () { "Is Even?" }
                        Ion.note (slot = "end", color = if isEven() then IonColor.Success else IonColor.Danger) { 
                            if isEven() then "Yes" else "No"
                        }
                    }
                }
            }
        }
        
        // createEffect demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "createEffect" }
                Ion.cardSubtitle () { "Side effects that run when dependencies change" }
            }
            Ion.cardContent () {
                Html.pre (style = "background: #f5f5f5; padding: 1rem; border-radius: 8px; font-size: 0.85rem;") {
                    Solid.For(
                        effectLog,
                        (fun logEntry _ -> 
                            Html.div () { logEntry }
                        )
                    )
                }
                Ion.note () { "The effect above logs every time count changes" }
            }
        }
        
        // Solid.For demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Solid.For" }
                Ion.cardSubtitle () { "Iterate over reactive arrays with automatic keying" }
            }
            Ion.cardContent () {
                Ion.buttons () {
                    Ion.button (
                        color = IonColor.Success,
                        onClick = fun _ ->
                            let newId = (items() |> Array.length) + 1
                            setItems (Array.append (items()) [| { Id = newId; Text = $"New task {newId}"; Done = false } |])
                    ) {
                        Ionicon.addCircle ()
                        " Add"
                    }
                    Ion.button (
                        color = IonColor.Danger,
                        onClick = fun _ ->
                            let current = items()
                            if current.Length > 0 then
                                setItems (Array.take (current.Length - 1) current)
                    ) {
                        Ionicon.removeCircle ()
                        " Remove"
                    }
                }
                
                Ion.list () {
                    Solid.For(
                        items,
                        (fun item getIndex ->
                            Ion.item () {
                                Ion.checkbox (
                                    slot = "start",
                                    isChecked = item.Done,
                                    onIonChange = fun _ ->
                                        let updated = items() |> Array.mapi (fun i t -> 
                                            if i = getIndex() then { t with Done = not t.Done } else t
                                        )
                                        setItems updated
                                ) { () }
                                Ion.label () { item.Text }
                                Ion.note (slot = "end") { $"#{getIndex()}" }
                            }
                        ),
                        fallback = Ion.item () { Ion.label (color = IonColor.Medium) { "No items yet" } }
                    )
                }
            }
        }
        
        // batch demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "batch" }
                Ion.cardSubtitle () { "Batch multiple updates into a single re-render" }
            }
            Ion.cardContent () {
                Ion.item () {
                    Ion.label () { $"Batch Count: {batchCount()}" }
                    Ion.note (slot = "end") { batchValue() }
                }
                Ion.button (
                    color = IonColor.Primary,
                    onClick = fun _ ->
                        // Without batch, each setter would trigger a re-render
                        Solid.batch (fun () ->
                            setBatchCount (batchCount() + 1)
                            setBatchValue $"Updated at count {batchCount() + 1}"
                        )
                ) {
                    "Batch Update"
                }
                Ion.note () { "Both values update in a single render cycle" }
            }
        }
        
        // Show/Switch demo
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Solid.Show & Solid.Switch" }
                Ion.cardSubtitle () { "Conditional rendering" }
            }
            Ion.cardContent () {
                Solid.Show(
                    ``when`` = isEven,
                    fallback = Ion.chip (color = IonColor.Danger) {
                        Ionicon.closeCircle ()
                        Ion.label () { "Odd number" }
                    }
                ) {
                    Ion.chip (color = IonColor.Success) {
                        Ionicon.checkmarkCircle ()
                        Ion.label () { "Even number" }
                    }
                }
                
                Solid.Switch() {
                    Solid.Match(``when`` = (fun () -> count() < 0)) {
                        Ion.item (color = IonColor.Danger) {
                            Ion.label () { "Negative range" }
                        }
                    }
                    Solid.Match(``when`` = (fun () -> count() = 0)) {
                        Ion.item (color = IonColor.Medium) {
                            Ion.label () { "Zero - the origin" }
                        }
                    }
                    Solid.Match(``when`` = (fun () -> count() > 0 && count() <= 10)) {
                        Ion.item (color = IonColor.Success) {
                            Ion.label () { "Small positive (1-10)" }
                        }
                    }
                    Solid.Match(``when`` = (fun () -> count() > 10)) {
                        Ion.item (color = IonColor.Warning) {
                            Ion.label () { "Large positive (>10)" }
                        }
                    }
                }
            }
        }
    }

// ============================================================================
// FORMS PAGE - Ionic form components with validation
// ============================================================================

[<JSX.Component>]
let FormsPage () =
    // Form state
    let name, setName = Solid.createSignal ""
    let email, setEmail = Solid.createSignal ""
    let password, setPassword = Solid.createSignal ""
    let favoriteColor, setFavoriteColor = Solid.createSignal "primary"
    let newsletter, setNewsletter = Solid.createSignal false
    let rating, setRating = Solid.createSignal 50.0
    
    // Validation memos
    let nameValid = Solid.createMemo (fun () -> name().Length >= 2)
    let emailValid = Solid.createMemo (fun () -> 
        let e = email()
        e.Contains("@") && e.Contains(".")
    )
    let passwordValid = Solid.createMemo (fun () -> password().Length >= 8)
    let formValid = Solid.createMemo (fun () -> nameValid() && emailValid() && passwordValid())
    
    Ion.content (class' = "ion-padding") {
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Registration Form" }
                Ion.cardSubtitle () { "With real-time validation" }
            }
            Ion.cardContent () {
                Ion.list () {
                    // Name input
                    Ion.item () {
                        Ion.input (
                            label = "Name",
                            labelPlacement = LabelPlacement.Floating,
                            placeholder = "Enter your name",
                            value = name(),
                            onIonInput = fun e -> setName (e.detail?value |> Option.ofObj |> Option.defaultValue "")
                        ) { () }
                    }
                    Solid.Show(``when`` = (fun () -> name().Length > 0)) {
                        Ion.note (color = if nameValid() then IonColor.Success else IonColor.Danger) {
                            if nameValid() then "Name is valid" else "Name must be at least 2 characters"
                        }
                    }
                    
                    // Email input
                    Ion.item () {
                        Ion.input (
                            type' = TextFieldType.Email,
                            label = "Email",
                            labelPlacement = LabelPlacement.Floating,
                            placeholder = "Enter your email",
                            value = email(),
                            onIonInput = fun e -> setEmail (e.detail?value |> Option.ofObj |> Option.defaultValue "")
                        ) { () }
                    }
                    Solid.Show(``when`` = (fun () -> email().Length > 0)) {
                        Ion.note (color = if emailValid() then IonColor.Success else IonColor.Danger) {
                            if emailValid() then "Email is valid" else "Please enter a valid email"
                        }
                    }
                    
                    // Password input
                    Ion.item () {
                        Ion.input (
                            type' = TextFieldType.Password,
                            label = "Password",
                            labelPlacement = LabelPlacement.Floating,
                            placeholder = "Minimum 8 characters",
                            value = password(),
                            onIonInput = fun e -> setPassword (e.detail?value |> Option.ofObj |> Option.defaultValue "")
                        ) { () }
                    }
                    Solid.Show(``when`` = (fun () -> password().Length > 0)) {
                        Ion.note (color = if passwordValid() then IonColor.Success else IonColor.Danger) {
                            if passwordValid() then "Password is valid" else "Password must be at least 8 characters"
                        }
                    }
                    
                    // Rating range
                    Ion.item () {
                        Ion.range (
                            label = $"Rating: {(int (rating()))}%%",
                            min = 0.0,
                            max = 100.0,
                            step = 1.0,
                            value = rating(),
                            onIonChange = fun e -> 
                                let v: float = e.detail?value
                                setRating v
                        ) { () }
                    }
                    
                    // Color select
                    Ion.item () {
                        Ion.select (
                            label = "Favorite Color",
                            value = favoriteColor(),
                            onIonChange = fun e -> setFavoriteColor (e.detail?value |> string)
                        ) {
                            Ion.selectOption (value = "primary") { "Blue" }
                            Ion.selectOption (value = "success") { "Green" }
                            Ion.selectOption (value = "warning") { "Yellow" }
                            Ion.selectOption (value = "danger") { "Red" }
                            Ion.selectOption (value = "tertiary") { "Purple" }
                        }
                    }
                    
                    // Newsletter toggle
                    Ion.item () {
                        Ion.toggle (
                            isChecked = newsletter(),
                            onIonChange = fun _ -> setNewsletter (not (newsletter()))
                        ) {
                            Ion.label () { "Subscribe to newsletter" }
                        }
                    }
                }
                
                Ion.button (
                    expand = ButtonExpand.Block,
                    color = (if formValid() then IonColor.Success else IonColor.Medium),
                    disabled = not (formValid()),
                    onClick = fun _ -> console.log($"Form submitted: {name()}, {email()}")
                ) {
                    Ionicon.send ()
                    " Submit"
                }
            }
        }
        
        // Form state display
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Form State" }
            }
            Ion.cardContent () {
                Html.pre (style = "background: #f5f5f5; padding: 1rem; border-radius: 8px;") {
                    Html.code () {
                        $"""{{
  name: "{name()}" ({if nameValid() then "valid" else "invalid"})
  email: "{email()}" ({if emailValid() then "valid" else "invalid"})
  password: "{"*" |> String.replicate (password().Length)}" ({if passwordValid() then "valid" else "invalid"})
  favoriteColor: "{favoriteColor()}"
  newsletter: {newsletter()}
  rating: {(int (rating()))}%%
  formValid: {formValid()}
}}"""
                    }
                }
            }
        }
    }

// ============================================================================
// MODALS PAGE - Overlays, modals, action sheets
// ============================================================================

[<JSX.Component>]
let ModalsPage () =
    let showModal, setShowModal = Solid.createSignal false
    let showActionSheet, setShowActionSheet = Solid.createSignal false
    let showAlert, setShowAlert = Solid.createSignal false
    let showToast, setShowToast = Solid.createSignal false
    let showLoading, setShowLoading = Solid.createSignal false
    let toastMessage, setToastMessage = Solid.createSignal "Hello from toast!"
    
    Ion.content (class' = "ion-padding") {
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Overlay Components" }
                Ion.cardSubtitle () { "Modals, action sheets, alerts, toasts" }
            }
            Ion.cardContent () {
                Ion.list () {
                    Ion.item (button = true, onClick = fun _ -> setShowModal true) {
                        Ionicon.albumsOutline (slot = "start", color = IonColor.Primary)
                        Ion.label () { "Open Modal" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> setShowActionSheet true) {
                        Ionicon.listOutline (slot = "start", color = IonColor.Secondary)
                        Ion.label () { "Open Action Sheet" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> setShowAlert true) {
                        Ionicon.alertCircleOutline (slot = "start", color = IonColor.Warning)
                        Ion.label () { "Show Alert" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> 
                        setToastMessage "Operation completed successfully!"
                        setShowToast true
                    ) {
                        Ionicon.chatbubbleOutline (slot = "start", color = IonColor.Success)
                        Ion.label () { "Show Toast" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> 
                        setShowLoading true
                        // Auto-hide after 2 seconds
                        window.setTimeout((fun () -> setShowLoading false), 2000) |> ignore
                    ) {
                        Ionicon.hourglassOutline (slot = "start", color = IonColor.Tertiary)
                        Ion.label () { "Show Loading (2s)" }
                    }
                }
            }
        }
        
        // Modal
        Ion.modal (isOpen = showModal(), onDidDismiss = fun _ -> setShowModal false) {
            Ion.header () {
                Ion.toolbar () {
                    Ion.title () { "Example Modal" }
                    Ion.buttons (slot = "end") {
                        Ion.button (onClick = fun _ -> setShowModal false) {
                            Ionicon.close ()
                            " Close"
                        }
                    }
                }
            }
            Ion.content (class' = "ion-padding") {
                Html.h2 () { "Modal Content" }
                Html.p () { "This is a modal overlay. It slides up from the bottom on mobile devices." }
                
                Ion.list () {
                    Ion.item () {
                        Ion.label () { "Option 1" }
                    }
                    Ion.item () {
                        Ion.label () { "Option 2" }
                    }
                    Ion.item () {
                        Ion.label () { "Option 3" }
                    }
                }
                
                Ion.button (
                    expand = ButtonExpand.Block,
                    color = IonColor.Primary,
                    onClick = fun _ -> setShowModal false
                ) {
                    Ionicon.checkmark ()
                    " Confirm Selection"
                }
            }
        }
        
        // Action Sheet
        Ion.actionSheet (
            isOpen = showActionSheet(),
            header = "Actions",
            onDidDismiss = fun _ -> setShowActionSheet false
        ) { () }
        
        // Alert
        Ion.alert (
            isOpen = showAlert(),
            header = "Confirm Action",
            message = "Are you sure you want to proceed?",
            onDidDismiss = fun _ -> setShowAlert false
        ) { () }
        
        // Toast
        Ion.toast (
            isOpen = showToast(),
            message = toastMessage(),
            duration = 2000.0,
            position = ToastPosition.Bottom,
            onDidDismiss = fun _ -> setShowToast false
        ) { () }
        
        // Loading
        Ion.loading (
            isOpen = showLoading(),
            message = "Please wait...",
            spinner = SpinnerName.Crescent
        ) { () }
    }

// ============================================================================
// DATA DISPLAY PAGE - Lists and cards
// ============================================================================

[<JSX.Component>]
let DataDisplayPage () =
    let users = [|
        { Id = 1; Name = "Alice Johnson"; Email = "alice@example.com" }
        { Id = 2; Name = "Bob Smith"; Email = "bob@example.com" }
        { Id = 3; Name = "Carol Williams"; Email = "carol@example.com" }
        { Id = 4; Name = "David Brown"; Email = "david@example.com" }
        { Id = 5; Name = "Eve Davis"; Email = "eve@example.com" }
    |]
    
    let searchTerm, setSearchTerm = Solid.createSignal ""
    let filteredUsers = Solid.createMemo (fun () ->
        let term = searchTerm().ToLowerInvariant()
        if term = "" then users
        else users |> Array.filter (fun u -> 
            u.Name.ToLowerInvariant().Contains(term) || 
            u.Email.ToLowerInvariant().Contains(term)
        )
    )
    
    Ion.content (class' = "ion-padding") {
        // Search bar
        Ion.searchbar (
            placeholder = "Search users...",
            value = searchTerm(),
            onIonInput = fun e -> setSearchTerm (e.detail?value |> Option.ofObj |> Option.defaultValue "")
        ) { () }
        
        // User list
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Users" }
                Ion.cardSubtitle () { $"{filteredUsers().Length} of {users.Length} shown" }
            }
            Ion.cardContent () {
                Ion.list () {
                    Solid.For(
                        filteredUsers,
                        (fun user _ ->
                            Ion.item () {
                                Ion.avatar (slot = "start") {
                                    // Placeholder avatar with initials
                                    Html.div (style = "width: 100%; height: 100%; display: flex; align-items: center; justify-content: center; background: var(--ion-color-primary); color: white; font-weight: bold;") {
                                        user.Name.Split(' ') |> Array.map (fun s -> if s.Length > 0 then string s.[0] else "") |> String.concat ""
                                    }
                                }
                                Ion.label () {
                                    Html.h2 () { user.Name }
                                    Html.p () { user.Email }
                                }
                            }
                        ),
                        fallback = Ion.item () { 
                            Ion.label (color = IonColor.Medium) { "No users found" } 
                        }
                    )
                }
            }
        }
        
        // Card grid
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Feature Cards" }
            }
            Ion.cardContent () {
                Ion.grid () {
                    Ion.row () {
                        Ion.col (size = "12", sizeMd = "6", sizeLg = "4") {
                            Ion.card (color = IonColor.Primary) {
                                Ion.cardHeader () {
                                    Ionicon.rocketOutline (size = "large")
                                    Ion.cardTitle () { "Fast" }
                                }
                                Ion.cardContent () {
                                    "Blazing fast performance with Solid.js fine-grained reactivity."
                                }
                            }
                        }
                        Ion.col (size = "12", sizeMd = "6", sizeLg = "4") {
                            Ion.card (color = IonColor.Secondary) {
                                Ion.cardHeader () {
                                    Ionicon.shieldCheckmarkOutline (size = "large")
                                    Ion.cardTitle () { "Type-Safe" }
                                }
                                Ion.cardContent () {
                                    "Full type safety with F# and Fable compiler."
                                }
                            }
                        }
                        Ion.col (size = "12", sizeMd = "6", sizeLg = "4") {
                            Ion.card (color = IonColor.Tertiary) {
                                Ion.cardHeader () {
                                    Ionicon.phonePortraitOutline (size = "large")
                                    Ion.cardTitle () { "Cross-Platform" }
                                }
                                Ion.cardContent () {
                                    "Build once, deploy to iOS, Android, and web."
                                }
                            }
                        }
                    }
                }
            }
        }
        
        // Skeleton loading example
        Ion.card () {
            Ion.cardHeader () {
                Ion.cardTitle () { "Skeleton Loading" }
                Ion.cardSubtitle () { "Placeholder content while loading" }
            }
            Ion.cardContent () {
                Ion.list () {
                    Solid.For(
                        (fun () -> [| 1; 2; 3 |]),
                        (fun _ _ ->
                            Ion.item () {
                                Ion.avatar (slot = "start") {
                                    Ion.skeletonText (animated = true, style = "width: 100%; height: 100%;") { () }
                                }
                                Ion.label () {
                                    Html.h2 () { 
                                        Ion.skeletonText (animated = true, style = "width: 80%;") { () }
                                    }
                                    Html.p () { 
                                        Ion.skeletonText (animated = true, style = "width: 60%;") { () }
                                    }
                                }
                            }
                        )
                    )
                }
            }
        }
    }

// ============================================================================
// APP COMPONENT - Main layout with navigation
// ============================================================================

[<JSX.Component>]
let App () =
    let currentPage, setCurrentPage = Solid.createSignal Home
    
    let pageTitle () =
        match currentPage() with
        | Home -> "Ionic + Fable + Solid"
        | HtmlElements -> "HTML Elements"
        | SolidApi -> "Solid.js API"
        | Forms -> "Form Handling"
        | Modals -> "Modals & Overlays"
        | DataDisplay -> "Data Display"
    
    let showBackButton () = currentPage() <> Home
    
    Ion.app () {
        Ion.header () {
            Ion.toolbar (color = IonColor.Primary) {
                Solid.Show(``when`` = showBackButton) {
                    Ion.buttons (slot = "start") {
                        Ion.button (onClick = fun _ -> setCurrentPage Home) {
                            Ionicon.arrowBack (slot = "icon-only")
                        }
                    }
                }
                Ion.title () { pageTitle() }
            }
        }
        
        Solid.Switch() {
            Solid.Match(``when`` = (fun () -> currentPage() = Home)) {
                HomePage setCurrentPage
            }
            Solid.Match(``when`` = (fun () -> currentPage() = HtmlElements)) {
                HtmlElementsPage ()
            }
            Solid.Match(``when`` = (fun () -> currentPage() = SolidApi)) {
                SolidApiPage ()
            }
            Solid.Match(``when`` = (fun () -> currentPage() = Forms)) {
                FormsPage ()
            }
            Solid.Match(``when`` = (fun () -> currentPage() = Modals)) {
                ModalsPage ()
            }
            Solid.Match(``when`` = (fun () -> currentPage() = DataDisplay)) {
                DataDisplayPage ()
            }
        }
    }

// ============================================================================
// ENTRY POINT
// ============================================================================

let main () =
    if document.readyState = "loading" then
        document.addEventListener("DOMContentLoaded", fun _ ->
            match document.getElementById "app" with
            | null -> 
                console.error "Could not find element with id 'app'"
                failwith "Missing #app element"
            | root -> 
                Core.startApp root App
        )
    else
        match document.getElementById "app" with
        | null -> 
            console.error "Could not find element with id 'app'"
            failwith "Missing #app element"
        | root -> 
            Core.startApp root App

main ()
