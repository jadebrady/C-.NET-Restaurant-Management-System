namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class ClientMenuOptions
{
    /// <summary>
    /// Displays to the client their current menu.
    /// </summary>
    /// <param name="sortedList">Takes in a parameter that contains a list of menu items.</param>
    public static void ClientDisplayMenu(List<OrderedFood> sortedList)
    {
        HelperMethods.DisplayMessage("This is your restaurant's current menu:");
        
        //Loop through each food, taking the name and price and displaying it to the console.
        //Formatting to ensure the price is at 2 decimal places.
        foreach (var menuItem in sortedList)
        {
            string formatted = string.Format("${0,7:F2} {1,7}", menuItem.FoodPrice, menuItem.FoodName);
            HelperMethods.DisplayMessage(formatted);
        }
    }
    
    /// <summary>
    /// Allows the client to add an item to their menu.
    /// </summary>
    /// <returns></returns>
    public static OrderedFood? Add_Item()
    {
        var client = Login.LoggedInUser as Client;
        
        if (client == null)
        {
            HelperMethods.DisplayError("You are not logged in as a client.");
            return null;
        }
        
        //Display the current menu before adding more items.
        ClientDisplayMenu(client.MenuItems);

        
        
        HelperMethods.DisplayMessage("Please enter the name of the new item (blank to cancel):");
        string menuName = GetMethods.GetString();
        
        if (string.IsNullOrWhiteSpace(menuName))
        {
            return null;
        }
        
        //Get the food name and price in a do while loop to make sure the input is valid.
        double menuPrice;
        do
        {
            string priceInput;

            HelperMethods.DisplayMessage("Please enter the price of the new item (without the $):");
            priceInput = GetMethods.GetString();
            
            if (priceInput.Contains('$'))
            {
                HelperMethods.DisplayError("Invalid price.");
                continue;
            }

            if (!double.TryParse(priceInput, out menuPrice) || menuPrice < 0 || menuPrice > 999.99)
            {
                HelperMethods.DisplayError("Invalid price.");
                continue;
            }

            break;

        } while (true);
        
        
        HelperMethods.DisplayMessage($"Successfully added {menuName} (${menuPrice:F2}) to menu.");
        
        //Add the new menu listing to the ordered food class. To ensure a customer can order it later on.
        client.MenuItems.Add(new OrderedFood(menuName, menuPrice));

        return new OrderedFood(menuName, menuPrice);
    }
    
    /// <summary>
    /// Allow the client to see any current orders they may have.
    /// </summary>
    public static void See_Current_Orders()
    {
        var client = Login.LoggedInUser as Client; 
        if (client == null)
        {
            HelperMethods.DisplayError("You are not logged in as a client.");
            return;
        }

        if (client.Orders.Count == 0)
        {
            HelperMethods.DisplayMessage("Your restaurant has no current orders.");
        }
        
        //Loop through the client orders list to see if there are any orders to display.
        foreach (var order in client.Orders)
        {
            HelperMethods.DisplayMessage($"Order #{order.OrderId} for {order.Customer.Name}: {order.Status}");
            
            //Loop through items with quantities tuple so it can
            //display the foods name and the quantity that was ordered by the customer.
            foreach (var (item, quantity) in order.ItemsWithQuantities)
            {
                HelperMethods.DisplayMessage($"{quantity} x {item.FoodName}");
            }
        }
        
        
    }
    
    /// <summary>
    /// Allow the client to mark an order as "cooking".
    /// </summary>
    public static void StartCookingOrder()
    {
        var client = Login.LoggedInUser as Client;
        if (client == null)
        {
            HelperMethods.DisplayError("You are not logged in as a client.");
            return;
        }
        
        //Create a variable for a list that holds all orders that have the status of "ordered".
        var orderedOrder = client.Orders
            .Where(order => order.Status == Enums.OrderStatus.Ordered).ToList();
        
        HelperMethods.DisplayMessage("Select an order once you are ready to start cooking:");
        
        //Loop through the that list to display the orders that fit the correct criteria.
        //Adding an index so each order is numbered for the user.
        int index = 1;
        foreach (var order in orderedOrder)
        { 
            HelperMethods.DisplayMessage($"{index}: Order #{order.OrderId} for {order.Customer.Name}");
            index++;
            
        }
        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        HelperMethods.DisplayMessage($"Please enter a choice between 1 and {index}:");
        int choice = GetMethods.GetInt();
        
        if (choice == index || choice < 1 || choice > orderedOrder.Count)
        {
            //User entered a number that was not an order.
            //Takes them back to previous menu.
            return;
        }
        
        //Variable for the order they selected to start cooking.
        var selectedOrder = orderedOrder[choice-1];
    
        //Set the Status to "cooking".
        selectedOrder.Status = Enums.OrderStatus.Cooking;
        HelperMethods.DisplayMessage($"Order #{selectedOrder.OrderId} " +
                                     $"is now marked as cooking. Please prepare " +
                                     $"the order, then mark it as finished cooking:");
        
        foreach (var (item, quantity) in selectedOrder.ItemsWithQuantities)
        {
            HelperMethods.DisplayMessage($"{quantity} x {item.FoodName}");
        }
        
    }
    
    
    /// <summary>
    /// Allows the client to mark the order as "cooked".
    /// </summary>
    public static void FinishCookingOrder()
    {
        var client = Login.LoggedInUser as Client;
        if (client == null)
        {
            HelperMethods.DisplayError("You are not logged in as a client.");
            return;
        }
        
        //Create a variable for a list that holds all orders that have the status of "cooking".
        var cookingOrder = client.Orders
            .Where(order => order.Status == Enums.OrderStatus.Cooking).ToList();
        
        HelperMethods.DisplayMessage("Select an order once you have finished preparing it:");
        
        //Loop through the that list to display the orders that fit the correct criteria.
        //Adding an index so each order is numbered for the user.
        int index = 1;
        foreach (var order in cookingOrder)
        {
            HelperMethods.DisplayMessage($"{index}: Order #{order.OrderId} for {order.Customer.Name}");
            index++;
        }
        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        HelperMethods.DisplayMessage($"Please enter a choice between 1 and {index}:");
        
        int choice = GetMethods.GetInt();
        
        if (choice == index || choice < 1 || choice > cookingOrder.Count)
        {
            //User entered a number that was not an order.
            //Takes them back to previous menu.
            return;
        }
        
        //Variable for the order they selected to finish cooking.
        var selectedOrder = cookingOrder[choice-1];
        
        //Set the status to "cooked".
        selectedOrder.Status = Enums.OrderStatus.Cooked;
        HelperMethods.DisplayMessage($"Order #{selectedOrder.OrderId} is now ready for collection.");
        
        //For the order that was selected this checks if there
        //is a deliverer assigned to the order and if they
        //have arrived at the restaurant ready to pick up the order.
        if (selectedOrder.DeliveryStatus == Enums.DeliveryStatuses.AtRestaurant)
        {
            HelperMethods.DisplayMessage($"Please take it to the deliverer with licence plate" +
                                     $" {selectedOrder.AssignedDeliverer.LicencePlate}, " +
                                     $"who is waiting to collect it.");
        }

        else if (selectedOrder.DeliveryStatus == Enums.DeliveryStatuses.Accepted)
        {
            HelperMethods.DisplayMessage($"The deliverer with licence plate" +
                                     $" {selectedOrder.AssignedDeliverer.LicencePlate} " +
                                     $"will be arriving soon to collect it.");
        }
        else
        {
            HelperMethods.DisplayMessage("No deliverer has been assigned yet.");
        }
        
    }
    
    /// <summary>
    /// Allows the client to mark the order as "being delivered".
    /// </summary>
    public static void HandleDeliverer()
    {
        var client = Login.LoggedInUser as Client;
        if (client == null)
        {
            HelperMethods.DisplayError("You are not logged in as a client.");
            return;
        }
        
        //Create a variable for a list that holds all orders that have the status of "at restaurant".
        var pickingUpOrders = client.Orders
            .Where(order => order.DeliveryStatus == Enums.DeliveryStatuses.AtRestaurant).ToList();
        
        HelperMethods.DisplayMessage("These deliverers have arrived and are waiting to collect orders.");
        HelperMethods.DisplayMessage("Select an order to indicate that the deliverer has collected it:");
        
        //Loop through the that list to display the orders that fit the correct criteria.
        //Adding an index so each order is numbered for the user.
        int index = 1;
        foreach (var order in pickingUpOrders)
        {
            HelperMethods.DisplayMessage($"{index}: Order #{order.OrderId} for {order.Customer.Name} (Deliverer licence plate: {order.AssignedDeliverer.LicencePlate}) (Order status: {order.Status})");
            index++;
        }
        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        HelperMethods.DisplayMessage($"Please enter a choice between 1 and {index}:");
        int choice = GetMethods.GetInt();
        
        if (choice == index || choice < 1 || choice > pickingUpOrders.Count)
        {
            //User entered a number that was not an order.
            //Takes them back to previous menu.
            return;
        }
        
        //Variable for the order they selected to hand off to deliverer.
        var selectedOrder = pickingUpOrders[choice-1];

        if (selectedOrder.Status != Enums.OrderStatus.Cooked)
        {
            HelperMethods.DisplayMessage("This order has not yet been cooked.");
        }

        if (selectedOrder.DeliveryStatus != Enums.DeliveryStatuses.AtRestaurant)
        {
            HelperMethods.DisplayMessage($"The deliverer has not yet arrived at the restaurant.");
        }
        
        //Sets the delivery status as "with deliverer" and the order status as "being delivered".
        selectedOrder.DeliveryStatus = Enums.DeliveryStatuses.WithDeliverer;
        selectedOrder.Status = Enums.OrderStatus.BeingDelivered;
        HelperMethods.DisplayMessage($"Order #{selectedOrder.OrderId} is now marked as being delivered.");

    }
}