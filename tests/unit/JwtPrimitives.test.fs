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

describe "JwtPrimitives.useJwt" (fun () ->

    it "decodes valid token payload" (fun () ->
        Solid.createRoot (fun _ ->
            let token, _ = Solid.createSignal validToken
            let jwt = JwtPrimitives.useJwtSimple token

            match jwt.Payload() with
            | Ok payload ->
                expect(payload.sub).toEqual(Some "1234567890")
            | Error _ ->
                failwith "Expected Ok payload"
        )
    )

    it "decodes valid token header" (fun () ->
        Solid.createRoot (fun _ ->
            let token, _ = Solid.createSignal validToken
            let jwt = JwtPrimitives.useJwtSimple token

            match jwt.Header() with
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
            let jwt = JwtPrimitives.useJwtSimple token

            match jwt.Payload() with
            | Ok _ -> failwith "Expected Error"
            | Error () -> expect(true).toBe true
        )
    )

    it "reactively updates when token changes" (fun () ->
        Solid.createRoot (fun _ ->
            let token, setToken = Solid.createSignal validToken
            let jwt = JwtPrimitives.useJwtSimple token

            // Initial value
            match jwt.Payload() with
            | Ok p1 -> expect(p1.sub).toEqual(Some "1234567890")
            | Error _ -> failwith "Expected Ok"

            // Change token
            setToken expiredToken

            // Should reflect new token
            match jwt.Payload() with
            | Ok p2 -> expect(p2.sub).toEqual(Some "user456")
            | Error _ -> failwith "Expected Ok after update"
        )
    )

    it "calls onError callback on decode failure" (fun () ->
        Solid.createRoot (fun _ ->
            let mutable errorCalled = false
            let options: UseJwtOptions<unit> = {
                FallbackValue = ()
                OnError = Some (fun _ -> errorCalled <- true)
            }

            let token, _ = Solid.createSignal malformedToken
            let jwt = JwtPrimitives.useJwtStandard token options

            // Access payload to trigger decode
            let _ = jwt.Payload()

            expect(errorCalled).toBe true
        )
    )
)

// =============================================================================
// Utility Function Tests
// =============================================================================

describe "JwtPrimitives.isExpired" (fun () ->

    it "returns true for expired token" (fun () ->
        let payload = JwtDecode.decode expiredToken
        let result = JwtPrimitives.isExpired payload
        expect(result).toBe true
    )

    it "returns false for future token" (fun () ->
        let payload = JwtDecode.decode futureToken
        let result = JwtPrimitives.isExpired payload
        expect(result).toBe false
    )

    it "returns true for token without exp" (fun () ->
        let payload = JwtDecode.decode validToken
        let result = JwtPrimitives.isExpired payload
        expect(result).toBe true
    )
)

describe "JwtPrimitives.getTimeToExpiry" (fun () ->

    it "returns zero for expired token" (fun () ->
        let payload = JwtDecode.decode expiredToken
        let result = JwtPrimitives.getTimeToExpiry payload
        expect(result).toEqual TimeSpan.Zero
    )

    it "returns positive time for future token" (fun () ->
        let payload = JwtDecode.decode futureToken
        let result = JwtPrimitives.getTimeToExpiry payload
        expect(result > TimeSpan.Zero).toBe true
    )

    it "returns zero for token without exp" (fun () ->
        let payload = JwtDecode.decode validToken
        let result = JwtPrimitives.getTimeToExpiry payload
        expect(result).toEqual TimeSpan.Zero
    )
)

describe "JwtPrimitives.isTokenExpired" (fun () ->

    it "returns true for expired token string" (fun () ->
        expect(JwtPrimitives.isTokenExpired expiredToken).toBe true
    )

    it "returns false for future token string" (fun () ->
        expect(JwtPrimitives.isTokenExpired futureToken).toBe false
    )

    it "returns true for malformed token" (fun () ->
        expect(JwtPrimitives.isTokenExpired malformedToken).toBe true
    )
)

// =============================================================================
// Reactive Accessor Tests
// =============================================================================

describe "JwtPrimitives.createExpiredAccessor" (fun () ->

    it "returns reactive expiration status" (fun () ->
        Solid.createRoot (fun _ ->
            let token, setToken = Solid.createSignal futureToken
            let isExpired = JwtPrimitives.createExpiredAccessor token

            // Future token is not expired
            expect(isExpired()).toBe false

            // Change to expired token
            setToken expiredToken

            // Should now be expired
            expect(isExpired()).toBe true
        )
    )
)

describe "JwtPrimitives.createTimeToExpiryAccessor" (fun () ->

    it "returns reactive time to expiry" (fun () ->
        Solid.createRoot (fun _ ->
            let token, setToken = Solid.createSignal futureToken
            let timeToExpiry = JwtPrimitives.createTimeToExpiryAccessor token

            // Future token has positive time
            expect(timeToExpiry() > TimeSpan.Zero).toBe true

            // Change to expired token
            setToken expiredToken

            // Expired token has zero time
            expect(timeToExpiry()).toEqual TimeSpan.Zero
        )
    )
)
