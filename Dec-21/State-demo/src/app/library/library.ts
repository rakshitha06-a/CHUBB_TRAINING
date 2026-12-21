
import { Component, signal } from '@angular/core';

@Component({
  selector: 'app-library',
  standalone: true,
  templateUrl: './library.html',
  styleUrl: './library.css'
})
export class Library {

  books = signal<number>(10);

  add() {
    this.books.update((value: number) => value + 1);
  }

  borrow() {
    if (this.books() > 0) {
      this.books.update((value: number) => value - 1);
    }
  }

  reset() {
    this.books.set(10);
  }
}
