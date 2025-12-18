import { initialize } from "@ionic/core/components";
import * as ionic$002Ebundle from "@ionic/core/css/ionic.bundle.css";
import * as icons from "ionicons/icons";
import { render } from "solid-js/web";

/**
 * Setup Ionic for SolidJS applications
 * Adds the 'ion-ce' class to document for custom elements build
 * and initializes Ionic with the provided configuration
 */
export function setupIonicSolid(config) {
    if (!(document == null) && !(document.documentElement == null)) {
        document.documentElement.classList.add("ion-ce");
    }
    if (config == null) {
        initialize();
    }
    else {
        initialize(config);
    }
}

function ensureImports() {
}

/**
 * App entry point helper
 * Initializes Ionic, imports CSS/icons, and renders the app
 */
export function startApp(root, app) {
    ensureImports();
    setupIonicSolid(undefined);
    render(app)(root);
}

/**
 * App entry point helper with Ionic configuration
 * Initializes Ionic with config, imports CSS/icons, and renders the app
 */
export function startAppWithConfig(config, root, app) {
    ensureImports();
    setupIonicSolid(config);
    render(app)(root);
}

/**
 * Create an empty IonicConfig for customization
 */
export function createConfig() {
    return {};
}

