import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Student } from '../models/student.models';
import { Lesson } from '../models/lesson.models';
import { Exam } from '../models/exam.models';
import { PagedResponse, QueryParams } from '../models/common.models';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class StudentService {
  private readonly apiUrl = `${environment.apiUrl}/students`;

  constructor(private http: HttpClient) {}

  getStudents(params: QueryParams): Observable<PagedResponse<Student>> {
    let httpParams = new HttpParams();
    Object.keys(params).forEach(key => {
      if (params[key] !== null && params[key] !== undefined && params[key] !== '') {
        httpParams = httpParams.set(key, params[key].toString());
      }
    });
    return this.http.get<PagedResponse<Student>>(this.apiUrl, { params: httpParams });
  }

  getMe(): Observable<Student> {
    return this.http.get<Student>(`${this.apiUrl}/me`);
  }

  getById(id: number): Observable<Student> {
    return this.http.get<Student>(`${this.apiUrl}/${id}`);
  }

  create(student: Omit<Student, 'id' | 'createdAt'>): Observable<Student> {
    return this.http.post<Student>(this.apiUrl, student);
  }

  update(id: number, student: Omit<Student, 'id' | 'createdAt'>): Observable<Student> {
    return this.http.put<Student>(`${this.apiUrl}/${id}`, student);
  }

  delete(id: number): Observable<any> {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

  getStudentExams(studentId: number): Observable<Exam[]> {
    return this.http.get<Exam[]>(`${this.apiUrl}/${studentId}/exams`);
  }

  getStudentLessons(studentId: number): Observable<Lesson[]> {
    return this.http.get<Lesson[]>(`${this.apiUrl}/${studentId}/lessons`);
  }
}
