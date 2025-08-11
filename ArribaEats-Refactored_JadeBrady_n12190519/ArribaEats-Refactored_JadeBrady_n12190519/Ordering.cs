namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Ordering
{
    /// <summary>
    /// Ordering Fields.
    /// </summary>
    public int OrderId { get; set; }
    public Client Restaurant { get; set; }
    public List<(OrderedFood Item, int Quantity)> ItemsWithQuantities { get; set; }    
    public Deliverer AssignedDeliverer { get; set; }
    public double TotalPrice { get; set; }
    public Customer Customer { get; set; }
    public Enums.OrderStatus Status { get; set; }
    public Enums.DeliveryStatuses DeliveryStatus { get; set; }


    
    /// <summary>
    /// Constructor for the Ordering class.
    /// </summary>
    /// <param name="orderId">Order ID for an order</param>
    /// <param name="restaurantName">Restaurant name of where the order is from</param>
    /// <param name="items">Name of the food in the order</param>
    /// <param name="deliverer">Deliverer who is assigned to the order</param>
    /// <param name="totalPrice">Total price of an order</param>
    /// <param name="customer">Customer who placed the order</param>
    public Ordering(int orderId, Client restaurantName, List<(OrderedFood Item, int Quantity)> items, Deliverer deliverer, double totalPrice, Customer customer)
    {
        OrderId = orderId;
        Restaurant = restaurantName;
        ItemsWithQuantities = items;
        AssignedDeliverer = deliverer;
        TotalPrice = totalPrice;
        Customer = customer;
    }
    
    
    /// <summary>
    /// Allows the customer to order from a menu.
    /// </summary>
    /// <param name="foodItems">List of food on the menu.</param>
    /// <returns>Boolean</returns>
    public static bool CustomerOrderMenu(List<OrderedFood> foodItems)
    {
        
        double totalPrice = 0;

        //Tracks the items added to the current order.
        List<(OrderedFood Item, int Quantity)> currentOrder = new List<(OrderedFood, int)>();
        while (true)
        {
            var customer = Login.LoggedInUser as Customer;

            int index = 1;
            
            //Display the menu of selected restaurant.
            HelperMethods.DisplayMessage($"Current order total: ${totalPrice:F2}");

            foreach (var item in foodItems)
            {
                //Formatted to make sure the price is to two decimal places.
                string formatted = string.Format("{0}: {1,7} {2, -7}",
                    index, $"${item.FoodPrice:F2}", item.FoodName);

                HelperMethods.DisplayMessage(formatted);
                index++;
            }

            HelperMethods.DisplayMessage($"{index}: Complete order");
            HelperMethods.DisplayMessage($"{index + 1}: Cancel order");
            HelperMethods.DisplayMessage($"Please enter a choice between 1 and {foodItems.Count + 2}:");

            int choice = GetMethods.GetInt();
            int quantity;
            
            //Choose an item to add to the order and specify the quantity.
            if (choice >= 1 && choice <= foodItems.Count)
            {
                OrderedFood foodItem = foodItems[choice - 1];
                while (true)
                {
                    HelperMethods.DisplayMessage($"Adding {foodItem.FoodName} to order.");
                    HelperMethods.DisplayMessage("Please enter quantity (0 to cancel):");
                    string input = GetMethods.GetString();
                    
                    if (int.TryParse(input, out quantity))
                    {
                        if (quantity == 0)
                        {
                            break;
                        }
                        if (quantity > 0)
                        {
                            //If the same food item is added twice, add them together merging the quantities.
                            int existingItemQuantity = currentOrder.FindIndex((x) => x.Item.FoodName == foodItem.FoodName);
                            if (existingItemQuantity >= 0)
                            {
                                var existingItem = currentOrder[existingItemQuantity];
                                currentOrder[existingItemQuantity] = (existingItem.Item, existingItem.Quantity + quantity);
                            }
                            else
                            {
                                //If it's not been added for a second time, add straight to the current order.
                                currentOrder.Add((foodItem, quantity));
                            }
                            HelperMethods.DisplayMessage($"Added {quantity} x {foodItem.FoodName} to order.");
                            //Calculate the total price after each item is added.
                            totalPrice += foodItem.FoodPrice * quantity;
                            break;
                        }
                    }
                    
                    HelperMethods.DisplayError("Invalid quantity.");

                }
                
                
            }
            //Place the order.
            else if (choice == foodItems.Count + 1)
            {
                //Generate an Order ID for the order.
                int currentOrderId = HelperMethods.GenerateOrderId();
                //Add the order to the Orders list.
                Ordering newOrder = new Ordering(currentOrderId,customer.SelectedRestaurant,
                    currentOrder, null, totalPrice, customer);
                //Add to the customers previous order list.
                customer.PreviousOrders.Add(newOrder);
                //Add to the selected restaurants order list
                customer.SelectedRestaurant.Orders.Add(newOrder);
                //Set the Status to "ordered" and delivery status "unassigned".
                newOrder.Status = Enums.OrderStatus.Ordered;
                newOrder.DeliveryStatus = Enums.DeliveryStatuses.Unassigned;
                HelperMethods.DisplayMessage($"Your order has been placed. Your order number is #{currentOrderId}.");
                return true;
            } 
            else if (choice == foodItems.Count + 2)
            {
                //Cancelling the order.
                //Return to previous menu.
                break;
            }
            else
            {
                HelperMethods.DisplayError("Invalid Choice");
            }
        }
        
        return false;

    }
    /// <summary>
    /// Allow the Customer to view their previous orders.
    /// </summary>
    public static void DisplayPreviousOrders()
    {
        var customer = Login.LoggedInUser as Customer;
        if (customer?.PreviousOrders.Count is 0 or null)
        {
            HelperMethods.DisplayMessage("You have not placed any orders.");
            return;
        }

        foreach (var order in customer.PreviousOrders)
        {
            HelperMethods.DisplayMessage($"Order #{order.OrderId} from {order.Restaurant.RestaurantName}: {order.Status}");
            if (order.Status == Enums.OrderStatus.Delivered)
            {
                HelperMethods.DisplayMessage($"This order was delivered by {order.AssignedDeliverer.Name}" +
                                             $" (licence plate: {order.AssignedDeliverer.LicencePlate})");
            }
            foreach (var (item, quantity) in order.ItemsWithQuantities)
            {
                HelperMethods.DisplayMessage($"{quantity} x {item.FoodName}");
            }
        }
    }
}