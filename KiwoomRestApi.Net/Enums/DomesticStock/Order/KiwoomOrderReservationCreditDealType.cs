using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Order
{
	/// <summary>
	/// 신용/대출 예약주문 신용구분
	/// </summary>
	/// <remarks>
	/// 자기융자매수·대주상환은 매수(kt03315), 자기융자상환·대출매도상환은 매도(kt03316)로 주문됩니다.
	/// </remarks>
	public enum KiwoomOrderReservationCreditDealType
	{
		/// <summary>
		/// 자기융자매수 (매수)
		/// </summary>
		[EnumMember(Value = "03")]
		SelfLoanBuy,
		/// <summary>
		/// 대주상환 (매수)
		/// </summary>
		[EnumMember(Value = "77")]
		StockLoanRepay,
		/// <summary>
		/// 자기융자상환 (매도)
		/// </summary>
		[EnumMember(Value = "33")]
		SelfLoanRepay,
		/// <summary>
		/// 대출매도상환 (매도)
		/// </summary>
		[EnumMember(Value = "88")]
		LoanSellRepay
	}
}
