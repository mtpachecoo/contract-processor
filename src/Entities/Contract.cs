public class Contract
{
    public int Number { get; set; }
    public DateTime Date { get; set; }
    public double TotalValue { get; set; }

    public List<Installment> installments = new List<Installment>();

    public Contract(int number, DateTime date, double totalValue)
    {
        Number = number;
        Date = date;
        TotalValue = totalValue;
    }

    public override string ToString()
    {
        return "Contract Number: " + Number + ", Date: " + Date.ToString("dd/MM/yyyy") + ", Total Value: " + TotalValue.ToString("F2");
    }
}