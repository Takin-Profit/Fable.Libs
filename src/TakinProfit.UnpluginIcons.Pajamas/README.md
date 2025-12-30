# TakinProfit.UnpluginIcons.Pajamas

Fable bindings for [Pajamas](https://icon-sets.iconify.design/pajamas/) icons (410 icons) via [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons.Pajamas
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
open TakinProfit.UnpluginIcons.Pajamas

// abuse
Pajamas.abuse()
Pajamas.abuse(width = "2em", color = "blue")

// accessibility
Pajamas.accessibility()
Pajamas.accessibility(width = "2em", color = "blue")

// account
Pajamas.account()
Pajamas.account(width = "2em", color = "blue")

```

## Available Icons

This package includes 410 icons. Browse all icons at:
https://icon-sets.iconify.design/pajamas/
