namespace KiwoomRestApi.Net.Enums.DomesticStock.RankingInfo
{
	/// <summary>
	/// KRX/NXT 괴리 정렬구분
	/// </summary>
	public enum KiwoomRankingInfoDisparitySortType
	{
		/// <summary>
		/// 괴리율
		/// </summary>
		Rate = 1,
		/// <summary>
		/// 괴리폭
		/// </summary>
		Gap = 2
	}

	/// <summary>
	/// 상위/하위 정렬구분
	/// </summary>
	public enum KiwoomRankingInfoTopBottomType
	{
		/// <summary>
		/// 상위
		/// </summary>
		Top = 1,
		/// <summary>
		/// 하위
		/// </summary>
		Bottom = 2
	}
}
