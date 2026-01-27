export interface Order {
  orderNumber: string;
  orderDate: string;
  customerName: string;
  customerNumber: string;
  orderLines: OrderLine[];
  totalAmount: number;
  totalItems: number;
}

export interface OrderLine {
  orderLineNumber: number;
  productNumber: string;
  quantity: number;
  name: string;
  description: string;
  price: number;
  productGroup: string;
  totalPrice: number;
}

export interface CreateOrderDto {
  orderNumber: string;
  orderDate: string;
  customerName: string;
  customerNumber: string;
  orderLines: CreateOrderLineDto[];
}

export interface CreateOrderLineDto {
  orderLineNumber: number;
  productNumber: string;
  quantity: number;
  name: string;
  description: string;
  price: number;
  productGroup: string;
}
