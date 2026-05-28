import { Subject } from './subject.model';

export interface Enrollment {
  id: number;
  subject: Subject;
  totalCredits: number;
}

export interface Classmate {
  id: number;
  name: string;
}
