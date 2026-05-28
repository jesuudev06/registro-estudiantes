import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Enrollment } from '../../../core/models/enrollment.model';
import { Subject } from '../../../core/models/subject.model';

@Injectable({ providedIn: 'root' })
export class EnrollmentService {
  private api = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getMyEnrollments() {
    return this.http.get<Enrollment[]>(`${this.api}/enrollments/me`);
  }

  getSubjects(search?: string) {
    const url = search?.trim()
      ? `${this.api}/subjects?search=${encodeURIComponent(search.trim())}`
      : `${this.api}/subjects`;
    return this.http.get<Subject[]>(url);
  }

  enroll(subjectId: number) {
    return this.http.post<Enrollment>(`${this.api}/enrollments`, { subjectId });
  }

  unenroll(subjectId: number) {
    return this.http.delete(`${this.api}/enrollments/${subjectId}`);
  }

  getClassmates(subjectId: number) {
    return this.http.get<string[]>(`${this.api}/enrollments/subject/${subjectId}/classmates`);
  }
}
