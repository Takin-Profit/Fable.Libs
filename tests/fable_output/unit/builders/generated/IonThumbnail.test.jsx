import { expect, it, describe } from "bun:test";
import { Ion_thumbnail_6AE17115 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.thumbnail", () => {
    it("creates an ion-thumbnail element", () => {
        let el;
        const builder$0040 = Ion_thumbnail_6AE17115();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
});

