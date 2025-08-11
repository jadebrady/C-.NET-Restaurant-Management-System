namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Customer : User
{
    /// <summary>
    /// Fields for the customer.
    /// </summary>
    public int X { get; set; }
    public int Y { get; set; }
    public Client? SelectedRestaurant {get; set;}
    public string Location => $"{X},{Y}";

    public void SetLocationXy(int x, int y)
    {
        X = x;
        Y = y;
    }
    /// <summary>
    /// Lists specific to the customer.
    /// A list of all customers.
    /// A list of all a customers previous orders.
    /// </summary>
    public static List<Customer> CustomerList = new List<Customer>();
    public List<Ordering> PreviousOrders = new List<Ordering>();
    
    /// <summary>
    /// Calculates all the customers previous orders cost added together.
    /// </summary>
    public double TotalSpent => PreviousOrders?.Sum(order => order.TotalPrice) ?? 0;

    /// <summary>
    /// Constructor for the customer.
    /// </summary>
    /// <param name="name">Name of the Customer</param>
    /// <param name="age">Age of the Customer</param>
    /// <param name="email">Email of the Customer</param>
    /// <param name="mobile">Phone number of the Customer</param>
    /// <param name="password">Password of the Customer</param>
    /// <param name="locationXy">Location X & Y of the Customer</param>
    public Customer(string name, int age, string email, string mobile, string password, string locationXy) : base(name, age, email, mobile, password)
    {
        //Location is set in Registration.
    }
    
    /// <summary>
    /// Method for registering as a customer type user.
    /// </summary>
    /// <returns>Message to the user letting them know it was successful.</returns>
    public override bool Register()
    {
        Registration.RegisterPersonalInfo(this);
        Registration.RegisterLocationCustomer(this);
        HelperMethods.DisplayMessage($"You have been successfully registered as a customer, {Name}!");
        return true;
    }
}