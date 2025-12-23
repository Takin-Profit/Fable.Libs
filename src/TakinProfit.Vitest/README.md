# TakinProfit.Vitest

Fable bindings for [Vitest](https://vitest.dev/) - modern testing framework.

## Installation

```bash
dotnet add package TakinProfit.Vitest
femto --resolve
```

## Quick Start

```fsharp
open TakinProfit.Vitest

describe "My Tests" (fun () ->
    it "should work" (fun () ->
        expect(1 + 1).toBe(2)
    )

    itAsync "should handle async" (fun () -> promise {
        let! result = fetchData()
        expect(result).toBeTruthy()
    })
)
```

## API

### describe / it

```fsharp
describe "Suite Name" (fun () ->
    it "test case" (fun () ->
        // assertions
    )
)
```

### Async Tests

```fsharp
itAsync "async test" (fun () -> promise {
    let! data = asyncOperation()
    expect(data).toEqual(expected)
})
```

### Expectations

```fsharp
expect(value).toBe(expected)
expect(value).toEqual(expected)
expect(value).toBeTruthy()
expect(value).toBeFalsy()
expect(fn).toThrow()
```

## License

MIT
