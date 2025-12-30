# TakinProfit.UnpluginIcons.CryptocurrencyColor

Fable bindings for [CryptocurrencyColor](https://icon-sets.iconify.design/cryptocurrency-color/) icons (483 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.CryptocurrencyColor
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
open TakinProfit.UnpluginIcons.CryptocurrencyColor

// 0xbtc
CryptocurrencyColor._0xbtc()
CryptocurrencyColor._0xbtc(width = "2em", color = "blue")

// 1inch
CryptocurrencyColor._1inch()
CryptocurrencyColor._1inch(width = "2em", color = "blue")

// 2give
CryptocurrencyColor._2give()
CryptocurrencyColor._2give(width = "2em", color = "blue")

```

## Available Icons

This package includes 483 icons. Browse all icons at:
https://icon-sets.iconify.design/cryptocurrency-color/
