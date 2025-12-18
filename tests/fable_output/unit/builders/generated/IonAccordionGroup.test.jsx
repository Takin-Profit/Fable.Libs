import { expect, it, describe } from "bun:test";
import { Ion_accordionGroup_Z600BE90 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.accordionGroup", () => {
    it("creates an ion-accordion-group element", () => {
        let el;
        const builder$0040 = Ion_accordionGroup_Z600BE90();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets animated property", () => {
        let el_1;
        const builder$0040_1 = Ion_accordionGroup_Z600BE90(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_2;
        const builder$0040_2 = Ion_accordionGroup_Z600BE90(undefined, true);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets expand property", () => {
        let el_3;
        const builder$0040_3 = Ion_accordionGroup_Z600BE90(undefined, undefined, "compact");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets mode property", () => {
        let el_4;
        const builder$0040_4 = Ion_accordionGroup_Z600BE90(undefined, undefined, undefined, "ios");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets multiple property", () => {
        let el_5;
        const builder$0040_5 = Ion_accordionGroup_Z600BE90(undefined, undefined, undefined, undefined, true);
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets readonly property", () => {
        let el_6;
        const builder$0040_6 = Ion_accordionGroup_Z600BE90(undefined, undefined, undefined, undefined, undefined, true);
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets value property", () => {
        let el_7;
        const builder$0040_7 = Ion_accordionGroup_Z600BE90(undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("handles ionChange event", () => {
        let handled = false;
        let el_8;
        const builder$0040_8 = Ion_accordionGroup_Z600BE90(undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
});

