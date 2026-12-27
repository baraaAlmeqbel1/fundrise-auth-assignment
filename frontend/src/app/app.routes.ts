import { Routes } from '@angular/router';

import { Home } from './Pages/home/home';
import { Aboutus } from './Pages/aboutus/aboutus';
import { Contactus } from './Pages/contactus/contactus';
import { Compaigns } from './Pages/compaigns/compaigns';
import { CompaignsDetails } from './Pages/compaignsdetails/compaignsdetails';
import { Login } from './Pages/login/login';
import { Rigester } from './Pages/rigester/rigester';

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

export const routes: Routes = [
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
  {
    path: 'admin',
    component: DashboardLayout,
    children: [
      { path: 'dashboard', component: Dashboard },
      { path: '', redirectTo: 'dashboard', pathMatch: 'full' },
    ],
  },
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
  { path: '**', redirectTo: '' },
];