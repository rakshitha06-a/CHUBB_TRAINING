
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { TicketService, Ticket } from '../../services/ticket';

@Component({
  selector: 'app-ticket-details',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css'
})
export class TicketDetails implements OnInit {

  ticket?: Ticket;

  constructor(
    private route: ActivatedRoute,
    public ticketService: TicketService
  ) {}

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (Number.isInteger(id) && id > 0) {
      this.ticket = this.ticketService.getTicket(id);
    }

  }

  resolveTicket(): void {
    if (this.ticket) {
      this.ticketService.resolveTicket(this.ticket.id);
      this.ticket = this.ticketService.getTicket(this.ticket.id);
    }
  }

}
