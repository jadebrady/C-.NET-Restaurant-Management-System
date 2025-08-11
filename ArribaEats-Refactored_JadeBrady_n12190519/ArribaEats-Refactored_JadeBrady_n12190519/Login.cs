namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Login
{
    public static User? LoggedInUser { get; set; }
    
    /// <summary>
    /// Takes in the user's email and password and logs them in.
    /// Depending on what type of user they are, they will be sent to
    /// either the client, customer or deliverer user menu to continue.
    /// </summary>
    /// <returns>A boolean value, either to the logged-in user menu or,
    /// back to the main menu if invalid login.</returns>
    public bool DisplayLoginMenu()
    {
        HelperMethods.DisplayMessage("Email: ");
        string? email = Console.ReadLine();

        User? foundUser = User.UsersList.Find(user => user.Email == email);
        
        HelperMethods.DisplayMessage("Password: ");
        string? password = Console.ReadLine();

        if (foundUser == null || foundUser.Password != password)
        {
            HelperMethods.DisplayError("Invalid email or password.");
            return false;
        }
        
        HelperMethods.DisplayMessage($"Welcome back, {foundUser.Name}!");
        LoggedInUser = foundUser;
        
        switch (foundUser.Type)
        {
            case Enums.UserType.Customer:
                return LoggedInUserMenus.DisplayCustomerMenu();
            case Enums.UserType.Deliverer:
                return LoggedInUserMenus.DisplayDelivererMenu();
            case Enums.UserType.Client:
                return LoggedInUserMenus.DisplayClientMenu();
            default:
                HelperMethods.DisplayError("An error has occured.");
                break;
        }
        return true;
    }
}