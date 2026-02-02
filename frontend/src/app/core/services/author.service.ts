import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Author } from '../models/author';

export interface AuthorPayload {
  name: string;
  bio?: string;
  birthDate?: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthorService {
  private readonly basePath = '/api/v1/authors';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Author[]> {
    return this.http.get<ApiResponse<Author[]>>(this.basePath).pipe(map((res) => res.data ?? []));
  }

  getById(id: string): Observable<Author> {
    return this.http.get<ApiResponse<Author>>(`${this.basePath}/${id}`).pipe(map((res) => res.data!));
  }

  create(payload: AuthorPayload): Observable<Author> {
    return this.http
      .post<ApiResponse<Author>>(this.basePath, payload)
      .pipe(map((res) => res.data!));
  }

  update(id: string, payload: AuthorPayload): Observable<void> {
    return this.http.put<ApiResponse<object>>(`${this.basePath}/${id}`, payload).pipe(map(() => void 0));
  }

  delete(id: string): Observable<void> {
    return this.http
      .delete<ApiResponse<object>>(`${this.basePath}/${id}`)
      .pipe(map(() => void 0));
  }
}
