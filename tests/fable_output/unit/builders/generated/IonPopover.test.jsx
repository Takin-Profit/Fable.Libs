import { expect, it, describe } from "bun:test";
import { Ion_popover_Z54EBB6A9 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.popover", () => {
    it("creates an ion-popover element", () => {
        let el;
        const builder$0040 = Ion_popover_Z54EBB6A9();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets alignment property", () => {
        let el_1;
        const builder$0040_1 = Ion_popover_Z54EBB6A9("center");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets animated property", () => {
        let el_2;
        const builder$0040_2 = Ion_popover_Z54EBB6A9(undefined, true);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets arrow property", () => {
        let el_3;
        const builder$0040_3 = Ion_popover_Z54EBB6A9(undefined, undefined, true);
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets backdropDismiss property", () => {
        let el_4;
        const builder$0040_4 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, true);
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets dismissOnSelect property", () => {
        let el_5;
        const builder$0040_5 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, true);
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets event property", () => {
        let el_6;
        const builder$0040_6 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "test-value");
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets focusTrap property", () => {
        let el_7;
        const builder$0040_7 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, true);
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("handles didDismiss event", () => {
        let handled = false;
        let el_8;
        const builder$0040_8 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
    it("handles didPresent event", () => {
        let handled_1 = false;
        let el_9;
        const builder$0040_9 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_9 = ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z721C83C5(builder$0040_9, "")));
        expect(el_9).toBeDefined();
    });
    it("handles ionPopoverDidDismiss event", () => {
        let handled_2 = false;
        let el_10;
        const builder$0040_10 = Ion_popover_Z54EBB6A9(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_2) => {
            handled_2 = true;
        });
        el_10 = ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "")));
        expect(el_10).toBeDefined();
    });
});

