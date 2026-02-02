import { Routes } from '@angular/router';
import { BooksPageComponent } from './pages/books/books-page.component';
import { AuthorsPageComponent } from './pages/authors/authors-page.component';
import { GenresPageComponent } from './pages/genres/genres-page.component';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'books' },
  { path: 'books', component: BooksPageComponent },
  { path: 'authors', component: AuthorsPageComponent },
  { path: 'genres', component: GenresPageComponent },
  { path: '**', redirectTo: 'books' }
];
