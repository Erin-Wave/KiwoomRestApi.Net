using KiwoomRestApi.Net.Enums;
using KiwoomRestApi.Net.Enums.DomesticStock.Order;
using KiwoomRestApi.Net.Objects;
using KiwoomRestApi.Net.Objects.Commons;
using KiwoomRestApi.Net.Objects.Models;
using KiwoomRestApi.Net.Objects.Models.DomesticStock;

using System;
using System.Threading;
using System.Threading.Tasks;

namespace KiwoomRestApi.Net.Clients.DomesticStocks
{
	/// <summary>
	/// 주문 API 클라이언트
	/// 현재 17개
	/// </summary>
	/// <param name="client"></param>
	public class KiwoomRestApiClientDomesticStockOrder(KiwoomRestApiClient client) : BaseClient
	{
		private readonly KiwoomRestApiClient _client = client;
		private readonly string _endpoint = ApiEndpoint.DomesticStock.Order;

		/// <summary>
		/// KiwoomOrderType.Buy | kt10000 | 주식 매수주문<br/>
		/// KiwoomOrderType.Sell | kt10001 | 주식 매도주문
		/// </summary>
		/// <param name="orderType"></param>
		/// <param name="domesticStockExchangeType"></param>
		/// <param name="stockCode"></param>
		/// <param name="orderQuantity"></param>
		/// <param name="transactionType"></param>
		/// <param name="orderPrice"></param>
		/// <param name="conditionPrice"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderPlaceOrder>> PlaceOrderAsync(KiwoomOrderType orderType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, string stockCode, decimal orderQuantity, KiwoomOrderTransactionType transactionType, decimal? orderPrice = null, decimal? conditionPrice = null, CancellationToken cancellationToken = default)
		{
			string apiId = orderType == KiwoomOrderType.Buy ? "kt10000" : "kt10001";
			var body = new HttpParameterMap()
				.AddField("dmst_stex_tp", domesticStockExchangeType)
				.AddField("stk_cd", stockCode)
				.AddField("ord_qty", orderQuantity)
				.AddField("trde_tp", transactionType)
				.AddField("ord_uv", orderPrice)
				.AddField("cond_uv", conditionPrice);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderPlaceOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt10002 | 주식 정정주문
		/// </summary>
		/// <param name="domesticStockExchangeType"></param>
		/// <param name="originalOrderId"></param>
		/// <param name="stockCode"></param>
		/// <param name="modifyQuantity"></param>
		/// <param name="modifyPrice"></param>
		/// <param name="modifyConditionPrice"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderModifyOrder>> ModifyOrderAsync(KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, string originalOrderId, string stockCode, decimal modifyQuantity, decimal modifyPrice, decimal? modifyConditionPrice = null, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt10002";
			var body = new HttpParameterMap()
				.AddField("dmst_stex_tp", domesticStockExchangeType)
				.AddField("orig_ord_no", originalOrderId)
				.AddField("stk_cd", stockCode)
				.AddField("mdfy_qty", modifyQuantity)
				.AddField("mdfy_uv", modifyPrice)
				.AddField("mdfy_cond_uv", modifyConditionPrice);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderModifyOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt10003 | 주식 취소주문
		/// </summary>
		/// <param name="domesticStockExchangeType"></param>
		/// <param name="originalOrderId"></param>
		/// <param name="stockCode"></param>
		/// <param name="cancelQuantity"></param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderCancelOrder>> CancelOrderAsync(KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, string originalOrderId, string stockCode, decimal? cancelQuantity = null, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt10003";

			// 취소수량 입력하지 않으면 잔량 전부 취소
			var _cancelQuantity = cancelQuantity ?? 0;

			var body = new HttpParameterMap()
				.AddField("dmst_stex_tp", domesticStockExchangeType)
				.AddField("orig_ord_no", originalOrderId)
				.AddField("stk_cd", stockCode)
				.AddField("cncl_qty", _cancelQuantity);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderCancelOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

        /// <summary>
        /// KiwoomOrderType.Buy | kt50000 | 금현물 매수주문<br/>
		/// KiwoomOrderType.Sell | kt50001 | 금현물 매도주문
        /// </summary>
        /// <param name="orderType"></param>
        /// <param name="stockCode"></param>
        /// <param name="orderQuantity"></param>
        /// <param name="transactionType"></param>
        /// <param name="orderPrice"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<KiwoomRestApiResponse<KiwoomOrderGoldSpotPlaceOrder>> GoldSpotPlaceOrderAsync(KiwoomOrderType orderType, KiwoomGoldSpotStockCode stockCode, decimal orderQuantity, KiwoomOrderGoldSpotTransactionType transactionType, decimal? orderPrice = null, CancellationToken cancellationToken = default)
        {
            string apiId = orderType == KiwoomOrderType.Buy ? "kt50000" : "kt50001";
			var body = new HttpParameterMap()
				.AddField("stk_cd", stockCode)
				.AddField("ord_qty", orderQuantity)
				.AddField("trde_tp", transactionType)
				.AddField("ord_uv", orderPrice);

            return await _client.PostKiwoomRestApiAsync<KiwoomOrderGoldSpotPlaceOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// | kt50002 | 금현물 정정주문
        /// </summary>
        /// <param name="originalOrderId"></param>
        /// <param name="stockCode"></param>
        /// <param name="modifyQuantity"></param>
        /// <param name="modifyPrice"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<KiwoomRestApiResponse<KiwoomOrderGoldSpotModifyOrder>> GoldSpotModifyOrderAsync(string originalOrderId, KiwoomGoldSpotStockCode stockCode, decimal modifyQuantity, decimal modifyPrice, CancellationToken cancellationToken = default)
        {
            const string apiId = "kt50002";
			var body = new HttpParameterMap()
				.AddField("orig_ord_no", originalOrderId)
				.AddField("stk_cd", stockCode)
				.AddField("mdfy_qty", modifyQuantity)
				.AddField("mdfy_uv", modifyPrice);

            return await _client.PostKiwoomRestApiAsync<KiwoomOrderGoldSpotModifyOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
        }

        /// <summary>
        /// | kt50003 | 금현물 취소주문
        /// </summary>
        /// <param name="originalOrderId"></param>
        /// <param name="stockCode"></param>
        /// <param name="cancelQuantity"></param>
        /// <param name="cancellationToken"></param>
        /// <returns></returns>
        public async Task<KiwoomRestApiResponse<KiwoomOrderGoldSpotCancelOrder>> GoldSpotCancelOrderAsync(string originalOrderId, KiwoomGoldSpotStockCode stockCode, decimal? cancelQuantity = null, CancellationToken cancellationToken = default)
        {
            const string apiId = "kt50003";

            // 취소수량 입력하지 않으면 잔량 전부 취소
            var _cancelQuantity = cancelQuantity ?? 0;

            var body = new HttpParameterMap()
                .AddField("orig_ord_no", originalOrderId)
                .AddField("stk_cd", stockCode)
                .AddField("cncl_qty", _cancelQuantity);

            return await _client.PostKiwoomRestApiAsync<KiwoomOrderGoldSpotCancelOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
        }

		/// <summary>
		/// KiwoomOrderType.Buy | kt03311 | 예약 매수주문<br/>
		/// KiwoomOrderType.Sell | kt03312 | 예약 매도주문
		/// </summary>
		/// <remarks>
		/// 응답의 예약일자(RegisterDate)와 예약번호(RegisterSequence)로 예약주문을 취소·정정합니다.
		/// </remarks>
		/// <param name="orderType">주문구분</param>
		/// <param name="reservationType">예약주문구분</param>
		/// <param name="domesticStockExchangeType">국내거래소구분 (KRX, NXT)</param>
		/// <param name="stockCode">종목코드</param>
		/// <param name="orderQuantity">주문수량</param>
		/// <param name="transactionType">매매구분</param>
		/// <param name="orderPrice">주문단가 (시장가는 미입력)</param>
		/// <param name="startDate">주문시작일 (일반 예약주문은 미입력)</param>
		/// <param name="endDate">주문종료일 (일반 예약주문은 미입력)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderReservationOrder>> ReserveOrderAsync(KiwoomOrderType orderType, KiwoomOrderReservationType reservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, string stockCode, decimal orderQuantity, KiwoomOrderReservationTransactionType transactionType, decimal? orderPrice = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
		{
			string apiId = orderType == KiwoomOrderType.Buy ? "kt03311" : "kt03312";
			var body = new HttpParameterMap()
				.AddField("rsrv_ord_tp", reservationType)
				.AddField("trde_tp", transactionType)
				.AddField("stk_cd", stockCode)
				.AddField("ord_qty", orderQuantity)
				.AddField("ord_uv", orderPrice)
				.AddField("strt_dt", startDate)
				.AddField("end_dt", endDate)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderReservationOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// 자기융자매수, 대주상환 | kt03315 | 신용/대출예약 매수주문<br/>
		/// 자기융자상환, 대출매도상환 | kt03316 | 신용/대출예약 매도주문
		/// </summary>
		/// <remarks>
		/// 신용구분(<paramref name="creditDealType"/>)에 따라 매수(kt03315)/매도(kt03316) TR이 결정됩니다.
		/// </remarks>
		/// <param name="creditDealType">신용구분</param>
		/// <param name="reservationType">예약주문구분</param>
		/// <param name="domesticStockExchangeType">국내거래소구분 (KRX, NXT)</param>
		/// <param name="stockCode">종목코드</param>
		/// <param name="orderQuantity">주문수량</param>
		/// <param name="transactionType">매매구분</param>
		/// <param name="loanDate">대출일자 (자기융자매수는 미입력, 그 외에는 잔고조회로 확인한 대출일 필수)</param>
		/// <param name="orderPrice">주문단가 (시장가는 미입력)</param>
		/// <param name="startDate">주문시작일 (일반 예약주문은 미입력)</param>
		/// <param name="endDate">주문종료일 (일반 예약주문은 미입력)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderReservationOrder>> ReserveCreditOrderAsync(KiwoomOrderReservationCreditDealType creditDealType, KiwoomOrderReservationType reservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, string stockCode, decimal orderQuantity, KiwoomOrderReservationTransactionType transactionType, DateTime? loanDate = null, decimal? orderPrice = null, DateTime? startDate = null, DateTime? endDate = null, CancellationToken cancellationToken = default)
		{
			string apiId = creditDealType is KiwoomOrderReservationCreditDealType.SelfLoanBuy or KiwoomOrderReservationCreditDealType.StockLoanRepay ? "kt03315" : "kt03316";
			var body = new HttpParameterMap()
				.AddField("rsrv_ord_tp", reservationType)
				.AddField("trde_tp", transactionType)
				.AddField("crd_deal_tp", creditDealType)
				.AddField("crd_loan_dt", loanDate)
				.AddField("stk_cd", stockCode)
				.AddField("ord_qty", orderQuantity)
				.AddField("ord_uv", orderPrice)
				.AddField("strt_dt", startDate)
				.AddField("end_dt", endDate)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderReservationOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt03313 | 예약주문 취소
		/// </summary>
		/// <param name="orderDate">주문일자 - 예약주문을 거래소로 전송할 날짜(주문 집행일)</param>
		/// <param name="registerDate">등록일자 - 예약주문이 시스템에 등록되는 날짜(신청일의 익영업일, 예약주문 응답의 예약일자)</param>
		/// <param name="registerSequence">등록일련번호 (예약주문 응답의 예약번호)</param>
		/// <param name="reservationType">예약주문구분</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderCancelReservationOrder>> CancelReservedOrderAsync(DateTime orderDate, DateTime registerDate, string registerSequence, KiwoomOrderReservationType reservationType, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt03313";
			var body = new HttpParameterMap()
				.AddField("ord_dt", orderDate)
				.AddField("rgst_dt", registerDate)
				.AddField("rgst_seq", registerSequence)
				.AddField("rsrv_ord_tp", reservationType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderCancelReservationOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt03317 | 일자별 예약 조회
		/// </summary>
		/// <remarks>
		/// 초당 1회로 호출이 제한됩니다.
		/// </remarks>
		/// <param name="orderDate">주문일자</param>
		/// <param name="reservationType">예약주문구분</param>
		/// <param name="domesticStockExchangeType">국내거래소구분 (KRX, NXT)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderGetDailyReservedOrders>> GetDailyReservedOrdersAsync(DateTime orderDate, KiwoomOrderReservationQueryType reservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt03317";
			var body = new HttpParameterMap()
				.AddField("ord_dt", orderDate)
				.AddField("rsrv_ord_tp", reservationType)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderGetDailyReservedOrders>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt03318 | 예약내역 조회
		/// </summary>
		/// <remarks>
		/// 초당 1회로 호출이 제한됩니다.
		/// </remarks>
		/// <param name="dateType">기준일구분</param>
		/// <param name="reservationType">예약주문구분</param>
		/// <param name="domesticStockExchangeType">국내거래소구분 (KRX, NXT)</param>
		/// <param name="baseDate">기준일자</param>
		/// <param name="isUnprocessedOnly">미처리 내역만 조회할지 여부</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderGetReservedOrders>> GetReservedOrdersAsync(KiwoomOrderReservationDateType dateType, KiwoomOrderReservationQueryType reservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, DateTime? baseDate = null, bool isUnprocessedOnly = false, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt03318";
			var body = new HttpParameterMap()
				.AddField("base_dt_tp", dateType)
				.AddField("qry_tp", isUnprocessedOnly)
				.AddField("base_dt", baseDate)
				.AddField("rsrv_ord_tp", reservationType)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderGetReservedOrders>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt03320 | 예약주문 단가 정정
		/// </summary>
		/// <remarks>
		/// 시장가 예약주문은 단가를 정정할 수 없습니다. 나머지 항목은 원예약주문의 값을 그대로 입력합니다.
		/// </remarks>
		/// <param name="registerDate">원예약주문의 등록일자</param>
		/// <param name="registerSequence">원예약주문의 등록일련번호</param>
		/// <param name="transactionType">원예약주문의 매매구분 (지정가, 조건부지정가)</param>
		/// <param name="stockCode">원예약주문의 종목코드</param>
		/// <param name="orderPrice">정정할 주문단가</param>
		/// <param name="originalReservationType">원예약주문구분</param>
		/// <param name="domesticStockExchangeType">원예약주문의 국내거래소구분 (KRX, NXT)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderReservationOrder>> ModifyReservedOrderPriceAsync(DateTime registerDate, string registerSequence, KiwoomOrderReservationTransactionType transactionType, string stockCode, decimal orderPrice, KiwoomOrderReservationType originalReservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt03320";
			var body = new HttpParameterMap()
				.AddField("rgst_dt", registerDate)
				.AddField("rgst_seq", registerSequence)
				.AddField("trde_tp", transactionType)
				.AddField("stk_cd", stockCode)
				.AddField("ord_uv", orderPrice)
				.AddField("orig_rsrv_ord_tp", originalReservationType)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderReservationOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt03321 | 기간예약주문 종료일자 정정
		/// </summary>
		/// <remarks>
		/// 기간예약주문(지정가)만 정정할 수 있으며, 시작일자는 바꿀 수 없고 종료일자는 시작일 기준 최대 30일 내에서 변경할 수 있습니다.
		/// </remarks>
		/// <param name="registerDate">원예약주문의 등록일자</param>
		/// <param name="registerSequence">원예약주문의 등록일련번호</param>
		/// <param name="stockCode">원예약주문의 종목코드</param>
		/// <param name="startDate">원예약주문의 시작일자</param>
		/// <param name="endDate">정정할 종료일자</param>
		/// <param name="originalReservationType">원예약주문구분 (기간예약(잔량), 기간예약(지정수량))</param>
		/// <param name="domesticStockExchangeType">원예약주문의 국내거래소구분 (KRX, NXT)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomOrderReservationOrder>> ModifyReservedOrderEndDateAsync(DateTime registerDate, string registerSequence, string stockCode, DateTime startDate, DateTime endDate, KiwoomOrderReservationType originalReservationType, KiwoomOrderDomesticStockExchangeType domesticStockExchangeType, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt03321";
			var body = new HttpParameterMap()
				.AddField("rgst_dt", registerDate)
				.AddField("rgst_seq", registerSequence)
				// 기간예약주문은 지정가만 가능합니다.
				.AddField("trde_tp", KiwoomOrderReservationTransactionType.Limit)
				.AddField("stk_cd", stockCode)
				.AddField("strt_dt", startDate)
				.AddField("end_dt", endDate)
				.AddField("orig_rsrv_ord_tp", originalReservationType)
				.AddField("dmst_stex_tp", domesticStockExchangeType);

			return await _client.PostKiwoomRestApiAsync<KiwoomOrderReservationOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}
    }
}
