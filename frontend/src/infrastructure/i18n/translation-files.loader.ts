import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Translation, TranslocoLoader } from '@jsverse/transloco';
import { Observable, forkJoin, map } from 'rxjs';
import {
  NamespaceContent,
  TRANSLATION_NAMESPACES,
  nestNamespaces,
  translationFileAddress,
} from './translation-files';

@Injectable({ providedIn: 'root' })
export class TranslationFilesLoader implements TranslocoLoader {
  private readonly http = inject(HttpClient);

  getTranslation(language: string): Observable<Translation> {
    const requests = TRANSLATION_NAMESPACES.map((namespace) => this.loadNamespace(language, namespace));
    return forkJoin(requests).pipe(map((files) => nestNamespaces(files)));
  }

  private loadNamespace(language: string, namespace: string): Observable<NamespaceContent> {
    return this.http
      .get<Translation>(translationFileAddress(language, namespace))
      .pipe(map((content) => ({ namespace, content })));
  }
}
