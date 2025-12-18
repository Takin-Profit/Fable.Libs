import { expect, it, describe } from "bun:test";
import { Ion_segmentView_Z115E94F4 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.segmentView", () => {
    it("creates an ion-segment-view element", () => {
        let el;
        const builder$0040 = Ion_segmentView_Z115E94F4();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets disabled property", () => {
        let el_1;
        const builder$0040_1 = Ion_segmentView_Z115E94F4(true);
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("handles ionSegmentViewScroll event", () => {
        let handled = false;
        let el_2;
        const builder$0040_2 = Ion_segmentView_Z115E94F4(undefined, (_arg) => {
            handled = true;
        });
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
});

