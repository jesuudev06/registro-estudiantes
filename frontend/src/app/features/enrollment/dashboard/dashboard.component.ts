import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ProgressBarModule } from 'primeng/progressbar';
import { EnrollmentService } from '../services/enrollment.service';
import { Enrollment } from '../../../core/models/enrollment.model';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [RouterLink, CardModule, ButtonModule, TagModule, ProgressBarModule],
  templateUrl: './dashboard.component.html'
})
export class DashboardComponent implements OnInit {
  private enrollmentService = inject(EnrollmentService);
  enrollments = signal<Enrollment[]>([]);
  totalCredits = signal(0);

  ngOnInit() {
    this.enrollmentService.getMyEnrollments().subscribe(data => {
      this.enrollments.set(data);
      this.totalCredits.set(data.reduce((sum, e) => sum + e.subject.credits, 0));
    });
  }
}
