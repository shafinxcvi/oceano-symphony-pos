import { Component, OnInit, OnDestroy } from '@angular/core';
import { TableService } from '../../core/services/table.service';
import { RestaurantTable, TableStatus } from '../../core/models';

@Component({
  selector: 'os-tables',
  templateUrl: './tables.component.html',
  styleUrls: ['./tables.component.scss'],
})
export class TablesComponent implements OnInit, OnDestroy {
  tables: RestaurantTable[] = [];
  filteredTables: RestaurantTable[] = [];
  groupedByArea: { area: string; tables: RestaurantTable[] }[] = [];
  ungroupedTables: RestaurantTable[] = [];
  hasSectionAreas = false;
  sectionAreas: string[] = [];
  selectedAreaId: string | null = null;
  now = Date.now();
  private timerInterval: any;

  sections = [
    { id: 'indoor',      label: 'INDOOR' },
    { id: 'nature',      label: 'NATURE' },
    { id: 'terrace',     label: 'TERRACE' },
    { id: 'grills-bar',  label: "GRILL'S BAR" },
    { id: 'other',       label: 'OTHER' },
  ];
  selectedSectionId = 'indoor';

  selectedTable: RestaurantTable | null = null;
  showBuilder = false;

  constructor(private tableService: TableService) {}

  ngOnInit(): void {
    this.tableService.loadTables();
    this.tableService.tables$.subscribe(tables => {
      this.tables = tables;
      this.recompute();
    });
    this.timerInterval = setInterval(() => { this.now = Date.now(); }, 1000);
  }

  ngOnDestroy(): void {
    clearInterval(this.timerInterval);
  }

  selectSection(sectionId: string): void {
    this.selectedSectionId = sectionId;
    this.selectedAreaId = null;
    this.recompute();
  }

  selectArea(area: string | null): void {
    this.selectedAreaId = area;
    this.recompute();
  }

  private sectionNameForId(id: string): string {
    const map: Record<string, string> = {
      'indoor': 'Indoor Section',
      'nature': 'Nature Section',
      'terrace': 'Terrace Section',
      'grills-bar': "Grill's Bar Section",
      'other': 'Other Tables',
    };
    return map[id] || '';
  }

  private recompute(): void {
    const sectionTables = this.tables.filter(t => t.section === this.sectionNameForId(this.selectedSectionId));

    const allAreas = new Set<string>();
    sectionTables.forEach(t => { if (t.area) allAreas.add(t.area); });
    this.hasSectionAreas = allAreas.size > 0;
    this.sectionAreas = Array.from(allAreas);

    if (this.hasSectionAreas && this.selectedAreaId) {
      this.filteredTables = sectionTables.filter(t => t.area === this.selectedAreaId);
    } else {
      this.filteredTables = sectionTables;
    }

    const groups = new Map<string, RestaurantTable[]>();
    this.filteredTables.forEach(t => {
      if (t.area) {
        if (!groups.has(t.area)) groups.set(t.area, []);
        groups.get(t.area)!.push(t);
      }
    });
    this.groupedByArea = Array.from(groups.entries()).map(([area, tables]) => ({ area, tables }));

    this.ungroupedTables = this.filteredTables.filter(t => !t.area);
  }

  getSectionTotal(id: string): number {
    return this.tables.filter(t => t.section === this.sectionNameForId(id)).length;
  }

  getAreaCount(area: string): number {
    return this.filteredTables.filter(t => t.area === area).length;
  }

  getStatusCount(status: TableStatus): number {
    return this.filteredTables.filter(t => t.status === status).length;
  }

  hasAreas(): boolean {
    return this.hasSectionAreas;
  }

  setStatus(table: RestaurantTable, status: TableStatus, event: Event): void {
    event.stopPropagation();
    this.tableService.updateTableStatus(table.id, status);
  }

  openBuilder(table: RestaurantTable): void {
    this.selectedTable = table;
    this.showBuilder = true;
  }

  closeBuilder(): void {
    this.showBuilder = false;
    this.selectedTable = null;
  }

  onOrderCreated(): void {
    this.showBuilder = false;
    this.selectedTable = null;
  }

  formatTime(date?: Date): string {
    if (!date) return '';
    const totalSeconds = Math.floor((this.now - new Date(date).getTime()) / 1000);
    if (totalSeconds < 0) return '00:00:00';
    const h = Math.floor(totalSeconds / 3600);
    const m = Math.floor((totalSeconds % 3600) / 60);
    const s = totalSeconds % 60;
    return `${String(h).padStart(2, '0')}:${String(m).padStart(2, '0')}:${String(s).padStart(2, '0')}`;
  }

  trackByArea(index: number, item: { area: string }): string {
    return item.area;
  }

  trackByTableId(index: number, table: RestaurantTable): number {
    return table.id;
  }
}
