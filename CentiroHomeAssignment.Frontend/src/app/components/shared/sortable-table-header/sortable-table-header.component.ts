import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';

export interface SortableColumn {
  key: string;
  label: string;
  sortable?: boolean;
}

@Component({
  selector: 'app-sortable-table-header',
  standalone: true,
  imports: [CommonModule],
  template: `
    <th 
      *ngFor="let column of columns()"
      [class.cursor-pointer]="column.sortable !== false"
      [class.hover:bg-gray-100]="column.sortable !== false"
      (click)="column.sortable !== false && onSort(column.key)"
      class="px-6 py-3 text-left text-xs font-medium text-gray-500 uppercase tracking-wider"
    >
      <div class="flex items-center gap-2">
        {{ column.label }}
        @if (column.sortable !== false && sortField() === column.key) {
          <svg 
            class="w-4 h-4 transition-transform" 
            [class.rotate-180]="sortDirection() === 'desc'" 
            fill="none" 
            stroke="currentColor" 
            viewBox="0 0 24 24"
          >
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 15l7-7 7 7"/>
          </svg>
        }
      </div>
    </th>
  `
})
export class SortableTableHeaderComponent {
  columns = input.required<SortableColumn[]>();
  sortField = input<string>('');
  sortDirection = input<'asc' | 'desc'>('asc');
  sort = output<string>();

  onSort(field: string) {
    this.sort.emit(field);
  }
}
