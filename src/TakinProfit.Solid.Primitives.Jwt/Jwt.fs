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
    fallbackValue: 'Fallback
    /// Error callback for decoding
    onError: (exn -> unit) option
}

/// Return type for useJwt
type UseJwtReturn<'Payload, 'Header, 'Fallback> = {
    /// Reactive accessor for decoded header
    header: Accessor<Result<'Header, 'Fallback>>
    /// Reactive accessor for decoded payload
    payload: Accessor<Result<'Payload, 'Fallback>>
}

// =============================================================================
// JWT Primitives
// =============================================================================

[<AutoOpen>]
module JwtPrimitives =

    /// Reactive decoded JWT token.
    ///
    /// Usage:
    ///   let token, setToken = Solid.createSignal "eyJhbGc..."
    ///   let jwt = useJwt token { fallbackValue = (); onError = None }
    ///
    ///   match jwt.payload() with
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
                options.onError |> Option.iter (fun handler -> handler ex)
                Error options.fallbackValue

        // Reactive header decoding
        let header = Solid.createMemo (fun () ->
            decodeWithFallback JwtDecode.decodeHeaderAs<'Header> (encodedJwt())
        )

        // Reactive payload decoding
        let payload = Solid.createMemo (fun () ->
            decodeWithFallback JwtDecode.decodeAs<'Payload> (encodedJwt())
        )

        { header = header; payload = payload }

    /// Check if JWT token payload is expired.
    /// Returns true if token is expired or has no exp claim.
    ///
    /// Usage:
    ///   match jwt.payload() with
    ///   | Ok payload -> isJwtExpired payload
    ///   | Error _ -> true
    let isJwtExpired (payload: JwtPayload) : bool =
        match payload.exp with
        | Some exp ->
            let nowSeconds = DateTimeOffset.UtcNow.ToUnixTimeSeconds() |> float
            exp < nowSeconds
        | None -> true

    /// Get time until JWT expiration in milliseconds.
    /// Returns 0 if expired or no exp claim.
    ///
    /// Usage:
    ///   match jwt.payload() with
    ///   | Ok payload ->
    ///       let ms = getJwtTimeToExpiry payload
    ///       printfn "Expires in: %f ms" ms
    ///   | Error _ -> 0.0
    let getJwtTimeToExpiry (payload: JwtPayload) : float =
        match payload.exp with
        | Some exp ->
            let expiryMs = exp * 1000.0
            let nowMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() |> float
            max 0.0 (expiryMs - nowMs)
        | None -> 0.0
