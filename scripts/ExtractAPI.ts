#!/usr/bin/env bun

/**
 * Extract Ionic component API from TypeScript definitions
 * Generates JSON files with properties, events, and methods for each component
 */

import { readFileSync, writeFileSync, mkdirSync } from 'fs';
import { join } from 'path';

const componentsFile = 'node_modules/@ionic/core/dist/types/components.d.ts';
const outputDir = 'scripts/api-reference';

// Read the TypeScript definitions
const content = readFileSync(componentsFile, 'utf-8');

// Extract all IonXxx interfaces - handle nested braces
const interfaceRegex = /interface (Ion[A-Z][a-zA-Z]+)\s*\{([\s\S]*?)\n    \}/g;
const propertyRegex = /(?:\/\*\*\s*\n\s*\*\s*([^*]+(?:\*(?!\/)[^*]+)*)\*\/\s*\n\s*)?"([^"]+)"(\?)?:\s*([^;]+);/g;

interface ComponentAPI {
  name: string;
  properties: Array<{
    name: string;
    type: string;
    description: string;
    default?: string;
  }>;
}

const components: ComponentAPI[] = [];

let match;
while ((match = interfaceRegex.exec(content)) !== null) {
  const [, interfaceName, body] = match;

  if (interfaceName.endsWith('CustomEvent') ||
      interfaceName.endsWith('Element') ||
      interfaceName === 'IonAnimationBuilder') {
    continue; // Skip event and element interfaces
  }

  const component: ComponentAPI = {
    name: interfaceName,
    properties: []
  };

  // Reset regex for property matching
  propertyRegex.lastIndex = 0;

  let propMatch;
  while ((propMatch = propertyRegex.exec(body)) !== null) {
    const [, comment, propName, optional, propType] = propMatch;

    // Parse the comment for description and default value
    let description = '';
    let defaultValue = undefined;

    if (comment) {
      const lines = comment.split('\n').map(l => l.trim().replace(/^\* ?/, ''));
      description = lines.filter(l => !l.startsWith('@')).join(' ').trim();
      const defaultMatch = comment.match(/@default\s+(.+)/);
      defaultValue = defaultMatch ? defaultMatch[1].trim() : undefined;
    }

    const fullType = optional ? `${propType.trim()} | undefined` : propType.trim();

    component.properties.push({
      name: propName,
      type: fullType,
      description: description || `Property ${propName}`,
      default: defaultValue
    });
  }

  if (component.properties.length > 0) {
    components.push(component);
  }
}

// Create output directory
try {
  mkdirSync(outputDir, { recursive: true });
} catch (e) {}

// Write individual component files
for (const component of components) {
  const filename = join(outputDir, `${component.name}.json`);
  writeFileSync(filename, JSON.stringify(component, null, 2));
  console.log(`✓ Generated ${component.name} (${component.properties.length} properties)`);
}

// Write master index
const index = {
  generated: new Date().toISOString(),
  components: components.map(c => ({
    name: c.name,
    propertyCount: c.properties.length
  }))
};

writeFileSync(join(outputDir, 'index.json'), JSON.stringify(index, null, 2));
console.log(`\n✅ Generated API reference for ${components.length} components`);
console.log(`📁 Output directory: ${outputDir}/`);
