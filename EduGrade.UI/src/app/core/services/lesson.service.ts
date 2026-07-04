import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Lesson } from '../models/lesson.models';
import { Student } from '../models/student.models';
import { PagedResponse, QueryParams } from '../models/common.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LessonService {
  private readonly apiUrl = `${environment.apiUrl}/lessons`;

  constructor(private http: HttpClient) {}

  getLessons(params: QueryParams): Observable<PagedResponse<Lesson>> {
    let httpParams = new HttpParams();
    Object.keys(params).forEach(key => {
      if (params[key] !== null && params[key] !== undefined && params[key] !== '') {
        httpParams = httpParams.set(key, params[key].toString());
      }
    });
    return this.http.get<PagedResponse<Lesson>>(this.apiUrl, { params: httpParams });
  }

  getById(id: number): Observable<Lesson> {
    return this.http.get<Lesson>(`${this.apiUrl}/${id}`);
  }

  create(lesson: Partial<Lesson>): Observable<{ message: string, data: Lesson }> {
    return this.http.post<{ message: string, data: Lesson }>(this.apiUrl, lesson);
  }

  update(id: number, lesson: Partial<Lesson>): Observable<{ message: string, data: Lesson }> {
    return this.http.put<{ message: string, data: Lesson }>(`${this.apiUrl}/${id}`, lesson);
  }

  delete(id: number): Observable<{ message: string }> {
    return this.http.delete<{ message: string }>(`${this.apiUrl}/${id}`);
  }

  registerStudent(lessonId: number, studentId: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/${lessonId}/students/${studentId}`, {});
  }

  unregisterStudent(lessonId: number, studentId: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${lessonId}/students/${studentId}`);
  }

  getRegisteredStudents(lessonId: number): Observable<Student[]> {
    return this.http.get<Student[]>(`${this.apiUrl}/${lessonId}/students`);
  }

  getLessonsByTeacher(firstName: string, lastName: string): Observable<Lesson[]> {
    let httpParams = new HttpParams()
      .set('firstName', firstName)
      .set('lastName', lastName);
    return this.http.get<Lesson[]>(`${this.apiUrl}/teacher`, { params: httpParams });
  }
}
