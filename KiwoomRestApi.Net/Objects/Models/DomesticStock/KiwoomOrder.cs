using KiwoomRestApi.Net.Converters;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;

namespace KiwoomRestApi.Net.Objects.Models.DomesticStock
{
	public record KiwoomOrderPlaceOrder
	{
		/// <summary>
		/// 주문번호
		/// </summary>
		[JsonProperty("ord_no")]
		public string? OrderId;
		/// <summary>
		/// 국내거래소구분
		/// </summary>
		[JsonProperty("dmst_stex_tp")]
		public string? DomesticExchangeType;
	}

	public record KiwoomOrderModifyOrder
	{
		/// <summary>
		/// 주문번호
		/// </summary>
		[JsonProperty("ord_no")]
		public string? OrderId;
		/// <summary>
		/// 모주문번호
		/// </summary>
		[JsonProperty("base_orig_ord_no")]
		public string? OriginalOrderId;
		/// <summary>
		/// 정정수량
		/// </summary>
		[JsonProperty("mdfy_qty")]
		public decimal? ModifyQuantity;
		/// <summary>
		/// 국내거래소구분
		/// </summary>
		[JsonProperty("dmst_stex_tp")]
		public string? DomesticExchangeType;
	}

	public record KiwoomOrderCancelOrder
	{
		/// <summary>
		/// 주문번호
		/// </summary>
		[JsonProperty("ord_no")]
		public string? OrderId;
		/// <summary>
		/// 모주문번호
		/// </summary>
		[JsonProperty("base_orig_ord_no")]
		public string? OriginalOrderId;
		/// <summary>
		/// 취소수량
		/// </summary>
		[JsonProperty("cncl_qty")]
		public decimal? CancelQuantity;
	}

	public record KiwoomOrderGoldSpotPlaceOrder
	{
        /// <summary>
        /// 주문번호
        /// </summary>
        [JsonProperty("ord_no")]
        public string? OrderId;
    }

    public record KiwoomOrderGoldSpotModifyOrder
    {
        /// <summary>
        /// 주문번호
        /// </summary>
        [JsonProperty("ord_no")]
        public string? OrderId;
        /// <summary>
        /// 모주문번호
        /// </summary>
        [JsonProperty("base_orig_ord_no")]
        public string? OriginalOrderId;
        /// <summary>
        /// 정정수량
        /// </summary>
        [JsonProperty("mdfy_qty")]
        public decimal? ModifyQuantity;
    }

    public record KiwoomOrderGoldSpotCancelOrder
    {
        /// <summary>
        /// 주문번호
        /// </summary>
        [JsonProperty("ord_no")]
        public string? OrderId;
        /// <summary>
        /// 모주문번호
        /// </summary>
        [JsonProperty("base_orig_ord_no")]
        public string? OriginalOrderId;
        /// <summary>
        /// 취소수량
        /// </summary>
        [JsonProperty("cncl_qty")]
        public decimal? CancelQuantity;
    }

