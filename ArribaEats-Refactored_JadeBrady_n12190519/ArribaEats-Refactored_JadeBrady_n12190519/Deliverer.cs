namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Deliverer : User
{
    /// <summary>
    /// Fields for the Deliverer.
    /// </summary>
    private string _licencePlate;
    
    public string LicencePlate => _licencePlate;
    public void SetLicencePlate(string licencePlate) => _licencePlate = licencePlate;
    
    /// <summary>
    /// Hold a list of all deliverers.
    /// </summary>
    public static List<Deliverer> DelivererList = new List<Deliverer>();

    /// <summary>
    /// Constructor for the Deliverer.
    /// </summary>
    /// <param name="name">Name of the Deliverer</param>
    /// <param name="age">Age of the Deliverer</param>
    /// <param name="email">Email of the Deliverer</param>
    /// <param name="mobile">Phone number of the Deliverer</param>
    /// <param name="password">Password of the Deliverer</param>
    /// <param name="licencePlate">Licence plate of the Deliverer</param>
    public Deliverer(string name, int age, string email, string mobile, string password, string licencePlate) : base(name, age, email, mobile, password)
    {
        _licencePlate = licencePlate;
    }
    /// <summary>
    /// Method for registering as a Deliverer type user.
    /// </summary>
    /// <returns>Message to the user letting them know it was successful.</returns>
    public override bool Register()
    {
        Registration.RegisterPersonalInfo(this);
        Registration.RegisterVehicle(this);
        HelperMethods.DisplayMessage($"You have been successfully registered as a deliverer, {Name}!");
        return true;
    }
}