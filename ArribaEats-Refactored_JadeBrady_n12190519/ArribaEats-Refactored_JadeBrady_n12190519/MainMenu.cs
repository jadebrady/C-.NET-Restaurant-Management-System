namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class MainMenu
{
    public User Client;
    public User Deliverer;
    public User Customer;
    /// <summary>
    /// Constructor to initialize Customer,
    /// Deliverer and Client fields with default empty values.
    /// </summary>
    public MainMenu()
    {
        Customer = new Customer("", 0, "", "", "", "");
        Deliverer = new Deliverer("", 0, "", "", "", "");
        Client = new Client("", 0, "", "", "", "",
            "", "");
    }
    /// <summary>
    /// Method to loop the program until it is exited.
    /// </summary>
    public void Run()
    {
        DisplayHeader();
        bool keepGoing = true;

        while (keepGoing)
        {
            keepGoing = DisplayMainMenu();
        }
    }
    /// <summary>
    /// Displays the main heading
    /// </summary>
    private void DisplayHeader()
    {
        HelperMethods.DisplayMessage("Welcome to Arriba Eats!");
    }
    /// <summary>
    /// Displays the Main Menu
    /// </summary>
    /// <returns>A boolean value, returning True unless exiting the program.</returns>
    private bool DisplayMainMenu()
    {
        
        //Main menu strings to display to the user.
        const string MAIN_STR = "Please make a choice from the menu below:";
        const string LOGIN_STR = "Login as a registered user";
        const string REGISTER_STR = "Register as a new user";
        const string EXIT_STR = "Exit";
        
        //Options as integers for switch statement clarity.
        const int LOGIN_INT = 0, REGISTER_INT = 1, EXIT = 2;
        
        int option = GetMethods.GetOption(MAIN_STR, LOGIN_STR, REGISTER_STR, EXIT_STR);
        
        Registration register = new Registration();
        Login login = new Login();
        
        switch (option)
        {
            case LOGIN_INT:
                login.DisplayLoginMenu();
                break;
            case REGISTER_INT:
                register.DisplayRegisterMenu();
                break;
            case EXIT:
                HelperMethods.DisplayMessage("Thank you for using Arriba Eats!");
                Environment.Exit(0);
                return false;
            default:
                HelperMethods.DisplayError("Invalid option");
                break;
        }
        return true;
    }
}