import { Subject } from './subject.model';

export interface Enrollment {
  id: number;
  subject: Subject;
  totalCredits: number;
}
