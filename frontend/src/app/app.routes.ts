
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
import { BackerLayout } from './Backer/backer-layout/backer-layout';
import { BackerDashboard } from './Backer/backer-dashboard/backer-dashboard';
import { MyPledges } from './Backer/my-pledges/my-pledges';
import { Notifications } from './Backer/notifications/notifications';
import { Following } from './Backer/following/following';
import { backerGuard } from './Backer/backer.guard';
import { BackCampaign } from './Backer/back-campaign/back-campaign';
import { PaymentSuccess } from './Backer/payment-success/payment-success';
import { PaymentCancel } from './Backer/payment-cancel/payment-cancel';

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
<<<<<<< HEAD
    {
    path: 'backer',
    component: BackerLayout,
    canActivate: [backerGuard],
    children: [
      { path: 'dashboard', component: BackerDashboard },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
      { path: 'pledges', component: MyPledges },
      { path: 'notifications', component: Notifications },
      { path: 'following', component: Following },
      { path: 'back/:id', component: BackCampaign },
    ],
  },

    {
    path: 'payment',
    component: BackerLayout,
    canActivate: [backerGuard],
    children: [
      { path: 'success', component: PaymentSuccess },
      { path: 'cancel', component: PaymentCancel },
    ],
  },
=======

  // Not found
>>>>>>> origin/main
  { path: '**', redirectTo: '' },
];