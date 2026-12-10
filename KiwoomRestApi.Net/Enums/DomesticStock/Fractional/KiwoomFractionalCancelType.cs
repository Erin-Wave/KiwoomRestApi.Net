using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Fractional
{
	/// <summary>
	/// 주문취소여부 (소수점)
	/// </summary>
	public enum KiwoomFractionalCancelType
	{
		/// <summary>
		/// 전체
		/// </summary>
		[EnumMember(Value = "%")]
		All,
		/// <summary>
		/// 취소
		/// </summary>
		[EnumMember(Value = "Y")]
		Canceled,
		/// <summary>
		/// 미취소
		/// </summary>
		[EnumMember(Value = "N")]
		NotCanceled
	}
}
