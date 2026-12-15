import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { BrandComponent } from './brand.component';

@Component({
  imports: [BrandComponent],
  template: `<eink-brand primary="EInk" secondary="terminal" size="display" />`,
})
class HostComponent {}

describe('BrandComponent', () => {
  function render(): HTMLElement {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('given a primary and secondary part when rendered then a space separates them', () => {
    const element = render();

    expect(element.querySelector('.brand')?.textContent.replace(/\s+/g, ' ').trim()).toBe('EInk terminal');
  });

  it('given the secondary part when rendered then it is shown in its own italic span', () => {
    const element = render();

    expect(element.querySelector('.secondary')?.textContent.trim()).toBe('terminal');
  });

  it('given a display size when rendered then the host carries that size', () => {
    const element = render();

    expect(element.querySelector('eink-brand')?.getAttribute('data-size')).toBe('display');
  });
});
