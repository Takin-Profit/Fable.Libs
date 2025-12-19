module App

open Fable.Core
open Fable.Core.JsInterop
open Browser.Dom
open Browser.Types
open TakinProfit.Solid
open TakinProfit.Solid.Ionic

// Use 'open type' to access Html members without prefix (h3, section, div, etc.)
open type Html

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
                p () { 
                    "This example app demonstrates how to use TakinProfit.Solid and TakinProfit.Solid.Ionic to build reactive applications with F#."
                }
            }
        }

        Ion.list () {
            Ion.listHeader () { 
                Ion.label () { "Examples" }
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate HtmlElements) {
                Icon.codeSlash (slot = "start", color = IonColor.Primary)
                Ion.label () { 
                    h3 () { "Raw HTML Elements" }
                    p () { "Forms, tables, semantic HTML" }
                }
                Icon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate SolidApi) {
                Icon.flash (slot = "start", color = IonColor.Warning)
                Ion.label () {
                    h3 () { "Solid.js API" }
                    p () { "Signals, effects, memos, For, Show, Switch" }
                }
                Icon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate Forms) {
                Icon.clipboard (slot = "start", color = IonColor.Success)
                Ion.label () {
                    h3 () { "Form Handling" }
                    p () { "Validation, two-way binding" }
                }
                Icon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate Modals) {
                Icon.layersOutline (slot = "start", color = IonColor.Tertiary)
                Ion.label () {
                    h3 () { "Modals & Overlays" }
                    p () { "Modal, popover, action sheet, toast" }
                }
                Icon.chevronForward (slot = "end")
            }
            
            Ion.item (button = true, onClick = fun _ -> navigate DataDisplay) {
                Icon.gridOutline (slot = "start", color = IonColor.Secondary)
                Ion.label () {
                    h3 () { "Data Display" }
                    p () { "Lists, cards, search filtering" }
                }
                Icon.chevronForward (slot = "end")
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
        article () {
            header () {
                h2 () { "Semantic HTML Elements" }
                p () { "Using proper semantic elements for accessibility and SEO." }
            }
            
            section () {
                h3 () { "Text Formatting" }
                p () {
                    "This is a paragraph with "
                    strong () { "bold text" }
                    ", "
                    em () { "italic text" }
                    ", and "
                    code () { "inline code" }
                    "."
                }
                
                blockquote () {
                    p () { "This is a blockquote. Perfect for highlighting important quotes or testimonials." }
                    footer () { "- A Famous Person" }
                }
            }
            
            section () {
                h3 () { "Lists" }
                div (style = "display: flex; gap: 2rem; flex-wrap: wrap;") {
                    div () {
                        h4 () { "Unordered List" }
                        ul () {
                            li () { "First item" }
                            li () { "Second item" }
                            li () { 
                                "Nested list:"
                                ul () {
                                    li () { "Nested item 1" }
                                    li () { "Nested item 2" }
                                }
                            }
                        }
                    }
                    div () {
                        h4 () { "Ordered List" }
                        ol () {
                            li () { "Step one" }
                            li () { "Step two" }
                            li () { "Step three" }
                        }
                    }
                    div () {
                        h4 () { "Definition List" }
                        dl () {
                            dt () { "F#" }
                            dd () { "A functional-first programming language" }
                            dt () { "Fable" }
                            dd () { "F# to JavaScript compiler" }
                        }
                    }
                }
            }
        }
        
        // Table Section
        section () {
            h3 () { "HTML Table" }
            table (style = "width: 100%; border-collapse: collapse;") {
                thead () {
                    tr () {
                        th (style = "border: 1px solid #ddd; padding: 8px; text-align: left;") { "ID" }
                        th (style = "border: 1px solid #ddd; padding: 8px; text-align: left;") { "Product" }
                        th (style = "border: 1px solid #ddd; padding: 8px; text-align: right;") { "Price" }
                        th (style = "border: 1px solid #ddd; padding: 8px; text-align: center;") { "In Stock" }
                    }
                }
                tbody () {
                    Solid.For(
                        (fun () -> tableData),
                        (fun item _ ->
                            tr () {
                                td (style = "border: 1px solid #ddd; padding: 8px;") { string item.id }
                                td (style = "border: 1px solid #ddd; padding: 8px;") { item.product }
                                td (style = "border: 1px solid #ddd; padding: 8px; text-align: right;") { $"${item.price}" }
                                td (style = "border: 1px solid #ddd; padding: 8px; text-align: center;") { 
                                    if item.inStock then "Yes" else "No"
                                }
                            }
                        )
                    )
                }
                tfoot () {
                    tr () {
                        td (style = "border: 1px solid #ddd; padding: 8px;") { () }
                        td (style = "border: 1px solid #ddd; padding: 8px; font-weight: bold;") { "Total" }
                        td (style = "border: 1px solid #ddd; padding: 8px; text-align: right; font-weight: bold;") { 
                            $"${tableData |> Array.sumBy (fun x -> x.price)}"
                        }
                        td (style = "border: 1px solid #ddd; padding: 8px;") { () }
                    }
                }
            }
        }
        
        // Raw HTML Form (non-Ionic)
        section () {
            h3 () { "Raw HTML Form" }
            form (onSubmit = fun e -> e.preventDefault()) {
                fieldset () {
                    legend () { "Contact Information" }
                    
                    div (style = "margin-bottom: 1rem;") {
                        label (htmlFor = "name") { "Name: " }
                        input (
                            type' = "text",
                            id = "name",
                            placeholder = "Enter your name",
                            onInput = fun e -> 
                                let target = e.target :?> HTMLInputElement
                                setFormData {| formData() with name = target.value |}
                        ) { () }
                    }
                    
                    div (style = "margin-bottom: 1rem;") {
                        label (htmlFor = "email") { "Email: " }
                        input (
                            type' = "email",
                            id = "email",
                            placeholder = "Enter your email",
                            onInput = fun e ->
                                let target = e.target :?> HTMLInputElement
                                setFormData {| formData() with email = target.value |}
                        ) { () }
                    }
                    
                    div (style = "margin-bottom: 1rem;") {
                        label (htmlFor = "message") { "Message: " }
                        br () { () }
                        textarea (id = "message", rows = 4, cols = 50, placeholder = "Enter your message") { () }
                    }
                    
                    button (type' = "submit") { "Submit" }
                }
            }
            
            div (style = "margin-top: 1rem; padding: 1rem; background: #f0f0f0; border-radius: 4px;") {
                h4 () { "Form State (reactive):" }
                pre () {
                    code () {
                        $"Name: {formData().name}\nEmail: {formData().email}"
                    }
                }
            }
        }
        
        // Media Elements
        section () {
            h3 () { "Media Elements" }
            figure () {
                img (
                    src = "https://via.placeholder.com/300x150",
                    alt = "Placeholder image",
                    style = "border-radius: 8px;"
                ) { () }
                figcaption () { "A placeholder image demonstrating the figure element" }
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
                        Icon.add ()
                    }
                    Ion.button (color = IonColor.Danger, onClick = fun _ -> setCount (count() - 1)) {
                        Icon.remove ()
                    }
                    Ion.button (color = IonColor.Medium, onClick = fun _ -> setCount 0) {
                        Icon.refreshOutline ()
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
                pre (style = "background: #f5f5f5; padding: 1rem; border-radius: 8px; font-size: 0.85rem;") {
                    Solid.For(
                        effectLog,
                        (fun logEntry _ -> 
                            div () { logEntry }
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
                        Icon.addCircle ()
                        " Add"
                    }
                    Ion.button (
                        color = IonColor.Danger,
                        onClick = fun _ ->
                            let current = items()
                            if current.Length > 0 then
                                setItems (Array.take (current.Length - 1) current)
                    ) {
                        Icon.removeCircle ()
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
                        Icon.closeCircle ()
                        Ion.label () { "Odd number" }
                    }
                ) {
                    Ion.chip (color = IonColor.Success) {
                        Icon.checkmarkCircle ()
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
                    Icon.send ()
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
                pre (style = "background: #f5f5f5; padding: 1rem; border-radius: 8px;") {
                    code () {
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
                        Icon.albumsOutline (slot = "start", color = IonColor.Primary)
                        Ion.label () { "Open Modal" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> setShowActionSheet true) {
                        Icon.listOutline (slot = "start", color = IonColor.Secondary)
                        Ion.label () { "Open Action Sheet" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> setShowAlert true) {
                        Icon.alertCircleOutline (slot = "start", color = IonColor.Warning)
                        Ion.label () { "Show Alert" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> 
                        setToastMessage "Operation completed successfully!"
                        setShowToast true
                    ) {
                        Icon.chatbubbleOutline (slot = "start", color = IonColor.Success)
                        Ion.label () { "Show Toast" }
                    }
                    
                    Ion.item (button = true, onClick = fun _ -> 
                        setShowLoading true
                        // Auto-hide after 2 seconds
                        window.setTimeout((fun () -> setShowLoading false), 2000) |> ignore
                    ) {
                        Icon.hourglassOutline (slot = "start", color = IonColor.Tertiary)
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
                            Icon.close ()
                            " Close"
                        }
                    }
                }
            }
            Ion.content (class' = "ion-padding") {
                h2 () { "Modal Content" }
                p () { "This is a modal overlay. It slides up from the bottom on mobile devices." }
                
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
                    Icon.checkmark ()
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
                                    div (style = "width: 100%; height: 100%; display: flex; align-items: center; justify-content: center; background: var(--ion-color-primary); color: white; font-weight: bold;") {
                                        user.Name.Split(' ') |> Array.map (fun s -> if s.Length > 0 then string s.[0] else "") |> String.concat ""
                                    }
                                }
                                Ion.label () {
                                    h2 () { user.Name }
                                    p () { user.Email }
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
                                    Icon.rocketOutline (size = "large")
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
                                    Icon.shieldCheckmarkOutline (size = "large")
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
                                    Icon.phonePortraitOutline (size = "large")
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
                                    h2 () { 
                                        Ion.skeletonText (animated = true, style = "width: 80%;") { () }
                                    }
                                    p () { 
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
                            Icon.arrowBack (slot = "icon-only")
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
