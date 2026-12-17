
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-policy-details',
  standalone: true,
  imports: [],
  templateUrl: './policy-details.html',
  styleUrl: './policy-details.css'
})
export class PolicyDetails {

  route = inject(ActivatedRoute);

  id = this.route.snapshot.paramMap.get('id');

}
