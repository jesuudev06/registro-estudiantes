import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { TagModule } from 'primeng/tag';
import { ButtonModule } from 'primeng/button';
import { DividerModule } from 'primeng/divider';
import { StudentsService } from '../services/students.service';
import { Student } from '../../../core/models/student.model';

@Component({
  selector: 'app-student-detail',
  standalone: true,
  imports: [RouterLink, CardModule, TagModule, ButtonModule, DividerModule],
  templateUrl: './student-detail.component.html'
})
export class StudentDetailComponent implements OnInit {
  private studentsService = inject(StudentsService);
  private route = inject(ActivatedRoute);
  student = signal<Student | null>(null);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.studentsService.getById(id).subscribe(d => this.student.set(d));
  }
}
