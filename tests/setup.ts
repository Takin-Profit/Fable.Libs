/**
 * Vitest setup file for Ionic/Solid.js tests
 * 
 * This file runs before each test file and sets up the test environment
 * to handle Ionic components that use Stencil's CSS registration.
 */

// Mock CSSStyleSheet.replaceSync if it doesn't exist or fails
// This is needed because Ionic components use Stencil which tries to register CSS
// and happy-dom doesn't fully support this functionality
if (typeof CSSStyleSheet !== 'undefined') {
  const originalReplaceSync = CSSStyleSheet.prototype.replaceSync;
  CSSStyleSheet.prototype.replaceSync = function(text: string) {
    try {
      // Try the original implementation first
      if (text !== undefined && text !== null) {
        return originalReplaceSync.call(this, text);
      }
    } catch {
      // Silently ignore CSS parsing errors in tests
      // These don't affect the component rendering tests
    }
  };
}

// Mock adoptedStyleSheets if needed
if (typeof document !== 'undefined' && !document.adoptedStyleSheets) {
  Object.defineProperty(document, 'adoptedStyleSheets', {
    value: [],
    writable: true,
    configurable: true,
  });
}

// Mock ShadowRoot.adoptedStyleSheets for web components
if (typeof ShadowRoot !== 'undefined') {
  const originalAttachShadow = Element.prototype.attachShadow;
  Element.prototype.attachShadow = function(init: ShadowRootInit) {
    const shadowRoot = originalAttachShadow.call(this, init);
    if (!('adoptedStyleSheets' in shadowRoot)) {
      Object.defineProperty(shadowRoot, 'adoptedStyleSheets', {
        value: [],
        writable: true,
        configurable: true,
      });
    }
    return shadowRoot;
  };
}

// Suppress console warnings for Solid.js computations outside createRoot
// These are expected in unit tests and don't indicate actual problems
const originalWarn = console.warn;
console.warn = (...args: unknown[]) => {
  const message = args[0];
  if (typeof message === 'string' && 
      message.includes('computations created outside a `createRoot` or `render`')) {
    return; // Suppress this specific warning
  }
  originalWarn.apply(console, args);
};

// Suppress console errors from Stencil/Ionic components that need browser APIs
// not fully available in happy-dom (like document.dir for RTL detection)
const originalError = console.error;
console.error = (...args: unknown[]) => {
  const message = args[0];
  // Suppress Stencil internal errors in tests
  if (typeof message === 'string' || message instanceof Error) {
    const msgStr = message instanceof Error ? message.message : message;
    if (msgStr.includes('Cannot read properties of undefined') ||
        msgStr.includes('isRTL') ||
        msgStr.includes('toLowerCase')) {
      return; // Suppress these known happy-dom limitations
    }
  }
  originalError.apply(console, args);
};

// Handle unhandled rejections from Stencil/Ionic components
// These occur when components try to use browser APIs not available in happy-dom
if (typeof process !== 'undefined') {
  process.on('unhandledRejection', (reason: unknown) => {
    const message = reason instanceof Error ? reason.message : String(reason);
    // Suppress known Stencil/Ionic errors in happy-dom
    if (message.includes('toLowerCase') || 
        message.includes('isRTL') ||
        message.includes('Cannot read properties of undefined')) {
      return; // Suppress silently
    }
    // Log other unhandled rejections
    console.error('Unhandled rejection:', reason);
  });
}

export {};
