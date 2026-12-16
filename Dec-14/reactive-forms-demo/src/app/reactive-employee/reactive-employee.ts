import { Component } from '@angular/core';
import {JsonPipe} from '@angular/common';

import{
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  Validators
}from '@angular/forms'

@Component({
  imports: [JsonPipe,ReactiveFormsModule],
  selector: 'app-reactive-employee',
  styleUrl: './reactive-employee.css',
  templateUrl: './reactive-employee.html',
})
export class ReactiveEmployee {
  employeeForm=new FormGroup({
    name: new FormControl('',[
      Validators.required,
      Validators.minLength(3)
    ]),
    email: new FormControl('',[
      Validators.required,
      Validators.email
    ]),
    department:new FormControl('',[
      Validators.required,
    ]),
    salary:new FormControl<number | null>(null,[
      Validators.required,
      Validators.min(10000)
    ])
  
});

submitted=false;

registerEmployee(){

  if(this.employeeForm.valid){
    console.log(this.employeeForm.value);
    this.submitted=true;
  }
}
resetForm(){
  this.employeeForm.reset();
  this.submitted=false;
}}