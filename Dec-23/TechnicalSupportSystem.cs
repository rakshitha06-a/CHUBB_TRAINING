
using System;
using System.Collections.Generic;

class Ticket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public string Status { get; set; }
}

class Program
{
    static Queue<Ticket> pendingTickets = new Queue<Ticket>();
    static Stack<Ticket> resolvedTickets = new Stack<Ticket>();

    static void Main(string[] args)
    {
        pendingTickets.Enqueue(new Ticket { TicketId = 101, Description = "Password reset", Status = "Pending" });
        pendingTickets.Enqueue(new Ticket { TicketId = 102, Description = "Network issue", Status = "Pending" });
        pendingTickets.Enqueue(new Ticket { TicketId = 103, Description = "Software installation", Status = "Pending" });
        pendingTickets.Enqueue(new Ticket { TicketId = 104, Description = "Printer issue", Status = "Pending" });
        pendingTickets.Enqueue(new Ticket { TicketId = 105, Description = "Email configuration", Status = "Pending" });

        DisplayPendingTickets();

        AddTicket(new Ticket
        {
            TicketId = 106,
            Description = "System error",
            Status = "Pending"
        });

        ProcessTicket();
        ProcessTicket();

        DisplayPendingTickets();

        DisplayMostRecentlyResolved();

        ReopenTicket();

        DisplayTicketCounts();
    }

    static bool TicketExists(int id)
    {
        foreach (Ticket t in pendingTickets)
        {
            if (t.TicketId == id)
            {
                return true;
            }
        }

        foreach (Ticket t in resolvedTickets)
        {
            if (t.TicketId == id)
            {
                return true;
            }
        }

        return false;
    }

    static void AddTicket(Ticket ticket)
    {
        if (TicketExists(ticket.TicketId))
        {
            Console.WriteLine("\nTicket ID already exists.");
            return;
        }

        ticket.Status = "Pending";
        pendingTickets.Enqueue(ticket);

        Console.WriteLine("\nNew ticket added successfully.");
    }

    static void ProcessTicket()
    {
        if (pendingTickets.Count == 0)
        {
            Console.WriteLine("\nNo pending tickets.");
            return;
        }

        Ticket ticket = pendingTickets.Dequeue();

        ticket.Status = "Resolved";

        resolvedTickets.Push(ticket);

        Console.WriteLine("\nTicket Processed:");
        Console.WriteLine("ID: " + ticket.TicketId);
        Console.WriteLine("Description: " + ticket.Description);
        Console.WriteLine("Status: " + ticket.Status);
    }

    static void DisplayPendingTickets()
    {
        Console.WriteLine("\nPending Tickets:");

        if (pendingTickets.Count == 0)
        {
            Console.WriteLine("No pending tickets.");
            return;
        }

        foreach (Ticket t in pendingTickets)
        {
            Console.WriteLine(t.TicketId + " " + t.Description + " " + t.Status);
        }
    }

    static void DisplayMostRecentlyResolved()
    {
        if (resolvedTickets.Count == 0)
        {
            Console.WriteLine("\nNo resolved tickets.");
            return;
        }

        Ticket t = resolvedTickets.Peek();

        Console.WriteLine("\nMost Recently Resolved Ticket:");
        Console.WriteLine("ID: " + t.TicketId);
        Console.WriteLine("Description: " + t.Description);
        Console.WriteLine("Status: " + t.Status);
    }

    static void ReopenTicket()
    {
        if (resolvedTickets.Count == 0)
        {
            Console.WriteLine("\nNo resolved ticket available to reopen.");
            return;
        }

        Ticket ticket = resolvedTickets.Pop();

        ticket.Status = "Pending";

        pendingTickets.Enqueue(ticket);

        Console.WriteLine("\nTicket Reopened:");
        Console.WriteLine("ID: " + ticket.TicketId);
        Console.WriteLine("Status: " + ticket.Status);
    }

    static void DisplayTicketCounts()
    {
        Console.WriteLine("\nTicket Counts:");

        Console.WriteLine("Pending Tickets: " + pendingTickets.Count);
        Console.WriteLine("Resolved Tickets: " + resolvedTickets.Count);
    }
}
