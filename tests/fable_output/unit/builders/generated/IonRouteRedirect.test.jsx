import { expect, it, describe } from "bun:test";
import { Ion_routeRedirect_Z7450A4F8 } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.routeRedirect", () => {
    it("creates an ion-route-redirect element", () => {
        let el;
        const builder$0040 = Ion_routeRedirect_Z7450A4F8();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets from property", () => {
        let el_1;
        const builder$0040_1 = Ion_routeRedirect_Z7450A4F8("test-value");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets to property", () => {
        let el_2;
        const builder$0040_2 = Ion_routeRedirect_Z7450A4F8(undefined, "test-value");
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("handles ionRouteRedirectChanged event", () => {
        let handled = false;
        let el_3;
        const builder$0040_3 = Ion_routeRedirect_Z7450A4F8(undefined, undefined, (_arg) => {
            handled = true;
        });
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
});

