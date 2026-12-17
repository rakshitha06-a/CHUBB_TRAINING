
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-policies',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './policies.html',
  styleUrl: './policies.css'
})
export class Policies {

  policies = [
    { id: 1, name: 'Life Insurance', price: 5000 },
    { id: 2, name: 'Health Insurance', price: 3000 },
    { id: 3, name: 'Vehicle Insurance', price: 2000 }
  ];

}
