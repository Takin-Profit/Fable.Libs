/// Tests for Solid.js JWT primitives
module TakinProfit.Solid.Primitives.Jwt.Tests

open System
open TakinProfit.Solid
open TakinProfit.Solid.Primitives.Jwt
open TakinProfit.JwtDecode
open TakinProfit.Vitest

// =============================================================================
// Test Tokens
// =============================================================================

// Header: {"alg":"HS256","typ":"JWT"}
// Payload: {"sub":"1234567890","name":"John Doe","iat":1516239022}
let validToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ.SflKxwRJSMeKKF2QT4fwpMeJf36POk6yJV_adQssw5c"

// Header: {"alg":"HS256","typ":"JWT","kid":"key-123"}
// Payload: {"sub":"user456","exp":1393286893,"iat":1393268893} - expired (Feb 2014)
let expiredToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCIsImtpZCI6ImtleS0xMjMifQ.eyJzdWIiOiJ1c2VyNDU2IiwiZXhwIjoxMzkzMjg2ODkzLCJpYXQiOjEzOTMyNjg4OTN9.fake_sig"

// Header: {"alg":"HS256","typ":"JWT"}
// Payload: {"sub":"future","exp":9999999999} - expires Nov 2286
let futureToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJmdXR1cmUiLCJleHAiOjk5OTk5OTk5OTl9.test_sig"

let malformedToken = "not.a.valid.token"

// =============================================================================
// useJwt Tests
// =============================================================================

describe "useJwt" (fun () ->

    it "decodes valid token payload" (fun () ->
        Solid.createRoot (fun _ ->
            let token, _ = Solid.createSignal validToken
            let jwt = useJwt<JwtPayload, JwtHeader, unit> token { fallbackValue = (); onError = None }

            match jwt.payload() with
            | Ok payload ->
                expect(payload.sub).toEqual(Some "1234567890")
            | Error _ ->
                failwith "Expected Ok payload"
        )
    )

    it "decodes valid token header" (fun () ->
        Solid.createRoot (fun _ ->
            let token, _ = Solid.createSignal validToken
            let jwt = useJwt<JwtPayload, JwtHeader, unit> token { fallbackValue = (); onError = None }

            match jwt.header() with
            | Ok header ->
                expect(header.alg).toEqual(Some "HS256")
                expect(header.typ).toEqual(Some "JWT")
            | Error _ ->
                failwith "Expected Ok header"
        )
    )

    it "returns error for malformed token" (fun () ->
        Solid.createRoot (fun _ ->
            let token, _ = Solid.createSignal malformedToken
            let jwt = useJwt<JwtPayload, JwtHeader, unit> token { fallbackValue = (); onError = None }

            match jwt.payload() with
            | Ok _ -> failwith "Expected Error"
            | Error () -> expect(true).toBe true
        )
    )

    it "reactively updates when token changes" (fun () ->
        Solid.createRoot (fun _ ->
            let token, setToken = Solid.createSignal validToken
            let jwt = useJwt<JwtPayload, JwtHeader, unit> token { fallbackValue = (); onError = None }

            // Initial value
            match jwt.payload() with
            | Ok p1 -> expect(p1.sub).toEqual(Some "1234567890")
            | Error _ -> failwith "Expected Ok"

            // Change token
            setToken expiredToken

            // Should reflect new token
            match jwt.payload() with
            | Ok p2 -> expect(p2.sub).toEqual(Some "user456")
            | Error _ -> failwith "Expected Ok after update"
        )
    )

    it "calls onError callback on decode failure" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable errorCalled = false
            let options: UseJwtOptions<unit> = {
                fallbackValue = ()
                onError = Some (fun _ -> errorCalled <- true)
            }

            let token, _ = Solid.createSignal malformedToken
            let jwt = useJwt<JwtPayload, JwtHeader, unit> token options

            // Access payload to trigger decode
            let _ = jwt.payload()

            expect(errorCalled).toBe true
        )
    )
)

// =============================================================================
// Utility Function Tests
// =============================================================================

describe "isJwtExpired" (fun () ->

    it "returns true for expired token" (fun () ->
        let payload = JwtDecode.decode expiredToken
        let result = isJwtExpired payload
        expect(result).toBe true
    )

    it "returns false for future token" (fun () ->
        let payload = JwtDecode.decode futureToken
        let result = isJwtExpired payload
        expect(result).toBe false
    )

    it "returns true for token without exp" (fun () ->
        let payload = JwtDecode.decode validToken
        let result = isJwtExpired payload
        expect(result).toBe true
    )
)

describe "getJwtTimeToExpiry" (fun () ->

    it "returns zero for expired token" (fun () ->
        let payload = JwtDecode.decode expiredToken
        let result = getJwtTimeToExpiry payload
        expect(result).toBe 0.0
    )

    it "returns positive time for future token" (fun () ->
        let payload = JwtDecode.decode futureToken
        let result = getJwtTimeToExpiry payload
        expect(result > 0.0).toBe true
    )

    it "returns zero for token without exp" (fun () ->
        let payload = JwtDecode.decode validToken
        let result = getJwtTimeToExpiry payload
        expect(result).toBe 0.0
    )
)
