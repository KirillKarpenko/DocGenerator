import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { DocumentDto, DocumentCreateRequest, DocumentUpdateRequest } from '../models/models';
import { environment } from '../../environments/environment';

@Injectable({ providedIn: 'root' })
export class DocumentService {
  private baseUrl = `${environment.apiUrl}/Documents`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<DocumentDto[]> {
    return this.http.get<DocumentDto[]>(this.baseUrl);
  }

  getById(id: string): Observable<DocumentDto> {
    return this.http.get<DocumentDto>(`${this.baseUrl}/${id}`);
  }

  create(req: DocumentCreateRequest): Observable<DocumentDto> {
    return this.http.post<DocumentDto>(this.baseUrl, req);
  }

  update(id: string, req: DocumentUpdateRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, req);
  }

  delete(id: string): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`);
  }

  exportPdf(id: string): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/${id}/export`, { responseType: 'blob' });
  }
}
