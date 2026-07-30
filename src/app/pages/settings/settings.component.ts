import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../core/services/auth.service';
import { TableService } from '../../core/services/table.service';
import { MenuService } from '../../core/services/menu.service';
import { RestaurantTable } from '../../core/models/table.model';
import { Category, MenuItem } from '../../core/models/menu.model';
import { User } from '../../core/models/user.model';

@Component({
  selector: 'os-settings',
  templateUrl: './settings.component.html',
  styleUrls: ['./settings.component.scss'],
})
export class SettingsComponent implements OnInit {
  activeTab: 'tables' | 'menu' | 'categories' | 'users' = 'tables';

  tables: RestaurantTable[] = [];
  categories: Category[] = [];
  menuItems: MenuItem[] = [];
  users: User[] = [];

  showTableForm = false;
  editingTable: RestaurantTable | null = null;
  tableName = '';
  tableCapacity = 4;
  tableSection = 'Indoor Section';
  tableArea = '';

  showCategoryForm = false;
  editingCategory: Category | null = null;
  categoryName = '';
  categorySortOrder = 0;
  categoryIsActive = true;

  showItemForm = false;
  editingItem: MenuItem | null = null;
  itemName = '';
  itemPrice = 0;
  itemDescription = '';
  itemCategoryId = 0;
  itemIsAvailable = true;

  showDeleteConfirm = false;
  deleteTarget: { type: string; id: number; name: string } | null = null;

  showUserForm = false;
  editingUser: User | null = null;
  userName = '';
  userPin = '';
  userRole = 'waiter';
  userIsActive = true;
  pinError = '';
  checkingPin = false;

  roles = ['admin', 'manager', 'cashier', 'waiter', 'kitchen', 'bartender', 'juice_bar'];

  sections = ['Indoor Section', 'Terrace Section', 'Nature Section', "Grill's Bar Section", 'Other Tables'];

  constructor(
    public auth: AuthService,
    private tableService: TableService,
    private menuService: MenuService,
  ) {}

  ngOnInit(): void {
    this.tableService.tables$.subscribe(t => this.tables = [...t]);
    this.menuService.categories$.subscribe(c => this.categories = [...c]);
    this.menuService.menuItems$.subscribe(m => this.menuItems = [...m]);
    this.tableService.loadTables();
    this.menuService.loadCategories();
    this.menuService.loadMenuItems();
    this.auth.getUsers().subscribe(u => this.users = u);
  }

  refreshAll(): void {
    this.tableService.loadTables();
    this.menuService.loadCategories();
    this.menuService.loadMenuItems();
    this.auth.getUsers().subscribe(u => this.users = u);
  }

  // --- Tables ---
  openTableForm(table?: RestaurantTable): void {
    if (table) {
      this.editingTable = table;
      this.tableName = table.name;
      this.tableCapacity = table.capacity;
      this.tableSection = table.section;
      this.tableArea = table.area || '';
    } else {
      this.editingTable = null;
      this.tableName = '';
      this.tableCapacity = 4;
      this.tableSection = 'Indoor Section';
      this.tableArea = '';
    }
    this.showTableForm = true;
  }

