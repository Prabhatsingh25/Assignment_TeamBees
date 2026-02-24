import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ApiService, Product, CreateOrderDto, OrderItem } from '../../services/api.service';

@Component({
  selector: 'app-place-order',
  templateUrl: './place-order.component.html',
  styleUrls: ['./place-order.component.css']
})
export class PlaceOrderComponent implements OnInit {
  products: Product[] = [];
  customerName = '';
  orderItems: OrderItem[] = [{ productId: 0, qty: 1 }];
  loading = false;
  error = '';
  success = '';

  constructor(
    private apiService: ApiService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.fetchProducts();
  }

  fetchProducts(): void {
    this.apiService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
      },
      error: (err) => {
        this.error = 'Failed to fetch products: ' + err.message;
      }
    });
  }

  addOrderItem(): void {
    this.orderItems.push({ productId: 0, qty: 1 });
  }

  removeOrderItem(index: number): void {
    if (this.orderItems.length > 1) {
      this.orderItems.splice(index, 1);
    }
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';
    this.success = '';

    // Validate order items
    const validItems = this.orderItems.filter(item => item.productId > 0 && item.qty > 0);
    if (validItems.length === 0) {
      this.error = 'Please add at least one product to the order';
      this.loading = false;
      return;
    }

    const orderData: CreateOrderDto = {
      customerName: this.customerName,
      orderItems: validItems
    };

    this.apiService.createOrder(orderData).subscribe({
      next: () => {
        this.success = 'Order placed successfully!';
        setTimeout(() => this.router.navigate(['/orders']), 2000);
      },
      error: (err) => {
        this.error = 'Failed to place order: ' + (err.error?.message || err.message);
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/orders']);
  }
}
