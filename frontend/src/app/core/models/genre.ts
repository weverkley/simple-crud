import { BookSummary } from './book';

export interface Genre {
  id: string;
  name: string;
  description?: string;
  createdAt: string;
  updatedAt?: string;
  books: BookSummary[];
}
