public class ContractService
{
    private IOnlinePaymentService _onlinePaymentService;   
    public ContractService(IOnlinePaymentService onlinePaymentService)
    {
        _onlinePaymentService = onlinePaymentService;
    }
    public void ProcessContract(Contract contract, int month)
    {
        double installment = contract.TotalValue / month;
        for(int i = 1; i <= month; i++)
        {
           double value = _onlinePaymentService.Interest(installment, i);
           value = _onlinePaymentService.PaymentFee(value);
           DateTime date = contract.Date.AddMonths(i);
           contract.AddInstallment(new Installment(date, value));
        }
        
    }
    
}