import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'events', pathMatch: 'full' },
  { path: 'login', loadComponent: () => import('./components/login/login.component').then(m => m.LoginComponent) },
  { path: 'register', loadComponent: () => import('./components/register/register.component').then(m => m.RegisterComponent) },
  { path: 'events', loadComponent: () => import('./components/event-list/event-list.component').then(m => m.EventListComponent) },
  { path: 'events/:id', loadComponent: () => import('./components/event-detail/event-detail.component').then(m => m.EventDetailComponent) },
  { path: 'my-bookings', canActivate: [authGuard], loadComponent: () => import('./components/my-bookings/my-bookings.component').then(m => m.MyBookingsComponent) },
  { path: 'manage', canActivate: [authGuard, roleGuard(['Organiser', 'Admin'])],
    loadComponent: () => import('./components/organiser-dashboard/organiser-dashboard.component').then(m => m.OrganiserDashboardComponent) },
  { path: 'manage/new', canActivate: [authGuard, roleGuard(['Organiser', 'Admin'])],
    loadComponent: () => import('./components/event-form/event-form.component').then(m => m.EventFormComponent) },
  { path: 'manage/:id/edit', canActivate: [authGuard, roleGuard(['Organiser', 'Admin'])],
    loadComponent: () => import('./components/event-form/event-form.component').then(m => m.EventFormComponent) },
  { path: 'admin', canActivate: [authGuard, roleGuard(['Admin'])],
    loadComponent: () => import('./components/admin-dashboard/admin-dashboard.component').then(m => m.AdminDashboardComponent) },
  { path: 'profile', canActivate: [authGuard], loadComponent: () => import('./components/profile/profile.component').then(m => m.ProfileComponent) },
  { path: '**', redirectTo: 'events' }
];
