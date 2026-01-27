import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-search-input',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="relative">
      <div class="pointer-events-none absolute inset-y-0 left-0 flex items-center pl-3">
        <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z"/>
        </svg>
      </div>
      <input 
        type="text" 
        [value]="value()"
        (input)="onInputChange($any($event.target).value)"
        [placeholder]="placeholder()"
        class="input pl-10 w-full"
      />
    </div>
  `
})
export class SearchInputComponent {
  value = input<string>('');
  placeholder = input<string>('Search...');
  valueChange = output<string>();

  onInputChange(newValue: string) {
    this.valueChange.emit(newValue);
  }
}
