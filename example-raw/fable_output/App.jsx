import { initialize } from "@ionic/core/components";
import { defineCustomElement } from "@ionic/core/components/ion-app";
import { defineCustomElement as defineCustomElement_1 } from "@ionic/core/components/ion-content";
import { defineCustomElement as defineCustomElement_2 } from "@ionic/core/components/ion-button";
import { defineCustomElement as defineCustomElement_3 } from "@ionic/core/components/ion-badge";
import { defineCustomElement as defineCustomElement_4 } from "@ionic/core/components/ion-header";
import { defineCustomElement as defineCustomElement_5 } from "@ionic/core/components/ion-toolbar";
import { defineCustomElement as defineCustomElement_6 } from "@ionic/core/components/ion-title";
import { defineCustomElement as defineCustomElement_7 } from "@ionic/core/components/ion-card";
import { defineCustomElement as defineCustomElement_8 } from "@ionic/core/components/ion-card-header";
import { defineCustomElement as defineCustomElement_9 } from "@ionic/core/components/ion-card-title";
import { defineCustomElement as defineCustomElement_10 } from "@ionic/core/components/ion-card-content";
import { class_type } from "./fable_modules/fable-library-js.4.28.0/Reflection.js";
import { toArray, append, singleton, empty } from "./fable_modules/fable-library-js.4.28.0/List.js";
import { item, equalsWith } from "./fable_modules/fable-library-js.4.28.0/Array.js";
import { defaultOf, equals } from "./fable_modules/fable-library-js.4.28.0/Util.js";
import { createSignal } from "solid-js";
import { render as render_1 } from "solid-js/web";

export function setupIonic() {
    initialize({});
    defineCustomElement();
    defineCustomElement_1();
    defineCustomElement_2();
    defineCustomElement_3();
    defineCustomElement_4();
    defineCustomElement_5();
    defineCustomElement_6();
    defineCustomElement_7();
    defineCustomElement_8();
    defineCustomElement_9();
    defineCustomElement_10();
}

export class ElementBuilder {
    constructor(render) {
        this.render = render;
    }
}

export function ElementBuilder_$reflection() {
    return class_type("App.ElementBuilder", undefined, ElementBuilder);
}

export function ElementBuilder_$ctor_292A5674(render) {
    return new ElementBuilder(render);
}

export function ElementBuilder__Zero(_) {
    return empty();
}

export function ElementBuilder__Yield_Z7BC2E9FD(_, x) {
    return singleton(x);
}

export function ElementBuilder__Yield_Z721C83C5(_, x) {
    return singleton(x);
}

export function ElementBuilder__Yield_Z724FA04A(_, accessor) {
    return singleton(accessor);
}

export function ElementBuilder__Yield_5106B011(_, accessor) {
    return singleton(accessor);
}

export function ElementBuilder__YieldFrom_8AFD0E1(_, xs) {
    return xs;
}

export function ElementBuilder__Combine_697E68CA(_, a, b) {
    return append(a, b());
}

export function ElementBuilder__Delay_77D785CB(_, f) {
    return f;
}

export function ElementBuilder__Run_77D785CB(_, f) {
    return _.render(f());
}

export class Ion {
    constructor() {
    }
}

export function Ion_$reflection() {
    return class_type("App.Ion", undefined, Ion);
}

/**
 * ion-app component
 */
export function Ion_get_app() {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-app>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-app>;
    });
}

/**
 * ion-header component
 */
export function Ion_get_header() {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-header>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-header>;
    });
}

/**
 * ion-toolbar component
 */
export function Ion_toolbar_6DFDD678(color) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-toolbar prop:color={color}>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-toolbar>;
    });
}

/**
 * ion-title component
 */
export function Ion_get_title() {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-title>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-title>;
    });
}

/**
 * ion-content component
 */
export function Ion_content_6DFDD678(class$0027) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-content class={class$0027}>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-content>;
    });
}

/**
 * ion-card component
 */
export function Ion_card_66CF920(button, disabled) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-card prop:button={button} prop:disabled={disabled}>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-card>;
    });
}

/**
 * ion-card-header component
 */
export function Ion_cardHeader_6FCE9E49(translucent) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-card-header prop:translucent={translucent}>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-card-header>;
    });
}

/**
 * ion-card-title component
 */
export function Ion_get_cardTitle() {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-card-title>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-card-title>;
    });
}

/**
 * ion-card-content component
 */
export function Ion_get_cardContent() {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-card-content>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-card-content>;
    });
}

/**
 * ion-button component
 */
export function Ion_button_5E2128EF(color, disabled, expand, fill, size, onClick) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return             <ion-button
                prop:color={color}
                prop:disabled={disabled}
                prop:expand={expand}
                prop:fill={fill}
                prop:size={size}
                on:click={onClick}>
                {(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}
            </ion-button>
        ;
    });
}

