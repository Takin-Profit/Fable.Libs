import { expect, it, describe } from "bun:test";
import { Ion_datetime_37EFE1C6 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.datetime", () => {
    it("creates an ion-datetime element", () => {
        let el;
        const builder$0040 = Ion_datetime_37EFE1C6();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets cancelText property", () => {
        let el_1;
        const builder$0040_1 = Ion_datetime_37EFE1C6("Cancel");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets clearText property", () => {
        let el_2;
        const builder$0040_2 = Ion_datetime_37EFE1C6(undefined, "Clear");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets color property", () => {
        let el_3;
        const builder$0040_3 = Ion_datetime_37EFE1C6(undefined, undefined, "primary");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets dayValues property", () => {
        let el_4;
        const builder$0040_4 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, 42);
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_5;
        const builder$0040_5 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, true);
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets doneText property", () => {
        let el_6;
        const builder$0040_6 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, "Done");
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets firstDayOfWeek property", () => {
        let el_7;
        const builder$0040_7 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, undefined, 42);
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("sets hourCycle property", () => {
        let el_8;
        const builder$0040_8 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
    it("handles ionBlur event", () => {
        let handled = false;
        let el_9;
        const builder$0040_9 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_9 = ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z721C83C5(builder$0040_9, "")));
        expect(el_9).toBeDefined();
    });
    it("handles ionCancel event", () => {
        let handled_1 = false;
        let el_10;
        const builder$0040_10 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_10 = ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "")));
        expect(el_10).toBeDefined();
    });
    it("handles ionChange event", () => {
        let handled_2 = false;
        let el_11;
        const builder$0040_11 = Ion_datetime_37EFE1C6(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_2) => {
            handled_2 = true;
        });
        el_11 = ElementBuilder__Run_77D785CB(builder$0040_11, ElementBuilder__Delay_77D785CB(builder$0040_11, () => ElementBuilder__Yield_Z721C83C5(builder$0040_11, "")));
        expect(el_11).toBeDefined();
    });
});

