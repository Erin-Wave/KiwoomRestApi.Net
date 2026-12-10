using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Fractional
{
	/// <summary>
	/// 매도수구분 (소수점)
	/// </summary>
	public enum KiwoomFractionalSellBuyType
	{
		/// <summary>
		/// 전체
		/// </summary>
		[EnumMember(Value = "%")]
		All,
		/// <summary>
		/// 매도
		/// </summary>
		[EnumMember(Value = "1")]
		Sell,
		/// <summary>
		/// 매수
		/// </summary>
		[EnumMember(Value = "2")]
		Buy
	}
}
