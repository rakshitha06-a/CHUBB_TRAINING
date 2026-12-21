
import { Component } from '@angular/core';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { TicketService, Ticket } from '../../services/ticket';

@Component({
  selector: 'app-tickets',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css'
})
export class Tickets {

  priority = 'All';

  constructor(
    public ticketService: TicketService,
    private route: ActivatedRoute
  ) {
    this.priority =
      this.route.snapshot.queryParamMap.get('priority') || 'All';
  }

  get filteredTickets(): Ticket[] {
    if (this.priority === 'All') {
      return this.ticketService.tickets();
    }

    return this.ticketService.tickets().filter(
      ticket => ticket.priority === this.priority
    );
  }

  onPriorityChange(value: string): void {
    this.priority = value;
  }

}
