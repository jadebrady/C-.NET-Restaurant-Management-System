namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Registration
{
    /// <summary>
    /// Displays the Menu for the user to select what type of user they are.
    /// </summary>
    public void DisplayRegisterMenu()
    {
        
        //Main menu strings to display to the user.
        const string MAIN_STR = "Which type of user would you like to register as?";
        const string CUSTOMER_STR = "Customer";
        const string DELIVERER_STR = "Deliverer";
        const string CLIENT_STR = "Client";
        const string RETURN_STR = "Return to the previous menu";
        
        //Into integers for switch statement clarity.
        const int CUSTOMER_INT = 0, DELIVERER_INT = 1, CLIENT_INT = 2, RETURN_INT = 3;
        
        int option = GetMethods.GetOption(MAIN_STR, CUSTOMER_STR, DELIVERER_STR, CLIENT_STR, RETURN_STR);
        
        User? newUser = null;
        
        //Depending on the user type will call the Register method, set their user type,
        //and add them to the correct list of users.
        switch (option)
        {
            case CUSTOMER_INT:
                newUser = new Customer("", 0, "", "", "", "");
                newUser.Register();
                newUser.Type = Enums.UserType.Customer;
                Customer.CustomerList.Add((Customer)newUser);
                break;
            case DELIVERER_INT:
                newUser = new Deliverer("", 0, "", "", "", "");
                newUser.Register();
                newUser.Type = Enums.UserType.Deliverer;
                Deliverer.DelivererList.Add((Deliverer)newUser);
                break;
            case CLIENT_INT:
                newUser = new Client("", 0, "", "", "", "", "", "");
                newUser.Register();
                newUser.Type = Enums.UserType.Client;
                Client.ClientList.Add((Client)newUser);
                break;
            case RETURN_INT:
                return;
            default:
                HelperMethods.DisplayError("Invalid option");
                break;
        }
        
        //Add the user of any type to an overarching User list.
        if (newUser != null)
        {
            User.UsersList.Add(newUser);
            Login.LoggedInUser = null;
        }
    }
    /// <summary>
    /// Gets and sets the users details, so they are stored and remembered.
    /// </summary>
    /// <param name="user"></param>
    public static void RegisterPersonalInfo(User user)
    {
        user.SetName(GetMethods.GetName());
        user.SetAge(GetMethods.GetAge());
        user.SetEmail(GetMethods.GetEmail());
        user.SetMobile(GetMethods.GetMobile());
        user.SetPassword(GetMethods.GetPassword());
    }
    
    /// <summary>
    /// Gets and sets a clients location.
    /// </summary>
    /// <param name="client"></param>
    public static void RegisterLocationClient(Client client)
    {
        (int x, int y) = GetMethods.GetClientLocation();
        client.SetLocationXy(x, y);
    }
    
    /// <summary>
    /// Gets and sets a customers location.
    /// </summary>
    /// <param name="customer"></param>
    public static void RegisterLocationCustomer(Customer customer)
    {
        (int x, int y) = GetMethods.GetCustomerLocation();
        customer.SetLocationXy(x, y);
    }

    /// <summary>
    /// Gets and sets a deliverers licence plate.
    /// </summary>
    /// <param name="deliverer"></param>
    public static void RegisterVehicle(Deliverer deliverer)
    {
        deliverer.SetLicencePlate(GetMethods.GetLicencePlate());
    }
    
    /// <summary>
    /// Gets and sets a clients Restaurants name and style.
    /// </summary>
    /// <param name="client"></param>
    public static void RegisterRestaurant(Client client)
    {
        client.SetRestaurantName(GetMethods.GetRestaurantName());
        client.SetRestaurantStyle(GetMethods.GetRestaurantStyle());
    }
    
    /// <summary>
    /// This menu allows the client to select which style their restaurant is.
    /// </summary>
    /// <returns>A string of the style they chose.</returns>
    public static string DisplayStyleMenu()
    {
        
        //Main menu strings
        const string MAIN_STR = "Please select your restaurant's style: ";
        const string ITALIAN_STR = "Italian";
        const string FRENCH_STR = "French";
        const string CHINESE_STR = "Chinese";
        const string JAPANESE_STR = "Japanese";
        const string AMERICAN_STR = "American";
        const string AUSTRALIAN_STR = "Australian";
        
        //Into integers for switch statement clarity.
        const int ITALIAN_INT = 0, FRENCH_INT = 1, CHINESE_INT = 2, JAPANESE_INT = 3, AMERICAN_INT = 4, AUSTRALIAN_INT = 5;
        
        int option = GetMethods.GetOption(MAIN_STR, ITALIAN_STR, FRENCH_STR, CHINESE_STR, JAPANESE_STR, AMERICAN_STR, AUSTRALIAN_STR);

        string SelectedStyle = "";
        
        switch (option)
        {
            case ITALIAN_INT:
                SelectedStyle = ITALIAN_STR;
                break;
            case FRENCH_INT:
                SelectedStyle = FRENCH_STR;
                break;
            case CHINESE_INT:
                SelectedStyle = CHINESE_STR;
                break;
            case JAPANESE_INT:
                SelectedStyle = JAPANESE_STR;
                break;
            case AMERICAN_INT:
                SelectedStyle = AMERICAN_STR;
                break;
            case AUSTRALIAN_INT:
                SelectedStyle = AUSTRALIAN_STR;
                break;
            default:
                HelperMethods.DisplayError("Invalid option");
                break;
        }
        
        return SelectedStyle;
    }
}