![Browser library that helps decoding JWT tokens which are Base64Url encoded](https://cdn.auth0.com/website/sdks/banners/jwt-decode-banner.png)

**IMPORTANT:** This library doesn't validate tokens, any well-formed JWT can be decoded. You should validate tokens in your server-side logic by using something like [Microsoft.AspNetCore.Authentication.JwtBearer](https://www.nuget.org/packages/Microsoft.AspNetCore.Authentication.JwtBearer), [express-jwt](https://github.com/auth0/express-jwt), [koa-jwt](https://github.com/stiang/koa-jwt), etc.

[![License](https://img.shields.io/:license-MIT-blue.svg?style=flat)](https://opensource.org/licenses/MIT)

## Installation

```bash
dotnet add package TakinProfit.JwtDecode
femto --resolve
```

## Usage

### Basic Decoding

Decode a JWT token payload:

```fsharp
open TakinProfit.JwtDecode

let token = "YOUR_JWT_TOKEN_HERE"

let decoded = JwtDecode.decode token

// decoded is of type JwtPayload:
// {
//     foo: Some "bar",
//     exp: Some 1393286893.0,
//     iat: Some 1393268893.0,
//     iss: None,
//     sub: None,
//     // ... other standard claims are None
// }
```

### Decode Header

Decode the JWT token header (useful when you need `kid` to verify a JWT):

```fsharp
open TakinProfit.JwtDecode

let token = "YOUR_JWT_TOKEN_HERE."

let decodedHeader = JwtDecode.decodeHeader token

// decodedHeader is of type JwtHeader:
// {
//     typ: Some "JWT",
//     alg: Some "HS256",
//     kid: None
// }
```

### Custom Payload Type

Decode with a custom type to access non-standard claims:

```fsharp
open TakinProfit.JwtDecode

// Define your custom payload type
type MyCustomPayload = {
    email: string
    role: string
    exp: float option
    // Other claims...
}

let token = "YOUR_JWT_TOKEN_HERE."

let decoded = JwtDecode.decodeAs<MyCustomPayload> token

// decoded.email = "user@example.com"
// decoded.role = "admin"
// decoded.exp = Some 1734567890.0
```

### Custom Header Type

Decode header with a custom type:

```fsharp
open TakinProfit.JwtDecode

// Define your custom header type
type MyCustomHeader = {
    typ: string
    alg: string
    kid: string option
}

let token = "YOUR_JWT_TOKEN_HERE."

let decoded = JwtDecode.decodeHeaderAs<MyCustomHeader> token

// decoded.typ = "JWT"
// decoded.alg = "HS256"
// decoded.kid = Some "some-key-id"
```

## Types

### JwtPayload

Standard JWT payload claims:

```fsharp
type JwtPayload = {
    /// Issuer
    iss: string option
    /// Subject
    sub: string option
    /// Audience - can be a string or array of strings
    aud: U2<string[], string> option
    /// Expiration time (Unix timestamp)
    exp: float option
    /// Not before (Unix timestamp)
    nbf: float option
    /// Issued at (Unix timestamp)
    iat: float option
    /// JWT ID
    jti: string option
}
```

### JwtHeader

Standard JWT header fields:

```fsharp
type JwtHeader = {
    /// Token type (usually "JWT")
    typ: string option
    /// Algorithm used for signing (e.g., "HS256", "RS256")
    alg: string option
    /// Key ID - useful when verifying a JWT
    kid: string option
}
```

### InvalidTokenError

Error thrown when token is invalid. This type extends the JavaScript `Error` type:

```fsharp
type InvalidTokenError = {
    message: string
    name: string
}
```

## Error Handling

A falsy or malformed token will throw an `InvalidTokenError` error. Handle it with try/catch:

```fsharp
open TakinProfit.JwtDecode
open Fable.Core.JsInterop

try
    let token = "invalid.token"
    let decoded = JwtDecode.decode token
    printfn "%A" decoded
with
| :? InvalidTokenError as ex ->
    printfn "Invalid token: %s" (ex?message)
| ex ->
    printfn "Unexpected error: %s" ex.Message
```

## Error Messages

The library works with valid JSON web tokens in the format:
```
[part1].[part2].[part3]
```

All parts must be valid base64 (url) encoded JSON.

Possible `InvalidTokenError` messages:

- `Invalid token specified: must be a string` - token passed was not a string
- `Invalid token specified: missing part #` - missing a dot (`.`) in the token
- `Invalid token specified: invalid base64 for part #` - part could not be base64 decoded
- `Invalid token specified: invalid json for part #` - part was not valid JSON

## Security Note

**IMPORTANT:** This library does NOT validate token signatures. Any well-formed JWT can be decoded.

You MUST validate tokens on your server-side logic using appropriate libraries for your framework.

## Extending Types

The `JwtPayload` and `JwtHeader` types can be extended or used as a base for your custom types to include non-standard claims:

```fsharp
// Your custom payload extending standard claims
type AppUserPayload = {
    iss: string option
    sub: string option
    exp: float option
    iat: float option
    // Custom claims
    userId: int
    permissions: string array
}

let decoded = JwtDecode.decodeAs<AppUserPayload> token
// decoded.userId = 12345
// decoded.permissions = [| "read"; "write" |]
```

---

<p align="center">
  <picture>
    <source media="(prefers-color-scheme: light)" srcset="https://cdn.auth0.com/website/sdks/logos/auth0_light_mode.png" width="150">
    <source media="(prefers-color-scheme: dark)" srcset="https://cdn.auth0.com/website/sdks/logos/auth0_dark_mode.png" width="150">
    <img alt="Auth0 Logo" src="https://cdn.auth0.com/website/sdks/logos/auth0_light_mode.png" width="150">
  </picture>
</p>
<p align="center">Auth0 is an easy to implement, adaptable authentication and authorization platform. To learn more checkout <a href="https://auth0.com/why-auth0">Why Auth0?</a></p>
<p align="center">
This project is licensed under the MIT license. See the <a href="https://github.com/auth0/jwt-decode/blob/master/LICENSE">jwt-decode LICENSE</a> file for more info.
</p>
