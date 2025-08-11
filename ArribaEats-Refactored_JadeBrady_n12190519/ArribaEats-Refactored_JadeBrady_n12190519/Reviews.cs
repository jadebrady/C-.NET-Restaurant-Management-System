namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Reviews(string customerName, int rating, string comment)
{
    /// <summary>
    /// Fields for the Reviews class.
    /// </summary>
    public string CustomerName { get; set; } = customerName;

    public int Rating { get; set; } = rating; // use int, not double
    public string Comment { get; set; } = comment;
    
    
    /// <summary>
    /// Allows the customer to view the reviews any restaurant has been given.
    /// </summary>
    /// <param name="restaurant">Selected restaurant.</param>
    public static void CustomerViewReviews(Client restaurant)
    {
        if (restaurant.Reviews.Count == 0)
        {
            HelperMethods.DisplayMessage("No reviews have been left for this restaurant.");
            return;
        }

        foreach (var review in restaurant.Reviews)
        {
            string starRating = new string('*', review.Rating);
            HelperMethods.DisplayMessage($"Reviewer: {review.CustomerName}\n" +
                                     $"Rating: {starRating}\n" +
                                     $"Comment: {review.Comment}");
        }
        
        
        
        
    }
    
    /// <summary>
    /// Allows the customer to leave a review after having been delivered an order.
    /// </summary>
    public static void CustomerLeaveReview()
    {
        var customer = Login.LoggedInUser as Customer;
        if (customer == null)
        {
            HelperMethods.DisplayError("You are not logged in as a customer.");
            return;
        }
        
        //Variable for all orders you are able to review. Must have been delivered and not rated by you before.
        var ordersToRate = customer.PreviousOrders
            .Where(order => order.DeliveryStatus == Enums.DeliveryStatuses.Delivered 
                            && order.Status != Enums.OrderStatus.Rated).ToList();
        
        HelperMethods.DisplayMessage("Select a previous order to rate the restaurant it came from:");
        
        //Display all the options to the customer.
        int index = 1;
        foreach (var order in ordersToRate)
        {
            HelperMethods.DisplayMessage($"{index}: Order #{order.OrderId} from {order.Restaurant.RestaurantName}");
            index++;
            
        }
        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        HelperMethods.DisplayMessage($"Please enter a choice between 1 and {index}:");
        
        int choice = GetMethods.GetInt();
        
        if (choice == index || choice < 1 || choice > ordersToRate.Count)
        {
            //Return to the previous menu.
            return;
        }
        
        var selectedRestaurantToReview = ordersToRate[choice-1];
        
        
        HelperMethods.DisplayMessage($"You are rating order #{selectedRestaurantToReview.OrderId}" +
                                 $" from {selectedRestaurantToReview.Restaurant.RestaurantName}:");
        
        //When selecting an order to rate the food you have delivered in that order will show as well.
        foreach (var (item, quantity) in selectedRestaurantToReview.ItemsWithQuantities)
        {
            HelperMethods.DisplayMessage($"{quantity} x {item.FoodName}");
        }
        
        HelperMethods.DisplayMessage("Please enter a rating for this restaurant (1-5, 0 to cancel):");
        int rating = GetMethods.GetInt();
        
        HelperMethods.DisplayMessage("Please enter a comment to accompany this rating:");
        string comment = GetMethods.GetString();
        
        //Add review to the list of reviews.
        var review = new Reviews(selectedRestaurantToReview.Customer.Name, rating, comment);
        selectedRestaurantToReview.Restaurant.Reviews.Add(review);
        //Set the status to Rated, so you cant review the same order twice.
        selectedRestaurantToReview.Status = Enums.OrderStatus.Rated;
        
        HelperMethods.DisplayMessage($"Thank you for rating {selectedRestaurantToReview.Restaurant.RestaurantName}.");
    }
}
