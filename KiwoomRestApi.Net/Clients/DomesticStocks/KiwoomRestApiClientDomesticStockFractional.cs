using KiwoomRestApi.Net.Enums.DomesticStock.Fractional;
using KiwoomRestApi.Net.Enums.DomesticStock.Order;
using KiwoomRestApi.Net.Objects;
using KiwoomRestApi.Net.Objects.Commons;
using KiwoomRestApi.Net.Objects.Models;
using KiwoomRestApi.Net.Objects.Models.DomesticStock;

using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace KiwoomRestApi.Net.Clients.DomesticStocks
{
	/// <summary>
	/// 소수점(국내주식 소수점 매매) API 클라이언트
	/// 현재 10개
	/// </summary>
	/// <remarks>
	/// 주문 TR(kt14401~kt14403)은 초당 5회, 조회 TR은 초당 1회로 호출이 제한됩니다.
	/// </remarks>
	/// <param name="client"></param>
	public class KiwoomRestApiClientDomesticStockFractional(KiwoomRestApiClient client) : BaseClient
	{
		private readonly KiwoomRestApiClient _client = client;
		private readonly string _endpoint = ApiEndpoint.DomesticStock.Fractional;

		/// <summary>
		/// | ka14640 | 소수점 가능종목 전체조회
		/// </summary>
		/// <param name="marketType">시장구분</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetAvailableStocks>> GetAvailableStocksAsync(KiwoomFractionalMarketType marketType = KiwoomFractionalMarketType.All, CancellationToken cancellationToken = default)
		{
			const string apiId = "ka14640";
			var body = new HttpParameterMap()
				.AddField("mrkt_tp", marketType);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetAvailableStocks>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14401 | 소수점 매수주문
		/// </summary>
		/// <remarks>
		/// 소수점 매수는 수량이 아닌 금액으로 주문합니다.
		/// </remarks>
		/// <param name="stockCode">종목코드</param>
		/// <param name="orderAmount">주문금액 (원)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalPlaceOrder>> PlaceBuyOrderAsync(string stockCode, decimal orderAmount, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14401";
			var body = new HttpParameterMap()
				.AddField("stk_cd", stockCode)
				.AddField("ord_amt", orderAmount);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalPlaceOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14402 | 소수점 매도주문
		/// </summary>
		/// <param name="stockCode">종목코드</param>
		/// <param name="orderQuantity">주문수량 (소수점 수량 가능, 예: 0.1)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalPlaceOrder>> PlaceSellOrderAsync(string stockCode, decimal orderQuantity, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14402";
			// 기본 decimal 포맷(F0)은 소수점을 버리므로 수량은 소수점까지 그대로 보냅니다.
			var body = new HttpParameterMap()
				.AddField("stk_cd", stockCode)
				.AddField("ord_qty", FormatQuantity(orderQuantity));

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalPlaceOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14403 | 소수점 취소주문
		/// </summary>
		/// <param name="orderExecutionDate">주문집행일자 (주문 응답 또는 미체결내역의 주문집행일)</param>
		/// <param name="orderRequestId">주문신청번호 (주문 응답 또는 미체결내역의 주문신청번호)</param>
		/// <param name="stockCode">종목코드</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalCancelOrder>> CancelOrderAsync(DateTime orderExecutionDate, string orderRequestId, string stockCode, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14403";
			var body = new HttpParameterMap()
				.AddField("ord_exct_dt", orderExecutionDate)
				.AddField("ord_rqst_no", orderRequestId)
				.AddField("stk_cd", stockCode);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalCancelOrder>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14404 | 소수점 체결배분내역 조회
		/// </summary>
		/// <param name="fromDate">조회시작체결일자</param>
		/// <param name="toDate">조회종료체결일자</param>
		/// <param name="sellBuyType">매도수구분</param>
		/// <param name="cancelType">주문취소여부</param>
		/// <param name="marketType">시장구분</param>
		/// <param name="filledType">체결여부</param>
		/// <param name="stockCode">종목코드 (미입력시 전체)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetFilledDistributions>> GetFilledDistributionsAsync(DateTime fromDate, DateTime toDate, KiwoomFractionalSellBuyType sellBuyType = KiwoomFractionalSellBuyType.All, KiwoomFractionalCancelType cancelType = KiwoomFractionalCancelType.All, KiwoomFractionalMarketType marketType = KiwoomFractionalMarketType.All, KiwoomFractionalFilledType filledType = KiwoomFractionalFilledType.All, string stockCode = "", CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14404";
			var body = new HttpParameterMap()
				.AddField("fr_ord_dt", fromDate)
				.AddField("to_ord_dt", toDate)
				.AddField("slby_tp", sellBuyType)
				.AddField("cncl_yn", cancelType)
				.AddField("mrkt_deal_tp", marketType)
				.AddField("stk_cd", stockCode)
				.AddField("cntr_yn", filledType)
				// 소수점처리구분은 명세상 전체(%)만 제공됩니다.
				.AddField("dcpn_proc_tp", "%");

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetFilledDistributions>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14405 | 소수점 미체결내역 조회
		/// </summary>
		/// <param name="sellBuyType">매도수구분</param>
		/// <param name="stockCode">종목코드 (미입력시 전체)</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetUnfilledOrders>> GetUnfilledOrdersAsync(KiwoomFractionalSellBuyType sellBuyType = KiwoomFractionalSellBuyType.All, string stockCode = "", CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14405";
			var body = new HttpParameterMap()
				.AddField("slby_tp", sellBuyType)
				.AddField("stk_cd", stockCode);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetUnfilledOrders>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14406 | 소수점 주문가능금액 조회
		/// </summary>
		/// <param name="orderType">조회구분 (매수: 매수가능금액, 매도: 매도가능수량)</param>
		/// <param name="stockCode">종목코드</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetAvailableOrderAmount>> GetAvailableOrderAmountAsync(KiwoomOrderType orderType, string stockCode, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14406";
			var body = new HttpParameterMap()
				.AddField("slby_tp", orderType == KiwoomOrderType.Buy ? "2" : "1")
				.AddField("stk_cd", stockCode);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetAvailableOrderAmount>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14407 | 소수점 잔고조회
		/// </summary>
		/// <param name="isExcludeDelisted">상장폐지종목 제외 여부</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetBalances>> GetBalancesAsync(bool isExcludeDelisted = false, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14407";
			var body = new HttpParameterMap()
				.AddField("qry_tp", isExcludeDelisted);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetBalances>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14430 | 소수점 온주전환 내역 조회
		/// </summary>
		/// <param name="fromDate">조회시작일자</param>
		/// <param name="toDate">조회종료일자</param>
		/// <param name="status">상태구분</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetConversions>> GetConversionsAsync(DateTime fromDate, DateTime toDate, KiwoomFractionalConversionStatus status = KiwoomFractionalConversionStatus.All, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14430";
			var body = new HttpParameterMap()
				.AddField("qry_fr_dt", fromDate)
				.AddField("qry_to_dt", toDate)
				.AddField("stat_tp", status);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetConversions>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// | kt14641 | 소수점 가능여부 조회
		/// </summary>
		/// <param name="stockCode">종목코드</param>
		/// <param name="cancellationToken"></param>
		/// <returns></returns>
		public async Task<KiwoomRestApiResponse<KiwoomFractionalGetOrderAvailability>> GetOrderAvailabilityAsync(string stockCode, CancellationToken cancellationToken = default)
		{
			const string apiId = "kt14641";
			var body = new HttpParameterMap()
				.AddField("stk_cd", stockCode);

			return await _client.PostKiwoomRestApiAsync<KiwoomFractionalGetOrderAvailability>(_endpoint, apiId, body, cancellationToken).ConfigureAwait(false);
		}

		/// <summary>
		/// 소수점 수량을 키움 API 형식(소수점 최대 6자리, 불필요한 0 제거)으로 변환합니다.
		/// </summary>
		/// <param name="quantity"></param>
		/// <returns></returns>
		internal static string FormatQuantity(decimal quantity)
		{
			return quantity.ToString("0.######", CultureInfo.InvariantCulture);
		}
	}
}
