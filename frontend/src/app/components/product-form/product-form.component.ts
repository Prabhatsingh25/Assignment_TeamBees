import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ApiService, Product } from '../../services/api.service';

@Component({
  selector: 'app-product-form',
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.css']
})
export class ProductFormComponent implements OnInit {
  productId: number | null = null;
  loading = false;
  error = '';
  success = '';
  imageFile: File | null = null;

  formData = {
    name: '',
    price: 0,
    stockQty: 0
  };

  constructor(
    private apiService: ApiService,
    private router: Router,
    private route: ActivatedRoute
  ) { }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.productId = +id;
      this.fetchProduct();
    }
  }

  fetchProduct(): void {
    if (this.productId) {
      this.apiService.getProduct(this.productId).subscribe({
        next: (product) => {
          this.formData = {
            name: product.name,
            price: product.price,
            stockQty: product.stockQty
          };
        },
        error: (err) => {
          this.error = 'Failed to fetch product: ' + err.message;
        }
      });
    }
  }

  onFileChange(event: any): void {
    if (event.target.files && event.target.files.length > 0) {
      this.imageFile = event.target.files[0];
    }
  }

  onSubmit(): void {
    this.loading = true;
    this.error = '';
    this.success = '';

    const productData: Product = {
      productId: this.productId || 0,
      name: this.formData.name,
      price: this.formData.price,
      stockQty: this.formData.stockQty
    };

    const operation = this.productId
      ? this.apiService.updateProduct(this.productId, productData)
      : this.apiService.createProduct(productData);

    operation.subscribe({
      next: (response: any) => {
        const id = this.productId || response.productId;
        this.success = this.productId ? 'Product updated successfully!' : 'Product created successfully!';

        // Upload image if provided
        if (this.imageFile) {
          const formData = new FormData();
          formData.append('image', this.imageFile);
          
          this.apiService.uploadProductImage(id, formData).subscribe({
            next: () => {
              this.success += ' Image uploaded successfully!';
              setTimeout(() => this.router.navigate(['/']), 2000);
            },
            error: (err) => {
              this.error = 'Product saved but image upload failed: ' + err.message;
              this.loading = false;
            }
          });
        } else {
          setTimeout(() => this.router.navigate(['/']), 2000);
        }
        
        this.loading = false;
      },
      error: (err) => {
        this.error = 'Failed to save product: ' + (err.error?.message || err.message);
        this.loading = false;
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/']);
  }
}
