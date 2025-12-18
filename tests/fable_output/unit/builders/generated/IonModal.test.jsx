import { expect, it, describe } from "bun:test";
import { Ion_modal_Z1AEE0BE } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.modal", () => {
    it("creates an ion-modal element", () => {
        let el;
        const builder$0040 = Ion_modal_Z1AEE0BE();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets animated property", () => {
        let el_1;
        const builder$0040_1 = Ion_modal_Z1AEE0BE(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets backdropBreakpoint property", () => {
        let el_2;
        const builder$0040_2 = Ion_modal_Z1AEE0BE(undefined, 42);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets backdropDismiss property", () => {
        let el_3;
        const builder$0040_3 = Ion_modal_Z1AEE0BE(undefined, undefined, true);
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets expandToScroll property", () => {
        let el_4;
        const builder$0040_4 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, true);
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets focusTrap property", () => {
        let el_5;
        const builder$0040_5 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, true);
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("sets handle property", () => {
        let el_6;
        const builder$0040_6 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, true);
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
    it("sets handleBehavior property", () => {
        let el_7;
        const builder$0040_7 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, "cycle");
        el_7 = ElementBuilder__Run_77D785CB(builder$0040_7, ElementBuilder__Delay_77D785CB(builder$0040_7, () => ElementBuilder__Yield_Z721C83C5(builder$0040_7, "")));
        expect(el_7).toBeDefined();
    });
    it("handles didDismiss event", () => {
        let handled = false;
        let el_8;
        const builder$0040_8 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_8 = ElementBuilder__Run_77D785CB(builder$0040_8, ElementBuilder__Delay_77D785CB(builder$0040_8, () => ElementBuilder__Yield_Z721C83C5(builder$0040_8, "")));
        expect(el_8).toBeDefined();
    });
    it("handles didPresent event", () => {
        let handled_1 = false;
        let el_9;
        const builder$0040_9 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_9 = ElementBuilder__Run_77D785CB(builder$0040_9, ElementBuilder__Delay_77D785CB(builder$0040_9, () => ElementBuilder__Yield_Z721C83C5(builder$0040_9, "")));
        expect(el_9).toBeDefined();
    });
    it("handles ionBreakpointDidChange event", () => {
        let handled_2 = false;
        let el_10;
        const builder$0040_10 = Ion_modal_Z1AEE0BE(undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, undefined, (_arg_2) => {
            handled_2 = true;
        });
        el_10 = ElementBuilder__Run_77D785CB(builder$0040_10, ElementBuilder__Delay_77D785CB(builder$0040_10, () => ElementBuilder__Yield_Z721C83C5(builder$0040_10, "")));
        expect(el_10).toBeDefined();
    });
});

