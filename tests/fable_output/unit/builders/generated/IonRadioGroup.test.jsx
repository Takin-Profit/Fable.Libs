import { expect, it, describe } from "bun:test";
import { Ion_radioGroup_3E56F379 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.radioGroup", () => {
    it("creates an ion-radio-group element", () => {
        let el;
        const builder$0040 = Ion_radioGroup_3E56F379();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets allowEmptySelection property", () => {
        let el_1;
        const builder$0040_1 = Ion_radioGroup_3E56F379(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets errorText property", () => {
        let el_2;
        const builder$0040_2 = Ion_radioGroup_3E56F379(undefined, undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets helperText property", () => {
        let el_3;
        const builder$0040_3 = Ion_radioGroup_3E56F379(undefined, undefined, undefined, "test-value");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("sets name property", () => {
        let el_4;
        const builder$0040_4 = Ion_radioGroup_3E56F379(undefined, undefined, undefined, undefined, "test-value");
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("sets value property", () => {
        let el_5;
        const builder$0040_5 = Ion_radioGroup_3E56F379(undefined, undefined, undefined, undefined, undefined, "test-value");
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
    it("handles ionChange event", () => {
        let handled = false;
        let el_6;
        const builder$0040_6 = Ion_radioGroup_3E56F379(undefined, undefined, undefined, undefined, undefined, undefined, (_arg) => {
            handled = true;
        });
        el_6 = ElementBuilder__Run_77D785CB(builder$0040_6, ElementBuilder__Delay_77D785CB(builder$0040_6, () => ElementBuilder__Yield_Z721C83C5(builder$0040_6, "")));
        expect(el_6).toBeDefined();
    });
});

