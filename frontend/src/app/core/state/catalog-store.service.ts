import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';
import { Author } from '../models/author';
import { Book } from '../models/book';
import { Genre } from '../models/genre';

@Injectable({
  providedIn: 'root'
})
export class CatalogStoreService {
  private readonly genresSubject = new BehaviorSubject<Genre[]>([]);
  private readonly authorsSubject = new BehaviorSubject<Author[]>([]);
  private readonly booksSubject = new BehaviorSubject<Book[]>([]);

  readonly genres$ = this.genresSubject.asObservable();
  readonly authors$ = this.authorsSubject.asObservable();
  readonly books$ = this.booksSubject.asObservable();

  setGenres(genres: Genre[]): void {
    this.genresSubject.next(genres);
  }

  setAuthors(authors: Author[]): void {
    this.authorsSubject.next(authors);
  }

  setBooks(books: Book[]): void {
    this.booksSubject.next(books);
  }
}
