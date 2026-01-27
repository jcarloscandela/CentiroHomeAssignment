import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './order-details.component.html'
})
export class OrderDetailsComponent implements OnInit {
  private orderService = inject(OrderService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  
  order = signal<Order | null>(null);
  loading = signal(false);
  error = signal<string | null>(null);

  ngOnInit() {
    const orderNumber = this.route.snapshot.paramMap.get('orderNumber');
    if (orderNumber) {
      this.loadOrder(orderNumber);
    }
  }

  loadOrder(orderNumber: string) {
    this.loading.set(true);
    this.error.set(null);
    
    this.orderService.getOrderByNumber(orderNumber).subscribe({
      next: (order) => {
        this.order.set(order);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load order. Please try again.');
        this.loading.set(false);
        console.error('Error loading order:', err);
      }
    });
  }

  deleteOrder() {
    const order = this.order();
    if (!order) return;

    if (!confirm(`Are you sure you want to delete order ${order.orderNumber}?`)) {
      return;
    }

    this.orderService.deleteOrder(order.orderNumber).subscribe({
      next: () => {
        this.router.navigate(['/orders']);
      },
      error: (err) => {
        alert('Failed to delete order. Please try again.');
        console.error('Error deleting order:', err);
      }
    });
  }

  formatDate(date: string): string {
    return new Date(date).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'long',
      day: 'numeric'
    });
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }
}
