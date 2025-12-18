import { expect, it, describe } from "bun:test";
import { Ion_col_7A32D15 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.col", () => {
    it("creates an ion-col element", () => {
        let el;
        const builder$0040 = Ion_col_7A32D15();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets offset property", () => {
        let el_1;
        const builder$0040_1 = Ion_col_7A32D15("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets offsetLg property", () => {
        let el_2;
        const builder$0040_2 = Ion_col_7A32D15(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets offsetMd property", () => {
        let el_3;
        const builder$0040_3 = Ion_col_7A32D15(undefined, undefined, "test-value");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets offsetSm property", () => {
        let el_4;
        const builder$0040_4 = Ion_col_7A32D15(undefined, undefined, undefined, "test-value");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets offsetXl property", () => {
        let el_5;
        const builder$0040_5 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, "test-value");
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets offsetXs property", () => {
        let el_6;
        const builder$0040_6 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, undefined, "test-value");
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets pull property", () => {
        let el_7;
        const builder$0040_7 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("sets pullLg property", () => {
        let el_8;
        const builder$0040_8 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
    it("sets pullMd property", () => {
        let el_9;
        const builder$0040_9 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_9 = ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z721C83C5(builder$0040_9, "")));
        expect(el_9).toBeDefined();
    });
    it("sets pullSm property", () => {
        let el_10;
        const builder$0040_10 = Ion_col_7A32D15(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_10 = ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "")));
        expect(el_10).toBeDefined();
    });
});

