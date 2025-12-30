# TakinProfit.UnpluginIcons.FaBrands

Fable bindings for [FaBrands](https://icon-sets.iconify.design/fa-brands/) icons (457 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.FaBrands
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
open TakinProfit.UnpluginIcons.FaBrands

// 500px
FaBrands._500px()
FaBrands._500px(width = "2em", color = "blue")

// accusoft
FaBrands.accusoft()
FaBrands.accusoft(width = "2em", color = "blue")

// adn
FaBrands.adn()
FaBrands.adn(width = "2em", color = "blue")

```

## Available Icons

This package includes 457 icons. Browse all icons at:
https://icon-sets.iconify.design/fa-brands/
