
import { Routes } from '@angular/router';

import { Home } from './Pages/home/home';
import { Aboutus } from './Pages/aboutus/aboutus';
import { Contactus } from './Pages/contactus/contactus';
import { Compaigns } from './Pages/compaigns/compaigns';
import { CompaignsDetails } from './Pages/compaignsdetails/compaignsdetails';
import { Login } from './Pages/login/login';
import { Rigester } from './Pages/rigester/rigester';
import { OwnerDashboardComponent } from './Pages/owner-dashboard/owner-dashboard.component';

import { PublicLayout } from './Layout/public-layout/public-layout';
import { DashboardLayout } from './Admin/dashboard-layout/dashboard-layout';
import { Dashboard } from './Admin/dashboard/dashboard';

import { CampaignsManagement } from './Admin/campaigns-management/campaigns-management';

import { AdminUsers } from './Admin/users/admin-users/admin-users';
import { AdminCategories } from './Admin/categories/admin-categories/admin-categories';
import { AdminReviews } from './Admin/reviews/admin-reviews/admin-reviews';
import { AdminGuard } from './guards/admin.guard';


export const routes: Routes = [
  // Public pages
  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', component: Home },
      { path: 'about', component: Aboutus },
      { path: 'contact', component: Contactus },
      { path: 'compaigns', component: Compaigns },
      { path: 'compaigns/:id', component: CompaignsDetails },
      { path: 'owner-dashboard', component: OwnerDashboardComponent },
      { path: 'login', component: Login },
      { path: 'register', component: Rigester },
    ],
  },

  // Admin pages
  {
    path: 'admin',
    component: DashboardLayout,
    canActivate: [AdminGuard],
    children: [
      {
        path: 'dashboard',
        component: Dashboard,
      },
      {
        path: 'users',
        loadComponent: () =>
          import('./Admin/users-management/users-management')
            .then((m) => m.UsersManagement),
      },
      {
        path: 'campaigns',
        component: CampaignsManagement,
      },
      {
        path: 'reports',
        loadComponent: () =>
          import('./Admin/reports/reports')
            .then((m) => m.Reports),
      },

{
  path: 'categories',
  loadComponent: () =>
    import('./Admin/categories-management/categories-management')
      .then(m => m.CategoriesManagement)
},

{
  path: 'jobs',
  loadComponent: () =>
    import('./Admin/admin-jobs/admin-jobs')
      .then(m => m.AdminJobs)
},
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },

      { path: 'dashboard', component: Dashboard },
      { path: 'users', component: AdminUsers },
      { path: 'categories', component: AdminCategories },
      { path: 'reviews', component: AdminReviews },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },

    ],
  },

  // Not found
  { path: '**', redirectTo: '' },
];