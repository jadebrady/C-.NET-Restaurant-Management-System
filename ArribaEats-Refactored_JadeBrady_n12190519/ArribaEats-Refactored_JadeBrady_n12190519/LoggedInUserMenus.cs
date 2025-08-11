namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class LoggedInUserMenus
{
    /// <summary>
    /// Displays the Customer user's main menu.
    /// </summary>
    public static bool DisplayCustomerMenu()
    {
        bool keepRunning = true;
        while (keepRunning)
        {
            
            const string MAIN_STR = "Please make a choice from the menu below: ";
            const string USER_INFO_STR = "Display your user information";
            const string RESTAURANT_LIST_STR = "Select a list of restaurants to order from";
            const string ORDER_STATUS_STR = "See the status of your orders";
            const string RATE_STR = "Rate a restaurant you've ordered from";
            const string LOGOUT_STR = "Log out";
        
            const int USER_INFO_INT = 0, RESTAURANT_LIST_INT = 1, ORDER_STATUS_INT = 2, RATE_INT = 3, LOGOUT_INT = 4;
        
            int option = GetMethods.GetOption(MAIN_STR, USER_INFO_STR, RESTAURANT_LIST_STR, ORDER_STATUS_STR, RATE_STR, LOGOUT_STR);


            switch (option)
            {
                case USER_INFO_INT:
                    UserInfo.User_Info();
                    break;
                case RESTAURANT_LIST_INT:
                    CustomerMenuOptions.Restaurant_List_Menu();
                    break;
                case ORDER_STATUS_INT:
                    Ordering.DisplayPreviousOrders();
                    break;
                case RATE_INT:
                    Reviews.CustomerLeaveReview();
                    break;
                case LOGOUT_INT:
                    Logout.LogoutUser();
                    return false;
                default:
                    HelperMethods.DisplayError("Invalid option");
                    break;
            }
        }
        return true;
    }

    /// <summary>
    /// Displays the deliverer user's main menu.
    /// </summary>
    public static bool DisplayDelivererMenu()
    {
        bool keepRunning = true;
        while (keepRunning)
        {

            //main menu strings
            const string MAIN_STR = "Please make a choice from the menu below: ";
            const string USER_INFO_STR = "Display your user information";
            const string ORDER_LIST_STR = "List orders available to deliver";
            const string PICKING_UP_ORDER_STR = "Arrived at restaurant to pick up order";
            const string MARK_AS_COMPLETE_STR = "Mark this delivery as complete";
            const string LOGOUT_STR = "Log out";
        
            const int USER_INFO_INT = 0, ORDER_LIST_INT = 1, PICKING_UP_ORDER_INT = 2, MARK_AS_COMPLETE_INT = 3, LOGOUT_INT = 4;
        
            int option = GetMethods.GetOption(MAIN_STR, USER_INFO_STR, ORDER_LIST_STR, PICKING_UP_ORDER_STR, MARK_AS_COMPLETE_STR, LOGOUT_STR);


            switch (option)
            {
                case USER_INFO_INT:
                    UserInfo.User_Info();
                    break;
                case ORDER_LIST_INT:
                    DelivererMenuOptions.DisplayOrdersAvailableForDelivery();
                    break;
                case PICKING_UP_ORDER_INT:
                    DelivererMenuOptions.ArrivedAtRestaurant();
                    break;
                case MARK_AS_COMPLETE_INT:
                    DelivererMenuOptions.CompleteTheDelivery();
                    break;
                case LOGOUT_INT:
                    Logout.LogoutUser();
                    return false;
                default:
                    HelperMethods.DisplayError("Invalid option");
                    break;
            }
        }

        return true;
    }
    
    /// <summary>
    /// Displays the Client user's main menu.
    /// </summary>
    public static bool DisplayClientMenu()
    {
        bool keepRunning = true;
        while (keepRunning)
        {

            //main menu strings
            const string MAIN_STR = "Please make a choice from the menu below: ";
            const string USER_INFO_STR = "Display your user information";
            const string ADD_ITEM_STR = "Add item to restaurant menu";
            const string CURRENT_ORDERS_STR = "See current orders";
            const string START_COOKING_STR = "Start cooking order";
            const string FINISH_COOKING_STR = "Finish cooking order";
            const string HANDLE_DELIVERER_STR = "Handle deliverers who have arrived";
            const string LOGOUT_STR = "Log out";
        
            const int USER_INFO_INT = 0, ADD_ITEM_INT = 1, CURRENT_ORDERS_INT = 2, START_COOKING_INT = 3, FINISH_COOKING_INT = 4, 
                HANDLE_DELIVERER_INT = 5, LOGOUT_INT = 6;
        
            int option = GetMethods.GetOption(MAIN_STR, USER_INFO_STR, ADD_ITEM_STR, CURRENT_ORDERS_STR, 
                START_COOKING_STR, FINISH_COOKING_STR, HANDLE_DELIVERER_STR, LOGOUT_STR);
       

            switch (option)
            {
                case USER_INFO_INT:
                    UserInfo.User_Info();
                    break;
                case ADD_ITEM_INT:
                    ClientMenuOptions.Add_Item();
                    break;
                case CURRENT_ORDERS_INT:
                    ClientMenuOptions.See_Current_Orders();
                    break;
                case START_COOKING_INT:
                    ClientMenuOptions.StartCookingOrder();
                    break;
                case FINISH_COOKING_INT:
                    ClientMenuOptions.FinishCookingOrder();
                    break;
                case HANDLE_DELIVERER_INT:
                    ClientMenuOptions.HandleDeliverer();
                    break;
                case LOGOUT_INT:
                    Logout.LogoutUser();
                    return false;
                default:
                    HelperMethods.DisplayError("Invalid option");
                    break;
            }        
        }

        return true;
    }
}