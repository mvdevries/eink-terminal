import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { AuthLayoutComponent } from './auth-layout.component';

@Component({
  imports: [AuthLayoutComponent],
  template: `<eink-auth-layout
    title="Sign in"
    brandPrimary="EInk"
    brandSecondary="terminal"
    tagline="Your screens"
    previewAlt="Example"
  >
    <form class="projected"></form>
  </eink-auth-layout>`,
})
class HostComponent {}

describe('AuthLayoutComponent', () => {
  function render(): HTMLElement {
    const fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
    return fixture.nativeElement as HTMLElement;
  }

  it('given a title when rendered then it is the page heading', () => {
    const element = render();

    expect(element.querySelector('h1')?.textContent.trim()).toBe('Sign in');
  });

  it('given brand parts when rendered then the shared brand shows them', () => {
    const element = render();

    expect(element.querySelector('eink-brand')?.textContent.replace(/\s+/g, ' ').trim()).toBe(
      'EInk terminal',
    );
  });

  it('given projected content when rendered then it sits below the heading', () => {
    const element = render();

    expect(element.querySelector('.content .projected')).not.toBeNull();
  });

  it('given a tagline when rendered then it shows as subtitle below the brand and an example screen is shown', () => {
    const element = render();

    expect(element.querySelector('.showcase eink-device-preview')).not.toBeNull();
    expect(element.querySelector('.intro .tagline')?.textContent.trim()).toBe('Your screens');
  });

  it('given three images when rendered then they are scattered in a collage of three', () => {
    TestBed.overrideTemplate(
      HostComponent,
      `<eink-auth-layout title="Sign in" brandPrimary="EInk" tagline="Your screens" previewAlt="Example" [images]="['a', 'b', 'c']" />`,
    );

    const element = render();

    expect(element.querySelector('.collage')?.getAttribute('data-count')).toBe('3');
    expect(element.querySelectorAll('.collage .shot')).toHaveLength(3);
  });
});
