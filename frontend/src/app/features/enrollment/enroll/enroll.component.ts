import { Component, inject, OnInit, OnDestroy, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subject as RxSubject } from 'rxjs';
import { debounceTime, distinctUntilChanged, switchMap } from 'rxjs/operators';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ToastModule } from 'primeng/toast';
import { InputTextModule } from 'primeng/inputtext';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { MessageService } from 'primeng/api';
import { EnrollmentService } from '../services/enrollment.service';
import { Enrollment } from '../../../core/models/enrollment.model';
import { Subject } from '../../../core/models/subject.model';

@Component({
  selector: 'app-enroll',
  standalone: true,
  imports: [FormsModule, CardModule, ButtonModule, TagModule, ToastModule, InputTextModule, IconFieldModule, InputIconModule],
  providers: [MessageService],
  templateUrl: './enroll.component.html',
  styleUrl: './enroll.component.css'
})
export class EnrollComponent implements OnInit, OnDestroy {
  private enrollmentService = inject(EnrollmentService);
  private messageService = inject(MessageService);
  private search$ = new RxSubject<string>();

  subjects = signal<Subject[]>([]);
  myEnrollments = signal<Enrollment[]>([]);
  loading = signal<number | null>(null);
  searchQuery = '';

  ngOnInit() {
    this.loadEnrollments();
    this.enrollmentService.getSubjects().subscribe(s => this.subjects.set(s));

    this.search$.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(q => this.enrollmentService.getSubjects(q))
    ).subscribe(s => this.subjects.set(s));
  }

  ngOnDestroy() {
    this.search$.complete();
  }

  onSearch(value: string) {
    this.search$.next(value);
  }

  loadEnrollments() {
    this.enrollmentService.getMyEnrollments().subscribe(e => this.myEnrollments.set(e));
  }

  loadData() {
    this.enrollmentService.getSubjects(this.searchQuery).subscribe(s => this.subjects.set(s));
    this.loadEnrollments();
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
