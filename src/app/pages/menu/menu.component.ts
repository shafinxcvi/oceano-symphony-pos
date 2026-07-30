import { Component, OnInit } from '@angular/core';
import { MenuService } from '../../core/services/menu.service';
import { Category, MenuItem } from '../../core/models';

@Component({
  selector: 'os-menu',
  templateUrl: './menu.component.html',
  styleUrls: ['./menu.component.scss'],
})
export class MenuComponent implements OnInit {
  categories: Category[] = [];
  menuItems: MenuItem[] = [];
  selectedCategoryId: number | null = null;
  searchTerm = '';

  constructor(private menuService: MenuService) {}

  ngOnInit(): void {
    this.menuService.categories$.subscribe(c => this.categories = c);
    this.menuService.menuItems$.subscribe(i => this.menuItems = i);
  }

  get filteredItems(): MenuItem[] {
    let items = this.selectedCategoryId
      ? this.menuItems.filter(i => i.categoryId === this.selectedCategoryId)
      : this.menuItems;

    if (this.searchTerm) {
      const term = this.searchTerm.toLowerCase();
      items = items.filter(i => i.name.toLowerCase().includes(term) || (i.description || '').toLowerCase().includes(term));
    }
    return items;
  }

  get availableCount(): number {
    return this.menuItems.filter(i => i.isAvailable && !i.is86d).length;
  }

  get eightySixCount(): number {
    return this.menuItems.filter(i => i.is86d).length;
  }

  toggle86(item: MenuItem): void {
    this.menuService.toggle86(item.id);
  }

  selectCategory(id: number | null): void {
    this.selectedCategoryId = this.selectedCategoryId === id ? null : id;
  }

  getCategoryName(categoryId: number): string {
    return this.categories.find(c => c.id === categoryId)?.name?.toUpperCase() || '';
  }
}
