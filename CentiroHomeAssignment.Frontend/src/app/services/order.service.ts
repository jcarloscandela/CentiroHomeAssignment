import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, CreateOrderDto } from '../models/order.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/orders`;

  getAllOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(this.apiUrl);
  }

  getOrderByNumber(orderNumber: string): Observable<Order> {
    return this.http.get<Order>(`${this.apiUrl}/${orderNumber}`);
  }

  getOrdersByCustomer(customerNumber: string): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.apiUrl}/customer/${customerNumber}`);
  }

  createOrder(order: CreateOrderDto): Observable<Order> {
    return this.http.post<Order>(this.apiUrl, order);
  }

  updateOrder(orderNumber: string, order: CreateOrderDto): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${orderNumber}`, order);
  }

  deleteOrder(orderNumber: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${orderNumber}`);
  }
}
