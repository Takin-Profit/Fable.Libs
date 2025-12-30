# TakinProfit.UnpluginIcons.TokenBranded

Fable bindings for [TokenBranded](https://icon-sets.iconify.design/token-branded/) icons (2019 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.TokenBranded
```

## Vite Configuration

Ensure unplugin-icons is configured in your `vite.config.ts`:

```typescript
import Icons from 'unplugin-icons/vite'

export default {
  plugins: [
    Icons({
      compiler: 'solid', // or 'react', 'vue3', etc.
      autoInstall: true
    })
  ]
}
```

## Usage

```fsharp
open TakinProfit.UnpluginIcons.TokenBranded

// 0x0
TokenBranded._0x0()
TokenBranded._0x0(width = "2em", color = "blue")

// 0xgas
TokenBranded._0xgas()
TokenBranded._0xgas(width = "2em", color = "blue")

// 10set
TokenBranded._10set()
TokenBranded._10set(width = "2em", color = "blue")

```

## Available Icons

This package includes 2019 icons. Browse all icons at:
https://icon-sets.iconify.design/token-branded/
