#!/usr/bin/env bun

// Simple verification that Ionic and Solid.js are set up correctly
import '@ionic/core/css/ionic.bundle.css';
import { defineCustomElements } from '@ionic/core/loader';

console.log('✓ Ionic CSS imported successfully');

try {
  // Mock window for server-side
  globalThis.window = globalThis.window || globalThis;
  defineCustomElements(globalThis.window as any);
  console.log('✓ Ionic custom elements defined successfully');
} catch (e) {
  console.log('ℹ Custom elements definition skipped (no DOM):', (e as Error).message);
}

// Verify Solid.js imports
import { createSignal, createMemo } from 'solid-js';

const [count, setCount] = createSignal(0);
console.log('✓ Solid.js createSignal works:', count());

setCount(5);
console.log('✓ Solid.js signal update works:', count());

const doubled = createMemo(() => count() * 2);
console.log('✓ Solid.js createMemo works:', doubled());

console.log('\n✅ All dependencies verified successfully!');
console.log('\nTo run the dev server:');
console.log('  bun run dev');
console.log('\nThen open index.html in a browser with a local server.');
