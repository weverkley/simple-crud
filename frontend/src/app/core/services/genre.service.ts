import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse } from '../models/api-response';
import { Genre } from '../models/genre';

export interface GenrePayload {
  name: string;
  description?: string;
}

@Injectable({
  providedIn: 'root'
})
export class GenreService {
  private readonly basePath = '/api/v1/genres';

  constructor(private http: HttpClient) {}

  getAll(): Observable<Genre[]> {
    return this.http.get<ApiResponse<Genre[]>>(this.basePath).pipe(map((res) => res.data ?? []));
  }

  getById(id: string): Observable<Genre> {
    return this.http.get<ApiResponse<Genre>>(`${this.basePath}/${id}`).pipe(map((res) => res.data!));
  }

  create(payload: GenrePayload): Observable<Genre> {
    return this.http
      .post<ApiResponse<Genre>>(this.basePath, payload)
      .pipe(map((res) => res.data!));
  }

  update(id: string, payload: GenrePayload): Observable<void> {
    return this.http.put<ApiResponse<object>>(`${this.basePath}/${id}`, payload).pipe(map(() => void 0));
  }

  delete(id: string): Observable<void> {
    return this.http
      .delete<ApiResponse<object>>(`${this.basePath}/${id}`)
      .pipe(map(() => void 0));
  }
}
