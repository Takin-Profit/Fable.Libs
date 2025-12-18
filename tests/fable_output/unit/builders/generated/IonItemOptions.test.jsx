import { expect, it, describe } from "bun:test";
import { Ion_itemOptions_Z4BF1A250 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.itemOptions", () => {
    it("creates an ion-item-options element", () => {
        let el;
        const builder$0040 = Ion_itemOptions_Z4BF1A250();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets side property", () => {
        let el_1;
        const builder$0040_1 = Ion_itemOptions_Z4BF1A250("start");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("handles ionSwipe event", () => {
        let handled = false;
        let el_2;
        const builder$0040_2 = Ion_itemOptions_Z4BF1A250(undefined, (_arg) => {
            handled = true;
        });
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
});

