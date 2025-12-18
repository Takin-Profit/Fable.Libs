import { expect, it, describe } from "bun:test";
import { Ion_listHeader_Z53D03A93 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.listHeader", () => {
    it("creates an ion-list-header element", () => {
        let el;
        const builder$0040 = Ion_listHeader_Z53D03A93();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets color property", () => {
        let el_1;
        const builder$0040_1 = Ion_listHeader_Z53D03A93("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets lines property", () => {
        let el_2;
        const builder$0040_2 = Ion_listHeader_Z53D03A93(undefined, "full");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets mode property", () => {
        let el_3;
        const builder$0040_3 = Ion_listHeader_Z53D03A93(undefined, undefined, "ios");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
});

