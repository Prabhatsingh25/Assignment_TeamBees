import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { ApiService, Product } from '../../services/api.service';

@Component({
  selector: 'app-product-list',
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = [];
  loading = true;
  error = '';

  constructor(
    private apiService: ApiService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.fetchProducts();
  }

  fetchProducts(): void {
    this.loading = true;
    this.apiService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        this.error = '';
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to fetch products: ' + err.message;
        this.loading = false;
      }
    });
  }

  editProduct(id: number): void {
    this.router.navigate(['/products/edit', id]);
  }

  deleteProduct(id: number): void {
    if (confirm('Are you sure you want to delete this product?')) {
      this.apiService.deleteProduct(id).subscribe({
        next: () => {
          this.fetchProducts();
        },
        error: (err) => {
          this.error = 'Failed to delete product: ' + err.message;
        }
      });
    }
  }

  getImageError(event: any): void {
    event.target.src = 'https://via.placeholder.com/200';
  }
}
