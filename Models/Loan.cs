using System.ComponentModel.DataAnnotations;

namespace MortgageCalculator.Models
{
	public class Loan
	{
		[Required]
		[Range(1, int.MaxValue, ErrorMessage = "Purchase Amount must be a least 1$")]
		public double PurchaseAmount { get; set; }

		[Range(0.0,100, ErrorMessage = "Interest rate must be between 0 and 100")]
		public double Rate { get; set; }

		[Range(1,100, ErrorMessage = "Term must be between 1 and 100 years.")]
		public int Term { get; set; }

		public double Payment { get; set; }

		public double TotalInterest { get; set; }
		public double TotalCost { get; set; }
		public List<LoanPayment> Payments { get; set; } = new();
	}
}
