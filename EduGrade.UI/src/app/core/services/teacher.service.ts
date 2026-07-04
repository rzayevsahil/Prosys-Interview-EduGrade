import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Teacher } from '../models/teacher.models';
import { Lesson } from '../models/lesson.models';
import { PagedResponse, QueryParams } from '../models/common.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TeacherService {
  private readonly apiUrl = `${environment.apiUrl}/teachers`;

  constructor(private http: HttpClient) {}

  getTeachers(params: QueryParams): Observable<PagedResponse<Teacher>> {
    let httpParams = new HttpParams();
    Object.keys(params).forEach(key => {
      if (params[key] !== null && params[key] !== undefined && params[key] !== '') {
        httpParams = httpParams.set(key, params[key].toString());
      }
    });
    return this.http.get<PagedResponse<Teacher>>(this.apiUrl, { params: httpParams });
  }

  getById(id: number): Observable<Teacher> {
    return this.http.get<Teacher>(`${this.apiUrl}/${id}`);
  }

  create(teacher: { firstName: string; lastName: string; email: string }): Observable<{ message: string, data: Teacher }> {
    return this.http.post<{ message: string, data: Teacher }>(this.apiUrl, teacher);
  }

  update(id: number, teacher: { firstName: string; lastName: string; email: string }): Observable<{ message: string, data: Teacher }> {
    return this.http.put<{ message: string, data: Teacher }>(`${this.apiUrl}/${id}`, teacher);
  }

  delete(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${id}`);
  }

  getTeacherLessons(teacherId: number): Observable<Lesson[]> {
    return this.http.get<Lesson[]>(`${this.apiUrl}/${teacherId}/lessons`);
  }
}
