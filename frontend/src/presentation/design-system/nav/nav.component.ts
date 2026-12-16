import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { BrandComponent } from '../brand/brand.component';

export interface NavItem {
  readonly id: string;
  readonly label: string;
  readonly route: string;
  readonly shortLabel?: string;
}

@Component({
  selector: 'eink-nav',
  imports: [NgTemplateOutlet, RouterLink, RouterLinkActive, BrandComponent],
  templateUrl: './nav.component.html',
  styleUrl: './nav.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NavComponent {
  readonly label = input.required<string>();
  readonly brandPrimary = input.required<string>();
  readonly brandSecondary = input<string>();
  readonly items = input<readonly NavItem[]>([]);
  readonly footerItems = input<readonly NavItem[]>([]);
  readonly username = input<string>();
  readonly signOutLabel = input.required<string>();
  readonly compact = input(false);
  readonly signOutRequested = output();

  protected readonly allItems = computed(() => [...this.items(), ...this.footerItems()]);
}