  saveTable(): void {
    const data = { name: this.tableName, capacity: this.tableCapacity, section: this.tableSection, area: this.tableArea || undefined };
    if (this.editingTable) {
      this.tableService.updateTable(this.editingTable.id, data).subscribe(() => {
        this.showTableForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    } else {
      this.tableService.createTable(data).subscribe(() => {
        this.showTableForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    }
  }

  // --- Categories ---
  openCategoryForm(category?: Category): void {
    if (category) {
      this.editingCategory = category;
      this.categoryName = category.name;
      this.categorySortOrder = category.sortOrder;
      this.categoryIsActive = category.isActive ?? true;
    } else {
      this.editingCategory = null;
      this.categoryName = '';
      this.categorySortOrder = this.categories.length + 1;
      this.categoryIsActive = true;
    }
    this.showCategoryForm = true;
  }

  saveCategory(): void {
    const data = { name: this.categoryName, sortOrder: this.categorySortOrder, isActive: this.categoryIsActive };
    if (this.editingCategory) {
      this.menuService.updateCategory(this.editingCategory.id, data).subscribe(() => {
        this.showCategoryForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    } else {
      this.menuService.createCategory({ name: this.categoryName, sortOrder: this.categorySortOrder }).subscribe(() => {
        this.showCategoryForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    }
  }

  // --- Menu Items ---
  openItemForm(item?: MenuItem): void {
    if (item) {
      this.editingItem = item;
      this.itemName = item.name;
      this.itemPrice = item.price;
      this.itemDescription = item.description || '';
      this.itemCategoryId = item.categoryId;
      this.itemIsAvailable = item.isAvailable;
    } else {
      this.editingItem = null;
      this.itemName = '';
      this.itemPrice = 0;
      this.itemDescription = '';
      this.itemCategoryId = this.categories[0]?.id || 0;
      this.itemIsAvailable = true;
    }
    this.showItemForm = true;
  }

  saveItem(): void {
    if (this.editingItem) {
      this.menuService.updateMenuItem(this.editingItem.id, {
        name: this.itemName, price: this.itemPrice, description: this.itemDescription || undefined,
        isAvailable: this.itemIsAvailable,
      }).subscribe(() => {
        this.showItemForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    } else {
      this.menuService.createMenuItem({
        name: this.itemName, price: this.itemPrice, description: this.itemDescription || undefined,
        categoryId: this.itemCategoryId, isAvailable: this.itemIsAvailable,
      }).subscribe(() => {
        this.showItemForm = false;
        this.tableService.loadTables();
        this.menuService.loadCategories();
        this.menuService.loadMenuItems();
      });
    }
  }

  // --- Delete ---
  confirmDelete(type: string, id: number, name: string): void {
    this.deleteTarget = { type, id, name };
    this.showDeleteConfirm = true;
  }

  executeDelete(): void {
    if (!this.deleteTarget) return;
    const { type, id } = this.deleteTarget;
    const afterDelete = () => {
      this.showDeleteConfirm = false;
      this.deleteTarget = null;
      this.tableService.loadTables();
      this.menuService.loadCategories();
      this.menuService.loadMenuItems();
    };
    if (type === 'table') this.tableService.deleteTable(id).subscribe(() => afterDelete());
    else if (type === 'category') this.menuService.deleteCategory(id).subscribe(() => afterDelete());
    else if (type === 'item') this.menuService.deleteMenuItem(id).subscribe(() => afterDelete());
    else if (type === 'user') this.auth.deleteUser(id).subscribe(() => afterDelete());
  }

  cancelDelete(): void {
    this.showDeleteConfirm = false;
    this.deleteTarget = null;
  }

  // --- Users ---
  openUserForm(user?: User): void {
    this.pinError = '';
    if (user) {
      this.editingUser = user;
      this.userName = user.name;
      this.userPin = '';
      this.userRole = user.role;
      this.userIsActive = user.active;
    } else {
      this.editingUser = null;
      this.userName = '';
      this.userPin = '';
      this.userRole = 'waiter';
      this.userIsActive = true;
    }
    this.showUserForm = true;
  }

  saveUser(): void {
    this.pinError = '';
    if (this.userPin && !/^\d{4}$/.test(this.userPin)) {
      this.pinError = 'PIN must be exactly 4 digits';
      return;
    }
    const needsPinCheck = !!this.userPin;
    if (needsPinCheck) {
      this.checkingPin = true;
      this.auth.checkPin(this.userPin).subscribe(available => {
        this.checkingPin = false;
        if (!available) {
          this.pinError = 'This PIN is already taken by another user';
          return;
        }
        this.doSaveUser();
      });
    } else {
      this.doSaveUser();
    }
  }

  get canSaveUser(): boolean {
    if (!this.userName) return false;
    if (this.checkingPin) return false;
    if (!this.editingUser && !this.userPin) return false;
    if (this.userPin && !/^\d{4}$/.test(this.userPin)) return false;
    return true;
  }

  private doSaveUser(): void {
    if (this.editingUser) {
      this.auth.updateUser(this.editingUser.id, {
        fullName: this.userName, role: this.userRole, isActive: this.userIsActive,
      }).subscribe(() => {
        if (this.userPin) {
          this.auth.adminChangePin(this.editingUser!.id, this.userPin).subscribe(() => {
            this.showUserForm = false;
            this.refreshAll();
          });
        } else {
          this.showUserForm = false;
          this.refreshAll();
        }
      });
    } else {
      this.auth.createUser({ fullName: this.userName, pin: this.userPin, role: this.userRole }).subscribe(() => {
        this.showUserForm = false;
        this.refreshAll();
      });
    }
  }
}
