import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'templates', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () =>
      import('./components/login/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./components/login/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'templates',
    loadComponent: () =>
      import('./components/templates/templates.component').then((m) => m.TemplatesComponent),
    canActivate: [authGuard],
  },
  {
    path: 'templates/:id',
    loadComponent: () =>
      import('./components/template-detail/template-detail.component').then(
        (m) => m.TemplateDetailComponent
      ),
    canActivate: [authGuard],
  },
  {
    path: 'my-templates',
    loadComponent: () =>
      import('./components/my-templates/my-templates.component').then(
        (m) => m.MyTemplatesComponent
      ),
    canActivate: [authGuard],
  },
  {
    path: 'my-templates/:id',
    loadComponent: () =>
      import('./components/document-detail/document-detail.component').then(
        (m) => m.DocumentDetailComponent
      ),
    canActivate: [authGuard],
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('./components/profile/profile.component').then((m) => m.ProfileComponent),
    canActivate: [authGuard],
  },
  {
    path: 'admin/templates/new',
    loadComponent: () =>
      import('./components/template-form/template-form.component').then((m) => m.TemplateFormComponent),
    canActivate: [authGuard],
  },
  {
    path: 'admin/templates/:id/edit',
    loadComponent: () =>
      import('./components/template-form/template-form.component').then((m) => m.TemplateFormComponent),
    canActivate: [authGuard],
  },
  { path: '**', redirectTo: 'templates' },
];
