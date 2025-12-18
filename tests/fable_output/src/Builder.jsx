import { class_type } from "../fable_modules/fable-library-js.4.28.0/Reflection.js";
import { toArray, append, ofArray, singleton, empty } from "../fable_modules/fable-library-js.4.28.0/List.js";
import { item, equalsWith } from "../fable_modules/fable-library-js.4.28.0/Array.js";
import { defaultOf, equals } from "../fable_modules/fable-library-js.4.28.0/Util.js";

export class ElementBuilder {
    constructor(render) {
        this.render = render;
    }
}

export function ElementBuilder_$reflection() {
    return class_type("TakinProfit.Fable.Solid.Ionic.ElementBuilder", undefined, ElementBuilder);
}

export function ElementBuilder_$ctor_292A5674(render) {
    return new ElementBuilder(render);
}

/**
 * Start with empty children list
 */
export function ElementBuilder__Zero(_) {
    return empty();
}

/**
 * Yield a JSX element child
 */
export function ElementBuilder__Yield_Z7BC2E9FD(_, x) {
    return singleton(x);
}

/**
 * Yield text content as a child
 */
export function ElementBuilder__Yield_Z721C83C5(_, x) {
    return singleton(x);
}

/**
 * Yield reactive int accessor (signal)
 */
export function ElementBuilder__Yield_Z724FA04A(_, accessor) {
    return singleton(accessor);
}

/**
 * Yield reactive string accessor (signal)
 */
export function ElementBuilder__Yield_5106B011(_, accessor) {
    return singleton(accessor);
}

/**
 * Yield reactive float accessor (signal)
 */
export function ElementBuilder__Yield_2B8B0091(_, accessor) {
    return singleton(accessor);
}

/**
 * Yield multiple children from a sequence
 */
export function ElementBuilder__YieldFrom_8AFD0E1(_, xs) {
    return xs;
}

/**
 * Yield multiple children from an array
 */
export function ElementBuilder__YieldFrom_Z3D92E378(_, xs) {
    return ofArray(xs);
}

/**
 * Combine two child lists
 */
export function ElementBuilder__Combine_697E68CA(_, a, b) {
    return append(a, b());
}

/**
 * Delay computation
 */
export function ElementBuilder__Delay_77D785CB(_, f) {
    return f;
}

/**
 * Execute the builder and render the element
 */
export function ElementBuilder__Run_77D785CB(_, f) {
    return _.render(f());
}

/**
 * Helper to wrap children as a fragment for JSX interpolation.
 * Handles empty, single, and multiple children cases.
 */
export function BuilderHelpers_frag(items) {
    const arr = toArray(items);
    if (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) {
        return <></>;
    }
    else if (!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) {
        return item(0, arr);
    }
    else {
        return <>{arr}</>;
    }
}

