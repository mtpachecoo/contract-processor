using System.Collections.Generic;

public class PaypalService : IOnlinePaymentService
{
     public double PaymentFee(double amount)
    {
        return amount + amount / 100 * 2;
    }

    public double Interest(double amount, int month)
    {
        return amount + amount / 100 * month;
    }
    
        
        
    
}