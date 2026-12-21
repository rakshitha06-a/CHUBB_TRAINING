
import { TestBed } from '@angular/core/testing';
import { LibraryService } from './library';

describe('LibraryService', () => {
  let service: LibraryService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(LibraryService);
  });

  it('should have 50 books initially', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should add 10 books to the library', () => {
    service.addBooks(10);

    expect(service.getAvailableBooks()).toBe(60);
  });

  it('should reduce book count after borrowing 5 books', () => {
    service.borrowBooks(5);

    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should reject borrowing more books than available', () => {
    expect(() => service.borrowBooks(60))
      .toThrowError('Not enough books available');

    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should update book count after borrowing and returning books', () => {
    service.borrowBooks(10);
    service.returnBooks(5);

    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should return true when 20 books are available', () => {
    expect(service.isAvailable(20)).toBeTruthy();
  });

  it('should return false when 100 books are unavailable', () => {
    expect(service.isAvailable(100)).toBeFalsy();
  });

  it('should reject adding negative quantity', () => {
    expect(() => service.addBooks(-5))
      .toThrowError('Quantity must be positive');

    expect(service.getAvailableBooks()).toBe(50);
  });

});
