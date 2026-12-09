using System;

// Step 1: Define the "shape" of data that travels with the event

public delegate void delegateFun(object obj, OrderStatusEventArgs cls);

public class OrderStatusEventArgs : EventArgs
{
    public int OrderId { get; }
    public string NewStatus { get; }

    public OrderStatusEventArgs(int orderId, string newStatus)
    {
        OrderId = orderId;
        NewStatus = newStatus;
    }
}

// Step 2: The class that OWNS the event
public class OrderService
{
    // This is the "doorbell" — outsiders can subscribe, only THIS class can ring it
    public event EventHandler<OrderStatusEventArgs> StatusChanged;
    //public EventHandler<OrderStatusEventArgs> StatusChanged;
    //public event delegateFun StatusChanged;

    public void MarkReadyForPickup(int orderId)
    {
        Console.WriteLine($"[OrderService] Order {orderId} status updated in database.");

        // Announce it happened — don't know or care who's listening
        StatusChanged.Invoke(this, new OrderStatusEventArgs(orderId, "ReadyForPickup"));
    }
}

// Step 3: Classes that REACT to the event — OrderService knows nothing about these
public class CustomerNotifier
{
    public void Notify(object sender, OrderStatusEventArgs e)
    {
        Console.WriteLine($"[CustomerNotifier] Push notification: Your order {e.OrderId} is {e.NewStatus}!");
    }
}

public class DriverNotifier
{
    public void Notify(object sender, OrderStatusEventArgs e)
    {
        Console.WriteLine($"[DriverNotifier] Alerting nearby drivers for order {e.OrderId}");
    }
}

public class AnalyticsLogger
{
    public void Log(object sender, OrderStatusEventArgs e)
    {
        Console.WriteLine($"[AnalyticsLogger] Logged: order {e.OrderId} -> {e.NewStatus} at {DateTime.Now}");
    }
}