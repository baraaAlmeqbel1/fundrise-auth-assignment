
import { Routes } from '@angular/router';

// Public pages
import { Home } from './Pages/home/home';
import { Aboutus } from './Pages/aboutus/aboutus';
import { Contactus } from './Pages/contactus/contactus';
import { Compaigns } from './Pages/compaigns/compaigns';
import { CompaignsDetails } from './Pages/compaignsdetails/compaignsdetails';
import { Login } from './Pages/login/login';
import { Rigester } from './Pages/rigester/rigester';

// Public layout
import { PublicLayout } from './Layout/public-layout/public-layout';

// Owner
import { OwnerLayout } from './Owner/owner-layout/owner-layout';
import { OwnerDashboardComponent } from './Pages/owner-dashboard/owner-dashboard.component';

// Admin
import { DashboardLayout } from './Admin/dashboard-layout/dashboard-layout';
import { Dashboard } from './Admin/dashboard/dashboard';
import { CampaignsManagement } from './Admin/campaigns-management/campaigns-management';
import { AdminGuard } from './guards/admin.guard';

// Backer
import { BackerLayout } from './Backer/backer-layout/backer-layout';
import { BackerDashboard } from './Backer/backer-dashboard/backer-dashboard';
import { MyPledges } from './Backer/my-pledges/my-pledges';
import { Notifications } from './Backer/notifications/notifications';
import { Following } from './Backer/following/following';
import { backerGuard } from './Backer/backer.guard';
import { BackCampaign } from './Backer/back-campaign/back-campaign';
import { PaymentSuccess } from './Backer/payment-success/payment-success';
import { PaymentCancel } from './Backer/payment-cancel/payment-cancel';

export const routes: Routes = [
  // Public website
  {
    path: '',
    component: PublicLayout,
    children: [
      { path: '', component: Home },
      { path: 'about', component: Aboutus },
      { path: 'contact', component: Contactus },
      { path: 'compaigns', component: Compaigns },
      { path: 'compaigns/:id', component: CompaignsDetails },
      { path: 'login', component: Login },
      { path: 'register', component: Rigester },
    ],
  },

  // Owner dashboard
  {
    path: 'owner',
    component: OwnerLayout,
    children: [
      {
        path: 'dashboard',
        component: OwnerDashboardComponent,
      },
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
  },

  // Keep the old Owner URL working
  {
    path: 'owner-dashboard',
    redirectTo: 'owner/dashboard',
    pathMatch: 'full',
  },

  // Admin dashboard
  {
    path: 'admin',
    component: DashboardLayout,
    canActivate: [AdminGuard],
    children: [
      { path: 'dashboard', component: Dashboard },

      {
        path: 'users',
        loadComponent: () =>
          import('./Admin/users-management/users-management').then(
            (m) => m.UsersManagement
          ),
      },

      { path: 'campaigns', component: CampaignsManagement },

      {
        path: 'reports',
        loadComponent: () =>
          import('./Admin/reports/reports').then((m) => m.Reports),
      },

      {
        path: 'categories',
        loadComponent: () =>
          import('./Admin/categories-management/categories-management').then(
            (m) => m.CategoriesManagement
          ),
      },

      {
        path: 'jobs',
        loadComponent: () =>
          import('./Admin/admin-jobs/admin-jobs').then((m) => m.AdminJobs),
      },

      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
  },

  // Backer dashboard
  {
    path: 'backer',
    component: BackerLayout,
    canActivate: [backerGuard],
    children: [
      { path: 'dashboard', component: BackerDashboard },
      { path: 'pledges', component: MyPledges },
      { path: 'notifications', component: Notifications },
      { path: 'following', component: Following },
      { path: 'back/:id', component: BackCampaign },

      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
    ],
  },

  // PayPal return pages
  {
    path: 'payment',
    component: BackerLayout,
    canActivate: [backerGuard],
    children: [
      { path: 'success', component: PaymentSuccess },
      { path: 'cancel', component: PaymentCancel },
    ],
  },

  // Unknown URL
  { path: '**', redirectTo: '' },
];
