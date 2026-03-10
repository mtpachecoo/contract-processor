public class Contract
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public double TotalValue { get; set; }

    public IReadOnlyCollection<Installment> Installments => _installments.AsReadOnly();
    private List<Installment> _installments = new List<Installment>();

    public Contract(int number, DateTime date, double totalValue)
    {
        Number = number;
        Date = date;
        TotalValue = totalValue;
    }

    public void AddInstallment(Installment installment)
    {
        if (installment == null)
        {
            throw new ArgumentNullException(nameof(installment));
        }
        _installments.Add(installment);
    }

    public override string ToString()
    {
        return "Contract Number: " + Number + ", Date: " + Date.ToString("dd/MM/yyyy") + ", Total Value: " + TotalValue.ToString("F2");
    }
}