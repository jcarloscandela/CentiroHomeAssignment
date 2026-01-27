import { Routes } from '@angular/router';
import { OrderListComponent } from './components/order-list/order-list.component';
import { OrderDetailsComponent } from './components/order-details/order-details.component';
import { OrderFormComponent } from './components/order-form/order-form.component';

export const routes: Routes = [
  { path: '', redirectTo: '/orders', pathMatch: 'full' },
  { path: 'orders', component: OrderListComponent },
  { path: 'orders/create', component: OrderFormComponent },
  { path: 'orders/:orderNumber', component: OrderDetailsComponent },
  { path: 'orders/:orderNumber/edit', component: OrderFormComponent },
  { path: '**', redirectTo: '/orders' }
];
