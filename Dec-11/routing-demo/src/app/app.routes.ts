import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Employees } from './employees/employees';
import { About } from './about/about';
import { Notfound } from './notfound/notfound';
import { EmployeesDetails } from './employees-details/employees-details';

export const routes: Routes = [
  { path: '', component: Home },
  { path: 'employees', component: Employees },
  { path: 'about', component: About },
  { path: '**', component: Notfound },
  { path: 'employees/:id', component: EmployeesDetails}
];