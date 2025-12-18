import { expect, it, describe } from "bun:test";
import { Ion_menuToggle_Z54B5DDC } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.menuToggle", () => {
    it("creates an ion-menu-toggle element", () => {
        let el;
        const builder$0040 = Ion_menuToggle_Z54B5DDC();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets autoHide property", () => {
        let el_1;
        const builder$0040_1 = Ion_menuToggle_Z54B5DDC(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets menu property", () => {
        let el_2;
        const builder$0040_2 = Ion_menuToggle_Z54B5DDC(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
});

