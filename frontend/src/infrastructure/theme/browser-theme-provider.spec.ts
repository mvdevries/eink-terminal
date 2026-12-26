import { TestBed } from '@angular/core/testing';
import { ThemeChoice } from '../../application/interfaces/theme-provider';
import { BrowserThemeProvider } from './browser-theme-provider';
import { DocumentTheme } from './document-theme';
import { ThemePreference } from './theme-preference';

class MemoryThemePreference {
  stored: ThemeChoice = 'system';

  read(): ThemeChoice {
    return this.stored;
  }

  write(choice: ThemeChoice): boolean {
    this.stored = choice;
    return true;
  }
}

class RecordingDocumentTheme {
  readonly applied: ThemeChoice[] = [];

  apply(choice: ThemeChoice): void {
    this.applied.push(choice);
  }
}

describe('BrowserThemeProvider', () => {
  let preference: MemoryThemePreference;
  let documentTheme: RecordingDocumentTheme;
  let provider: BrowserThemeProvider;

  beforeEach(() => {
    preference = new MemoryThemePreference();
    documentTheme = new RecordingDocumentTheme();
    TestBed.configureTestingModule({
      providers: [
        BrowserThemeProvider,
        { provide: ThemePreference, useValue: preference },
        { provide: DocumentTheme, useValue: documentTheme },
      ],
    });
    provider = TestBed.inject(BrowserThemeProvider);
  });

  it('given a stored dark theme when restored then it is active and applied', () => {
    preference.stored = 'dark';

    provider.restore();

    expect(provider.activeTheme()).toBe('dark');
    expect(documentTheme.applied).toEqual(['dark']);
  });

  it('given the system theme when light is used then it is active, applied and stored', () => {
    provider.use('light');

    expect(provider.activeTheme()).toBe('light');
    expect(documentTheme.applied).toEqual(['light']);
    expect(preference.stored).toBe('light');
  });
});
