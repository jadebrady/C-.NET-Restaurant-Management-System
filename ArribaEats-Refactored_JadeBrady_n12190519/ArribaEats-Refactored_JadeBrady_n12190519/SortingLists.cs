namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class SortingLists
{
    /// <summary>
    /// This method has the layout for displaying a sorted list to the user.
    /// </summary>
    /// <param name="sortedList">client list.</param>
    public static Client? DisplaySortedList(List<Client> sortedList)
    {
        var customer = Login.LoggedInUser as Customer;
        int index = 1;

        HelperMethods.DisplayMessage("You can order from the following restaurants:");
        HelperMethods.DisplayMessage(string.Format("{0,-22}{1,-8}{2,-6}{3,-12}{4,-6}",
            "Restaurant Name", "Loc", "Dist", "Style", "Rating"));
        
        //Shows each restaurant formatted with the above headings and with an index so they are all numbered.
        foreach (var client in sortedList)
        {
            string loc = $"{client.X},{client.Y}";
            int dist = customer != null ? CalculateClientCustomerDistance(client, customer): 0 ;
            string ratingDisplay = client.Reviews.Any() ? client.AverageRating.ToString("F1") : "-";
            string formatted = string.Format("{0}: {1,-20}{2,-8}{3,-6}{4,-12}{5,-6}",
                index, client.RestaurantName, loc, dist, client.RestaurantStyle, ratingDisplay);

            HelperMethods.DisplayMessage(formatted);
            index++;
        }

        HelperMethods.DisplayMessage($"{index}: Return to the previous menu");
        int choice = GetMethods.GetInt($"Please enter a choice between 1 and {index}:");

        if (choice >= 1 && choice < index)
        {
            return sortedList[choice - 1];
        }
        return null;
    }
    
    /// <summary>
    /// Dictionary of the valid restaurant styles, so they can be sorted in this order.
    /// </summary>
    private static readonly Dictionary<string, int> StyleOrder = new Dictionary<string, int>()
    {
        { "Italian", 1 },
        { "French", 2 },
        { "Chinese", 3 },
        { "Japanese", 4 },
        { "American", 5 },
        { "Australian", 6 }
    };
    /// <summary>
    /// Calculate the distance between customer and client.
    /// </summary>
    /// <param name="client">Client location</param>
    /// <param name="customer">Customer location</param>
    /// <returns>int</returns>
    public static int CalculateClientCustomerDistance(Client client, Customer? customer)
    {
        int dx = client.X - customer.X;
        int dy = client.Y - customer.Y;

        return Math.Abs(dx) + Math.Abs(dy);    
    }
    
    /// <summary>
    /// Method to sort the client list alphabetically.
    /// </summary>
    /// <returns>Sorted list.</returns>
    public static List<Client>SortAlphabetically()
    {
        return Client.ClientList.OrderBy(client => client.RestaurantName).ToList();
    }
    /// <summary>
    /// Method to sort the client list by distance.
    /// </summary>
    /// <returns>Sorted list.</returns>
    public static List<Client> SortDistance()
    { 
        var customer = Login.LoggedInUser as Customer;
        return Client.ClientList
            .OrderBy(client => CalculateClientCustomerDistance(client, customer))
            .ThenBy(client => client.RestaurantName)
            .ToList();
    }
    /// <summary>
    /// Method to sort the client list by restaurant style.
    /// </summary>
    /// <returns>Sorted list.</returns>
    public static List<Client> SortStyle()
    {
        return Client.ClientList
            .OrderBy(client => StyleOrder.ContainsKey(client.RestaurantStyle) ? StyleOrder[client.RestaurantStyle] : int.MaxValue)
            .ThenBy(client => client.RestaurantName)
            .ToList();
        
    }
    /// <summary>
    /// Method to sort the client list by rating, highest at the top.
    /// </summary>
    /// <returns>Sorted list.</returns>
    public static List<Client> SortRating()
    {
        return Client.ClientList
            .OrderByDescending(client => client.AverageRating)
            .ThenBy(client => client.RestaurantName)
            .ToList();
    }
    
}