namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class CustomerMenuOptions
{
    /// <summary>
    /// Allows the customer to sort the restaurants in a way of their choice.
    /// </summary>
     public static void Restaurant_List_Menu()
    {
        //Main menu strings to display to user.
        const string MAIN_STR = "How would you like the list of restaurants ordered? ";
        const string ALPHA_STR = "Sorted alphabetically by name";
        const string DISTANCE_STR = "Sorted by distance";
        const string STYLE_STR = "Sorted by style";
        const string RATING_STR = "Sorted by average rating";
        const string RETURN_STR = "Return to the previous menu";

        //Options as integers for switch statement clarity.
        const int ALPHA_INT = 0, DISTANCE_INT = 1, STYLE_INT = 2, RATING_INT = 3, RETURN_INT = 4;

        int option = GetMethods.GetOption(MAIN_STR, ALPHA_STR, DISTANCE_STR, STYLE_STR, RATING_STR, RETURN_STR);
        Client? selectedRestaurant = null;
        
        //Each case takes the list of clients and sorts them using the sorting lists methods
        //When the user selects a restaurant from one of these lists it is stored as selectedRestaurant.
        switch (option)
        {
            case ALPHA_INT:
                List<Client> sortedAlpha = SortingLists.SortAlphabetically();
                selectedRestaurant = SortingLists.DisplaySortedList(sortedAlpha);
                break;
            case DISTANCE_INT:
                List<Client> sortedDistance = SortingLists.SortDistance();
                selectedRestaurant = SortingLists.DisplaySortedList(sortedDistance);
                break;
            case STYLE_INT:
                List<Client> sortedStyle = SortingLists.SortStyle();
                selectedRestaurant = SortingLists.DisplaySortedList(sortedStyle);
                break;
            case RATING_INT:
                List<Client> sortedRating = SortingLists.SortRating();
                selectedRestaurant = SortingLists.DisplaySortedList(sortedRating);
                break;
            case RETURN_INT:
                return;
            default:
                HelperMethods.DisplayError("Invalid option");
                return;
        }
        
        //Once the user selects a restaurant, this calls the OrderFromRestaurantMenu to proceed with the order.
        if (selectedRestaurant != null)
        {
            OrderFromRestaurantMenu(selectedRestaurant);

        }
        
    }

     /// <summary>
     /// Allows the customer to order from the restaurant they selected.
     /// </summary>
     /// <param name="selectedRestaurant">Selected Restaurant from above.</param>
     /// <returns>A boolean value.</returns>
    public static bool OrderFromRestaurantMenu(Client selectedRestaurant)
    {
        var customer = Login.LoggedInUser as Customer;
        if (customer == null)
        {
            HelperMethods.DisplayError("No customer logged in.");
            return false;
        }
        
        customer.SelectedRestaurant = selectedRestaurant;
        HelperMethods.DisplayMessage($"Placing order from {selectedRestaurant.RestaurantName}.");
        
        //Main menu strings to display to the user.
        const string MENU_ORDER_STR = "See this restaurant's menu and place an order";
        const string SEE_REVIEWS_STR = "See reviews for this restaurant";
        const string RETURN_STR = "Return to main menu";

        const int MENU_ORDER_INT = 0, SEE_REVIEWS_INT = 1, RETURN_INT = 2;
        
        //Loops the menu so the user can come back to it after they select a restaurant.
        //Gives the customer the option to view the selected restaurants menu or see their reviews.
        while (true)
        {
            int option = GetMethods.GetOptionNoTitle(MENU_ORDER_STR, SEE_REVIEWS_STR, RETURN_STR);

            switch (option)
            {
                case MENU_ORDER_INT:
                    List<OrderedFood> menuItems = selectedRestaurant.MenuItems;
                    Ordering.CustomerOrderMenu(menuItems);
                    break;
                case SEE_REVIEWS_INT:
                    Reviews.CustomerViewReviews(selectedRestaurant);
                    break;
                case RETURN_INT:
                    return true;
                default:
                    HelperMethods.DisplayError("Invalid option");
                    break;
            }
            
        }
        
    }
}