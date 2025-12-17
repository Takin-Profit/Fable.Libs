// Global test setup for Bun tests
// Sets up jsdom for DOM testing

import { JSDOM } from "jsdom";

// Create a basic DOM environment
const dom = new JSDOM("<!DOCTYPE html><html><body></body></html>", {
  url: "http://localhost",
  pretendToBeVisual: true,
});

// Set global DOM objects
globalThis.document = dom.window.document;
globalThis.window = dom.window as unknown as Window & typeof globalThis;
globalThis.HTMLElement = dom.window.HTMLElement;
globalThis.Element = dom.window.Element;
globalThis.Node = dom.window.Node;
globalThis.Text = dom.window.Text;

// Console log for debugging
console.log("✓ Test environment initialized with jsdom");
