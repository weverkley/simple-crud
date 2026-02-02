import { Component, OnInit } from '@angular/core';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { AsyncPipe } from '@angular/common';
import { AuthorService } from '../../core/services/author.service';
import { BookService } from '../../core/services/book.service';
import { GenreService } from '../../core/services/genre.service';
import { CatalogStoreService } from '../../core/state/catalog-store.service';
import { BookDialogComponent } from './book-dialog.component';
import { Book } from '../../core/models/book';
import { Author } from '../../core/models/author';
import { Genre } from '../../core/models/genre';

@Component({
  selector: 'app-books-page',
  imports: [
    MatTableModule,
    MatButtonModule,
    MatIconModule,
    MatDialogModule,
    MatSnackBarModule,
    AsyncPipe
  ],
  template: `
    <div>
      <h2>Livros</h2>
      <button mat-flat-button color="primary" (click)="openDialog()">Novo livro</button>

      <table mat-table [dataSource]="(books$ | async) ?? []" class="mat-elevation-z1">
        <ng-container matColumnDef="title">
          <th mat-header-cell *matHeaderCellDef>Titulo</th>
          <td mat-cell *matCellDef="let item">{{ item.title }}</td>
        </ng-container>

        <ng-container matColumnDef="author">
          <th mat-header-cell *matHeaderCellDef>Autor</th>
          <td mat-cell *matCellDef="let item">{{ item.authorName }}</td>
        </ng-container>

        <ng-container matColumnDef="genre">
          <th mat-header-cell *matHeaderCellDef>Genero</th>
          <td mat-cell *matCellDef="let item">{{ item.genreName }}</td>
        </ng-container>

        <ng-container matColumnDef="publicationDate">
          <th mat-header-cell *matHeaderCellDef>Publicacao</th>
          <td mat-cell *matCellDef="let item">{{ item.publicationDate || '-' }}</td>
        </ng-container>

        <ng-container matColumnDef="actions">
          <th mat-header-cell *matHeaderCellDef>Acoes</th>
          <td mat-cell *matCellDef="let item">
            <button mat-icon-button (click)="openDialog(item)" aria-label="Editar livro">
              <mat-icon>edit</mat-icon>
            </button>
            <button mat-icon-button color="warn" (click)="onDelete(item)" aria-label="Remover livro">
              <mat-icon>delete</mat-icon>
            </button>
          </td>
        </ng-container>

        <tr mat-header-row *matHeaderRowDef="displayedColumns"></tr>
        <tr mat-row *matRowDef="let row; columns: displayedColumns"></tr>
      </table>
    </div>
  `
})
export class BooksPageComponent implements OnInit {
  readonly displayedColumns = ['title', 'author', 'genre', 'publicationDate', 'actions'];
  readonly books$;

  private authors: Author[] = [];
  private genres: Genre[] = [];

  constructor(
    private dialog: MatDialog,
    private snackBar: MatSnackBar,
    private authorService: AuthorService,
    private genreService: GenreService,
    private bookService: BookService,
    private store: CatalogStoreService
  ) {
    this.books$ = this.store.books$;
  }

  ngOnInit(): void {
    this.loadLookups();
    this.loadBooks();
  }

  openDialog(book?: Book): void {
    const dialogRef = this.dialog.open(BookDialogComponent, {
      data: { book, authors: this.authors, genres: this.genres }
    });

    dialogRef.afterClosed().subscribe((result) => {
      if (!result) return;

      if (book) {
        this.bookService.update(book.id, result).subscribe(() => {
          this.snackBar.open('Livro atualizado', 'Ok', { duration: 2000 });
          this.loadBooks();
        });
      } else {
        this.bookService.create(result).subscribe(() => {
          this.snackBar.open('Livro criado', 'Ok', { duration: 2000 });
          this.loadBooks();
        });
      }
    });
  }

  onDelete(book: Book): void {
    if (!confirm(`Remover livro "${book.title}"?`)) return;

    this.bookService.delete(book.id).subscribe(() => {
      this.snackBar.open('Livro removido', 'Ok', { duration: 2000 });
      this.loadBooks();
    });
  }

  private loadLookups(): void {
    this.authorService.getAll().subscribe((authors) => {
      this.authors = authors;
      this.store.setAuthors(authors);
    });

    this.genreService.getAll().subscribe((genres) => {
      this.genres = genres;
      this.store.setGenres(genres);
    });
  }

  private loadBooks(): void {
    this.bookService.getAll().subscribe((books) => this.store.setBooks(books));
  }
}
