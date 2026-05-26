import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
  { path: 'register', loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent) },
  { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent) },
  { path: 'dashboard', loadComponent: () => import('./features/enrollment/dashboard/dashboard.component').then(m => m.DashboardComponent), canActivate: [authGuard] },
  { path: 'enroll', loadComponent: () => import('./features/enrollment/enroll/enroll.component').then(m => m.EnrollComponent), canActivate: [authGuard] },
  { path: 'subjects/:id/classmates', loadComponent: () => import('./features/enrollment/classmates/classmates.component').then(m => m.ClassmatesComponent), canActivate: [authGuard] },
  { path: 'students', loadComponent: () => import('./features/students/list/students-list.component').then(m => m.StudentsListComponent), canActivate: [authGuard] },
  { path: 'students/:id', loadComponent: () => import('./features/students/detail/student-detail.component').then(m => m.StudentDetailComponent), canActivate: [authGuard] },
  { path: 'profile', loadComponent: () => import('./features/students/profile/profile.component').then(m => m.ProfileComponent), canActivate: [authGuard] },
  { path: '**', redirectTo: 'dashboard' }
];
