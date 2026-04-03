namespace simple_calculator.Models
{
    public class EmiModel
    {
        public double Principal { get; set; }
        public double Rate { get; set; }   
        public int Time { get; set; }      
        public double EMI { get; set; }
        public double TotalPayment { get; set; }
        public double TotalInterest { get; set; }
    }
}
