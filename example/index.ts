// Temporary TypeScript example to verify Ionic/Solid.js setup
// This will be replaced with compiled F# code once Fable is set up

import '@ionic/core/css/ionic.bundle.css';
import { defineCustomElements } from '@ionic/core/loader';
import { render } from 'solid-js/web';
import { createSignal } from 'solid-js';

// Initialize Ionic web components
defineCustomElements(window);

function Counter() {
  const [count, setCount] = createSignal(0);

  return (
    <ion-app>
      <ion-header>
        <ion-toolbar color="primary">
          <ion-title>Counter Demo</ion-title>
        </ion-toolbar>
      </ion-header>
      <ion-content class="ion-padding">
        <ion-card>
          <ion-card-header>
            <ion-card-title>Current Count</ion-card-title>
          </ion-card-header>
          <ion-card-content>
            <ion-badge color="success">{count()}</ion-badge>
            <div style="margin-top: 1rem; display: flex; gap: 0.5rem;">
              <ion-button onClick={() => setCount(count() - 1)}>
                <ion-icon name="remove-outline" slot="start"></ion-icon>
                Decrement
              </ion-button>
              <ion-button onClick={() => setCount(count() + 1)}>
                <ion-icon name="add-outline" slot="start"></ion-icon>
                Increment
              </ion-button>
            </div>
          </ion-card-content>
        </ion-card>

        <ion-card>
          <ion-card-header>
            <ion-card-title>Component Tests</ion-card-title>
          </ion-card-header>
          <ion-card-content>
            <ion-text color="primary">
              <h3>Button Styles</h3>
            </ion-text>
            <div style="display: flex; flex-direction: column; gap: 0.5rem;">
              <ion-button>Default</ion-button>
              <ion-button fill="outline">Outline</ion-button>
              <ion-button fill="clear">Clear</ion-button>
              <ion-button expand="block" color="danger">Block Danger</ion-button>
            </div>
          </ion-card-content>
        </ion-card>
      </ion-content>
    </ion-app>
  );
}

const root = document.getElementById('app');
if (root) {
  render(() => Counter(), root);
}
