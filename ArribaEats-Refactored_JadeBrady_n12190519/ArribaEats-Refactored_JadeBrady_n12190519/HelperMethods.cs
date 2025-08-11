namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class HelperMethods
{
    /// <summary>
    /// Display a message to console.
    /// </summary>
    /// <param name="msg"></param>
    public static void DisplayMessage(string msg)
    {
        Console.WriteLine(msg);
    }
   
    /// <summary>
    /// Displays error message to te console
    /// </summary>
    /// <param name="msg">error message being displayed</param>
    public static void DisplayError(string msg)
    {
        Console.WriteLine(msg);
    }
    
    /// <summary>
    /// Validates the Location inputted by user is x, y and if it is valid. extracts the x and y value.
    /// </summary>
    /// <returns>Boolean.</returns>
    public static bool ValidLocation(string input, out int x, out int y)
    {
        x = y = 0;
        var parts = input.Split(',');

        if (parts.Length != 2)
        {
            return false;
        }
        return int.TryParse(parts[0].Trim(), out x) && int.TryParse(parts[1].Trim(), out y);
    }
    /// <summary>
    /// Calculate distance using 2 sets of x and y.
    /// </summary>
    /// <param name="x1">Location X</param>
    /// <param name="y1">Location Y</param>
    /// <param name="x2">Location X of someone else</param>
    /// <param name="y2">Location Y of someone else</param>
    /// <returns>Distance from x1,y1 to x2,y2</returns>
    public static int CalculateDistance(int x1, int y1, int x2, int y2)
    {
        int dx = x1 - x2;
        int dy = y1 - y2;
        return Math.Abs(dx) + Math.Abs(dy);
    }
    /// <summary>
    /// Checks if a deliverer has already been assigned an order.
    /// </summary>
    /// <param name="deliverer">User deliverer.</param>
    /// <returns>Boolean depending on if a deliverer has an order or not.</returns>
    public static bool DelivererHasAssignedOrder(Deliverer deliverer)
    {
        return Client.ClientList
            .SelectMany(Client => Client.Orders)
            .Any(Ordering => Ordering.AssignedDeliverer == deliverer && Ordering.DeliveryStatus == Enums.DeliveryStatuses.Accepted);
    }
    
    /// <summary>
    /// Generates an order ID and adds one each time it runs.
    /// </summary>
    private static int _lastOrderId = 1;
    public static int GenerateOrderId()
    {
        return _lastOrderId++;
    }
}