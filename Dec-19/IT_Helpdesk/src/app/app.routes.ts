
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Login } from './pages/login/login';
import { Dashboard } from './pages/dashboard/dashboard';
import { Tickets } from './pages/tickets/tickets';
import { TicketDetails } from './pages/ticket-details/ticket-details';
import { Summary } from './pages/summary/summary';
import { Admin } from './pages/admin/admin';
import { AccessDenied } from './pages/access-denied/access-denied';

import { authGuard, adminGuard } from './guards/auth-guard';

export const routes: Routes = [

  {
    path: '',
    component: Home
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [authGuard],
    children: [

      {
        path: '',
        redirectTo: 'tickets',
        pathMatch: 'full'
      },

      {
        path: 'tickets',
        component: Tickets
      },

      {
        path: 'tickets/:id',
        component: TicketDetails
      },

      {
        path: 'summary',
        component: Summary,
        canActivate: [adminGuard]
      }

    ]
  },

  {
    path: 'admin',
    component: Admin,
    canActivate: [adminGuard]
  },

  {
    path: 'access-denied',
    component: AccessDenied
  },

  {
    path: '**',
    redirectTo: ''
  }

];
