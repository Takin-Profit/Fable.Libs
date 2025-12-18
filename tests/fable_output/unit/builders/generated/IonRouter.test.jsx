import { expect, it, describe } from "bun:test";
import { Ion_router_Z26EEC89C } from "../../../src/Ion.g.jsx";
import { ElementBuilder__Yield_Z721C83C5, ElementBuilder__Delay_77D785CB, ElementBuilder__Run_77D785CB } from "../../../src/Builder.jsx";

describe("Ion.router", () => {
    it("creates an ion-router element", () => {
        let el;
        const builder$0040 = Ion_router_Z26EEC89C();
        el = ElementBuilder__Run_77D785CB(builder$0040, ElementBuilder__Delay_77D785CB(builder$0040, () => ElementBuilder__Yield_Z721C83C5(builder$0040, "")));
        expect(el).toBeDefined();
    });
    it("sets root property", () => {
        let el_1;
        const builder$0040_1 = Ion_router_Z26EEC89C("/");
        el_1 = ElementBuilder__Run_77D785CB(builder$0040_1, ElementBuilder__Delay_77D785CB(builder$0040_1, () => ElementBuilder__Yield_Z721C83C5(builder$0040_1, "")));
        expect(el_1).toBeDefined();
    });
    it("sets useHash property", () => {
        let el_2;
        const builder$0040_2 = Ion_router_Z26EEC89C(undefined, true);
        el_2 = ElementBuilder__Run_77D785CB(builder$0040_2, ElementBuilder__Delay_77D785CB(builder$0040_2, () => ElementBuilder__Yield_Z721C83C5(builder$0040_2, "")));
        expect(el_2).toBeDefined();
    });
    it("handles ionRouteDidChange event", () => {
        let handled = false;
        let el_3;
        const builder$0040_3 = Ion_router_Z26EEC89C(undefined, undefined, (_arg) => {
            handled = true;
        });
        el_3 = ElementBuilder__Run_77D785CB(builder$0040_3, ElementBuilder__Delay_77D785CB(builder$0040_3, () => ElementBuilder__Yield_Z721C83C5(builder$0040_3, "")));
        expect(el_3).toBeDefined();
    });
    it("handles ionRouteWillChange event", () => {
        let handled_1 = false;
        let el_4;
        const builder$0040_4 = Ion_router_Z26EEC89C(undefined, undefined, undefined, (_arg_1) => {
            handled_1 = true;
        });
        el_4 = ElementBuilder__Run_77D785CB(builder$0040_4, ElementBuilder__Delay_77D785CB(builder$0040_4, () => ElementBuilder__Yield_Z721C83C5(builder$0040_4, "")));
        expect(el_4).toBeDefined();
    });
});

