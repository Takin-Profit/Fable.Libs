import { expect, it, describe } from "bun:test";
import { Ion_refresherContent_7B7ED315 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.refresherContent", () => {
    it("creates an ion-refresher-content element", () => {
        let el;
        const builder$0040 = Ion_refresherContent_7B7ED315();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets pullingIcon property", () => {
        let el_1;
        const builder$0040_1 = Ion_refresherContent_7B7ED315("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets pullingText property", () => {
        let el_2;
        const builder$0040_2 = Ion_refresherContent_7B7ED315(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets refreshingSpinner property", () => {
        let el_3;
        const builder$0040_3 = Ion_refresherContent_7B7ED315(undefined, undefined, "test-value");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets refreshingText property", () => {
        let el_4;
        const builder$0040_4 = Ion_refresherContent_7B7ED315(undefined, undefined, undefined, "test-value");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
});

