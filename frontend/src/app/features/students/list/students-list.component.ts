import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { InputTextModule } from 'primeng/inputtext';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { Subject, debounceTime, distinctUntilChanged, switchMap } from 'rxjs';
import { StudentsService } from '../services/students.service';
import { Student } from '../../../core/models/student.model';

@Component({
  selector: 'app-students-list',
  standalone: true,
  imports: [RouterLink, FormsModule, TableModule, InputTextModule, ButtonModule, TagModule, IconFieldModule, InputIconModule],
  templateUrl: './students-list.component.html'
})
export class StudentsListComponent implements OnInit {
  private studentsService = inject(StudentsService);
  students = signal<Student[]>([]);
  searchQuery = '';
  private search$ = new Subject<string>();

  ngOnInit() {
    this.studentsService.getAll().subscribe(d => this.students.set(d));
    this.search$.pipe(
      debounceTime(300),
      distinctUntilChanged(),
      switchMap(q => q.length >= 2
        ? this.studentsService.search(q)
        : this.studentsService.getAll())
    ).subscribe(d => this.students.set(d));
  }

  onSearch(value: string) {
    this.search$.next(value);
  }
}
