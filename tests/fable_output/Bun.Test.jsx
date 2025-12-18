import { expect } from "bun:test";

/**
 * String expectation helper
 */
export function Expect_expectString(value) {
    return expect(value);
}

/**
 * Check if element has attribute
 */
export function DomTest_hasAttribute(attrName, el) {
    return el.hasAttribute(attrName);
}

/**
 * Get attribute value
 */
export function DomTest_getAttribute(attrName, el) {
    return el.getAttribute(attrName);
}

/**
 * Check tag name
 */
export function DomTest_hasTagName(expected, el) {
    return el.tagName.toLowerCase() === expected.toLowerCase();
}

/**
 * Get element's outer HTML
 */
export function DomTest_outerHTML(el) {
    return el.outerHTML;
}

/**
 * Get element's inner HTML
 */
export function DomTest_innerHTML(el) {
    return el.innerHTML;
}

/**
 * Get element's text content
 */
export function DomTest_textContent(el) {
    return el.textContent;
}

/**
 * Count children
 */
export function DomTest_childCount(el) {
    return el.childElementCount;
}

