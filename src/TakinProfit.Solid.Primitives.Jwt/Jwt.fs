/// Solid.js JWT primitives for reactive token management
///
/// Provides reactive primitives for working with JWT tokens in Solid.js applications,
/// combining TakinProfit.Solid reactivity with TakinProfit.JwtDecode decoding.
///
/// Based on VueUse's useJwt pattern.
namespace TakinProfit.Solid.Primitives.Jwt

open System
open Fable.Core
open TakinProfit.Solid
open TakinProfit.JwtDecode

// =============================================================================
// Types
// =============================================================================

/// Options for useJwt
type UseJwtOptions<'Fallback> = {
    /// Value returned when encounter error on decoding
    FallbackValue: 'Fallback
    /// Error callback for decoding
    OnError: (exn -> unit) option
}

/// Return type for useJwt
type UseJwtReturn<'Payload, 'Header, 'Fallback> = {
    /// Reactive accessor for decoded header
    Header: Accessor<Result<'Header, 'Fallback>>
    /// Reactive accessor for decoded payload
    Payload: Accessor<Result<'Payload, 'Fallback>>
}

// =============================================================================
// useJwt Primitive
// =============================================================================

/// Reactive JWT decoding primitives
[<RequireQualifiedAccess>]
module JwtPrimitives =

    /// Default options with null fallback
    let defaultOptions<'Fallback> (fallback: 'Fallback) : UseJwtOptions<'Fallback> = {
        FallbackValue = fallback
        OnError = None
    }

    /// Reactive decoded JWT token.
    ///
    /// Usage:
    ///   let token, setToken = Solid.createSignal "eyJhbGc..."
    ///   let { Header = header; Payload = payload } = JwtPrimitives.useJwt token
    ///
    ///   // Access decoded values
    ///   match payload() with
    ///   | Ok p -> printfn "Expires: %A" p.exp
    ///   | Error _ -> printfn "Invalid token"
    let useJwt<'Payload, 'Header, 'Fallback>
        (encodedJwt: Accessor<string>)
        (options: UseJwtOptions<'Fallback>)
        : UseJwtReturn<'Payload, 'Header, 'Fallback> =

        let decodeWithFallback decoder token =
            try
                Ok (decoder token)
            with ex ->
                options.OnError |> Option.iter (fun handler -> handler ex)
                Error options.FallbackValue

        // Reactive header decoding
        let header = Solid.createMemo (fun () ->
            decodeWithFallback JwtDecode.decodeHeaderAs<'Header> (encodedJwt())
        )

        // Reactive payload decoding
        let payload = Solid.createMemo (fun () ->
            decodeWithFallback JwtDecode.decodeAs<'Payload> (encodedJwt())
        )

        { Header = header; Payload = payload }

    /// Reactive decoded JWT with standard types.
    /// Convenience overload using JwtPayload and JwtHeader.
    let useJwtStandard
        (encodedJwt: Accessor<string>)
        (options: UseJwtOptions<unit>)
        : UseJwtReturn<JwtPayload, JwtHeader, unit> =
        useJwt<JwtPayload, JwtHeader, unit> encodedJwt options

    /// Simple useJwt with default error handling (returns Result).
    ///
    /// Usage:
    ///   let token, _ = Solid.createSignal "eyJhbGc..."
    ///   let jwt = JwtPrimitives.useJwtSimple token
    ///
    ///   match jwt.Payload() with
    ///   | Ok payload -> // use payload
    ///   | Error () -> // handle error
    let useJwtSimple (encodedJwt: Accessor<string>) =
        useJwtStandard encodedJwt { FallbackValue = (); OnError = None }

    // =========================================================================
    // Utility Functions
    // =========================================================================

    /// Check if JWT token payload is expired.
    /// Returns true if token is expired or has no exp claim.
    ///
    /// Usage:
    ///   match jwt.Payload() with
    ///   | Ok payload -> JwtPrimitives.isExpired payload
    ///   | Error _ -> true
    let isExpired (payload: JwtPayload) : bool =
        match payload.exp with
        | Some exp ->
            let nowSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() |> float
            exp < nowSeconds
        | None -> true

    /// Get time until JWT expiration.
    /// Returns TimeSpan.Zero if expired or no exp claim.
    ///
    /// Usage:
    ///   match jwt.Payload() with
    ///   | Ok payload ->
    ///       let remaining = JwtPrimitives.getTimeToExpiry payload
    ///       printfn "Expires in: %A" remaining
    ///   | Error _ -> TimeSpan.Zero
    let getTimeToExpiry (payload: JwtPayload) : TimeSpan =
        match payload.exp with
        | Some exp ->
            let expiryMs = int64 (exp * 1000.0)
            let nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
            let remainingMs = max 0L (expiryMs - nowMs)
            TimeSpan.FromMilliseconds(float remainingMs)
        | None -> TimeSpan.Zero

    /// Get expiration time as DateTimeOffset.
    /// Returns None if no exp claim.
    let getExpiration (payload: JwtPayload) : DateTimeOffset option =
        payload.exp
        |> Option.map (fun exp -> DateTimeOffset.FromUnixTimeSeconds(int64 exp))

    /// Check if JWT token string is expired.
    /// Returns true if token is invalid, expired, or has no exp claim.
    let isTokenExpired (token: string) : bool =
        try
            let payload = JwtDecode.decode token
            isExpired payload
        with _ -> true

    /// Create a reactive accessor that indicates if the token is expired.
    ///
    /// Usage:
    ///   let token, _ = Solid.createSignal "eyJhbGc..."
    ///   let isExpired = JwtPrimitives.createExpiredAccessor token
    ///
    ///   Solid.Show(``when`` = isExpired) {
    ///       Html.div () { "Token has expired!" }
    ///   }
    let createExpiredAccessor (encodedJwt: Accessor<string>) : Accessor<bool> =
        Solid.createMemo (fun () -> isTokenExpired (encodedJwt()))

    /// Create a reactive accessor for time until expiration.
    /// Updates when the token changes.
    let createTimeToExpiryAccessor (encodedJwt: Accessor<string>) : Accessor<TimeSpan> =
        Solid.createMemo (fun () ->
            try
                let payload = JwtDecode.decode (encodedJwt())
                getTimeToExpiry payload
            with _ -> TimeSpan.Zero
        )
