<p>
  <img width="100%" src="https://assets.solidjs.com/banner?type=Primitives&background=tiles&project=JWT" alt="Solid Primitives JWT">
</p>

# TakinProfit.Solid.Primitives.Jwt

Reactive JWT token management for Solid.js applications.

- [`useJwt`](#usejwt) - Reactive JWT token decoder
- [`isJwtExpired`](#isjwtexpired) - Check if token is expired
- [`getJwtTimeToExpiry`](#getjwttimetoexpiry) - Get time until expiration

## Installation

```bash
dotnet add package TakinProfit.Solid.Primitives.Jwt
femto --resolve
```

## Overview

This package provides reactive primitives for working with JWT (JSON Web Tokens) in Solid.js applications. It combines:

- Solid.js reactive signals and memos
- TakinProfit.JwtDecode token decoding
- Automatic reactive decoding on token changes
- Expiration checking utilities

## Quick Start

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt
open TakinProfit.JwtDecode

// Define your JWT payload type
type UserJwtPayload = {
    sub: string          // Subject (user ID)
    name: string         // User name
    exp: float option    // Expiration time
    iat: float option    // Issued at
}

type JwtHeader = {
    alg: string          // Algorithm
    typ: string option    // Type
}

// Create JWT signal
let token, setToken = Solid.createSignal "eyJhbGc..."

// Decode JWT reactively
let jwt = useJwt token {
    fallbackValue = { sub = ""; name = ""; exp = None; iat = None }
    onError = Some(fun ex -> printfn "Decode error: %A" ex)
}

// Access decoded payload
match jwt.payload() with
| Ok payload ->
    printfn "User: %s" payload.sub
    printfn "Name: %s" payload.name
    printfn "Expires: %A" payload.exp
| Error _ ->
    printfn "Invalid token"

// Access decoded header
match jwt.header() with
| Ok header ->
    printfn "Algorithm: %s" header.alg
| Error _ -> ()
```

## Types

### UseJwtOptions

Options for useJwt primitive.

```fsharp
type UseJwtOptions<'Fallback> = {
    fallbackValue: 'Fallback                  // Value returned on decode error
    onError: (exn -> unit) option           // Error callback
}
```

### UseJwtReturn

Return type from useJwt.

```fsharp
type UseJwtReturn<'Payload, 'Header, 'Fallback> = {
    header: Accessor<Result<'Header, 'Fallback>>    // Decoded header
    payload: Accessor<Result<'Payload, 'Fallback>>  // Decoded payload
}
```

### JwtPayload

Base JWT payload type (from TakinProfit.JwtDecode).

```fsharp
type JwtPayload = {
    iss: string option    // Issuer
    sub: string option    // Subject
    aud: string option    // Audience
    exp: float option    // Expiration time (Unix timestamp)
    nbf: float option    // Not before (Unix timestamp)
    iat: float option    // Issued at (Unix timestamp)
    jti: string option    // JWT ID
}
```

## API

### useJwt

Creates reactive decoded JWT accessors that update when the encoded token changes.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

// Simple usage with fallback
let jwt = useJwt token {
    fallbackValue = { sub = ""; exp = None }
    onError = None
}

// Access payload
match jwt.payload() with
| Ok payload ->
    printfn "User: %s" payload.sub
| Error fallback ->
    printfn "Using fallback: %A" fallback
```

**Type signature:**
```fsharp
let useJwt<'Payload, 'Header, 'Fallback>
    (encodedJwt: Accessor<string>)
    (options: UseJwtOptions<'Fallback>)
    : UseJwtReturn<'Payload, 'Header, 'Fallback>
```

### isJwtExpired

Checks if JWT payload is expired. Returns true if token is expired or has no `exp` claim.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

match jwt.payload() with
| Ok payload ->
    if isJwtExpired payload then
        printfn "Token is expired!"
    else
        printfn "Token is valid"
| Error _ ->
    printfn "Invalid token"
```

**Type signature:**
```fsharp
let isJwtExpired (payload: JwtPayload) : bool
```

### getJwtTimeToExpiry

Gets milliseconds until JWT expiration. Returns 0 if expired or no `exp` claim.

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

match jwt.payload() with
| Ok payload ->
    let ms = getJwtTimeToExpiry payload
    if ms > 0.0 then
        let seconds = ms / 1000.0
        printfn "Expires in: %.0f seconds" seconds
    else
        printfn "Token expired!"
| Error _ ->
    printfn "Invalid token"
```

**Type signature:**
```fsharp
let getJwtTimeToExpiry (payload: JwtPayload) : float
```

## Real-World Examples

### Token Display Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

type TokenDisplayProps = {
    token: string
}

let TokenDisplay (props: TokenDisplayProps) =
    let tokenSignal, setTokenSignal = Solid.createSignal props.token

    let jwt = useJwt tokenSignal {
        fallbackValue = { sub = "unknown"; name = "Unknown"; exp = None; iat = None }
        onError = Some(fun ex -> printfn "Token error: %A" ex)
    }

    let isExpired = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload -> isJwtExpired payload
        | Error _ -> true
    )

    let timeToExpiry = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload -> getJwtTimeToExpiry payload
        | Error _ -> 0.0
    )

    Html.div (class' = "token-display") {
        Html.h3 () { "JWT Token Info" }

        match jwt.payload() with
        | Ok payload ->
            Html.div (class' = "payload") {
                Html.p () { sprintf "Subject: %s" payload.sub }
                Html.p () { sprintf "Name: %s" payload.name }
                match payload.exp with
                | Some exp ->
                    Html.p () { sprintf "Expires: %s" (DateTimeOffset.FromUnixTimeSeconds(int64 exp).ToString()) }
                | None -> ()
            }
        | Error _ ->
            Html.p (class' = "error") { "Invalid token" }

        Html.div (class' = sprintf "status %s" (if isExpired() then "expired" else "valid")) {
            if isExpired() then
                "Token is expired!"
            else
                sprintf "Token expires in %.0f seconds" (timeToExpiry() / 1000.0)
        }
    }
```

### Auth Guard Component

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

type AuthGuardProps = {
    token: string option
    children: JSX.Element
}

let AuthGuard (props: AuthGuardProps) =
    let tokenSignal, setTokenSignal = Solid.createSignal props.token

    let jwt = useJwt (fun () -> defaultArg (tokenSignal()) "") {
        fallbackValue = { sub = ""; exp = None }
        onError = None
    }

    let isValid = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload ->
            not (isJwtExpired payload)
        | Error _ -> false
    )

    Solid.Show (``when`` = isValid) {
        props.children
    }

    Solid.Show (``when`` = (fun () -> not isValid())) {
        Html.div (class' = "auth-error") {
            "Authentication required - please log in"
        }
    }
```

### Auto-Refresh Token

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

let AutoRefreshToken () =
    let token, setToken = Solid.createSignal ""
    let refreshing, setRefreshing = Solid.createSignal false

    let jwt = useJwt token {
        fallbackValue = { sub = ""; exp = None }
        onError = None
    }

    // Check if token needs refresh (30 seconds before expiry)
    Solid.createEffect (fun () ->
        match jwt.payload() with
        | Ok payload ->
            let ms = getJwtTimeToExpiry payload
            if ms > 0.0 && ms < 30000.0 && not refreshing() then
                printfn "Token expiring soon, refreshing..."
                setRefreshing true
                promise {
                    // Simulate API call to refresh token
                    do! Fable.Core.JS.Async.Sleep 1000
                    let! newToken = refreshTokenApi()
                    setToken newToken
                    setRefreshing false
                }
        | Error _ -> ()
    )

    Html.div () {
        Html.h2 () { "Auto-Refreshing Token" }

        match jwt.payload() with
        | Ok payload ->
            let ms = getJwtTimeToExpiry payload
            Html.p () {
                sprintf "Time to expiry: %.0f seconds" (ms / 1000.0)
            }

            if refreshing() then
                Html.p (class' = "refreshing") { "Refreshing token..." }
        | Error _ ->
            Html.p (class' = "error") { "Invalid token" }
    }
```

### Token Expiry Warning

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

let TokenExpiryWarning (props: {| token: string; warningSeconds: float |}) =
    let tokenSignal, setTokenSignal = Solid.createSignal props.token

    let jwt = useJwt tokenSignal {
        fallbackValue = { exp = None }
        onError = None
    }

    let timeToExpiry = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload -> getJwtTimeToExpiry payload
        | Error _ -> 0.0
    )

    let isExpiringSoon = Solid.createMemo (fun () ->
        let ms = timeToExpiry()
        ms > 0.0 && ms < (props.warningSeconds * 1000.0)
    )

    let isExpired = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload -> isJwtExpired payload
        | Error _ -> false
    )

    Html.div () {
        Solid.Show (``when`` = isExpiringSoon) {
            Html.div (class' = "warning") {
                sprintf "Token expires in %.0f seconds!" (timeToExpiry() / 1000.0)
            }
        }

        Solid.Show (``when`` = isExpired) {
            Html.div (class' = "error") {
                "Token has expired!"
            }
        }
    }
```

### User Info from Token

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

type UserInfoProps = {
    token: string
}

let UserInfo (props: UserInfoProps) =
    let tokenSignal, setTokenSignal = Solid.createSignal props.token

    let jwt = useJwt tokenSignal {
        fallbackValue = {
            sub = ""
            name = ""
            email = None
            exp = None
            iat = None
        }
        onError = None
    }

    let isValid = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload -> not (isJwtExpired payload)
        | Error _ -> false
    )

    Html.div (class' = "user-info") {
        match jwt.payload() with
        | Ok payload when isValid() ->
            Html.div () {
                Html.h3 () { "User Information" }
                Html.p () { sprintf "ID: %s" payload.sub }
                Html.p () { sprintf "Name: %s" payload.name }

                match payload.email with
                | Some email ->
                    Html.p () { sprintf "Email: %s" email }
                | None -> ()

                match payload.exp with
                | Some exp ->
                    Html.p () {
                        sprintf "Expires: %s"
                            (DateTimeOffset.FromUnixTimeSeconds(int64 exp).ToString("yyyy-MM-dd HH:mm:ss"))
                    }
                | None -> ()
            }
        | Ok payload ->
            Html.p (class' = "error") { "Token is expired" }
        | Error _ ->
            Html.p (class' = "error") { "Invalid token" }
    }
```

### Token Decoder Tool

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

let TokenDecoder () =
    let input, setInput = Solid.createSignal ""
    let tokenSignal, setTokenSignal = Solid.createSignal ""

    let jwt = useJwt tokenSignal {
        fallbackValue = { sub = ""; exp = None; iat = None; iss = None }
        onError = Some(fun ex -> printfn "Error: %A" ex)
    }

    let handleInput (e: Browser.Types.Event) =
        let value = (e.target :?> HTMLInputElement).value
        setInput value
        setTokenSignal value

    Html.div (class' = "token-decoder") {
        Html.h2 () { "JWT Decoder" }

        Html.textarea (
            placeholder = "Paste JWT token here...",
            value = input(),
            onInput = handleInput,
            rows = 5,
            cols = 50
        ) {}

        match jwt.payload() with
        | Ok payload ->
            Html.div (class' = "decoded") {
                Html.h3 () { "Payload" }
                Html.pre () { sprintf "%A" payload }

                if isJwtExpired payload then
                    Html.p (class' = "warning") {
                        sprintf "Token expired on %s"
                            (match payload.exp with
                             | Some exp -> DateTimeOffset.FromUnixTimeSeconds(int64 exp).ToString()
                             | None -> "unknown")
                    }
                else
                    let ms = getJwtTimeToExpiry payload
                    Html.p (class' = "valid") {
                        sprintf "Token expires in %.0f seconds" (ms / 1000.0)
                    }
            }
        | Error fallback ->
            Html.p (class' = "error") {
                sprintf "Invalid or incomplete token. Showing fallback: %A" fallback
            }
    }
```

### Token Manager

```fsharp
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt

let TokenManager () =
    let token, setToken = Solid.createSignal ""
    let showToken, setShowToken = Solid.createSignal false

    let jwt = useJwt token {
        fallbackValue = { sub = ""; exp = None }
        onError = Some(fun ex -> printfn "Decode error: %A" ex)
    }

    let tokenStatus = Solid.createMemo (fun () ->
        match jwt.payload() with
        | Ok payload ->
            if isJwtExpired payload then "expired"
            else "valid"
        | Error _ -> "invalid"
    )

    Html.div (class' = "token-manager") {
        Html.h2 () { "Token Manager" }

        Html.div (class' = "status") {
            sprintf "Token status: %s" tokenStatus()
        }

        Html.button (
            onClick = fun _ -> setShowToken (not showToken())
        ) {
            if showToken() then "Hide Token" else "Show Token"
        }

        Solid.Show (``when`` = showToken) {
            Html.div (class' = "token-display") {
                Html.code () { token() }
            }
        }

        match jwt.payload() with
        | Ok payload ->
            Html.div (class' = "info") {
                Html.p () { sprintf "Subject: %s" payload.sub }
                match payload.exp with
                | Some exp ->
                    Html.p () {
                        sprintf "Expires: %s" (DateTimeOffset.FromUnixTimeSeconds(int64 exp).ToString())
                    }
                    let ms = getJwtTimeToExpiry payload
                    if ms > 0.0 then
                        Html.p () { sprintf "Time to expiry: %.0f seconds" (ms / 1000.0) }
                | None -> ()
            }
        | Error _ ->
            Html.p (class' = "error") { "Invalid token" }
    }
```

## API Reference

### Main Functions

| Function | Type Signature |
|----------|---------------|
| `useJwt` | `Accessor<string> -> UseJwtOptions<'Fallback> -> UseJwtReturn<'Payload, 'Header, 'Fallback>` |

### Utility Functions

| Function | Type Signature |
|----------|---------------|
| `isJwtExpired` | `JwtPayload -> bool` |
| `getJwtTimeToExpiry` | `JwtPayload -> float` |

## Notes

- The `useJwt` primitive uses Solid's `createMemo` to reactively decode the JWT whenever the token signal changes
- The `fallbackValue` is returned when decoding fails (invalid token, malformed, etc.)
- The `onError` callback is called when decoding fails (useful for logging)
- `isJwtExpired` returns true if the token has no `exp` claim (treats missing exp as expired)
- `getJwtTimeToExpiry` returns milliseconds (divide by 1000 for seconds)

## License

MIT
