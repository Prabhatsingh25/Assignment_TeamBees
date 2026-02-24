import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

export interface Product {
  productId: number;
  name: string;
  price: number;
  stockQty: number;
  imageUrl?: string;
  blobName?: string;
}

export interface OrderItem {
  productId: number;
  qty: number;
}

export interface CreateOrderDto {
  customerName: string;
  orderItems: OrderItem[];
}

export interface Order {
  orderId: number;
  customerName: string;
  orderDate: string;
  status: string;
  orderItems: OrderItem[];
}

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private productServiceUrl = environment.productServiceUrl;
  private orderServiceUrl = environment.orderServiceUrl;

  constructor(private http: HttpClient) { }

  // Product Service APIs
  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.productServiceUrl}/products`);
  }

  getProduct(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.productServiceUrl}/products/${id}`);
  }

  createProduct(product: Product): Observable<Product> {
    return this.http.post<Product>(`${this.productServiceUrl}/products`, product);
  }

  updateProduct(id: number, product: Product): Observable<any> {
    return this.http.put(`${this.productServiceUrl}/products/${id}`, product);
  }

  deleteProduct(id: number): Observable<any> {
    return this.http.delete(`${this.productServiceUrl}/products/${id}`);
  }

  uploadProductImage(id: number, formData: FormData): Observable<any> {
    return this.http.post(`${this.productServiceUrl}/products/${id}/image`, formData);
  }

  // Order Service APIs
  createOrder(order: CreateOrderDto): Observable<Order> {
    return this.http.post<Order>(`${this.orderServiceUrl}/orders`, order);
  }

  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.orderServiceUrl}/orders`);
  }

  getOrder(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.orderServiceUrl}/orders/${id}`);
  }
}
