namespace KiwoomRestApi.Net.Enums.DomesticStock.Order
{
	/// <summary>
	/// 예약주문구분
	/// </summary>
	public enum KiwoomOrderReservationType
	{
		/// <summary>
		/// 일반
		/// </summary>
		Normal = 1,
		/// <summary>
		/// 기간예약(잔량)
		/// </summary>
		PeriodRemaining = 2,
		/// <summary>
		/// 기간예약(지정수량)
		/// </summary>
		PeriodFixedQuantity = 3
	}

	/// <summary>
	/// 예약주문구분 (조회용)
	/// </summary>
	public enum KiwoomOrderReservationQueryType
	{
		/// <summary>
		/// 전체
		/// </summary>
		All = 0,
		/// <summary>
		/// 일반
		/// </summary>
		Normal = 1,
		/// <summary>
		/// 기간예약(잔량)
		/// </summary>
		PeriodRemaining = 2,
		/// <summary>
		/// 기간예약(지정수량)
		/// </summary>
		PeriodFixedQuantity = 3
	}

	/// <summary>
	/// 예약주문 조회 기준일구분
	/// </summary>
	public enum KiwoomOrderReservationDateType
	{
		/// <summary>
		/// 주문전송일
		/// </summary>
		OrderSendDate = 0,
		/// <summary>
		/// 예약등록일
		/// </summary>
		RegisterDate = 1
	}
}
