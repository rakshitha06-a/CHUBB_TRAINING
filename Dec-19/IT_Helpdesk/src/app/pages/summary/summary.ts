
import { Component } from '@angular/core';
import { TicketService } from '../../services/ticket';

@Component({
  selector: 'app-summary',
  standalone: true,
  templateUrl: './summary.html',
  styleUrl: './summary.css'
})
export class Summary {

  constructor(public ticketService: TicketService) {}

}
