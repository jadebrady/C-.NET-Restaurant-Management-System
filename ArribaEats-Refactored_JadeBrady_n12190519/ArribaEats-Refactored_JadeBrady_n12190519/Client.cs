namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Client : User
{
    /// <summary>
    /// Fields for the client
    /// </summary>
    private string _restaurantName;

    private string _restaurantStyle;
    public int X { get; set; }
    public int Y { get; set; }
    
    public string RestaurantName => _restaurantName;
    public string RestaurantStyle => _restaurantStyle;
    public string Location => $"{X},{Y}";

    public void SetRestaurantName(string restName) => _restaurantName = restName;
    public void SetRestaurantStyle(string style) => _restaurantStyle = style;
    
    public void SetLocationXy(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static List<Client> ClientList = new List<Client>();
    public List<Reviews> Reviews { get; set; } = new List<Reviews>();
    public double AverageRating => Reviews.Any() ? Reviews.Average(r => r.Rating) : 0.0;
    
    public List<OrderedFood> MenuItems { get; set; } = new List<OrderedFood>();
    public List<Ordering> Orders { get; set; } = new List<Ordering>();


    /// <summary>
    /// Constructor for the Client
    /// </summary>
    /// <param name="name">Name of the Client</param>
    /// <param name="age">Age of the Client</param>
    /// <param name="email">Email of the Client</param>
    /// <param name="mobile">Phone number of the Client</param>
    /// <param name="password">Password of the Client</param>
    /// <param name="restaurantName">Name of the Restaurant</param>
    /// <param name="restaurantStyle">Style of the Restaurant</param>
    /// <param name="locationXy">Location X & Y of the Restaurant</param>

    public Client(string name, int age, string email, string mobile, string password, string restaurantName, string restaurantStyle, string locationXy) : base(name, age, email, mobile, password)
    {
        _restaurantName = restaurantName;
        _restaurantStyle = restaurantStyle;
    }
    
    public override bool Register()
    {
        Registration.RegisterPersonalInfo(this);
        Registration.RegisterRestaurant(this);
        Registration.RegisterLocationClient(this);
        HelperMethods.DisplayMessage($"You have been successfully registered as a client, {Name}!");
        return true;
    }

}