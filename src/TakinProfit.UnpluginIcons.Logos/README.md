# TakinProfit.UnpluginIcons.Logos

Fable bindings for [Logos](https://icon-sets.iconify.design/logos/) icons (1837 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Logos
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
open TakinProfit.UnpluginIcons.Logos

// 100tb
Logos._100tb()
Logos._100tb(width = "2em", color = "blue")

// 500px
Logos._500px()
Logos._500px(width = "2em", color = "blue")

// active-campaign
Logos.activeCampaign()
Logos.activeCampaign(width = "2em", color = "blue")

```

## Available Icons

This package includes 1837 icons. Browse all icons at:
https://icon-sets.iconify.design/logos/
