import { Component, inject, OnInit, signal } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';
import { EnrollmentService } from '../services/enrollment.service';
import { Enrollment } from '../../../core/models/enrollment.model';
import { Subject } from '../../../core/models/subject.model';

@Component({
  selector: 'app-enroll',
  standalone: true,
  imports: [CardModule, ButtonModule, TagModule, ToastModule],
  providers: [MessageService],
  templateUrl: './enroll.component.html',
  styleUrl: './enroll.component.css'
})
export class EnrollComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  private messageService = inject(MessageService);

  subjects = signal<Subject[]>([]);
  myEnrollments = signal<Enrollment[]>([]);
  loading = signal<number | null>(null);

  ngOnInit() {
    this.loadData();
  }

  loadData() {
    this.enrollmentService.getSubjects().subscribe(s => this.subjects.set(s));
    this.enrollmentService.getMyEnrollments().subscribe(e => this.myEnrollments.set(e));
  }

  isEnrolled(subjectId: number): boolean {
    return this.myEnrollments().some(e => e.subject.id === subjectId);
  }

  canEnroll(subject: Subject): boolean {
    if (this.myEnrollments().length >= 3) return false;
    if (this.isEnrolled(subject.id)) return false;
    const enrolledProfessors = this.myEnrollments().map(e => e.subject.professorName);
    return !enrolledProfessors.includes(subject.professorName);
  }

  enroll(subjectId: number) {
    this.loading.set(subjectId);
    this.enrollmentService.enroll(subjectId).subscribe({
      next: () => {
        this.messageService.add({ severity: 'success', summary: '¡Inscrito!', detail: 'Inscripción exitosa.' });
        this.loadData();
        this.loading.set(null);
      },
      error: (err) => {
        this.messageService.add({ severity: 'error', summary: 'Error', detail: err.error?.message });
        this.loading.set(null);
      }
    });
  }

  unenroll(subjectId: number) {
    this.enrollmentService.unenroll(subjectId).subscribe({
      next: () => {
        this.messageService.add({ severity: 'info', summary: 'Desinscrito', detail: 'Eliminado de la materia.' });
        this.loadData();
      }
    });
  }
}
