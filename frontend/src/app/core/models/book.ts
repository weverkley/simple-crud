export interface Book {
  id: string;
  title: string;
  summary?: string;
  publicationDate?: string;
  genreId: string;
  genreName: string;
  authorId: string;
  authorName: string;
  createdAt: string;
  updatedAt?: string;
}

export interface BookSummary {
  id: string;
  title: string;
}
