using KiwoomRestApi.Net.Converters;
using KiwoomRestApi.Net.Objects.Commons;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;

namespace KiwoomRestApi.Net.Objects.Models.DomesticStock
{
	public record KiwoomFractionalGetAvailableStocks
	{
		/// <summary>
		/// 소수점 가능종목 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomFractionalGetAvailableStockItem>? Items;
	}
	public record KiwoomFractionalGetAvailableStockItem
	{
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
		/// 현재가
		/// </summary>
		[JsonProperty("cur_prc")]
		public KiwoomDecimal? CurrentPrice;
		/// <summary>
		/// 등락률
		/// </summary>
		[JsonProperty("flu_rt")]
		public KiwoomDecimal? ChangeRate;
		/// <summary>
		/// 거래량
		/// </summary>
		[JsonProperty("trde_qty")]
		public decimal? Volume;
		/// <summary>
		/// 전일대비기호
		/// </summary>
		[JsonProperty("pred_pre_sig")]
		public string? ChangeSign;
		/// <summary>
		/// 전일대비
		/// </summary>
		[JsonProperty("pred_pre")]
		public KiwoomDecimal? Change;
		/// <summary>
		/// 소수점매매가능여부 (Y/N)
		/// </summary>
		[JsonProperty("jm_sosuyn")]
		public string? FractionalTradeAvailable;
	}

