using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Order
{
	/// <summary>
	/// 예약주문 매매구분
	/// </summary>
	public enum KiwoomOrderReservationTransactionType
	{
		/// <summary>
		/// 지정가 (기간예약주문은 지정가만 가능)
		/// </summary>
		[EnumMember(Value = "00")]
		Limit,
		/// <summary>
		/// 시장가 (단가정정 불가)
		/// </summary>
		[EnumMember(Value = "03")]
		Market,
		/// <summary>
		/// 조건부지정가
		/// </summary>
		[EnumMember(Value = "05")]
		ConditionalLimit
	}
}
