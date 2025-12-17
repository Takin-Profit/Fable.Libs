#!/usr/bin/env bun

/**
 * Extract COMPLETE Ionic component API from docs.json
 * Includes: properties, events (with typed details), methods, slots, CSS parts, CSS variables
 */

import { readFileSync, writeFileSync, mkdirSync } from 'fs';
import { join } from 'path';

const docsFile = 'node_modules/@ionic/core/dist/docs.json';
const outputDir = 'scripts/api-full';

// Read the docs.json
const docs = JSON.parse(readFileSync(docsFile, 'utf-8'));

interface PropInfo {
  name: string;
  type: string;
  description: string;
  default?: string;
  required: boolean;
  attribute?: string; // HTML attribute name (may differ from prop name)
}

interface EventInfo {
  name: string;
  detail: string;
  description: string;
  bubbles: boolean;
  cancelable: boolean;
}

interface MethodInfo {
  name: string;
  signature: string;
  description: string;
  parameters: Array<{
    name: string;
    type: string;
    description: string;
  }>;
  returns: {
    type: string;
    description: string;
  };
}

interface SlotInfo {
  name: string;
  description: string;
}

interface CSSPartInfo {
  name: string;
  description: string;
}

interface CSSVarInfo {
  name: string;
  description: string;
}

interface ComponentAPI {
  tag: string;
  description: string;
  encapsulation: string;
  props: PropInfo[];
  events: EventInfo[];
  methods: MethodInfo[];
  slots: SlotInfo[];
  cssParts: CSSPartInfo[];
  cssVars: CSSVarInfo[];
}

// Create output directory
try {
  mkdirSync(outputDir, { recursive: true });
} catch (e) {}

const components: ComponentAPI[] = [];

for (const comp of docs.components) {
  const api: ComponentAPI = {
    tag: comp.tag,
    description: comp.docs || '',
    encapsulation: comp.encapsulation || 'none',
    props: [],
    events: [],
    methods: [],
    slots: [],
    cssParts: [],
    cssVars: []
  };

  // Extract properties
  for (const prop of comp.props || []) {
    api.props.push({
      name: prop.name,
      type: prop.type,
      description: prop.docs || '',
      default: prop.default,
      required: prop.required || false,
      attribute: prop.attr
    });
  }

  // Extract events
  for (const event of comp.events || []) {
    api.events.push({
      name: event.event,
      detail: event.detail || 'void',
      description: event.docs || '',
      bubbles: event.bubbles || false,
      cancelable: event.cancelable || false
    });
  }

  // Extract methods
  for (const method of comp.methods || []) {
    api.methods.push({
      name: method.name,
      signature: method.signature || '',
      description: method.docs || '',
      parameters: (method.parameters || []).map((p: any) => ({
        name: p.name,
        type: p.type,
        description: p.docs || ''
      })),
      returns: {
        type: method.returns?.type || 'void',
        description: method.returns?.docs || ''
      }
    });
  }

  // Extract slots
  for (const slot of comp.slots || []) {
    api.slots.push({
      name: slot.name || '', // Empty string = default slot
      description: slot.docs || ''
    });
  }

  // Extract CSS shadow parts
  for (const part of comp.parts || []) {
    api.cssParts.push({
      name: part.name,
      description: part.docs || ''
    });
  }

  // Extract CSS custom properties
  for (const style of comp.styles || []) {
    api.cssVars.push({
      name: style.name,
      description: style.docs || ''
    });
  }

  components.push(api);

  // Write individual component file
  const filename = join(outputDir, `${comp.tag}.json`);
  writeFileSync(filename, JSON.stringify(api, null, 2));

  console.log(`✓ ${comp.tag}: ${api.props.length} props, ${api.events.length} events, ${api.methods.length} methods, ${api.slots.length} slots`);
}

// Write master index
const index = {
  generated: new Date().toISOString(),
  source: 'node_modules/@ionic/core/dist/docs.json',
  componentCount: components.length,
  components: components.map(c => ({
    tag: c.tag,
    props: c.props.length,
    events: c.events.length,
    methods: c.methods.length,
    slots: c.slots.length,
    cssParts: c.cssParts.length,
    cssVars: c.cssVars.length
  }))
};

writeFileSync(join(outputDir, 'index.json'), JSON.stringify(index, null, 2));

console.log(`\n✓ Generated ${components.length} component API files to ${outputDir}/`);

// Summary statistics
const totalProps = components.reduce((sum, c) => sum + c.props.length, 0);
const totalEvents = components.reduce((sum, c) => sum + c.events.length, 0);
const totalMethods = components.reduce((sum, c) => sum + c.methods.length, 0);
const totalSlots = components.reduce((sum, c) => sum + c.slots.length, 0);

console.log(`\nTotal: ${totalProps} props, ${totalEvents} events, ${totalMethods} methods, ${totalSlots} slots`);
