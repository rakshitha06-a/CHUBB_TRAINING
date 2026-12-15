
import { Component, input, output } from '@angular/core';

@Component({
  selector: 'app-updatemarks',
  imports: [],
  templateUrl: './updatemarks.html',
  styleUrl: './updatemarks.css'
})
export class UpdateMarks {

  mathematics = input<number>(75);
  science = input<number>(80);
  english = input<number>(85);

  marksChanged = output<{
    mathematics: number;
    science: number;
    english: number;
  }>();

  increaseMarks(subject: string) {

    let math = this.mathematics();
    let sci = this.science();
    let eng = this.english();

    if (subject === 'mathematics') {
      math = Math.min(100, math + 5);
    }

    if (subject === 'science') {
      sci = Math.min(100, sci + 5);
    }

    if (subject === 'english') {
      eng = Math.min(100, eng + 5);
    }

    this.marksChanged.emit({
      mathematics: math,
      science: sci,
      english: eng
    });
  }

  decreaseMarks(subject: string) {

    let math = this.mathematics();
    let sci = this.science();
    let eng = this.english();

    if (subject === 'mathematics') {
      math = Math.max(0, math - 5);
    }

    if (subject === 'science') {
      sci = Math.max(0, sci - 5);
    }

    if (subject === 'english') {
      eng = Math.max(0, eng - 5);
    }

    this.marksChanged.emit({
      mathematics: math,
      science: sci,
      english: eng
    });
  }

  resetMarks() {

    this.marksChanged.emit({
      mathematics: 75,
      science: 80,
      english: 85
    });

  }
}
