import { Component, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormControl } from '@angular/forms';

@Component({
  selector: 'app-form-field',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div>
      <label class="label">
        {{ label() }} 
        @if (required()) {
          <span class="text-danger-500">*</span>
        }
      </label>
      <input 
        [type]="type()"
        [formControl]="control()"
        [class.border-danger-500]="showError()"
        [class]="inputClass()"
        [placeholder]="placeholder()"
      />
      @if (showError() && errorMessage()) {
        <p class="mt-1 text-sm text-danger-600">
          {{ errorMessage() }}
        </p>
      }
    </div>
  `
})
export class FormFieldComponent {
  label = input.required<string>();
  control = input.required<FormControl>();
  type = input<string>('text');
  placeholder = input<string>('');
  required = input<boolean>(false);
  errorMessage = input<string>('');
  inputClass = input<string>('input');

  showError() {
    const ctrl = this.control();
    return ctrl.invalid && (ctrl.dirty || ctrl.touched);
  }
}
