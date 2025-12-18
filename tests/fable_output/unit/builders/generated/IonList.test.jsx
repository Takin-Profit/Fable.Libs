import { expect, it, describe } from "bun:test";
import { Ion_list_Z27B62084 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.list", () => {
    it("creates an ion-list element", () => {
        let el;
        const builder$0040 = Ion_list_Z27B62084();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets inset property", () => {
        let el_1;
        const builder$0040_1 = Ion_list_Z27B62084(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets lines property", () => {
        let el_2;
        const builder$0040_2 = Ion_list_Z27B62084(undefined, "full");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("sets mode property", () => {
        let el_3;
        const builder$0040_3 = Ion_list_Z27B62084(undefined, undefined, "ios");
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
});

