import { expect, it, describe } from "bun:test";
import { Ion_segmentButton_ZA2E9EBC } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.segmentButton", () => {
    it("creates an ion-segment-button element", () => {
        let el;
        const builder$0040 = Ion_segmentButton_ZA2E9EBC();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets contentId property", () => {
        let el_1;
        const builder$0040_1 = Ion_segmentButton_ZA2E9EBC("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_2;
        const builder$0040_2 = Ion_segmentButton_ZA2E9EBC(undefined, true);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets layout property", () => {
        let el_3;
        const builder$0040_3 = Ion_segmentButton_ZA2E9EBC(undefined, undefined, "icon-top");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets mode property", () => {
        let el_4;
        const builder$0040_4 = Ion_segmentButton_ZA2E9EBC(undefined, undefined, undefined, "ios");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets type property", () => {
        let el_5;
        const builder$0040_5 = Ion_segmentButton_ZA2E9EBC(undefined, undefined, undefined, undefined, "button");
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets value property", () => {
        let el_6;
        const builder$0040_6 = Ion_segmentButton_ZA2E9EBC(undefined, undefined, undefined, undefined, undefined, 42);
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
});

