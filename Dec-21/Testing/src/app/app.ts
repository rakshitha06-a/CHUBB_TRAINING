import { Component } from '@angular/core';
import { Counter } from './counter/counter';
import { Temperature } from './temperature/temperature';
import { Payroll } from './payroll/payroll';
import { Product } from './product/product';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Counter,Temperature,Payroll,Product],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {}