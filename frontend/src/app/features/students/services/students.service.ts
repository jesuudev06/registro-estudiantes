import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Student, UpdateStudentRequest } from '../../../core/models/student.model';

@Injectable({ providedIn: 'root' })
export class StudentsService {
  private api = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<Student[]>(`${this.api}/students`);
  }

  search(q: string) {
    return this.http.get<Student[]>(`${this.api}/students/search?q=${encodeURIComponent(q)}`);
  }

  getMe() {
    return this.http.get<Student>(`${this.api}/students/me`);
  }

  getById(id: number) {
    return this.http.get<Student>(`${this.api}/students/${id}`);
  }

  update(data: UpdateStudentRequest) {
    return this.http.put<Student>(`${this.api}/students/me`, data);
  }

  delete() {
    return this.http.delete(`${this.api}/students/me`);
  }
}
