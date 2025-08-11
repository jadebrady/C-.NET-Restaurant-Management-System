namespace ArribaEats_Refactored_JadeBrady_n12190519;

public class Enums
{
    //Class to hold the enums to keep track of statuses and user types.
    public enum DeliveryStatuses
    {
        Unassigned,
        Accepted,
        AtRestaurant,
        WithDeliverer,
        Delivered
    }

    public enum OrderStatus
    {
        Ordered,
        Cooking,
        Cooked,
        BeingDelivered,
        Delivered,
        Rated
    }
    
    public enum UserType
    {
        Customer,
        Deliverer,
        Client
    }
}