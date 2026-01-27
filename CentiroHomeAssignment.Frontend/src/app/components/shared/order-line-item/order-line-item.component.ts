import { Component, input, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormGroup } from '@angular/forms';

@Component({
  selector: 'app-order-line-item',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div [formGroup]="formGroup()" class="border border-gray-200 rounded-lg p-4 bg-gray-50">
      <div class="flex justify-between items-center mb-4">
        <h3 class="text-lg font-medium text-gray-900">Line {{ lineNumber() }}</h3>
        @if (showRemoveButton()) {
          <button 
            type="button" 
            (click)="remove.emit()"
            class="text-danger-600 hover:text-danger-700"
          >
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12"/>
            </svg>
          </button>
        }
      </div>

      <div class="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        <div class="hidden">
          <input type="number" formControlName="orderLineNumber" class="input" />
        </div>

        <div>
          <label class="label">
            Product Number <span class="text-danger-500">*</span>
          </label>
          <input 
            type="text" 
            formControlName="productNumber"
            [class.border-danger-500]="isFieldInvalid('productNumber')"
            class="input uppercase"
            placeholder="PROD-001"
          />
          @if (isFieldInvalid('productNumber')) {
            <p class="mt-1 text-sm text-danger-600">Required</p>
          }
        </div>

        <div>
          <label class="label">
            Product Name <span class="text-danger-500">*</span>
          </label>
          <input 
            type="text" 
            formControlName="name"
            [class.border-danger-500]="isFieldInvalid('name')"
            class="input"
            placeholder="Product Name"
          />
          @if (isFieldInvalid('name')) {
            <p class="mt-1 text-sm text-danger-600">Required</p>
          }
        </div>

        <div>
          <label class="label">
            Product Group <span class="text-danger-500">*</span>
          </label>
          <input 
            type="text" 
            formControlName="productGroup"
            [class.border-danger-500]="isFieldInvalid('productGroup')"
            class="input"
            placeholder="Electronics"
          />
          @if (isFieldInvalid('productGroup')) {
            <p class="mt-1 text-sm text-danger-600">Required</p>
          }
        </div>

        <div class="md:col-span-2 lg:col-span-3">
          <label class="label">
            Description <span class="text-danger-500">*</span>
          </label>
          <textarea 
            formControlName="description"
            [class.border-danger-500]="isFieldInvalid('description')"
            class="input"
            rows="2"
            placeholder="Product description"
          ></textarea>
          @if (isFieldInvalid('description')) {
            <p class="mt-1 text-sm text-danger-600">Required</p>
          }
        </div>

        <div>
          <label class="label">
            Quantity <span class="text-danger-500">*</span>
          </label>
          <input 
            type="number" 
            formControlName="quantity"
            [class.border-danger-500]="isFieldInvalid('quantity')"
            class="input"
            min="1"
            placeholder="1"
          />
          @if (isFieldInvalid('quantity')) {
            <p class="mt-1 text-sm text-danger-600">Must be at least 1</p>
          }
        </div>

        <div>
          <label class="label">
            Unit Price <span class="text-danger-500">*</span>
          </label>
          <input 
            type="number" 
            formControlName="price"
            [class.border-danger-500]="isFieldInvalid('price')"
            class="input"
            min="0"
            step="0.01"
            placeholder="0.00"
          />
          @if (isFieldInvalid('price')) {
            <p class="mt-1 text-sm text-danger-600">Must be 0 or greater</p>
          }
        </div>

        <div>
          <label class="label">Line Total</label>
          <div class="input bg-gray-100 font-semibold text-gray-900">
            {{ calculateLineTotal() }}
          </div>
        </div>
      </div>
    </div>
  `
})
export class OrderLineItemComponent {
  formGroup = input.required<FormGroup>();
  lineNumber = input.required<number>();
  showRemoveButton = input<boolean>(true);
  remove = output<void>();

  isFieldInvalid(fieldName: string): boolean {
    const field = this.formGroup().get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  calculateLineTotal(): string {
    const line = this.formGroup().value;
    const total = (line.quantity || 0) * (line.price || 0);
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(total);
  }
}
