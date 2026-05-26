import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { EnrollmentService } from '../services/enrollment.service';

@Component({
  selector: 'app-classmates',
  standalone: true,
  imports: [TableModule, ButtonModule, TagModule, RouterLink],
  templateUrl: './classmates.component.html'
})
export class ClassmatesComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  private route = inject(ActivatedRoute);
  classmates = signal<string[]>([]);
  subjectId = signal(0);

  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.subjectId.set(id);
    this.enrollmentService.getClassmates(id).subscribe(data => this.classmates.set(data));
  }
}
