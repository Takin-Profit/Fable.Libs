import { expect, it, describe } from "bun:test";
import { Ion_range_7473FBB3 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.range", () => {
    it("creates an ion-range element", () => {
        let el;
        const builder$0040 = Ion_range_7473FBB3();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets activeBarStart property", () => {
        let el_1;
        const builder$0040_1 = Ion_range_7473FBB3(42);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets color property", () => {
        let el_2;
        const builder$0040_2 = Ion_range_7473FBB3(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets debounce property", () => {
        let el_3;
        const builder$0040_3 = Ion_range_7473FBB3(undefined, undefined, 42);
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_4;
        const builder$0040_4 = Ion_range_7473FBB3(undefined, undefined, undefined, true);
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets dualKnobs property", () => {
        let el_5;
        const builder$0040_5 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, true);
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets label property", () => {
        let el_6;
        const builder$0040_6 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, "test-value");
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets labelPlacement property", () => {
        let el_7;
        const builder$0040_7 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, "start");
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("sets max property", () => {
        let el_8;
        const builder$0040_8 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, 42);
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
    it("sets min property", () => {
        let el_9;
        const builder$0040_9 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, 42);
        el_9 = ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z721C83C5(builder$0040_9, "")));
        expect(el_9).toBeDefined();
    });
    it("sets mode property", () => {
        let el_10;
        const builder$0040_10 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "ios");
        el_10 = ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "")));
        expect(el_10).toBeDefined();
    });
    it("handles ionBlur event", () => {
        let handled = false;
        let el_11;
        const builder$0040_11 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_11 = ElementBuilder__Run_77D785CB(builder$0040_11, ElementBuilder__Delay_77D785CB(builder$0040_11, () => ElementBuilder__Yield_Z721C83C5(builder$0040_11, "")));
        expect(el_11).toBeDefined();
    });
    it("handles ionChange event", () => {
        let handled_1 = false;
        let el_12;
        const builder$0040_12 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_12 = ElementBuilder__Run_77D785CB(builder$0040_12, ElementBuilder__Delay_77D785CB(builder$0040_12, () => ElementBuilder__Yield_Z721C83C5(builder$0040_12, "")));
        expect(el_12).toBeDefined();
    });
    it("handles ionFocus event", () => {
        let handled_2 = false;
        let el_13;
        const builder$0040_13 = Ion_range_7473FBB3(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_2) => {
            handled_2 = true;
        });
        el_13 = ElementBuilder__Run_77D785CB(builder$0040_13, ElementBuilder__Delay_77D785CB(builder$0040_13, () => ElementBuilder__Yield_Z721C83C5(builder$0040_13, "")));
        expect(el_13).toBeDefined();
    });
});

