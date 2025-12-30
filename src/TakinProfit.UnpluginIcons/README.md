# TakinProfit.UnpluginIcons

Core Fable bindings for [unplugin-icons](https://github.com/unplugin/unplugin-icons).

## Installation

```bash
dotnet add package TakinProfit.UnpluginIcons
```

For type-safe icons, also install collection packages:
```bash
dotnet add package TakinProfit.UnpluginIcons.Mdi
dotnet add package TakinProfit.UnpluginIcons.Tabler
# etc.
```

## Vite Configuration

```typescript
// vite.config.ts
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

### Type-safe (recommended)
```fsharp
open TakinProfit.UnpluginIcons.Mdi

Mdi.home()
Mdi.settings(width = "2em", color = "red")
```

### Dynamic (fallback)
```fsharp
open TakinProfit.UnpluginIcons

Icon.icon("mdi", iconName, width = "1.5em")
```
