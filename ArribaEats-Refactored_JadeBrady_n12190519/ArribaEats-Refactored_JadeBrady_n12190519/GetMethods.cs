namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class GetMethods
{

    /// <summary>
    /// reads the string that was inputted by the user
    /// </summary>
    /// <returns>string of the user input</returns>
    public static string GetString()
    {
        string? input = Console.ReadLine();
        return input ?? "";
    }
    /// <summary>
    /// reads a string from console and
    /// converts to int and return the int value
    /// </summary>
    /// <returns>int of the user input</returns>
    public static int GetInt()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int i))
            {
                return i;            
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
    }
    /// <summary>
    /// Print the message, reads in string from console
    /// covert to int and return converted value
    /// </summary>
    /// <param name="msg">message to console</param>
    /// <returns>int of user input</returns>
    public static int GetInt(string msg)
    {
        while (true)
        {
            Console.WriteLine($"{msg}");
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int i))
            {
                return i;            
            }
            else
            {
                Console.WriteLine("Invalid input.");
            }
        }
        
    }
    /// <summary>
    /// Display list of options to the user in a numbered menu.
    /// </summary>
    /// <param name="title">Title for the options.</param>
    /// <param name="options">List of options.</param>
    /// <returns>Index of the selected option</returns>
    public static int GetOption(string title, params object[] options)
    {
        if (options.Length <= 0)
        {
            return -1;
        }
        
        Console.WriteLine(title);
        int digitsNeeded = (int)(Math.Floor(Math.Log10(options.Length)));
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{(i + 1).ToString().PadLeft(digitsNeeded)}: {options[i]}");
        }

        int option = GetInt($"Please enter a choice between 1 and {options.Length}:");
        return option -1;
    }
    /// <summary>
    /// Display list of options to the user in a numbered menu.
    /// </summary>
    /// <param name="options">List of options.</param>
    /// <returns>Index of the selected option</returns>
    public static int GetOptionNoTitle(params object[] options)
    {
        if (options.Length <= 0)
        {
            return -1;
        }
        
        int digitsNeeded = (int)(Math.Floor(Math.Log10(options.Length)));
        for (int i = 0; i < options.Length; i++)
        {
            Console.WriteLine($"{(i + 1).ToString().PadLeft(digitsNeeded)}: {options[i]}");
        }

        int option = GetInt($"Please enter a choice between 1 and {options.Length}:");
        return option -1;
    }
    /// <summary>
    /// Get the name inputted by user, with validations.
    /// </summary>
    /// <returns>string Name.</returns>
    public static string GetName()
    {
        string name;
        do
        {
            HelperMethods.DisplayMessage("Please enter your name: ");
            name = GetString();

            if (string.IsNullOrWhiteSpace(name) || name.Length < 1 || name.Any(c => !char.IsLetter(c) && c != ' ' && c != '-' && c != '\''))
            {
                HelperMethods.DisplayError("Invalid name.");
            }
        } while (string.IsNullOrWhiteSpace(name) || name.Length < 1 || name.Any(c => !char.IsLetter(c) && c!= ' ' && c != '-' && c != '\''));
        
        return name;
    }
    /// <summary>
    /// Get age inputted by user, with validations.
    /// </summary>
    /// <returns>int Age.</returns>
    public static int GetAge()
    {
        int age;
        string? input;
        do
        {
            HelperMethods.DisplayMessage("Please enter your age (18-100): ");
            input = Console.ReadLine();

            if (!int.TryParse(input, out age))
            {
                HelperMethods.DisplayError("Invalid age.");
                continue;
            }

            if (age < 18 || age > 100)
            {
                HelperMethods.DisplayError("Invalid age.");
            }

        } while (!int.TryParse(input, out age) || age < 18 || age > 100);

        return age;
    }
    /// <summary>
    /// Gets email inputted from user, with validations.
    /// </summary>
    /// <returns>string Email.</returns>
    public static string GetEmail()
    {
        string email;
        do
        {
            HelperMethods.DisplayMessage("Please enter your email address: ");
            email = GetString();
            if (User.UsersList.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                HelperMethods.DisplayError("This email address is already in use.");
                email = "";
            } else if (!email.Contains('@') || email.StartsWith('@') || email.EndsWith('@'))
            {
                HelperMethods.DisplayError("Invalid email address.");
            }
            
        } while (!email.Contains('@')|| email.StartsWith('@') || email.EndsWith('@'));
        return email;
    }
    /// <summary>
    /// Gets mobile number inputted by user, with validations.
    /// </summary>
    /// <returns>string mobile number.</returns>
    public static string GetMobile()
    {
        string mobile;
        do
        {
            HelperMethods.DisplayMessage("Please enter your mobile phone number: ");
            mobile = GetString();
            
            if (mobile.Length != 10 || !mobile.StartsWith("0") || !mobile.All(char.IsDigit))
            {
                HelperMethods.DisplayError("Invalid phone number.");
            }
        } while (mobile.Length != 10 || !mobile.StartsWith("0") || !mobile.All(char.IsDigit));
        return mobile;
    }
    /// <summary>
    /// Gets password inputted by user, with validations.
    /// </summary>
    /// <returns>string Password.</returns>
    public static string GetPassword()
    {
        string password;
        string confirmPassword;
        do
        {
            do
            {
                HelperMethods.DisplayMessage("Your password must:\n- be at least 8 characters long" +
                                             "\n- contain a number\n- contain a lowercase letter" +
                                             "\n- contain an uppercase letter");
                HelperMethods.DisplayMessage("Please enter a password: ");
                password = GetString();
                
                if (password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit))
                {
                    HelperMethods.DisplayError("Invalid password.");
                }
            }while(password.Length < 8 || !password.Any(char.IsUpper) || !password.Any(char.IsLower) || !password.Any(char.IsDigit));
            
            HelperMethods.DisplayMessage("Please confirm your password: ");
            confirmPassword = GetString();
            if (confirmPassword != password)
            {
                HelperMethods.DisplayError("Passwords do not match.");
            }
        } while (confirmPassword != password);
        return password;
    }
    /// <summary>
    /// Gets x, y location from user, with validation.
    /// </summary>
    /// <returns>int x, int y</returns>
    public static (int x, int y) GetClientLocation()
    {
        string locationXy;
        int x, y;
        
        while (true)
        {
            HelperMethods.DisplayMessage("Please enter your location (in the form of X,Y): ");
            locationXy = GetString();

            if (HelperMethods.ValidLocation(locationXy, out x, out y))
            {
                break;
            }
            HelperMethods.DisplayError("Invalid location.");
        }
        return (x, y);
    }
    /// <summary>
    /// Gets x, y location from user, with validation.
    /// </summary>
    /// <returns>int x, int y</returns>
    public static (int x, int y) GetCustomerLocation()
    {
        string locationXy;
        int x, y;

        while (true)
        {
            HelperMethods.DisplayMessage("Please enter your location (in the form of X,Y): ");
            locationXy = GetString();

            if (HelperMethods.ValidLocation(locationXy, out x, out y))
            {
                break;
            }

            HelperMethods.DisplayError("Invalid location.");
        }
        return (x, y);
    }
    /// <summary>
    /// Gets licence plate from user, with validation.
    /// </summary>
    /// <returns>string Licence plate.</returns>
    public static string GetLicencePlate()
    {
        string licencePlate;
        do
        {
            HelperMethods.DisplayMessage("Please enter your licence plate: ");
            licencePlate = GetString();

            if (licencePlate.Length < 1 || licencePlate.Length > 8 ||
                !licencePlate.All(c => char.IsUpper(c) || char.IsDigit(c) || c == ' '))
            {
                HelperMethods.DisplayError("Invalid licence plate.");
            }

        } while (licencePlate.Length < 1 || licencePlate.Length > 8 ||
                 !licencePlate.All(c => char.IsUpper(c) || char.IsDigit(c) || c == ' '));

        return licencePlate;
    }
    /// <summary>
    /// Gets Restaurant Name from user, with validation.
    /// </summary>
    /// <returns>string Restaurant name.</returns>
    public static string GetRestaurantName()
    {
        string restaurantName;
        do
        {
            HelperMethods.DisplayMessage("Please enter your restaurant's name: ");
            restaurantName = GetString();
            if (string.IsNullOrWhiteSpace(restaurantName) || restaurantName.Length < 1)
            {
                HelperMethods.DisplayError("Invalid restaurant name.");
            }
            
        } while (string.IsNullOrWhiteSpace(restaurantName) || restaurantName.Length < 1);
        return restaurantName;
    }
    /// <summary>
    /// Gets Restaurant Style from user, with validation.
    /// </summary>
    /// <returns>string Restaurant style.</returns>
    public static string GetRestaurantStyle()
    {
        string restaurantStyle;
        string style;
        do
        {
            style = Registration.DisplayStyleMenu();
            restaurantStyle = style;
        } while (string.IsNullOrEmpty(restaurantStyle));
        return restaurantStyle;
    }

    

    
    

}
