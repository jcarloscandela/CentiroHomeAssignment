import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.model';
import { SearchInputComponent } from '../shared/search-input/search-input.component';

@Component({
  selector: 'app-order-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule, SearchInputComponent],
  templateUrl: './order-list.component.html'
})
export class OrderListComponent implements OnInit {
  private orderService = inject(OrderService);
  
  orders = signal<Order[]>([]);
  filteredOrders = signal<Order[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);
  searchTerm = signal('');
  sortField = signal<keyof Order>('orderNumber');
  sortDirection = signal<'asc' | 'desc'>('asc');

  tableColumns = [
    { key: 'orderNumber', label: 'Order Number' },
    { key: 'orderDate', label: 'Order Date' },
    { key: 'customerName', label: 'Customer' },
    { key: 'totalItems', label: 'Items' },
    { key: 'totalAmount', label: 'Total Amount' },
    { key: 'actions', label: 'Actions', sortable: false }
  ];

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.loading.set(true);
    this.error.set(null);
    
    this.orderService.getAllOrders().subscribe({
      next: (orders) => {
        this.orders.set(orders);
        this.filteredOrders.set(orders);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load orders. Please try again.');
        this.loading.set(false);
        console.error('Error loading orders:', err);
      }
    });
  }

  onSearch(term: string) {
    this.searchTerm.set(term);
    const lowerTerm = term.toLowerCase();
    
    if (!term) {
      this.filteredOrders.set(this.orders());
      return;
    }

    const filtered = this.orders().filter(order =>
      order.orderNumber.toLowerCase().includes(lowerTerm) ||
      order.customerName.toLowerCase().includes(lowerTerm) ||
      order.customerNumber.toLowerCase().includes(lowerTerm)
    );
    
    this.filteredOrders.set(filtered);
  }

  sortBy(field: keyof Order) {
    if (this.sortField() === field) {
      this.sortDirection.set(this.sortDirection() === 'asc' ? 'desc' : 'asc');
    } else {
      this.sortField.set(field);
      this.sortDirection.set('asc');
    }

    const sorted = [...this.filteredOrders()].sort((a, b) => {
      const aVal = a[field];
      const bVal = b[field];
      const direction = this.sortDirection() === 'asc' ? 1 : -1;

      if (typeof aVal === 'string' && typeof bVal === 'string') {
        return aVal.localeCompare(bVal) * direction;
      }
      if (typeof aVal === 'number' && typeof bVal === 'number') {
        return (aVal - bVal) * direction;
      }
      return 0;
    });

    this.filteredOrders.set(sorted);
  }

  deleteOrder(orderNumber: string, event: Event) {
    event.preventDefault();
    event.stopPropagation();
    
    if (!confirm(`Are you sure you want to delete order ${orderNumber}?`)) {
      return;
    }

    this.orderService.deleteOrder(orderNumber).subscribe({
      next: () => {
        this.orders.set(this.orders().filter(o => o.orderNumber !== orderNumber));
        this.filteredOrders.set(this.filteredOrders().filter(o => o.orderNumber !== orderNumber));
      },
      error: (err) => {
        alert('Failed to delete order. Please try again.');
        console.error('Error deleting order:', err);
      }
    });
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString();
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }
}
