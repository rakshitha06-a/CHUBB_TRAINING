using System;
using System.Collections.Generic;

class SupportTicket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public int Priority { get; set; }
    public string Status { get; set; }
}

class Program
{
    static string ClassifyPriority(int priority)
    {
        return priority switch
        {
            1 => "Critical",
            2 => "High",
            3 => "Medium",
            4 => "Low",
            _ => "Invalid"
        };
    }

    static void Main()
    {
        List<SupportTicket> tickets = new List<SupportTicket>()
        {
            new SupportTicket { TicketId=1, Description="Server Down", Priority=1, Status="Open" },
            new SupportTicket { TicketId=2, Description="Login Issue", Priority=2, Status="Open" },
            new SupportTicket { TicketId=3, Description="UI Bug", Priority=3, Status="Closed" },
            new SupportTicket { TicketId=4, Description="Slow Loading", Priority=4, Status="Open" },
            new SupportTicket { TicketId=5, Description="Database Error", Priority=1, Status="Closed" }
        };

        // 1. Classify every ticket

        Console.WriteLine("Ticket Classification:");

        foreach (var ticket in tickets)
        {
            Console.WriteLine(
                ticket.TicketId + " - " +
                ClassifyPriority(ticket.Priority)
            );
        }

        // 2. Property Pattern Matching

        Console.WriteLine("\nCritical Open Tickets:");

        foreach (var ticket in tickets)
        {
            if (ticket is { Priority: 1, Status: "Open" })
            {
                Console.WriteLine(ticket.Description);
            }
        }

        // 3. Null Pattern Matching

        SupportTicket missingTicket = null;

        if (missingTicket is null)
        {
            Console.WriteLine("\nTicket not found");
        }
        else
        {
            Console.WriteLine(missingTicket.Description);
        }
    }
}