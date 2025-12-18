import { expect, it, describe } from "bun:test";
import { Ion_pickerColumn_Z6726B690 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.pickerColumn", () => {
    it("creates an ion-picker-column element", () => {
        let el;
        const builder$0040 = Ion_pickerColumn_Z6726B690();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets color property", () => {
        let el_1;
        const builder$0040_1 = Ion_pickerColumn_Z6726B690("primary");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_2;
        const builder$0040_2 = Ion_pickerColumn_Z6726B690(undefined, true);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets mode property", () => {
        let el_3;
        const builder$0040_3 = Ion_pickerColumn_Z6726B690(undefined, undefined, "ios");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets value property", () => {
        let el_4;
        const builder$0040_4 = Ion_pickerColumn_Z6726B690(undefined, undefined, undefined, 42);
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("handles ionChange event", () => {
        let handled = false;
        let el_5;
        const builder$0040_5 = Ion_pickerColumn_Z6726B690(undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
});

