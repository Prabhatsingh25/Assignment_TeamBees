import { Component, OnInit } from '@angular/core';
import { ApiService, Order } from '../../services/api.service';

@Component({
  selector: 'app-order-history',
  templateUrl: './order-history.component.html',
  styleUrls: ['./order-history.component.css']
})
export class OrderHistoryComponent implements OnInit {
  orders: Order[] = [];
  loading = true;
  error = '';

  constructor(private apiService: ApiService) { }

  ngOnInit(): void {
    this.fetchOrders();
  }

  fetchOrders(): void {
    this.loading = true;
    this.apiService.getOrders().subscribe({
      next: (data) => {
        this.orders = data;
        this.error = '';
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to fetch orders: ' + err.message;
        this.loading = false;
      }
    });
  }

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString() + ' ' + date.toLocaleTimeString();
  }
}
