import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ExamSession, ExamResult } from '../models/exam.models';
import { PagedResponse, QueryParams } from '../models/common.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ExamService {
  private readonly apiUrl = `${environment.apiUrl}/examsessions`;

  constructor(private http: HttpClient) {}

  getSessions(params: QueryParams): Observable<PagedResponse<ExamSession>> {
    let httpParams = new HttpParams();
    Object.keys(params).forEach(key => {
      if (params[key] !== null && params[key] !== undefined && params[key] !== '') {
        httpParams = httpParams.set(key, params[key].toString());
      }
    });
    return this.http.get<PagedResponse<ExamSession>>(this.apiUrl, { params: httpParams });
  }

  getSessionById(id: number): Observable<ExamSession> {
    return this.http.get<ExamSession>(`${this.apiUrl}/${id}`);
  }

  createSession(session: { lessonId: number; examDate: string; title?: string }): Observable<{ message: string; data: ExamSession }> {
    return this.http.post<{ message: string; data: ExamSession }>(this.apiUrl, session);
  }

  updateSession(id: number, session: { examDate: string; title?: string }): Observable<{ message: string; data: ExamSession }> {
    return this.http.put<{ message: string; data: ExamSession }>(`${this.apiUrl}/${id}`, session);
  }

  deleteSession(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${id}`);
  }

  getResultsBySession(sessionId: number): Observable<ExamResult[]> {
    return this.http.get<ExamResult[]>(`${this.apiUrl}/${sessionId}/results`);
  }

  updateResultScore(sessionId: number, resultId: number, score: number | null): Observable<{ message: string; data: ExamResult }> {
    return this.http.put<{ message: string; data: ExamResult }>(`${this.apiUrl}/${sessionId}/results/${resultId}`, { score });
  }
}
