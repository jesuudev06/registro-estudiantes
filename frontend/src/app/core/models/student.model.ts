import { Subject } from './subject.model';

export interface Student {
  id: number;
  firstName: string;
  middleName: string | null;
  lastName: string;
  secondLastName: string | null;
  email: string;
  phone: string | null;
  documentType: string;
  documentNumber: string;
  enrolledSubjects: Subject[];
}

export interface UpdateStudentRequest {
  firstName: string;
  middleName: string | null;
  lastName: string;
  secondLastName: string | null;
  phone: string | null;
}
