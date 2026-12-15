
import { Component, signal, computed } from '@angular/core';
import { UpdateMarks } from './updatemarks/updatemarks';

@Component({
  selector: 'app-root',
  imports: [UpdateMarks],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  studentName = 'Arjun Kumar';

  mathematics = signal(75);
  science = signal(80);
  english = signal(85);

  totalMarks = computed(() =>
    this.mathematics() +
    this.science() +
    this.english()
  );

  percentage = computed(() =>
    (this.totalMarks() / 300) * 100
  );

  result = computed(() =>
    this.percentage() >= 40 ? 'PASS' : 'FAIL'
  );

  updateMarks(marks: {
    mathematics: number;
    science: number;
    english: number;
  }) {

    this.mathematics.set(marks.mathematics);
    this.science.set(marks.science);
    this.english.set(marks.english);

  }
}
