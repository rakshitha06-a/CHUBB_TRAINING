import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
@Component({
  imports: [],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})

/*
export class Employee {
  salary = 85000;

  increaseSalary() {
    this.salary = this.salary + 5000;
  }

  decreaseSalary() {
    this.salary = this.salary - 5000;
  }

  resetSalary() {
    this.salary = 85000;
  }
}
*/

/*export class Employee {
  employeeId = 101;
  employeeName= 'John Doe';
  designation= 'Software Engineer';
  experience= 5;
  salary= 75000;
  department= 'IT';
}*/

/*
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
@Component({
  imports: [FormsModule],
  selector: 'app-employee',
  styleUrl: './employee.css',
  templateUrl: './employee.html',
})
export class Employee {
  // One Way data binding -- Interpolation
  // Two way data binding -- ngModel
  employeeId = 101;
  employeeName = 'Rahul Sharma';
  designation = 'Software Architect';
  experience = 18;
  salary = 85000;
  department = 'IT';
  // After getting the data from the front end,
  // call an API logic to update the employee details
  updateEmployeeDetails() {
    // call an API logic to update the employee details
    console.log('Employee details updated successfully');
  }
}
*/

export class Employee {
  isDisabled = true;
  website = 'https://angular.dev';
}