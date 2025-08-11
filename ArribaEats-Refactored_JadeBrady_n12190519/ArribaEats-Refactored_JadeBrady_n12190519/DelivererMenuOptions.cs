namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class DelivererMenuOptions
{
    /// <summary>
    /// Allows the deliverer to view the orders that need a deliverer assigned to them.
    /// </summary>
    public static void DisplayOrdersAvailableForDelivery()
    {
        var deliverer = Login.LoggedInUser as Deliverer;
        if (deliverer == null)
        {
            HelperMethods.DisplayError("You are not logged in as a deliverer.");
            return;
        }
        
        //Uses a boolean method to see if they have already been assigned a delivery. 
        if (HelperMethods.DelivererHasAssignedOrder(deliverer))
        {
            HelperMethods.DisplayError("You have already selected an order for delivery.");
            return;
        }
        
        //Get the location of the deliverer.
        (int delivererX, int delivererY) = GetMethods.GetClientLocation();
        
        List<Ordering> unassignedOrders = new List<Ordering>();
        
        //Loop through the clients.
        foreach (var restaurant in Client.ClientList)
        {
            //Loop through the orders the clients have.
            foreach (var order in restaurant.Orders)
            {
                //If there is no assigned deliverer and order is ordered,
                //cooking or cooked, add to unassigned orders list.
                if (order?.AssignedDeliverer == null &&
                    (order?.Status == Enums.OrderStatus.Ordered ||
                     order?.Status == Enums.OrderStatus.Cooking ||
                     order?.Status == Enums.OrderStatus.Cooked))
                {
                    unassignedOrders.Add(order);
                    
                }
            }
        }
        
        //Order them by orderId so they come up in the same order they were placed.
        unassignedOrders = unassignedOrders.OrderBy(o => o.OrderId).ToList();

        HelperMethods.DisplayMessage("The following orders are available for delivery. Select an order to accept it:");
        HelperMethods.DisplayMessage(string.Format("{0, -3}{1, -10}{2, -22}{3, -10}{4, -22}{5, -10}{6, -10}",
            "  ", "Order", "Restaurant Name", "Loc", "Customer Name", "Loc", "Dist" ));

        int index = 1;
        
        //Loop through the unassigned orders and display to the deliverer all the relevant details
        //including the distance the deliverer would have to travel for each.
        foreach (var order in unassignedOrders)
        {
            var customer = order.Customer;
            string restaurantCoords = order.Restaurant.X + "," + order.Restaurant.Y;
            string customerCoords = customer.X + "," + customer.Y;
            int distDelivererToRestaurant =
                HelperMethods.CalculateDistance(delivererX, delivererY, order.Restaurant.X, order.Restaurant.Y); 
            int distRestaurantToCustomer = 
                HelperMethods.CalculateDistance(order.Restaurant.X, order.Restaurant.Y, customer.X, customer.Y);
            int totalDist = distDelivererToRestaurant + distRestaurantToCustomer;
            
            string formatted = string.Format("{0}: {1, -10}{2, -22}{3, -10}{4, -22}{5, -10}{6, -10}", 
            index, order.OrderId, order.Restaurant.RestaurantName,restaurantCoords,customer.Name,customerCoords,totalDist);

            HelperMethods.DisplayMessage(formatted);
            index++;
        }
        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        HelperMethods.DisplayMessage($"Please enter a choice between 1 and {index}:");
        
        int choice = GetMethods.GetInt();
        
        //Deliverer accepts an order and the delivery status is changed to "accepted".
        if (choice >= 1 && choice <= unassignedOrders.Count)
        {
            var selectedOrder = unassignedOrders[choice-1];
            string selectedRestaurantCoords = selectedOrder.Restaurant.X + "," + selectedOrder.Restaurant.Y;
            selectedOrder.AssignedDeliverer = deliverer;
            HelperMethods.DisplayMessage($"Thanks for accepting the order. " +
                                     $"Please head to {selectedOrder.Restaurant.RestaurantName} at " +
                                     $"{selectedRestaurantCoords} to pick it up.");
            selectedOrder.DeliveryStatus = Enums.DeliveryStatuses.Accepted;
            selectedOrder.AssignedDeliverer = deliverer;
        } 
        else
        {
            HelperMethods.DisplayError("Invalid choice.");
        }
    }
    
    /// <summary>
    /// Allows the deliverer to mark their status as "at restaurant".
    /// </summary>
    public static void ArrivedAtRestaurant()
    {
        var deliverer = Login.LoggedInUser as Deliverer;
        if (deliverer == null)
        {
            HelperMethods.DisplayError("You are not logged in as a deliverer.");
            return;
        }
        List<Ordering> assignedOrders = new List<Ordering>();
        
        //Loops through all clients
        foreach (var client in Client.ClientList)
        {
            //Loops through all orders they have
            foreach (var order in client.Orders)
            {
                if (order.AssignedDeliverer == deliverer && (order.Status == Enums.OrderStatus.Cooked ||
                                                             order.Status == Enums.OrderStatus.Cooking ||
                                                             order.Status == Enums.OrderStatus.Ordered ||
                                                             order.Status == Enums.OrderStatus.BeingDelivered))
                {
                    //Adds the orders with the desired status to this list.
                    assignedOrders.Add(order);
                }
            }
        }
        
        var currentOrder = assignedOrders.FirstOrDefault
                (o => o.Status == Enums.OrderStatus.Cooked
                      || o.Status == Enums.OrderStatus.Cooking 
                      || o.Status == Enums.OrderStatus.Ordered 
                      || o.Status == Enums.OrderStatus.BeingDelivered);
        
        var restaurant = currentOrder?.Restaurant.RestaurantName;
        var orderId = currentOrder?.OrderId;
        var customer = currentOrder?.Customer;

        if (assignedOrders.Count == 0)
        {
            HelperMethods.DisplayError("You have not yet accepted an order.");
            return;
        }
        
        if (assignedOrders.Any(o => o.Status == Enums.OrderStatus.Cooked))
        {
            HelperMethods.DisplayMessage($"Thanks. We have informed {restaurant} that you have arrived" +
                                     $" and are ready to pick up order #{orderId}.");
            HelperMethods.DisplayMessage($"Please show the staff this screen as confirmation.");
        }

        if (assignedOrders.Any(o => o.Status == Enums.OrderStatus.Cooking 
                                    || o.Status == Enums.OrderStatus.Ordered))
        {
            HelperMethods.DisplayMessage($"Thanks. We have informed {restaurant} that you have arrived" +
                                    $" and are ready to pick up order #{orderId}.");
            HelperMethods.DisplayMessage($"Please show the staff this screen as confirmation.");
            HelperMethods.DisplayMessage("The order is still being prepared, so please" +
                                     " wait patiently until it is ready.");
        }

        if (assignedOrders.Any(o => o.Status == Enums.OrderStatus.BeingDelivered))
        {
            HelperMethods.DisplayMessage("You have already picked up this order.");
        }

        if (currentOrder == null)
        {
            return;
        }
        
        if (currentOrder.DeliveryStatus == Enums.DeliveryStatuses.AtRestaurant)
        {
            HelperMethods.DisplayMessage("You have already indicated that you have arrived at this restaurant.");
        }
        
        //Set delivery status to "at restaurant".
        currentOrder.DeliveryStatus = Enums.DeliveryStatuses.AtRestaurant;
        HelperMethods.DisplayMessage($"When you have the order, please deliver it to {customer?.Name} at {customer?.Location}.");
        
    }
    
    /// <summary>
    /// Allows the deliverer to set the delivery status and order status to "delivered"
    /// </summary>
    public static void CompleteTheDelivery()
    {
        var deliverer = Login.LoggedInUser as Deliverer;
        
        //Variable to find all the ordered the deliverer has picked up to deliver.
        var pickedUpOrders = Client.ClientList
            .SelectMany(client => client.Orders)
            .Where(order => order.AssignedDeliverer == deliverer && order.Status == 
                Enums.OrderStatus.BeingDelivered && order.DeliveryStatus == Enums.DeliveryStatuses.WithDeliverer)
            .ToList();

        if (pickedUpOrders.Count == 0)
        {
            HelperMethods.DisplayMessage("You have not yet accepted an order.");
            return;
        }
        
    
        var currentOrder = pickedUpOrders.FirstOrDefault();
        if (currentOrder == null)
        {
            return;
        }
        if (currentOrder.DeliveryStatus != Enums.DeliveryStatuses.WithDeliverer && 
            currentOrder.Status != Enums.OrderStatus.BeingDelivered)
        {
            HelperMethods.DisplayMessage("You have not yet picked up this order.");
            return;
        }
        
        //Set the statuses to "delivered".
        currentOrder.DeliveryStatus = Enums.DeliveryStatuses.Delivered;
        currentOrder.Status = Enums.OrderStatus.Delivered;
        HelperMethods.DisplayMessage("Thank you for making the delivery.");

    }
    
}