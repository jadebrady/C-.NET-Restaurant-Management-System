namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Logout
{
    /// <summary>
    /// Logs the current user out and clears the logged-in user.
    /// </summary>
    public static void LogoutUser()
    {
        Login.LoggedInUser = null;
        HelperMethods.DisplayMessage("You are now logged out.");
    }
}