
import { Component, signal } from '@angular/core';
import { Employee } from './employee/employee';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Employee],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  showEmployee = signal(false);

  salary = signal(50000);

  showComponent() {
    this.showEmployee.set(true);
  }

  increaseSalary() {
    this.salary.update(value => value + 5000);
  }

  hideComponent() {
    this.showEmployee.set(false);
  }

}


/*
import { Component } from '@angular/core';

import {
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DatePipe,
  PercentPipe,
  DecimalPipe,
  SlicePipe,
  JsonPipe
} from '@angular/common';
import { MaskPipe } from './mask-pipe-pipe';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    MaskPipe,
    UpperCasePipe,
    LowerCasePipe,
    TitleCasePipe,
    CurrencyPipe,
    DatePipe,
    PercentPipe,
    DecimalPipe,
    SlicePipe,
    JsonPipe
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})

export class App {
 policyNumber='1234567890';
 accountNumber='9154644611';
 mobileNumber='9490146907';

}
*/