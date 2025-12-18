import { expect, it, describe } from "bun:test";
import { Ion_navLink_588F2EEF } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.navLink", () => {
    it("creates an ion-nav-link element", () => {
        let el;
        const builder$0040 = Ion_navLink_588F2EEF();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets routerDirection property", () => {
        let el_1;
        const builder$0040_1 = Ion_navLink_588F2EEF(undefined, undefined, undefined, "forward");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
});

