
import { Injectable, signal } from '@angular/core';

export interface Ticket {
  id: number;
  title: string;
  department: string;
  priority: string;
  status: string;
  description: string;
}

@Injectable({
  providedIn: 'root'
})
export class TicketService {

  tickets = signal<Ticket[]>([
    {
      id: 101,
      title: 'Laptop not working',
      department: 'IT',
      priority: 'High',
      status: 'Resolved',
      description: 'Laptop is not starting properly.'
    },
    {
      id: 102,
      title: 'VPN connection failed',
      department: 'Finance',
      priority: 'High',
      status: 'Open',
      description: 'Unable to connect to company VPN.'
    },
    {
      id: 103,
      title: 'Password reset',
      department: 'HR',
      priority: 'Low',
      status: 'Resolved',
      description: 'Employee requested a password reset.'
    },
    {
      id: 104,
      title: 'Printer not responding',
      department: 'HR',
      priority: 'Medium',
      status: 'Open',
      description: 'Office printer is not responding.'
    },
    {
      id: 105,
      title: 'Email access issue',
      department: 'IT',
      priority: 'High',
      status: 'Resolved',
      description: 'Unable to access company email.'
    },
    {
      id: 106,
      title: 'Software installation',
      department: 'Finance',
      priority: 'Low',
      status: 'Resolved',
      description: 'Required software installation completed.'
    }
  ]);

  getTicket(id: number): Ticket | undefined {
    return this.tickets().find(ticket => ticket.id === id);
  }

  getTotal(): number {
    return this.tickets().length;
  }

  getOpen(): number {
    return this.tickets().filter(t => t.status === 'Open').length;
  }

  getResolved(): number {
    return this.tickets().filter(t => t.status === 'Resolved').length;
  }

  resolveTicket(id: number): void {
    this.tickets.update(items =>
      items.map(ticket =>
        ticket.id === id
          ? { ...ticket, status: 'Resolved' }
          : ticket
      )
    );
  }
}
