import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-productdetails',
  standalone: true,
  imports: [],
  templateUrl: './productdetails.html',
  styleUrl: './productdetails.css'
})
export class ProductDetails {

  route = inject(ActivatedRoute);
  router = inject(Router);

  productId = this.route.snapshot.paramMap.get('id');
  productName = this.route.snapshot.paramMap.get('name');

  products = [
    { id: 101, name: 'Laptop', price: 55000 },
    { id: 102, name: 'Smartphone', price: 25000 },
    { id: 103, name: 'Monitor', price: 12000 },
    { id: 104, name: 'Keyboard', price: 1500 },
    { id: 105, name: 'Mouse', price: 800 }
  ];

  isValidProduct = this.products.some(
    p => p.id === Number(this.productId) && p.name === this.productName
  );

  goBack() {
    this.router.navigate(['/products']);
  }
}