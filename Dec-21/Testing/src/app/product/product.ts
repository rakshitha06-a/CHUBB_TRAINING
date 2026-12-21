
import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  selector: 'app-product',
  standalone: true,
  imports: [],
  templateUrl: './product.html',
  styleUrl: './product.css'
})
export class Product {

  private discountService = inject(Discount);

  productPrice = 2000;

  finalPrice = signal(2000);

  calculateFinalPrice() {

    const discount = this.discountService.getDiscountPercentage();

    const discountAmount = this.productPrice * discount / 100;

    this.finalPrice.set(this.productPrice - discountAmount);

  }

}
