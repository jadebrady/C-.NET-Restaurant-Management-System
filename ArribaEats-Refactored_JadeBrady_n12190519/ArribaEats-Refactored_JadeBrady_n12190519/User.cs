namespace ArribaEats_Refactored_JadeBrady_n12190519;

public abstract class User
{
    
    /// <summary>
    /// Fields for the User class.
    /// </summary>
    
    private string _name;
    private int _age;
    private string _email;
    private string _mobile;
    private string _password;
    
    public string Name => _name;
    public int Age => _age;
    public string Email => _email;
    public string Mobile => _mobile;
    public string Password => _password;
    
    public void SetName(string name) => _name = name;
    public void SetAge(int age) => _age = age;
    public void SetEmail(string email) => _email = email;
    public void SetMobile(string mobile) => _mobile = mobile;
    public void SetPassword(string password) => _password = password;
    public Enums.UserType Type { get; set; }
    
    //List to store all users.
    public static List<User> UsersList = new List<User>();

    /// <summary>
    /// A constructor for the User Details
    /// </summary>
    /// <param name="name">Name of the User</param>
    /// <param name="age">Age of the User</param>
    /// <param name="email">Email of the User</param>
    /// <param name="mobile">Mobile number of the User</param>
    /// <param name="password">Password of the User</param>
    
    public User(string name, int age, string email, string mobile, string password){

        _name = name;
        _age = age;
        _email = email;
        _mobile = mobile;
        _password = password;
    }
    
    //Abstract Register method for the child classes to override.
    public abstract bool Register();
    
}