import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FileButtonComponent } from './file-button.component';

@Component({
  imports: [FileButtonComponent],
  template: `<eink-file-button accept=".zip" variant="primary" (fileChosen)="chosen.set($event)"
    >Upload</eink-file-button
  >`,
})
class HostComponent {
  readonly chosen = signal<File | undefined>(undefined);
}

describe('FileButtonComponent', () => {
  function render(): { host: HostComponent; element: HTMLElement } {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    return { host: fixture.componentInstance, element: fixture.nativeElement as HTMLElement };
  }

  function picker(element: HTMLElement): HTMLInputElement {
    const found = element.querySelector<HTMLInputElement>('input[type="file"]');
    if (found === null) {
      throw new Error('Missing file picker');
    }
    return found;
  }

  it('given an accept filter when rendered then the hidden picker only offers those files', () => {
    const { element } = render();

    expect(picker(element).accept).toBe('.zip');
  });

  it('given the button when pressed then the hidden picker opens', () => {
    const { element } = render();
    const click = vi.spyOn(picker(element), 'click');

    element.querySelector('button')?.click();

    expect(click).toHaveBeenCalled();
  });

  it('given a chosen file when the picker changes then the file is emitted and the picker is cleared', () => {
    const { host, element } = render();
    const file = new File(['zip'], 'app.zip');
    const input = picker(element);
    const files = { item: () => file } as unknown as FileList;
    Object.defineProperty(input, 'files', { value: files });

    input.dispatchEvent(new Event('change'));

    expect(host.chosen()).toBe(file);
    expect(input.value).toBe('');
  });
});
