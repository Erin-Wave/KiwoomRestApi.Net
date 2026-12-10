using System.Runtime.Serialization;

namespace KiwoomRestApi.Net.Enums.DomesticStock.Fractional
{
	/// <summary>
	/// 온주전환 상태구분 (소수점)
	/// </summary>
	public enum KiwoomFractionalConversionStatus
	{
		/// <summary>
		/// 전체
		/// </summary>
		[EnumMember(Value = "%")]
		All,
		/// <summary>
		/// 전환대기
		/// </summary>
		[EnumMember(Value = "0")]
		Waiting,
		/// <summary>
		/// 전환완료
		/// </summary>
		[EnumMember(Value = "1")]
		Completed,
		/// <summary>
		/// 취소
		/// </summary>
		[EnumMember(Value = "2")]
		Canceled
	}
}
