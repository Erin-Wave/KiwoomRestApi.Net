namespace KiwoomRestApi.Net.Enums.DomesticStock.StockInfo
{
	/// <summary>
	/// 거래대금조건
	/// </summary>
	public enum KiwoomStockInfoTransactionAmountCondition
	{
		/// <summary>
		/// 전체조회
		/// </summary>
		All = 0,
		/// <summary>
		/// 3천만원이상
		/// </summary>
		Over30M = 3,
		/// <summary>
		/// 5천만원이상
		/// </summary>
		Over50M = 5,
		/// <summary>
		/// 1억원이상
		/// </summary>
		Over100M = 10,
		/// <summary>
		/// 3억원이상
		/// </summary>
		Over300M = 30,
		/// <summary>
		/// 5억원이상
		/// </summary>
		Over500M = 50,
		/// <summary>
		/// 10억원이상
		/// </summary>
		Over1B = 100,
		/// <summary>
		/// 30억원이상
		/// </summary>
		Over3B = 300,
		/// <summary>
		/// 50억원이상
		/// </summary>
		Over5B = 500,
		/// <summary>
		/// 100억원이상
		/// </summary>
		Over10B = 1000,
		/// <summary>
		/// 300억원이상
		/// </summary>
		Over30B = 3000,
		/// <summary>
		/// 500억원이상
		/// </summary>
		Over50B = 5000
	}
}
