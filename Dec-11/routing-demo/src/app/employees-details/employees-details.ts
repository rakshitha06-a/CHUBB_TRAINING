import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-employees-details',
  styleUrl: './employees-details.css',
  templateUrl: './employees-details.html',
})
export class EmployeesDetails {
  activatedRoute = inject(ActivatedRoute);
  router=inject(Router);
  employeeId = this.activatedRoute.snapshot.paramMap.get('id');
  goBack() {
    this.router.navigate(['/employees']);
  }

}
