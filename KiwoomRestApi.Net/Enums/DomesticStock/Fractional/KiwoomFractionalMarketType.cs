using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Fractional
{
	/// <summary>
	/// 시장구분 (소수점)
	/// </summary>
	public enum KiwoomFractionalMarketType
	{
		/// <summary>
		/// 전체
		/// </summary>
		[EnumMember(Value = "%")]
		All,
		/// <summary>
		/// 코스피(장내)
		/// </summary>
		[EnumMember(Value = "1")]
		Kospi,
		/// <summary>
		/// 코스닥
		/// </summary>
		[EnumMember(Value = "0")]
		Kosdaq
	}
}
