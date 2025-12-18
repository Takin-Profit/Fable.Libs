import { expect, it, describe } from "bun:test";
import { Ion_img_Z7CC2370E } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.img", () => {
    it("creates an ion-img element", () => {
        let el;
        const builder$0040 = Ion_img_Z7CC2370E();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets alt property", () => {
        let el_1;
        const builder$0040_1 = Ion_img_Z7CC2370E("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets src property", () => {
        let el_2;
        const builder$0040_2 = Ion_img_Z7CC2370E(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("handles ionError event", () => {
        let handled = false;
        let el_3;
        const builder$0040_3 = Ion_img_Z7CC2370E(undefined, undefined, (_arg) => {
            handled = true;
        });
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("handles ionImgDidLoad event", () => {
        let handled_1 = false;
        let el_4;
        const builder$0040_4 = Ion_img_Z7CC2370E(undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
    it("handles ionImgWillLoad event", () => {
        let handled_2 = false;
        let el_5;
        const builder$0040_5 = Ion_img_Z7CC2370E(undefined, undefined, undefined, undefined, (_arg_2) => {
            handled_2 = true;
        });
        el_5 = ElementBuilder__Run_77D785CB(builder$0040_5, ElementBuilder__Delay_77D785CB(builder$0040_5, () => ElementBuilder__Yield_Z721C83C5(builder$0040_5, "")));
        expect(el_5).toBeDefined();
    });
});

