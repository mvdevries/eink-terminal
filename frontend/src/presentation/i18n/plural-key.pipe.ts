import { Pipe, PipeTransform } from '@angular/core';

export function pluralKey(key: string, count: number): string {
  return `${key}.${count === 1 ? 'one' : 'other'}`;
}

@Pipe({ name: 'pluralKey' })
export class PluralKeyPipe implements PipeTransform {
  transform(key: string, count: number): string {
    return pluralKey(key, count);
  }
}
