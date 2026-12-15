
import { Component } from '@angular/core';

@Component({
  selector: 'app-product-stock',
  standalone: true,
  templateUrl: './product-stock.html',
  styleUrl: './product-stock.css'
})
export class ProductStock {

  products = [
    { id: 101, name: 'Laptop', stock: 10 },
    { id: 102, name: 'Mouse', stock: 0 },
    { id: 103, name: 'Keyboard', stock: 3 },
    { id: 104, name: 'Monitor', stock: 15 }
  ];

  purchase(product: any) {
    if (product.stock > 0) {
      product.stock--;
      alert(product.name + ' purchased successfully!');
    }
  }
}
