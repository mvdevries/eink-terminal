import { Injectable, inject } from '@angular/core';
import { Title } from '@angular/platform-browser';
import { RouterStateSnapshot, TitleStrategy } from '@angular/router';
import { LocalizedText } from '../../i18n/localized-text.service';

@Injectable({ providedIn: 'root' })
export class EinkTitleStrategy extends TitleStrategy {
  private readonly title = inject(Title);
  private readonly localized = inject(LocalizedText);

  override updateTitle(snapshot: RouterStateSnapshot): void {
    const appName = this.localized.translate('common.appName');
    const key = this.buildTitle(snapshot);
    this.title.setTitle(key === undefined ? appName : `${this.localized.translate(key)} · ${appName}`);
  }
}