	public record KiwoomOrderReservationOrder
	{
		/// <summary>
		/// 예약일자 (예약주문 취소·정정 시 등록일자로 사용)
		/// </summary>
		[JsonProperty("rgst_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? RegisterDate;
		/// <summary>
		/// 예약번호 (예약주문 취소·정정 시 등록일련번호로 사용)
		/// </summary>
		[JsonProperty("rgst_seq")]
		public string? RegisterSequence;
	}

	public record KiwoomOrderCancelReservationOrder
	{
	}

	public record KiwoomOrderGetDailyReservedOrders
	{
		/// <summary>
		/// 일자별 예약 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomOrderGetDailyReservedOrderItem>? Items;
	}
	public record KiwoomOrderGetDailyReservedOrderItem
	{
		/// <summary>
		/// 예약등록일자
		/// </summary>
		[JsonProperty("rsrv_rgst_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? ReservationRegisterDate;
		/// <summary>
		/// 주문일자
		/// </summary>
		[JsonProperty("ord_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderDate;
		/// <summary>
		/// 종목코드
		/// </summary>
		[JsonProperty("stk_cd")]
		public string? StockCode;
		/// <summary>
		/// 예약번호
		/// </summary>
		[JsonProperty("rgst_seq")]
		public string? RegisterSequence;
		/// <summary>
		/// 예약구분 (1:일반, 2:기간예약(잔량), 3:기간예약(지정수량))
		/// </summary>
		[JsonProperty("rsrv_ord_tp")]
		public string? ReservationType;
		/// <summary>
		/// 종목명
		/// </summary>
		[JsonProperty("stk_nm")]
		public string? StockName;
		/// <summary>
		/// 주문번호
		/// </summary>
		[JsonProperty("ord_no")]
		public string? OrderId;
		/// <summary>
		/// 매도수구분
		/// </summary>
		[JsonProperty("slby_tp")]
		public string? SellBuyType;
		/// <summary>
		/// 매매구분
		/// </summary>
		[JsonProperty("trde_tp")]
		public string? TransactionType;
		/// <summary>
		/// 최초주문수량
		/// </summary>
		[JsonProperty("orig_ord_qty")]
		public decimal? OriginalOrderQuantity;
		/// <summary>
		/// 누적체결량
		/// </summary>
		[JsonProperty("accm_cntr_qty")]
		public decimal? AccumulatedTradeQuantity;
		/// <summary>
		/// 주문수량
		/// </summary>
		[JsonProperty("ord_qty")]
		public decimal? OrderQuantity;
		/// <summary>
		/// 주문단가
		/// </summary>
		[JsonProperty("ord_uv")]
		public decimal? OrderPrice;
		/// <summary>
		/// 주문시작일
		/// </summary>
		[JsonProperty("strt_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? StartDate;
		/// <summary>
		/// 주문종료일
		/// </summary>
		[JsonProperty("end_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? EndDate;
		/// <summary>
		/// 자동해지여부 (Y/N)
		/// </summary>
		[JsonProperty("auto_abnd_yn")]
		public string? AutoCancelYn;
		/// <summary>
		/// 자동해지일자
		/// </summary>
		[JsonProperty("auto_abnd_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? AutoCancelDate;
		/// <summary>
		/// 처리내용
		/// </summary>
		[JsonProperty("proc_cntn")]
		public string? ProcessMessage;
		/// <summary>
		/// 신용구분
		/// </summary>
		[JsonProperty("crd_deal_tp")]
		public string? CreditDealType;
		/// <summary>
		/// 대출일자
		/// </summary>
		[JsonProperty("crd_loan_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? LoanDate;
		/// <summary>
		/// 주문입력일자
		/// </summary>
		[JsonProperty("inpt_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? InputDate;
		/// <summary>
		/// 주문입력시간
		/// </summary>
		[JsonProperty("inpt_time")]
		[JsonConverter(typeof(KiwoomTimeSpanConverter))]
		public TimeSpan? InputTime;
		/// <summary>
		/// 매매구분명
		/// </summary>
		[JsonProperty("trde_tp_nm")]
		public string? TransactionTypeName;
		/// <summary>
		/// 예약주문구분명
		/// </summary>
		[JsonProperty("rsrv_ord_tp_nm")]
		public string? ReservationTypeName;
		/// <summary>
		/// 매도수구분명
		/// </summary>
		[JsonProperty("slby_tp_nm")]
		public string? SellBuyTypeName;
		/// <summary>
		/// 신용구분명
		/// </summary>
		[JsonProperty("crd_deal_tp_nm")]
		public string? CreditDealTypeName;
		/// <summary>
		/// 국내거래소구분명
		/// </summary>
		[JsonProperty("dmst_stex_tp_nm")]
		public string? DomesticExchangeTypeName;
	}

	public record KiwoomOrderGetReservedOrders
	{
		/// <summary>
		/// 예약내역 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomOrderGetReservedOrderItem>? Items;
	}
	public record KiwoomOrderGetReservedOrderItem
	{
		/// <summary>
		/// 예약등록일자
		/// </summary>
		[JsonProperty("rsrv_rgst_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? ReservationRegisterDate;
		/// <summary>
		/// 예약번호
		/// </summary>
		[JsonProperty("rgst_seq")]
		public string? RegisterSequence;
		/// <summary>
		/// 예약구분 (1:일반, 2:기간예약(잔량), 3:기간예약(지정수량))
		/// </summary>
		[JsonProperty("rsrv_ord_tp")]
		public string? ReservationType;
		/// <summary>
		/// 매도수구분
		/// </summary>
		[JsonProperty("slby_tp")]
		public string? SellBuyType;
		/// <summary>
		/// 매매구분
		/// </summary>
		[JsonProperty("trde_tp")]
		public string? TransactionType;
		/// <summary>
		/// 신용구분
		/// </summary>
		[JsonProperty("crd_deal_tp")]
		public string? CreditDealType;
		/// <summary>
		/// 대출일자
		/// </summary>
		[JsonProperty("crd_loan_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? LoanDate;
		/// <summary>
		/// 종목코드
		/// </summary>
		[JsonProperty("stk_cd")]
		public string? StockCode;
		/// <summary>
		/// 종목명
		/// </summary>
		[JsonProperty("stk_nm")]
		public string? StockName;
		/// <summary>
		/// 최초주문수량
		/// </summary>
		[JsonProperty("orig_ord_qty")]
		public decimal? OriginalOrderQuantity;
		/// <summary>
		/// 최초주문단가
		/// </summary>
		[JsonProperty("orig_ord_uv")]
		public decimal? OriginalOrderPrice;
		/// <summary>
		/// 주문시작일
		/// </summary>
		[JsonProperty("strt_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? StartDate;
		/// <summary>
		/// 주문종료일
		/// </summary>
		[JsonProperty("end_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? EndDate;
		/// <summary>
		/// 누적체결량
		/// </summary>
		[JsonProperty("accm_cntr_qty")]
		public decimal? AccumulatedTradeQuantity;
		/// <summary>
		/// 해지일자
		/// </summary>
		[JsonProperty("abnd_work_time")]
		public string? CancelWorkTime;
		/// <summary>
		/// 작업일자 (명세 표에는 없고 응답 예시에만 있는 항목)
		/// </summary>
		[JsonProperty("work_time")]
		public string? WorkTime;
		/// <summary>
		/// 실주문수량
		/// </summary>
		[JsonProperty("ord_qty")]
		public decimal? OrderQuantity;
		/// <summary>
		/// 실주문단가
		/// </summary>
		[JsonProperty("ord_uv")]
		public decimal? OrderPrice;
		/// <summary>
		/// 처리메시지
		/// </summary>
		[JsonProperty("proc_cntn")]
		public string? ProcessMessage;
		/// <summary>
		/// 주문일자
		/// </summary>
		[JsonProperty("ord_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderDate;
		/// <summary>
		/// 등록일자 (예약주문 취소·정정 시 사용)
		/// </summary>
		[JsonProperty("rgst_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? RegisterDate;
		/// <summary>
		/// 매매구분명
		/// </summary>
		[JsonProperty("trde_tp_nm")]
		public string? TransactionTypeName;
		/// <summary>
		/// 예약주문구분명
		/// </summary>
		[JsonProperty("rsrv_ord_tp_nm")]
		public string? ReservationTypeName;
		/// <summary>
		/// 매도수구분명
		/// </summary>
		[JsonProperty("slby_tp_nm")]
		public string? SellBuyTypeName;
		/// <summary>
		/// 신용구분명
		/// </summary>
		[JsonProperty("crd_deal_tp_nm")]
		public string? CreditDealTypeName;
		/// <summary>
		/// 국내거래소구분
		/// </summary>
		[JsonProperty("dmst_stex_tp")]
		public string? DomesticExchangeType;
		/// <summary>
		/// 국내거래소구분명 (명세 표에는 없고 응답 예시에만 있는 항목)
		/// </summary>
		[JsonProperty("dmst_stex_tp_nm")]
		public string? DomesticExchangeTypeName;
	}
}
