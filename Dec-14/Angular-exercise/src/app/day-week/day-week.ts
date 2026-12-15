
import { Component } from '@angular/core';

@Component({
  selector: 'app-day-week',
  standalone: true,
  templateUrl: './day-week.html',
  styleUrl: './day-week.css'
})
export class DayWeek {

  day = 1;

  selectDay(value: number) {
    this.day = value;
  }
}
