/// Tests for jwt-decode bindings
module TakinProfit.JwtDecode.Tests

open TakinProfit.JwtDecode
open TakinProfit.Vitest

// =============================================================================
// Test Tokens (valid JWT structure: header.payload.signature)
// =============================================================================

// Header: {"alg":"HS256","typ":"JWT"}
// Payload: {"sub":"1234567890","name":"John Doe","iat":1516239022}
let validToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c"

// Header: {"alg":"HS256","typ":"JWT","kid":"key-123"}
// Payload: {"foo":"bar","exp":1393286893,"iat":1393268893}
let tokenWithKid = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCIsImtpZCI6ImtleS0xMjMifQ.eyJmb28iOiJiYXIiLCJleHAiOjEzOTMyODY4OTMsImlhdCI6MTM5MzI2ODg5M30.fake_signature"

// Invalid tokens
let malformedToken = "not.a.valid.token"

// =============================================================================
// Tests
// =============================================================================

describe "JwtDecode.decode" (fun () ->

    it "decodes a valid token payload" (fun () ->
        let payload = JwtDecode.decode validToken
        expect(payload.sub).toEqual(Some "1234567890")
        expect(payload.iat).toEqual(Some 1516239022.0)
    )
)

describe "JwtDecode.decodeAs" (fun () ->

    it "decodes with custom type" (fun () ->
        let payload = JwtDecode.decodeAs<{| sub: string; name: string; iat: float |}> validToken
        expect(payload.sub).toBe "1234567890"
        expect(payload.name).toBe "John Doe"
    )
)

describe "JwtDecode.decodeHeader" (fun () ->

    it "decodes token header" (fun () ->
        let header = JwtDecode.decodeHeader validToken
        expect(header.alg).toEqual(Some "HS256")
        expect(header.typ).toEqual(Some "JWT")
    )

    it "decodes header with kid" (fun () ->
        let header = JwtDecode.decodeHeader tokenWithKid
        expect(header.kid).toEqual(Some "key-123")
    )
)

describe "JwtDecode error handling" (fun () ->

    it "throws InvalidTokenError for malformed token" (fun () ->
        expect(fun () -> JwtDecode.decode malformedToken |> ignore).toThrow()
    )

    it "throws for empty string" (fun () ->
        expect(fun () -> JwtDecode.decode "" |> ignore).toThrow()
    )
)
