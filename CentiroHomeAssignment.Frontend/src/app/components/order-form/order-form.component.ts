import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, FormArray, Validators, ReactiveFormsModule } from '@angular/forms';
import { OrderService } from '../../services/order.service';
import { CreateOrderDto, CreateOrderLineDto } from '../../models/order.model';
import { FormFieldComponent } from '../shared/form-field/form-field.component';
import { OrderLineItemComponent } from '../shared/order-line-item/order-line-item.component';

@Component({
  selector: 'app-order-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, FormFieldComponent, OrderLineItemComponent],
  templateUrl: './order-form.component.html'
})
export class OrderFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private orderService = inject(OrderService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  
  orderForm: FormGroup;
  isEditMode = signal(false);
  loading = signal(false);
  error = signal<string | null>(null);
  orderNumber = signal<string | null>(null);

  constructor() {
    this.orderForm = this.fb.group({
      orderNumber: ['', [Validators.required, Validators.pattern(/^[A-Z0-9-]+$/)]],
      orderDate: ['', Validators.required],
      customerName: ['', Validators.required],
      customerNumber: ['', [Validators.required, Validators.pattern(/^[A-Z0-9-]+$/)]],
      orderLines: this.fb.array([])
    });
  }

  ngOnInit() {
    const orderNumber = this.route.snapshot.paramMap.get('orderNumber');
    
    if (orderNumber) {
      this.isEditMode.set(true);
      this.orderNumber.set(orderNumber);
      this.loadOrder(orderNumber);
    } else {
      // Set default date to today
      this.orderForm.patchValue({
        orderDate: new Date().toISOString().split('T')[0]
      });
      // Add one empty line by default
      this.addOrderLine();
    }
  }

  get orderLines(): FormArray {
    return this.orderForm.get('orderLines') as FormArray;
  }

  loadOrder(orderNumber: string) {
    this.loading.set(true);
    this.error.set(null);
    
    this.orderService.getOrderByNumber(orderNumber).subscribe({
      next: (order) => {
        // Disable order number field in edit mode
        this.orderForm.patchValue({
          orderNumber: order.orderNumber,
          orderDate: order.orderDate.split('T')[0],
          customerName: order.customerName,
          customerNumber: order.customerNumber
        });
        
        this.orderForm.get('orderNumber')?.disable();
        
        // Clear existing lines and add order lines
        this.orderLines.clear();
        order.orderLines.forEach(line => {
          this.orderLines.push(this.createOrderLineGroup(line));
        });
        
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load order. Please try again.');
        this.loading.set(false);
        console.error('Error loading order:', err);
      }
    });
  }

  createOrderLineGroup(line?: any): FormGroup {
    return this.fb.group({
      orderLineNumber: [line?.orderLineNumber || this.orderLines.length + 1, [Validators.required, Validators.min(1)]],
      productNumber: [line?.productNumber || '', [Validators.required, Validators.pattern(/^[A-Z0-9-]+$/)]],
      name: [line?.name || '', Validators.required],
      description: [line?.description || '', Validators.required],
      quantity: [line?.quantity || 1, [Validators.required, Validators.min(1)]],
      price: [line?.price || 0, [Validators.required, Validators.min(0)]],
      productGroup: [line?.productGroup || '', Validators.required]
    });
  }

  addOrderLine() {
    this.orderLines.push(this.createOrderLineGroup());
  }

  removeOrderLine(index: number) {
    if (this.orderLines.length > 1) {
      this.orderLines.removeAt(index);
      // Renumber remaining lines
      this.renumberOrderLines();
    }
  }

  renumberOrderLines() {
    this.orderLines.controls.forEach((control, index) => {
      control.patchValue({ orderLineNumber: index + 1 });
    });
  }

  calculateLineTotal(line: any): number {
    return (line.quantity || 0) * (line.price || 0);
  }

  calculateOrderTotal(): number {
    return this.orderLines.controls.reduce((sum, control) => {
      const line = control.value;
      return sum + this.calculateLineTotal(line);
    }, 0);
  }

  calculateTotalItems(): number {
    return this.orderLines.controls.reduce((sum, control) => {
      return sum + (control.value.quantity || 0);
    }, 0);
  }

  onSubmit() {
    if (this.orderForm.invalid) {
      this.orderForm.markAllAsTouched();
      
      // Build detailed error message
      const errors: string[] = [];
      
      // Check order info fields
      if (this.orderForm.get('orderNumber')?.invalid) errors.push('Order Number');
      if (this.orderForm.get('orderDate')?.invalid) errors.push('Order Date');
      if (this.orderForm.get('customerName')?.invalid) errors.push('Customer Name');
      if (this.orderForm.get('customerNumber')?.invalid) errors.push('Customer Number');
      
      // Check order lines
      this.orderLines.controls.forEach((line, index) => {
        if (line.invalid) {
          const lineErrors: string[] = [];
          if (line.get('productNumber')?.invalid) lineErrors.push('Product Number');
          if (line.get('name')?.invalid) lineErrors.push('Name');
          if (line.get('productGroup')?.invalid) lineErrors.push('Group');
          if (line.get('description')?.invalid) lineErrors.push('Description');
          if (line.get('quantity')?.invalid) lineErrors.push('Quantity');
          if (line.get('price')?.invalid) lineErrors.push('Price');
          
          if (lineErrors.length > 0) {
            errors.push(`Line ${index + 1}: ${lineErrors.join(', ')}`);
          }
        }
      });
      
      const errorMessage = errors.length > 0 
        ? `Invalid fields: ${errors.join('; ')}` 
        : 'Please fill in all required fields correctly.';
      
      this.error.set(errorMessage);
      console.log('Form validation errors:', this.orderForm.errors);
      console.log('Form value:', this.orderForm.value);
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    const formValue = this.orderForm.getRawValue();
    const orderDto: CreateOrderDto = {
      orderNumber: formValue.orderNumber,
      orderDate: new Date(formValue.orderDate).toISOString(),
      customerName: formValue.customerName,
      customerNumber: formValue.customerNumber,
      orderLines: formValue.orderLines.map((line: any) => ({
        orderLineNumber: line.orderLineNumber,
        productNumber: line.productNumber,
        name: line.name,
        description: line.description,
        quantity: line.quantity,
        price: line.price,
        productGroup: line.productGroup
      }))
    };

    if (this.isEditMode()) {
      this.orderService.updateOrder(this.orderNumber()!, orderDto).subscribe({
        next: () => {
          this.router.navigate(['/orders', orderDto.orderNumber]);
        },
        error: (err: any) => {
          this.error.set(err.error?.errors?.join(', ') || 'Failed to save order. Please try again.');
          this.loading.set(false);
          console.error('Error saving order:', err);
        }
      });
    } else {
      this.orderService.createOrder(orderDto).subscribe({
        next: () => {
          this.router.navigate(['/orders', orderDto.orderNumber]);
        },
        error: (err: any) => {
          this.error.set(err.error?.errors?.join(', ') || 'Failed to save order. Please try again.');
          this.loading.set(false);
          console.error('Error saving order:', err);
        }
      });
    }
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }

  getControl(fieldName: string): any {
    return this.orderForm.get(fieldName);
  }

  isFieldInvalid(fieldName: string): boolean {
    const field = this.orderForm.get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }

  isLineFieldInvalid(index: number, fieldName: string): boolean {
    const field = this.orderLines.at(index).get(fieldName);
    return !!(field && field.invalid && (field.dirty || field.touched));
  }
}
