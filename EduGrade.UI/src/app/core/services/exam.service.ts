import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Exam } from '../models/exam.models';
import { PagedResponse, QueryParams } from '../models/common.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ExamService {
  private readonly apiUrl = `${environment.apiUrl}/exams`;

  constructor(private http: HttpClient) {}

  getExams(params: QueryParams): Observable<PagedResponse<Exam>> {
    let httpParams = new HttpParams();
    Object.keys(params).forEach(key => {
      if (params[key] !== null && params[key] !== undefined && params[key] !== '') {
        httpParams = httpParams.set(key, params[key].toString());
      }
    });
    return this.http.get<PagedResponse<Exam>>(this.apiUrl, { params: httpParams });
  }

  getById(id: number): Observable<Exam> {
    return this.http.get<Exam>(`${this.apiUrl}/${id}`);
  }

  create(exam: Omit<Exam, 'id' | 'lessonCode' | 'lessonName' | 'studentNumber' | 'studentFirstName' | 'studentLastName' | 'createdAt'>): Observable<Exam> {
    return this.http.post<Exam>(this.apiUrl, exam);
  }

  update(id: number, exam: { score: number; examDate: string }): Observable<Exam> {
    return this.http.put<Exam>(`${this.apiUrl}/${id}`, exam);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }
}
