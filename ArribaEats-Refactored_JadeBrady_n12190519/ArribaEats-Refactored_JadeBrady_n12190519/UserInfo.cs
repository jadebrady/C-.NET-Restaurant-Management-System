namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class UserInfo
{
    /// <summary>
    /// Displays the logged-in user's information.
    /// </summary>
    public static void User_Info()
    {
        if (Login.LoggedInUser == null)
        {
            HelperMethods.DisplayError("Please login first");
            return;
        }
        HelperMethods.DisplayMessage($"Your user details are as follows:" +
                                 $"\nName: {Login.LoggedInUser.Name}" +
                                 $"\nAge: {Login.LoggedInUser.Age}" +
                                 $"\nEmail: {Login.LoggedInUser.Email}" +
                                 $"\nMobile: {Login.LoggedInUser.Mobile}");
        
        //Depending on the user type, different information is shown.
        //This is captured by using a switch statement for each user type.
        switch (Login.LoggedInUser.Type)
        {
            case Enums.UserType.Customer:
                var customer = Login.LoggedInUser as Customer;
                HelperMethods.DisplayMessage($"Location: {customer?.Location}" +
                                         $"\nYou've made {customer?.PreviousOrders.Count} order(s) and spent a total of ${customer?.TotalSpent:F2} here.");
                break;
            case Enums.UserType.Deliverer:
                var deliverer = Login.LoggedInUser as Deliverer;
                HelperMethods.DisplayMessage($"Licence plate: {deliverer?.LicencePlate}");
                Ordering assignedOrder = null;
                
                foreach (var clientList in Client.ClientList)
                {
                    foreach (var order in clientList.Orders)
                    {
                        if (order.AssignedDeliverer == deliverer)
                        {
                            assignedOrder = order;
                            break;
                        }
                    }
                    if (assignedOrder != null) break;
                }

                if (assignedOrder != null && (assignedOrder.DeliveryStatus == Enums.DeliveryStatuses.Accepted 
                                              || assignedOrder.DeliveryStatus == Enums.DeliveryStatuses.WithDeliverer 
                                              || assignedOrder.DeliveryStatus == Enums.DeliveryStatuses.AtRestaurant))
                {
                    HelperMethods.DisplayMessage($"Current delivery:" +
                                             $"\nOrder #{assignedOrder.OrderId} from " +
                                             $"{assignedOrder.Restaurant.RestaurantName}" +
                                             $" at {assignedOrder.Restaurant.Location}." +
                                             $"\nTo be delivered to {assignedOrder.Customer.Name}" +
                                             $" at {assignedOrder.Customer.Location}.");
                }
                break;
            case Enums.UserType.Client:
                var client = Login.LoggedInUser as Client;
                HelperMethods.DisplayMessage($"Restaurant name: {client?.RestaurantName}" +
                                         $"\nRestaurant style: {client?.RestaurantStyle}" +
                                         $"\nRestaurant location: {client?.Location}");
                break;
            default:
                HelperMethods.DisplayError("An error has occured.");
                break;
        }
    }
}