import { BookSummary } from './book';

export interface Author {
  id: string;
  name: string;
  bio?: string;
  birthDate?: string;
  createdAt: string;
  updatedAt?: string;
  books: BookSummary[];
}
