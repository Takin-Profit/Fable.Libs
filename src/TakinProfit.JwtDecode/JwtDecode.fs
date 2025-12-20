/// Fable bindings for jwt-decode library
///
/// IMPORTANT: This library doesn't validate the token, any well-formed JWT can be decoded.
/// You should validate the token in your server-side logic by using something like
/// express-jwt, koa-jwt, Microsoft.AspNetCore.Authentication.JwtBearer, etc.
///
/// See: https://github.com/auth0/jwt-decode
namespace TakinProfit.JwtDecode

open Fable.Core
open Fable.Core.JsInterop

// =============================================================================
// Types
// =============================================================================

/// Options for jwtDecode function
type JwtDecodeOptions = {
    /// If true, decode the header instead of the payload
    header: bool option
}

/// Standard JWT header fields
type JwtHeader = {
    /// Token type (usually "JWT")
    typ: string option
    /// Algorithm used for signing (e.g., "HS256", "RS256")
    alg: string option
    /// Key ID - useful when verifying a JWT
    kid: string option
}

/// Standard JWT payload claims
/// Note: Extend this type to include custom claims from your tokens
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

/// Error thrown when token is invalid (extends JavaScript Error)
[<Import("InvalidTokenError", "jwt-decode")>]
type InvalidTokenError =
    abstract message: string
    abstract name: string

// =============================================================================
// Decode Functions
// =============================================================================

/// JWT decoding functions
///
/// IMPORTANT: This library doesn't validate the token!
/// Any well-formed JWT can be decoded. Validate tokens on your server.
[<RequireQualifiedAccess>]
module JwtDecode =

    /// Decode a JWT token payload with standard claims.
    /// Throws InvalidTokenError if token is malformed.
    ///
    /// IMPORTANT: This does NOT validate the token signature!
    [<Import("jwtDecode", "jwt-decode")>]
    let decode (token: string) : JwtPayload = jsNative

    /// Decode a JWT token payload with custom type.
    /// Throws InvalidTokenError if token is malformed.
    ///
    /// IMPORTANT: This does NOT validate the token signature!
    [<Import("jwtDecode", "jwt-decode")>]
    let decodeAs<'T> (token: string) : 'T = jsNative

    /// Decode a JWT token header.
    /// Throws InvalidTokenError if token is malformed.
    ///
    /// IMPORTANT: This does NOT validate the token signature!
    [<Import("jwtDecode", "jwt-decode"); Emit("$0($1, { header: true })")>]
    let decodeHeader (token: string) : JwtHeader = jsNative

    /// Decode a JWT token header with custom type.
    /// Throws InvalidTokenError if token is malformed.
    ///
    /// IMPORTANT: This does NOT validate the token signature!
    [<Import("jwtDecode", "jwt-decode"); Emit("$0($1, { header: true })")>]
    let decodeHeaderAs<'T> (token: string) : 'T = jsNative
