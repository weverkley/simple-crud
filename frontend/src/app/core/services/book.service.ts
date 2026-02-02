import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Book } from '../models/book';

export interface BookPayload {
  title: string;
  summary?: string;
  publicationDate?: string;
  genreId: string;
  authorId: string;
}

@Injectable({
  providedIn: 'root'
})
export class BookService {
  private readonly basePath = '/api/v1/books';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Book[]> {
    return this.http.get<ApiResponse<Book[]>>(this.basePath).pipe(map((res) => res.data ?? []));
  }

  getById(id: string): Observable<Book> {
    return this.http.get<ApiResponse<Book>>(`${this.basePath}/${id}`).pipe(map((res) => res.data!));
  }

  create(payload: BookPayload): Observable<Book> {
    return this.http
      .post<ApiResponse<Book>>(this.basePath, payload)
      .pipe(map((res) => res.data!));
  }

  update(id: string, payload: BookPayload): Observable<void> {
    return this.http.put<ApiResponse<object>>(`${this.basePath}/${id}`, payload).pipe(map(() => void 0));
  }

  delete(id: string): Observable<void> {
    return this.http
      .delete<ApiResponse<object>>(`${this.basePath}/${id}`)
      .pipe(map(() => void 0));
  }
}
