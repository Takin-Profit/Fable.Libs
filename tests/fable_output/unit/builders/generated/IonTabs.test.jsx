import { expect, it, describe } from "bun:test";
import { Ion_tabs_Z5197B28B } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.tabs", () => {
    it("creates an ion-tabs element", () => {
        let el;
        const builder$0040 = Ion_tabs_Z5197B28B();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("handles ionTabsDidChange event", () => {
        let handled = false;
        let el_1;
        const builder$0040_1 = Ion_tabs_Z5197B28B((_arg) => {
            handled = true;
        });
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("handles ionTabsWillChange event", () => {
        let handled_1 = false;
        let el_2;
        const builder$0040_2 = Ion_tabs_Z5197B28B(undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
});

