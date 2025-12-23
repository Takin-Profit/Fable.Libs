# TakinProfit.JwtDecode

Fable bindings for [jwt-decode](https://github.com/auth0/jwt-decode) - lightweight JWT decoding library.

## Installation

```bash
dotnet add package TakinProfit.JwtDecode
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.JwtDecode

// Decode JWT payload
let payload = jwtDecode<{| sub: string; exp: int |}> token

printfn "User: %s, Expires: %d" payload.sub payload.exp

// Get header
let header = jwtDecodeHeader token
```

## API

### jwtDecode

Decode JWT payload:

```fsharp
type MyClaims = { sub: string; email: string; roles: string array }

let claims = jwtDecode<MyClaims> token
```

### jwtDecodeHeader

Decode JWT header:

```fsharp
let header = jwtDecodeHeader token
// header.alg - algorithm
// header.typ - token type
```

## License

MIT