	public record KiwoomFractionalPlaceOrder
	{
		/// <summary>
		/// 주문신청번호 (취소주문 시 사용)
		/// </summary>
		[JsonProperty("ord_rqst_no")]
		public string? OrderRequestId;
		/// <summary>
		/// 주문일
		/// </summary>
		[JsonProperty("ord_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderDate;
		/// <summary>
		/// 주문집행일 (취소주문 시 사용)
		/// </summary>
		[JsonProperty("ord_exct_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderExecutionDate;
		/// <summary>
		/// 주문시간구분
		/// </summary>
		[JsonProperty("ord_time_tp")]
		public string? OrderTimeType;
	}

	public record KiwoomFractionalCancelOrder
	{
		/// <summary>
		/// filler
		/// </summary>
		[JsonProperty("filler")]
		public string? Filler;
	}

	public record KiwoomFractionalGetFilledDistributions
	{
		/// <summary>
		/// 소수점 체결배분내역 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomFractionalGetFilledDistributionItem>? Items;
	}
	public record KiwoomFractionalGetFilledDistributionItem
	{
		/// <summary>
		/// 체결일자
		/// </summary>
		[JsonProperty("cntr_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? TradeDate;
		/// <summary>
		/// 주문일자
		/// </summary>
		[JsonProperty("ord_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderDate;
		/// <summary>
		/// 주문신청번호
		/// </summary>
		[JsonProperty("ord_no")]
		public string? OrderRequestId;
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
		/// 매도수구분 (1:매도, 2:매수, 3:매도취소, 4:매수취소)
		/// </summary>
		[JsonProperty("slby_tp")]
		public string? SellBuyType;
		/// <summary>
		/// 매도수구분명
		/// </summary>
		[JsonProperty("slby_tp_nm")]
		public string? SellBuyTypeName;
		/// <summary>
		/// 주문금액
		/// </summary>
		[JsonProperty("ord_amt")]
		public decimal? OrderAmount;
		/// <summary>
		/// 주문수량
		/// </summary>
		[JsonProperty("ord_qty")]
		public decimal? OrderQuantity;
		/// <summary>
		/// 신청기준가격
		/// </summary>
		[JsonProperty("rqst_base_pric")]
		public decimal? RequestBasePrice;
		/// <summary>
		/// 체결수량
		/// </summary>
		[JsonProperty("cntr_qty")]
		public decimal? TradeQuantity;
		/// <summary>
		/// 체결단가
		/// </summary>
		[JsonProperty("cntr_uv")]
		public decimal? TradePrice;
		/// <summary>
		/// 체결금액
		/// </summary>
		[JsonProperty("cntr_amt")]
		public decimal? TradeAmount;
		/// <summary>
		/// 수수료
		/// </summary>
		[JsonProperty("cmsn")]
		public decimal? Commission;
		/// <summary>
		/// 세금
		/// </summary>
		[JsonProperty("tax")]
		public decimal? Tax;
		/// <summary>
		/// 체결일시 (명세상 YYYY/MM/DD HH24:MI:SS, 응답 예시는 HHmmss)
		/// </summary>
		[JsonProperty("cntr_time")]
		public string? TradeTime;
		/// <summary>
		/// 주문일시 (명세상 YYYY/MM/DD HH24:MI:SS, 응답 예시는 HHmmss)
		/// </summary>
		[JsonProperty("ord_time")]
		public string? OrderTime;
		/// <summary>
		/// 주문집행일시 (명세상 YYYY/MM/DD HH24:MI:SS, 응답 예시는 yyyyMMddHHmmss)
		/// </summary>
		[JsonProperty("ord_exct_time")]
		public string? OrderExecutionTime;
		/// <summary>
		/// 취소여부 (Y:취소, N:미취소)
		/// </summary>
		[JsonProperty("cncl_yn")]
		public string? CancelYn;
		/// <summary>
		/// 취소여부명
		/// </summary>
		[JsonProperty("cncl_yn_nm")]
		public string? CancelYnName;
		/// <summary>
		/// 소수점처리구분
		/// </summary>
		[JsonProperty("dcpn_proc_yn")]
		public string? FractionalProcessType;
		/// <summary>
		/// 소수점처리구분명
		/// </summary>
		[JsonProperty("dcpn_proc_yn_nm")]
		public string? FractionalProcessTypeName;
		/// <summary>
		/// 처리내역
		/// </summary>
		[JsonProperty("proc_cntn")]
		public string? ProcessMessage;
		/// <summary>
		/// 주문시간구분
		/// </summary>
		[JsonProperty("ord_time_tp")]
		public string? OrderTimeType;
	}

	public record KiwoomFractionalGetUnfilledOrders
	{
		/// <summary>
		/// 소수점 미체결내역 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomFractionalGetUnfilledOrderItem>? Items;
	}
	public record KiwoomFractionalGetUnfilledOrderItem
	{
		/// <summary>
		/// 주문일자
		/// </summary>
		[JsonProperty("ord_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderDate;
		/// <summary>
		/// 주문집행일자 (취소주문 시 사용)
		/// </summary>
		[JsonProperty("ord_exct_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? OrderExecutionDate;
		/// <summary>
		/// 주문신청번호 (취소주문 시 사용)
		/// </summary>
		[JsonProperty("ord_rqst_no")]
		public string? OrderRequestId;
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
		/// 매도수구분 (1:매도, 2:매수)
		/// </summary>
		[JsonProperty("slby_tp")]
		public string? SellBuyType;
		/// <summary>
		/// 매도수구분명
		/// </summary>
		[JsonProperty("slby_tp_nm")]
		public string? SellBuyTypeName;
		/// <summary>
		/// 주문금액
		/// </summary>
		[JsonProperty("ord_amt")]
		public decimal? OrderAmount;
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
		/// 처리구분명
		/// </summary>
		[JsonProperty("proc_tp_nm")]
		public string? ProcessTypeName;
		/// <summary>
		/// 처리내역
		/// </summary>
		[JsonProperty("proc_cntn")]
		public string? ProcessMessage;
		/// <summary>
		/// 소수점처리구분
		/// </summary>
		[JsonProperty("dcpn_proc_tp")]
		public string? FractionalProcessType;
		/// <summary>
		/// 주문시간
		/// </summary>
		[JsonProperty("ord_time")]
		[JsonConverter(typeof(KiwoomTimeSpanConverter))]
		public TimeSpan? OrderTime;
		/// <summary>
		/// 주문시간구분
		/// </summary>
		[JsonProperty("ord_time_tp")]
		public string? OrderTimeType;
	}

	public record KiwoomFractionalGetAvailableOrderAmount
	{
		/// <summary>
		/// 매수가능금액
		/// </summary>
		[JsonProperty("buy_alowa")]
		public decimal? BuyAvailableAmount;
		/// <summary>
		/// 매도가능수량
		/// </summary>
		[JsonProperty("sell_alowq")]
		public decimal? SellAvailableQuantity;
	}

	public record KiwoomFractionalGetBalances
	{
		/// <summary>
		/// 총평가금액
		/// </summary>
		[JsonProperty("tot_est_amt")]
		public decimal? TotalEvaluationAmount;
		/// <summary>
		/// 총매입금액
		/// </summary>
		[JsonProperty("tot_book_amt2")]
		public decimal? TotalPurchaseAmount;
		/// <summary>
		/// 총손익금액
		/// </summary>
		[JsonProperty("tot_lspft")]
		public KiwoomDecimal? TotalProfitLoss;
		/// <summary>
		/// 총수익률
		/// </summary>
		[JsonProperty("tot_lspft_ratio")]
		public KiwoomDecimal? TotalProfitRate;
		/// <summary>
		/// 소수점 잔고 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomFractionalGetBalanceItem>? Items;
	}
	public record KiwoomFractionalGetBalanceItem
	{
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
		/// 보유수량
		/// </summary>
		[JsonProperty("real_qty")]
		public decimal? HoldingQuantity;
		/// <summary>
		/// 매도가능수량
		/// </summary>
		[JsonProperty("sell_alowq")]
		public decimal? SellAvailableQuantity;
		/// <summary>
		/// 결제잔고
		/// </summary>
		[JsonProperty("qty")]
		public decimal? SettlementQuantity;
		/// <summary>
		/// 전일매도수량
		/// </summary>
		[JsonProperty("pred_sellq")]
		public decimal? PreviousDaySellQuantity;
		/// <summary>
		/// 전일매수수량
		/// </summary>
		[JsonProperty("pred_buyq")]
		public decimal? PreviousDayBuyQuantity;
		/// <summary>
		/// 금일매도수량
		/// </summary>
		[JsonProperty("tdy_sellq")]
		public decimal? TodaySellQuantity;
		/// <summary>
		/// 금일매수수량
		/// </summary>
		[JsonProperty("tdy_buyq")]
		public decimal? TodayBuyQuantity;
		/// <summary>
		/// 매입가
		/// </summary>
		[JsonProperty("avg_prc")]
		public decimal? AveragePrice;
		/// <summary>
		/// 현재가
		/// </summary>
		[JsonProperty("cur_prc")]
		public decimal? CurrentPrice;
		/// <summary>
		/// 평가손익
		/// </summary>
		[JsonProperty("est_lspft")]
		public KiwoomDecimal? EvaluationProfitLoss;
		/// <summary>
		/// 수익률
		/// </summary>
		[JsonProperty("est_ratio")]
		public KiwoomDecimal? ProfitRate;
		/// <summary>
		/// 매입금액
		/// </summary>
		[JsonProperty("book_amt2")]
		public decimal? PurchaseAmount;
		/// <summary>
		/// 평가금액
		/// </summary>
		[JsonProperty("est_amt")]
		public decimal? EvaluationAmount;
		/// <summary>
		/// 수수료
		/// </summary>
		[JsonProperty("cmsn")]
		public decimal? Commission;
		/// <summary>
		/// 세금
		/// </summary>
		[JsonProperty("tax")]
		public decimal? Tax;
		/// <summary>
		/// 손익분기매입가
		/// </summary>
		[JsonProperty("pl_prch_prc")]
		public decimal? BreakEvenPrice;
		/// <summary>
		/// 전일순매매수량
		/// </summary>
		[JsonProperty("pred_net_trde_qty")]
		public KiwoomDecimal? PreviousDayNetTradeQuantity;
		/// <summary>
		/// 금일순매매수량
		/// </summary>
		[JsonProperty("tdy_net_trde_qty")]
		public KiwoomDecimal? TodayNetTradeQuantity;
		/// <summary>
		/// 전환예정수량 (온주 전환 예정 수량)
		/// </summary>
		[JsonProperty("cnvt_frcs_qty")]
		public decimal? ConversionExpectedQuantity;
	}

	public record KiwoomFractionalGetConversions
	{
		/// <summary>
		/// 온주전환 내역 리스트
		/// </summary>
		[JsonProperty("result_list")]
		public IEnumerable<KiwoomFractionalGetConversionItem>? Items;
	}
	public record KiwoomFractionalGetConversionItem
	{
		/// <summary>
		/// 신청일자
		/// </summary>
		[JsonProperty("rqst_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? RequestDate;
		/// <summary>
		/// 신청시간
		/// </summary>
		[JsonProperty("rqst_time")]
		[JsonConverter(typeof(KiwoomTimeSpanConverter))]
		public TimeSpan? RequestTime;
		/// <summary>
		/// 신청번호
		/// </summary>
		[JsonProperty("seq")]
		public string? RequestId;
		/// <summary>
		/// 상태 (0:전환대기, 1:전환완료, 2:취소)
		/// </summary>
		[JsonProperty("stat_tp")]
		public string? Status;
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
		/// 전환신청수량
		/// </summary>
		[JsonProperty("cnvt_rqst_qty")]
		public decimal? ConversionRequestQuantity;
		/// <summary>
		/// 전환일자
		/// </summary>
		[JsonProperty("cnvt_dt")]
		[JsonConverter(typeof(KiwoomDateTimeConverter))]
		public DateTime? ConversionDate;
		/// <summary>
		/// 전환시간
		/// </summary>
		[JsonProperty("cnvt_time")]
		[JsonConverter(typeof(KiwoomTimeSpanConverter))]
		public TimeSpan? ConversionTime;
	}

	public record KiwoomFractionalGetOrderAvailability
	{
		/// <summary>
		/// 소수점매매가능여부 (Y/N)
		/// </summary>
		[JsonProperty("dcpn_ord_alow_yn")]
		public string? FractionalOrderAvailable;
	}
}
