import { expect, it, describe } from "bun:test";
import { Ion_accordion_Z2764B3EB } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.accordion", () => {
    it("creates an ion-accordion element", () => {
        let el;
        const builder$0040 = Ion_accordion_Z2764B3EB();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_1;
        const builder$0040_1 = Ion_accordion_Z2764B3EB(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets mode property", () => {
        let el_2;
        const builder$0040_2 = Ion_accordion_Z2764B3EB(undefined, "ios");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets readonly property", () => {
        let el_3;
        const builder$0040_3 = Ion_accordion_Z2764B3EB(undefined, undefined, true);
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets toggleIcon property", () => {
        let el_4;
        const builder$0040_4 = Ion_accordion_Z2764B3EB(undefined, undefined, undefined, "test-value");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets toggleIconSlot property", () => {
        let el_5;
        const builder$0040_5 = Ion_accordion_Z2764B3EB(undefined, undefined, undefined, undefined, "end");
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets value property", () => {
        let el_6;
        const builder$0040_6 = Ion_accordion_Z2764B3EB(undefined, undefined, undefined, undefined, undefined, "test-value");
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
});

