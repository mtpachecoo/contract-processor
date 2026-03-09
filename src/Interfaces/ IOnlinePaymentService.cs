public interface IOnlinePaymentService
{
    public double PaymentFee(double amount);
    public double Interest(double value, int month);
    
    

}