/**
 * ion-badge component
 */
export function Ion_badge_6DFDD678(color) {
    return ElementBuilder_$ctor_292A5674((children) => {
        let arr;
        return <ion-badge prop:color={color}>{(arr = toArray(children), (!equalsWith(equals, arr, defaultOf()) && (arr.length === 0)) ? <></> : ((!equalsWith(equals, arr, defaultOf()) && (arr.length === 1)) ? item(0, arr) : <>{arr}</>))}</ion-badge>;
    });
}

export function App() {
    const patternInput = createSignal(0);
    const setCount = patternInput[1];
    const count = patternInput[0];
    const builder$0040 = Ion_get_app();
    return ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => {
        let builder$0040_1;
        return ElementBuilder__Combine_697E68CA(builder$0040, ElementBuilder__Yield_Z7BC2E9FD(builder$0040, (builder$0040_1 = Ion_get_header(), ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => {
            let builder$0040_2;
            return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_1, (builder$0040_2 = Ion_toolbar_6DFDD678(), ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => {
                let builder$0040_3;
                return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_2, (builder$0040_3 = Ion_get_title(), ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "Counter Demo")))));
            }))));
        })))), ElementBuilder__Delay_77D785CB(builder$0040, () => {
            let builder$0040_4;
            return ElementBuilder__Yield_Z7BC2E9FD(builder$0040, (builder$0040_4 = Ion_content_6DFDD678("ion-padding"), ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => {
                let builder$0040_5;
                return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_4, (builder$0040_5 = Ion_card_66CF920(), ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => {
                    let builder$0040_6;
                    return ElementBuilder__Combine_697E68CA(builder$0040_5, ElementBuilder__Yield_Z7BC2E9FD(builder$0040_5, (builder$0040_6 = Ion_cardHeader_6FCE9E49(), ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => {
                        let builder$0040_7;
                        return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_6, (builder$0040_7 = Ion_get_cardTitle(), ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "Ionic + Solid + Fable")))));
                    })))), ElementBuilder__Delay_77D785CB(builder$0040_5, () => {
                        let builder$0040_8;
                        return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_5, (builder$0040_8 = Ion_get_cardContent(), ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Combine_697E68CA(builder$0040_8, ElementBuilder__Yield_Z724FA04A(builder$0040_8, count), ElementBuilder__Delay_77D785CB(builder$0040_8, () => {
                            let builder$0040_9;
                            return ElementBuilder__Combine_697E68CA(builder$0040_8, ElementBuilder__Yield_Z7BC2E9FD(builder$0040_8, (builder$0040_9 = Ion_badge_6DFDD678("primary"), ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z724FA04A(builder$0040_9, count))))), ElementBuilder__Delay_77D785CB(builder$0040_8, () => {
                                let builder$0040_10;
                                return ElementBuilder__Combine_697E68CA(builder$0040_8, ElementBuilder__Yield_Z7BC2E9FD(builder$0040_8, (builder$0040_10 = Ion_button_5E2128EF("primary", undefined, undefined, undefined, undefined, (_arg) => {
                                    setCount(count() + 1);
                                }), ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "Increment"))))), ElementBuilder__Delay_77D785CB(builder$0040_8, () => {
                                    let builder$0040_11;
                                    return ElementBuilder__Combine_697E68CA(builder$0040_8, ElementBuilder__Yield_Z7BC2E9FD(builder$0040_8, (builder$0040_11 = Ion_button_5E2128EF("danger", undefined, undefined, undefined, undefined, (_arg_1) => {
                                        setCount(count() - 1);
                                    }), ElementBuilder__Run_77D785CB(builder$0040_11, ElementBuilder__Delay_77D785CB(builder$0040_11, () => ElementBuilder__Yield_Z721C83C5(builder$0040_11, "Decrement"))))), ElementBuilder__Delay_77D785CB(builder$0040_8, () => {
                                        let builder$0040_12;
                                        return ElementBuilder__Yield_Z7BC2E9FD(builder$0040_8, (builder$0040_12 = Ion_button_5E2128EF("medium", undefined, undefined, undefined, undefined, (_arg_2) => {
                                            setCount(0);
                                        }), ElementBuilder__Run_77D785CB(builder$0040_12, ElementBuilder__Delay_77D785CB(builder$0040_12, () => ElementBuilder__Yield_Z721C83C5(builder$0040_12, "Reset")))));
                                    }));
                                }));
                            }));
                        }))))));
                    }));
                }))));
            }))));
        }));
    }));
}

export function main() {
    setupIonic();
    render_1(() => <App></App>, document.getElementById("app"));
}

main();

