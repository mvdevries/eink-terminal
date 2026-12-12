export function notImplemented(name: string, ...context: readonly unknown[]): never {
  throw new Error(`Not implemented: ${name} (${context.length} arguments)`);
}
