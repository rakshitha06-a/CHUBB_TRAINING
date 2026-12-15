
import { Component } from '@angular/core';
import { StudentGrades } from './student-grades/student-grades';
import { ProductStock } from './product-stock/product-stock';
import { DayWeek } from './day-week/day-week';
import { CityManagement } from './city-management/city-management';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    StudentGrades,
    ProductStock,
    DayWeek,
    CityManagement
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
}
