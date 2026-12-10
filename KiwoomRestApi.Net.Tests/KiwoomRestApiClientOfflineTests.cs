using KiwoomRestApi.Net.Clients;
using KiwoomRestApi.Net.Configuration;
using KiwoomRestApi.Net.Enums.DomesticStock.Chart;
using KiwoomRestApi.Net.Enums.DomesticStock.Etf;
using KiwoomRestApi.Net.Enums.DomesticStock.Fractional;
using KiwoomRestApi.Net.Enums.DomesticStock.MarketCondition;
using KiwoomRestApi.Net.Enums.DomesticStock.Order;
using KiwoomRestApi.Net.Enums.DomesticStock.RankingInfo;
using KiwoomRestApi.Net.Enums.DomesticStock.StockInfo;
using KiwoomRestApi.Net.Enums.DomesticStock.Theme;
using KiwoomRestApi.Net.Enums.UsStock.Chart;
using KiwoomRestApi.Net.Enums.UsStock.MarketCondition;
using KiwoomRestApi.Net.Objects.Models.DomesticStock;
using KiwoomRestApi.Net.Objects.Models.UsStock;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

using System.Net;
using System.Text;

namespace KiwoomRestApi.Net.Tests
{
	/// <summary>
	/// 키움 서버에 접속하지 않고 요청(엔드포인트, api-id, 본문)과 응답 역직렬화를 검증하는 테스트입니다.
	/// 응답 JSON은 키움 REST API 가이드의 응답 예시를 사용합니다.
	/// </summary>
	public class KiwoomRestApiClientOfflineTests
	{
		private sealed class StubHandler(string responseJson) : HttpMessageHandler
		{
			public HttpRequestMessage? Request { get; private set; }
			public JObject Body { get; private set; } = [];

			public string ApiId => Request!.Headers.GetValues("api-id").Single();
			public string Path => Request!.RequestUri!.AbsolutePath;
			public string? this[string key] => Body[key]?.Value<string>();

			protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
			{
				Request = request;
				if (request.Content != null)
				{
					Body = JObject.Parse(await request.Content.ReadAsStringAsync(cancellationToken));
				}

				return new HttpResponseMessage(HttpStatusCode.OK)
				{
					Content = new StringContent(responseJson, Encoding.UTF8, "application/json")
				};
			}
		}

		private static (KiwoomRestApiClient Client, StubHandler Handler) Create(string responseJson)
		{
			var handler = new StubHandler(responseJson);
			var client = new KiwoomRestApiClient(new KiwoomConfiguration
			{
				AppKey = "test-app-key",
				SecretKey = "test-secret-key",
				Token = "test-token",
				HttpClient = new HttpClient(handler) { BaseAddress = new Uri("https://localhost") }
			});

			return (client, handler);
		}

		private const string EmptyOk = """{ "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }""";

		#region Fractional
		[TestCase(KiwoomFractionalMarketType.All, "%")]
		[TestCase(KiwoomFractionalMarketType.Kospi, "1")]
		[TestCase(KiwoomFractionalMarketType.Kosdaq, "0")]
		public async Task GetFractionalAvailableStocks_SendsMarketTypeAndParsesItems(KiwoomFractionalMarketType marketType, string expected)
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{ "stk_cd": "000070", "stk_nm": "삼양홀딩스", "cur_prc": "+60500", "flu_rt": "+0.17", "trde_qty": "848", "pred_pre_sig": "2", "pred_pre": "+100", "jm_sosuyn": "Y" },
						{ "stk_cd": "000080", "stk_nm": "하이트진로", "cur_prc": "+15740", "flu_rt": "+0.19", "trde_qty": "16770", "pred_pre_sig": "2", "pred_pre": "+30", "jm_sosuyn": "Y" }
					],
					"return_code": 0,
					"return_msg": "정상적으로 처리되었습니다"
				}
				""");

			var result = await client.DomesticStock.Fractional.GetAvailableStocksAsync(marketType);
			var item = result.Data!.Items!.First();

			Assert.Multiple(() =>
			{
				Assert.That(handler.Path, Is.EqualTo("/api/dostk/frac"));
				Assert.That(handler.ApiId, Is.EqualTo("ka14640"));
				Assert.That(handler["mrkt_tp"], Is.EqualTo(expected));
				Assert.That(result.ReturnCode, Is.EqualTo(0));
				Assert.That(result.Data.Items!.Count(), Is.EqualTo(2));
				Assert.That(item.StockCode, Is.EqualTo("000070"));
				Assert.That(item.CurrentPrice!.Value, Is.EqualTo(60500m));
				Assert.That(item.CurrentPrice.Direction, Is.EqualTo("+"));
				Assert.That(item.Volume, Is.EqualTo(848m));
				Assert.That(item.FractionalTradeAvailable, Is.EqualTo("Y"));
			});
		}

		[Test]
		public async Task PlaceFractionalBuyOrder_SendsAmountAndParsesOrder()
		{
			var (client, handler) = Create("""
				{ "ord_rqst_no": "000000001", "ord_dt": "20260811", "ord_exct_dt": "20260812", "ord_time_tp": "1", "return_code": 0, "return_msg": "소수점매매 주문신청 입력이 완료되었습니다." }
				""");

			var result = await client.DomesticStock.Fractional.PlaceBuyOrderAsync("005930", 500_000);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14401"));
				Assert.That(handler["stk_cd"], Is.EqualTo("005930"));
				Assert.That(handler["ord_amt"], Is.EqualTo("500000"));
				Assert.That(result.Data!.OrderRequestId, Is.EqualTo("000000001"));
				Assert.That(result.Data.OrderDate, Is.EqualTo(new DateTime(2026, 8, 11)));
				Assert.That(result.Data.OrderExecutionDate, Is.EqualTo(new DateTime(2026, 8, 12)));
				Assert.That(result.Data.OrderTimeType, Is.EqualTo("1"));
			});
		}

		[TestCase(0.1, "0.1")]
		[TestCase(1.5, "1.5")]
		[TestCase(2, "2")]
		[TestCase(0.123456, "0.123456")]
		public async Task PlaceFractionalSellOrder_KeepsFractionalQuantity(decimal quantity, string expected)
		{
			var (client, handler) = Create("""
				{ "ord_rqst_no": "000000004", "ord_dt": "20260812", "ord_exct_dt": "20260812", "ord_time_tp": "2", "return_code": 0, "return_msg": "소수점매매 주문신청 입력이 완료되었습니다." }
				""");

			await client.DomesticStock.Fractional.PlaceSellOrderAsync("005930", quantity);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14402"));
				Assert.That(handler["ord_qty"], Is.EqualTo(expected));
			});
		}

		[Test]
		public async Task CancelFractionalOrder_SendsExecutionDateAndRequestId()
		{
			var (client, handler) = Create("""{ "filler": "", "return_code": 0, "return_msg": "소수점매매 주문신청 취소 완료 되었습니다." }""");

			var result = await client.DomesticStock.Fractional.CancelOrderAsync(new DateTime(2026, 8, 12), "4", "005930");

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14403"));
				Assert.That(handler["ord_exct_dt"], Is.EqualTo("20260812"));
				Assert.That(handler["ord_rqst_no"], Is.EqualTo("4"));
				Assert.That(handler["stk_cd"], Is.EqualTo("005930"));
				Assert.That(result.ReturnCode, Is.EqualTo(0));
			});
		}

		[Test]
		public async Task GetFractionalFilledDistributions_SendsAllFiltersAndParsesItems()
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{
							"cntr_dt": "20260922", "ord_dt": "20260921", "ord_no": "000000001", "stk_cd": "A005930", "stk_nm": "삼성전자",
							"slby_tp": "2", "slby_tp_nm": "매수", "ord_amt": "000000000500000", "ord_qty": "4.343000", "rqst_base_pric": "000000160100",
							"cntr_qty": "4.343000", "cntr_uv": "000000103600", "cntr_amt": "000000449935", "cmsn": "000000000067", "tax": "000000000000",
							"cntr_time": "114102", "ord_time": "165336", "ord_exct_time": "20260922114003", "cncl_yn": "N", "cncl_yn_nm": "미취소",
							"dcpn_proc_yn": "1", "dcpn_proc_yn_nm": "주문집행", "proc_cntn": "주문 집행이 완료되었습니다.", "ord_time_tp": "1"
						}
					],
					"return_code": 0,
					"return_msg": "계좌별 소수점 주문체결 내역이 조회되었습니다."
				}
				""");

			var result = await client.DomesticStock.Fractional.GetFilledDistributionsAsync(new DateTime(2026, 8, 28), new DateTime(2026, 9, 28));
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14404"));
				Assert.That(handler["fr_ord_dt"], Is.EqualTo("20260828"));
				Assert.That(handler["to_ord_dt"], Is.EqualTo("20260928"));
				Assert.That(handler["slby_tp"], Is.EqualTo("%"));
				Assert.That(handler["cncl_yn"], Is.EqualTo("%"));
				Assert.That(handler["mrkt_deal_tp"], Is.EqualTo("%"));
				Assert.That(handler["stk_cd"], Is.EqualTo(""));
				Assert.That(handler["cntr_yn"], Is.EqualTo("%"));
				Assert.That(handler["dcpn_proc_tp"], Is.EqualTo("%"));
				Assert.That(item.TradeDate, Is.EqualTo(new DateTime(2026, 9, 22)));
				Assert.That(item.OrderAmount, Is.EqualTo(500_000m));
				Assert.That(item.OrderQuantity, Is.EqualTo(4.343m));
				Assert.That(item.TradeAmount, Is.EqualTo(449_935m));
				Assert.That(item.Commission, Is.EqualTo(67m));
				Assert.That(item.OrderExecutionTime, Is.EqualTo("20260922114003"));
			});
		}

		[Test]
		public async Task GetFractionalFilledDistributions_SendsSelectedFilters()
		{
			var (client, handler) = Create(EmptyOk);

			await client.DomesticStock.Fractional.GetFilledDistributionsAsync(DateTime.Today, DateTime.Today, KiwoomFractionalSellBuyType.Sell, KiwoomFractionalCancelType.NotCanceled, KiwoomFractionalMarketType.Kosdaq, KiwoomFractionalFilledType.Filled, "005930");

			Assert.Multiple(() =>
			{
				Assert.That(handler["slby_tp"], Is.EqualTo("1"));
				Assert.That(handler["cncl_yn"], Is.EqualTo("N"));
				Assert.That(handler["mrkt_deal_tp"], Is.EqualTo("0"));
				Assert.That(handler["cntr_yn"], Is.EqualTo("Y"));
				Assert.That(handler["stk_cd"], Is.EqualTo("005930"));
			});
		}

		[Test]
		public async Task GetFractionalUnfilledOrders_ParsesItems()
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{ "ord_dt": "20260811", "ord_exct_dt": "20260811", "ord_rqst_no": "000000001", "stk_cd": "A005930", "stk_nm": "삼성전자", "slby_tp": "2", "slby_tp_nm": "모으기매수", "ord_amt": "000000000430000", "ord_qty": "0.000000", "ord_uv": "0000205500", "proc_tp_nm": "주문접수", "proc_cntn": "", "dcpn_proc_tp": "0", "ord_time": "092001", "ord_time_tp": "1" },
						{ "ord_dt": "20260811", "ord_exct_dt": "20260811", "ord_rqst_no": "000000003", "stk_cd": "A000660", "stk_nm": "SK하이닉스", "slby_tp": "2", "slby_tp_nm": "매수", "ord_amt": "000000000500000", "ord_qty": "0.000000", "ord_uv": "0002200000", "proc_tp_nm": "주문접수", "proc_cntn": "", "dcpn_proc_tp": "0", "ord_time": "142208", "ord_time_tp": "4" }
					],
					"return_code": 0,
					"return_msg": "계좌별 소수점 미체결 내역이 조회되었습니다."
				}
				""");

			var result = await client.DomesticStock.Fractional.GetUnfilledOrdersAsync(KiwoomFractionalSellBuyType.Buy, "000660");
			var items = result.Data!.Items!.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14405"));
				Assert.That(handler["slby_tp"], Is.EqualTo("2"));
				Assert.That(handler["stk_cd"], Is.EqualTo("000660"));
				Assert.That(items, Has.Count.EqualTo(2));
				Assert.That(items[0].OrderPrice, Is.EqualTo(205_500m));
				Assert.That(items[0].OrderTime, Is.EqualTo(new TimeSpan(9, 20, 1)));
				Assert.That(items[1].OrderAmount, Is.EqualTo(500_000m));
				Assert.That(items[1].OrderTimeType, Is.EqualTo("4"));
			});
		}

		[TestCase(KiwoomOrderType.Buy, "2")]
		[TestCase(KiwoomOrderType.Sell, "1")]
		public async Task GetFractionalAvailableOrderAmount_MapsOrderType(KiwoomOrderType orderType, string expected)
		{
			var (client, handler) = Create("""{ "buy_alowa": "000095173559", "sell_alowq": "0.000000", "return_code": 0, "return_msg": "조회 완료되었습니다." }""");

			var result = await client.DomesticStock.Fractional.GetAvailableOrderAmountAsync(orderType, "005930");

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14406"));
				Assert.That(handler["slby_tp"], Is.EqualTo(expected));
				Assert.That(result.Data!.BuyAvailableAmount, Is.EqualTo(95_173_559m));
				Assert.That(result.Data.SellAvailableQuantity, Is.EqualTo(0m));
			});
		}

		[TestCase(false, "0")]
		[TestCase(true, "1")]
		public async Task GetFractionalBalances_SendsQueryTypeAndParsesTotals(bool isExcludeDelisted, string expected)
		{
			var (client, handler) = Create("""
				{
					"tot_est_amt": "000000003101974", "tot_book_amt2": "000000002300967", "tot_lspft": "000000000793996", "tot_lspft_ratio": "34.51",
					"result_list": [
						{ "stk_cd": "A000660", "stk_nm": "SK하이닉스", "real_qty": "1.223000", "sell_alowq": "1.223000", "qty": "1.223000", "pred_sellq": "0.000000", "pred_buyq": "0.000000", "tdy_sellq": "0.000000", "tdy_buyq": "0.000000", "avg_prc": "000001468855", "cur_prc": "000002178000", "est_lspft": "000000861289", "est_ratio": "47.95", "book_amt2": "000000001796410", "est_amt": "000000002663694", "cmsn": "000000000668", "tax": "000000005327", "pl_prch_prc": "000001473757", "pred_net_trde_qty": "0.000000", "tdy_net_trde_qty": "0.000000", "cnvt_frcs_qty": "000000000001" },
						{ "stk_cd": "A005930", "stk_nm": "삼성전자", "real_qty": "1.869000", "sell_alowq": "1.869000", "qty": "1.869000", "pred_sellq": "0.000000", "pred_buyq": "0.000000", "tdy_sellq": "0.000000", "tdy_buyq": "0.000000", "avg_prc": "000000269960", "cur_prc": "000000234500", "est_lspft": "-00000067293", "est_ratio": "-13.34", "book_amt2": "000000000504557", "est_amt": "000000000438280", "cmsn": "000000000140", "tax": "000000000876", "pl_prch_prc": "000000270504", "pred_net_trde_qty": "0.000000", "tdy_net_trde_qty": "0.000000", "cnvt_frcs_qty": "000000000001" }
					],
					"return_code": 0,
					"return_msg": "조회가 완료되었습니다."
				}
				""");

			var result = await client.DomesticStock.Fractional.GetBalancesAsync(isExcludeDelisted);
			var items = result.Data!.Items!.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14407"));
				Assert.That(handler["qry_tp"], Is.EqualTo(expected));
				Assert.That(result.Data.TotalEvaluationAmount, Is.EqualTo(3_101_974m));
				Assert.That(result.Data.TotalProfitRate!.Value, Is.EqualTo(34.51m));
				Assert.That(items[0].HoldingQuantity, Is.EqualTo(1.223m));
				Assert.That(items[0].AveragePrice, Is.EqualTo(1_468_855m));
				Assert.That(items[1].EvaluationProfitLoss!.Value, Is.EqualTo(67_293m));
				Assert.That(items[1].EvaluationProfitLoss.Direction, Is.EqualTo("-"));
				Assert.That(items[1].ConversionExpectedQuantity, Is.EqualTo(1m));
			});
		}

		[TestCase(KiwoomFractionalConversionStatus.All, "%")]
		[TestCase(KiwoomFractionalConversionStatus.Waiting, "0")]
		[TestCase(KiwoomFractionalConversionStatus.Completed, "1")]
		[TestCase(KiwoomFractionalConversionStatus.Canceled, "2")]
		public async Task GetFractionalConversions_SendsStatusAndParsesItems(KiwoomFractionalConversionStatus status, string expected)
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{ "rqst_dt": "20260810", "rqst_time": "180003", "seq": "000000007", "stat_tp": "1", "stk_cd": "A005930", "stk_nm": "삼성전자보통주", "cnvt_rqst_qty": "000000000000001", "cnvt_dt": "20260811", "cnvt_time": "040332" }
					],
					"return_code": 0,
					"return_msg": "조회가 완료되었습니다"
				}
				""");

			var result = await client.DomesticStock.Fractional.GetConversionsAsync(new DateTime(2026, 5, 11), new DateTime(2026, 8, 11), status);
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14430"));
				Assert.That(handler["qry_fr_dt"], Is.EqualTo("20260511"));
				Assert.That(handler["qry_to_dt"], Is.EqualTo("20260811"));
				Assert.That(handler["stat_tp"], Is.EqualTo(expected));
				Assert.That(item.RequestDate, Is.EqualTo(new DateTime(2026, 8, 10)));
				Assert.That(item.RequestTime, Is.EqualTo(new TimeSpan(18, 0, 3)));
				Assert.That(item.ConversionRequestQuantity, Is.EqualTo(1m));
				Assert.That(item.ConversionTime, Is.EqualTo(new TimeSpan(4, 3, 32)));
			});
		}

		[Test]
		public async Task GetFractionalOrderAvailability_ParsesFlag()
		{
			var (client, handler) = Create("""{ "dcpn_ord_alow_yn": "Y", "return_code": 0, "return_msg": "조회가 완료되었습니다." }""");

			var result = await client.DomesticStock.Fractional.GetOrderAvailabilityAsync("000660");

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt14641"));
				Assert.That(handler["stk_cd"], Is.EqualTo("000660"));
				Assert.That(result.Data!.FractionalOrderAvailable, Is.EqualTo("Y"));
			});
		}
		#endregion

		#region Reservation Order
		private const string ReservationOrderResponse = """{ "rgst_dt": "20260813", "rgst_seq": "0000010", "return_code": 0, "return_msg": "예약주문 입력이 완료되었습니다." }""";

		[TestCase(KiwoomOrderType.Buy, "kt03311")]
		[TestCase(KiwoomOrderType.Sell, "kt03312")]
		public async Task ReserveOrder_SendsSpecFieldsAndParsesRegistration(KiwoomOrderType orderType, string expectedApiId)
		{
			var (client, handler) = Create(ReservationOrderResponse);

			var result = await client.DomesticStock.Order.ReserveOrderAsync(orderType, KiwoomOrderReservationType.PeriodFixedQuantity, KiwoomOrderDomesticStockExchangeType.Krx, "005930", 1, KiwoomOrderReservationTransactionType.Limit, 300_000, new DateTime(2026, 8, 14), new DateTime(2026, 8, 17));

			Assert.Multiple(() =>
			{
				Assert.That(handler.Path, Is.EqualTo("/api/dostk/ordr"));
				Assert.That(handler.ApiId, Is.EqualTo(expectedApiId));
				Assert.That(handler["rsrv_ord_tp"], Is.EqualTo("3"));
				Assert.That(handler["trde_tp"], Is.EqualTo("00"));
				Assert.That(handler["stk_cd"], Is.EqualTo("005930"));
				Assert.That(handler["ord_qty"], Is.EqualTo("1"));
				Assert.That(handler["ord_uv"], Is.EqualTo("300000"));
				Assert.That(handler["strt_dt"], Is.EqualTo("20260814"));
				Assert.That(handler["end_dt"], Is.EqualTo("20260817"));
				Assert.That(handler["dmst_stex_tp"], Is.EqualTo("KRX"));
				Assert.That(result.Data!.RegisterDate, Is.EqualTo(new DateTime(2026, 8, 13)));
				Assert.That(result.Data.RegisterSequence, Is.EqualTo("0000010"));
			});
		}

		[Test]
		public async Task ReserveOrder_MarketOrderWithoutPriceOrPeriod()
		{
			var (client, handler) = Create(ReservationOrderResponse);

			await client.DomesticStock.Order.ReserveOrderAsync(KiwoomOrderType.Buy, KiwoomOrderReservationType.Normal, KiwoomOrderDomesticStockExchangeType.Nxt, "005930", 3, KiwoomOrderReservationTransactionType.Market);

			Assert.Multiple(() =>
			{
				Assert.That(handler["rsrv_ord_tp"], Is.EqualTo("1"));
				Assert.That(handler["trde_tp"], Is.EqualTo("03"));
				Assert.That(handler["ord_uv"], Is.EqualTo(""));
				Assert.That(handler["strt_dt"], Is.EqualTo(""));
				Assert.That(handler["end_dt"], Is.EqualTo(""));
				Assert.That(handler["dmst_stex_tp"], Is.EqualTo("NXT"));
			});
		}

		[TestCase(KiwoomOrderReservationCreditDealType.SelfLoanBuy, "kt03315", "03")]
		[TestCase(KiwoomOrderReservationCreditDealType.StockLoanRepay, "kt03315", "77")]
		[TestCase(KiwoomOrderReservationCreditDealType.SelfLoanRepay, "kt03316", "33")]
		[TestCase(KiwoomOrderReservationCreditDealType.LoanSellRepay, "kt03316", "88")]
		public async Task ReserveCreditOrder_ChoosesTrByCreditDealType(KiwoomOrderReservationCreditDealType creditDealType, string expectedApiId, string expectedDealType)
		{
			var (client, handler) = Create(ReservationOrderResponse);

			await client.DomesticStock.Order.ReserveCreditOrderAsync(creditDealType, KiwoomOrderReservationType.Normal, KiwoomOrderDomesticStockExchangeType.Krx, "005930", 1, KiwoomOrderReservationTransactionType.ConditionalLimit, new DateTime(2026, 8, 14), 300_000);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo(expectedApiId));
				Assert.That(handler["crd_deal_tp"], Is.EqualTo(expectedDealType));
				Assert.That(handler["crd_loan_dt"], Is.EqualTo("20260814"));
				Assert.That(handler["trde_tp"], Is.EqualTo("05"));
			});
		}

		[Test]
		public async Task CancelReservedOrder_SendsDatesAndSequence()
		{
			var (client, handler) = Create("""{ "return_code": 0, "return_msg": "예약주문취소가 완료되었습니다." }""");

			var result = await client.DomesticStock.Order.CancelReservedOrderAsync(new DateTime(2026, 8, 14), new DateTime(2026, 8, 14), "3", KiwoomOrderReservationType.Normal);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt03313"));
				Assert.That(handler["ord_dt"], Is.EqualTo("20260814"));
				Assert.That(handler["rgst_dt"], Is.EqualTo("20260814"));
				Assert.That(handler["rgst_seq"], Is.EqualTo("3"));
				Assert.That(handler["rsrv_ord_tp"], Is.EqualTo("1"));
				Assert.That(result.ReturnCode, Is.EqualTo(0));
				Assert.That(result.Data, Is.Not.Null);
			});
		}

		[Test]
		public async Task GetDailyReservedOrders_ParsesItems()
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{
							"rsrv_rgst_dt": "20260812", "ord_dt": "20260813", "stk_cd": "", "rgst_seq": "0000003", "rsrv_ord_tp": "1", "stk_nm": "삼성전자", "ord_no": "0000001",
							"slby_tp": "2", "trde_tp": "00", "orig_ord_qty": "0000000001", "accm_cntr_qty": "0000000000", "ord_qty": "0000000001", "ord_uv": "0000299000",
							"strt_dt": "", "end_dt": "", "auto_abnd_yn": "N", "auto_abnd_dt": "", "proc_cntn": "장내매수주문이 완료되었습니다.", "crd_deal_tp": "00", "crd_loan_dt": "",
							"inpt_dt": "20260812", "inpt_time": "164307", "trde_tp_nm": "보통", "rsrv_ord_tp_nm": "일반", "slby_tp_nm": "매수", "crd_deal_tp_nm": "", "dmst_stex_tp_nm": "KRX"
						}
					],
					"return_code": 0,
					"return_msg": "조회가 완료되었습니다."
				}
				""");

			var result = await client.DomesticStock.Order.GetDailyReservedOrdersAsync(new DateTime(2026, 8, 13), KiwoomOrderReservationQueryType.All, KiwoomOrderDomesticStockExchangeType.Krx);
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt03317"));
				Assert.That(handler["ord_dt"], Is.EqualTo("20260813"));
				Assert.That(handler["rsrv_ord_tp"], Is.EqualTo("0"));
				Assert.That(handler["dmst_stex_tp"], Is.EqualTo("KRX"));
				Assert.That(item.ReservationRegisterDate, Is.EqualTo(new DateTime(2026, 8, 12)));
				Assert.That(item.RegisterSequence, Is.EqualTo("0000003"));
				Assert.That(item.OrderPrice, Is.EqualTo(299_000m));
				Assert.That(item.StartDate, Is.Null);
				Assert.That(item.InputTime, Is.EqualTo(new TimeSpan(16, 43, 7)));
				Assert.That(item.DomesticExchangeTypeName, Is.EqualTo("KRX"));
			});
		}

		[TestCase(false, "0")]
		[TestCase(true, "1")]
		public async Task GetReservedOrders_SendsQueryTypeAndParsesItems(bool isUnprocessedOnly, string expected)
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{
							"rsrv_rgst_dt": "20260812", "rgst_seq": "0000003", "rsrv_ord_tp": "1", "slby_tp": "2", "trde_tp": "00", "crd_deal_tp": "00", "crd_loan_dt": "",
							"stk_cd": "A005930", "stk_nm": "삼성전자", "orig_ord_qty": "0000000001", "orig_ord_uv": "0000299000", "strt_dt": "", "end_dt": "",
							"accm_cntr_qty": "0000000000", "abnd_work_time": "", "work_time": "20260812", "ord_qty": "0000000001", "ord_uv": "0000299000",
							"proc_cntn": "미처리", "ord_dt": "20260813", "rgst_dt": "20260813", "trde_tp_nm": "보통", "rsrv_ord_tp_nm": "일반", "slby_tp_nm": "매수",
							"crd_deal_tp_nm": "", "dmst_stex_tp": "KRX", "dmst_stex_tp_nm": "KRX"
						}
					],
					"return_code": 0,
					"return_msg": "조회가 완료되었습니다."
				}
				""");

			var result = await client.DomesticStock.Order.GetReservedOrdersAsync(KiwoomOrderReservationDateType.OrderSendDate, KiwoomOrderReservationQueryType.All, KiwoomOrderDomesticStockExchangeType.Krx, new DateTime(2026, 8, 13), isUnprocessedOnly);
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt03318"));
				Assert.That(handler["base_dt_tp"], Is.EqualTo("0"));
				Assert.That(handler["qry_tp"], Is.EqualTo(expected));
				Assert.That(handler["base_dt"], Is.EqualTo("20260813"));
				Assert.That(handler["rsrv_ord_tp"], Is.EqualTo("0"));
				Assert.That(item.StockCode, Is.EqualTo("A005930"));
				Assert.That(item.OriginalOrderPrice, Is.EqualTo(299_000m));
				Assert.That(item.RegisterDate, Is.EqualTo(new DateTime(2026, 8, 13)));
				Assert.That(item.WorkTime, Is.EqualTo("20260812"));
				Assert.That(item.DomesticExchangeType, Is.EqualTo("KRX"));
			});
		}

		[Test]
		public async Task ModifyReservedOrderPrice_SendsOriginalReservationFields()
		{
			var (client, handler) = Create("""{ "rgst_dt": "20261123", "rgst_seq": "0000092", "return_code": 0, "return_msg": "예약주문 단가정정이 완료되었습니다." }""");

			var result = await client.DomesticStock.Order.ModifyReservedOrderPriceAsync(new DateTime(2026, 11, 23), "92", KiwoomOrderReservationTransactionType.ConditionalLimit, "000320", 70_000, KiwoomOrderReservationType.Normal, KiwoomOrderDomesticStockExchangeType.Krx);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt03320"));
				Assert.That(handler["rgst_dt"], Is.EqualTo("20261123"));
				Assert.That(handler["rgst_seq"], Is.EqualTo("92"));
				Assert.That(handler["trde_tp"], Is.EqualTo("05"));
				Assert.That(handler["ord_uv"], Is.EqualTo("70000"));
				Assert.That(handler["orig_rsrv_ord_tp"], Is.EqualTo("1"));
				Assert.That(result.Data!.RegisterSequence, Is.EqualTo("0000092"));
			});
		}

		[Test]
		public async Task ModifyReservedOrderEndDate_SendsLimitTypeAndPeriod()
		{
			var (client, handler) = Create("""{ "rgst_dt": "20261123", "rgst_seq": "0000094", "return_code": 0, "return_msg": "예약주문 기간정정(연장및축소)이 완료되었습니다." }""");

			await client.DomesticStock.Order.ModifyReservedOrderEndDateAsync(new DateTime(2026, 11, 23), "94", "000320", new DateTime(2026, 11, 23), new DateTime(2026, 11, 27), KiwoomOrderReservationType.PeriodRemaining, KiwoomOrderDomesticStockExchangeType.Nxt);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("kt03321"));
				Assert.That(handler["trde_tp"], Is.EqualTo("00"));
				Assert.That(handler["strt_dt"], Is.EqualTo("20261123"));
				Assert.That(handler["end_dt"], Is.EqualTo("20261127"));
				Assert.That(handler["orig_rsrv_ord_tp"], Is.EqualTo("2"));
				Assert.That(handler["dmst_stex_tp"], Is.EqualTo("NXT"));
			});
		}
		#endregion

		#region RankingInfo
		[Test]
		public async Task GetAfterMarketChangeRateTops_DefaultConditions()
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{ "rank": "1", "stk_cd": "161000_AL", "stk_nm": "애경케미칼", "cur_prc": "+12180", "pred_pre_sig": "2", "pred_pre": "+230", "flu_rt": "+1.92", "sel_req": "5193", "buy_req": "12865", "trde_qty": "171203", "cntr_str": "69.12", "pred_rt": "+100.43", "trde_prica": "2089" },
						{ "rank": "2", "stk_cd": "034310_AL", "stk_nm": "NICE", "cur_prc": "+11790", "pred_pre_sig": "2", "pred_pre": "+210", "flu_rt": "+1.81", "sel_req": "778", "buy_req": "298", "trde_qty": "1", "cntr_str": "36.72", "pred_rt": "-1.38", "trde_prica": "0" }
					],
					"return_code": 0,
					"return_msg": "정상적으로 처리되었습니다"
				}
				""");

			var result = await client.DomesticStock.RankingInfo.GetAfterMarketChangeRateTopsAsync(KiwoomRankingInfoMarketType.All, KiwoomRankingInfoChangeSortType.UpRate, false, KiwoomRankingInfoStockCondition.All, 0, KiwoomRankingInfoCreditCondition.All);
			var items = result.Data!.Items!.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(handler.Path, Is.EqualTo("/api/dostk/rkinfo"));
				Assert.That(handler.ApiId, Is.EqualTo("ka11310"));
				Assert.That(handler["mrkt_tp"], Is.EqualTo("0"));
				Assert.That(handler["qry_tp"], Is.EqualTo("1"));
				Assert.That(handler["updown_incls"], Is.EqualTo("0"));
				Assert.That(handler["stk_tp"], Is.EqualTo("0"));
				Assert.That(handler["trde_qty_tp"], Is.EqualTo("0"));
				Assert.That(handler["crd_tp"], Is.EqualTo("0"));
				Assert.That(handler["pric_tp"], Is.EqualTo("0"));
				Assert.That(handler["pric_cnd_usr"], Is.EqualTo("0"));
				Assert.That(handler["price_cnd_min"], Is.EqualTo(""));
				Assert.That(handler["mac_tp"], Is.EqualTo("0"));
				Assert.That(handler["mac_cnd_usr"], Is.EqualTo("0"));
				Assert.That(handler["trde_prica_tp"], Is.EqualTo("0"));
				Assert.That(handler["trde_prica_cnd_usr"], Is.EqualTo("0"));
				Assert.That(handler["trde_prica_cnd_min_sgin"], Is.EqualTo(""));
				Assert.That(handler["stex_tp"], Is.EqualTo("3"));
				Assert.That(handler.Body.ContainsKey("price_cnd_tp"), Is.False);
				Assert.That(items[0].Rank, Is.EqualTo(1));
				Assert.That(items[0].StockCode, Is.EqualTo("161000_AL"));
				Assert.That(items[0].TradeStrength, Is.EqualTo(69.12m));
				Assert.That(items[0].PreviousDayRate!.Value, Is.EqualTo(100.43m));
				Assert.That(items[1].PreviousDayRate!.Direction, Is.EqualTo("-"));
			});
		}

		[Test]
		public async Task GetAfterMarketChangeRateTops_UserRangeConditions()
		{
			var (client, handler) = Create(EmptyOk);

			await client.DomesticStock.RankingInfo.GetAfterMarketChangeRateTopsAsync(
				KiwoomRankingInfoMarketType.Kosdaq, KiwoomRankingInfoChangeSortType.Flat, true, KiwoomRankingInfoStockCondition.ExcludeEtf, 10_000, KiwoomRankingInfoCreditCondition.CreditShortSale,
				KiwoomRankingInfoPriceCondition.Over10K, KiwoomRankingInfoMarketCapCondition.Over1T, 100_000_000,
				priceRange: new KiwoomRankingInfoRangeCondition { Min = 10_000, Max = 100_000, IsMaxInclusive = false },
				marketCapRange: new KiwoomRankingInfoRangeCondition { Min = 100_000_000_000 },
				transactionAmountRange: new KiwoomRankingInfoRangeCondition { Min = 300_000_000 });

			Assert.Multiple(() =>
			{
				Assert.That(handler["mrkt_tp"], Is.EqualTo("101"));
				Assert.That(handler["qry_tp"], Is.EqualTo("5"));
				Assert.That(handler["updown_incls"], Is.EqualTo("1"));
				Assert.That(handler["stk_tp"], Is.EqualTo("14"));
				Assert.That(handler["trde_qty_tp"], Is.EqualTo("10"));
				Assert.That(handler["crd_tp"], Is.EqualTo("8"));
				Assert.That(handler["pric_tp"], Is.EqualTo("5"));
				Assert.That(handler["mac_tp"], Is.EqualTo("9"));
				Assert.That(handler["trde_prica_tp"], Is.EqualTo("10"));
				Assert.That(handler["pric_cnd_usr"], Is.EqualTo("1"));
				Assert.That(handler["price_cnd_min"], Is.EqualTo("10000"));
				Assert.That(handler["price_cnd_max"], Is.EqualTo("100000"));
				Assert.That(handler["price_cnd_min_sign"], Is.EqualTo("1"));
				Assert.That(handler["price_cnd_max_sign"], Is.EqualTo("0"));
				Assert.That(handler["mac_cnd_usr"], Is.EqualTo("1"));
				Assert.That(handler["mac_cnd_min"], Is.EqualTo("1000"));
				Assert.That(handler["mac_cnd_max"], Is.EqualTo(""));
				Assert.That(handler["trde_prica_cnd_usr"], Is.EqualTo("1"));
				Assert.That(handler["trde_prica_cnd_min"], Is.EqualTo("3"));
				Assert.That(handler["trde_prica_cnd_min_sgin"], Is.EqualTo("1"));
				Assert.That(handler["trde_prica_cnd_max_sign"], Is.EqualTo("1"));
			});
		}

		[Test]
		public async Task GetKrxNxtDisparityRanks_SendsSortAndParsesItems()
		{
			var (client, handler) = Create("""
				{
					"result_list": [
						{ "rank": "1", "stk_cd": "043370_NX", "stk_nm": "피에이치에이", "nxt_cur_prc": "+11420", "nxt_pred_pre_sig": "2", "nxt_pred_pre": "+220", "nxt_flu_rt": "+1.96", "nxt_trde_qty": "4491", "nxt_trde_prica": "49", "krx_cur_prc": "11200", "krx_pred_pre_sig": "3", "krx_pred_pre": "0", "krx_flu_rt": "0.00", "krx_trde_qty": "28456", "krx_trde_prica": "313", "disp_gap": "+220", "disp_rt": "+1.97" },
						{ "rank": "2", "stk_cd": "287840_NX", "stk_nm": "인투셀", "nxt_cur_prc": "+18400", "nxt_pred_pre_sig": "2", "nxt_pred_pre": "+80", "nxt_flu_rt": "+0.44", "nxt_trde_qty": "10922", "nxt_trde_prica": "202", "krx_cur_prc": "-18150", "krx_pred_pre_sig": "5", "krx_pred_pre": "-170", "krx_flu_rt": "-0.93", "krx_trde_qty": "19613", "krx_trde_prica": "362", "disp_gap": "+250", "disp_rt": "+1.38" }
					],
					"return_code": 0,
					"return_msg": "정상적으로 처리되었습니다"
				}
				""");

			var result = await client.DomesticStock.RankingInfo.GetKrxNxtDisparityRanksAsync(KiwoomRankingInfoMarketType.Kosdaq, KiwoomRankingInfoDisparitySortType.Gap, KiwoomRankingInfoTopBottomType.Bottom, new DateTime(2026, 10, 7), true);
			var items = result.Data!.Items!.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("ka11370"));
				Assert.That(handler["mrkt_tp"], Is.EqualTo("101"));
				Assert.That(handler["sort_tp_1"], Is.EqualTo("2"));
				Assert.That(handler["sort_tp_2"], Is.EqualTo("2"));
				Assert.That(handler["dt"], Is.EqualTo("20261007"));
				Assert.That(handler["krx_after_tp"], Is.EqualTo("1"));
				Assert.That(items[0].NxtCurrentPrice!.Value, Is.EqualTo(11_420m));
				Assert.That(items[0].KrxCurrentPrice!.Value, Is.EqualTo(11_200m));
				Assert.That(items[0].DisparityRate!.Value, Is.EqualTo(1.97m));
				Assert.That(items[1].KrxCurrentPrice!.Direction, Is.EqualTo("-"));
				Assert.That(items[1].NxtVolume, Is.EqualTo(10_922m));
			});
		}
		#endregion

		#region Theme
		[Test]
		public async Task GetInfostockSectorComponentStocks_SendsSpecFieldsAndParsesItems()
		{
			var (client, handler) = Create("""
				{
					"flu_rt": "+0.01", "dt_prft_rt": "-1.04",
					"result_list": [
						{ "stk_cd": "357780_AL", "stk_nm": "솔브레인", "cur_prc": "+525000", "flu_sig": "2", "pred_pre": "+8000", "flu_rt": "+1.55", "acc_trde_qty": "6112", "trde_prica": "3170", "sel_bid": "+525000", "sel_req": "180", "buy_bid": "+518000", "buy_req": "350", "dt_prft_rt_n": "+26.51", "mac": "40837" }
					],
					"return_code": 0,
					"return_msg": "정상적으로 처리되었습니다"
				}
				""");

			var result = await client.DomesticStock.Theme.GetInfostockSectorComponentStocksAsync("064", KiwoomThemeStockExchangeType.Unified, 2);
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(handler.Path, Is.EqualTo("/api/dostk/thme"));
				Assert.That(handler.ApiId, Is.EqualTo("ka06550"));
				Assert.That(handler["date_tp"], Is.EqualTo("2"));
				Assert.That(handler["thema_grp_cd"], Is.EqualTo("064"));
				Assert.That(handler["stex_tp"], Is.EqualTo("3"));
				Assert.That(result.Data.PeriodProfitRate!.Direction, Is.EqualTo("-"));
				Assert.That(item.TransactionAmount, Is.EqualTo(3_170m));
				Assert.That(item.PeriodProfitRate!.Value, Is.EqualTo(26.51m));
				Assert.That(item.MarketCap, Is.EqualTo(40_837m));
			});
		}

		[Test]
		public async Task GetInfostockThemeCodes_SendsEmptyBodyAndParsesList()
		{
			var (client, handler) = Create("""
				{
					"return_msg": "정상적으로 처리되었습니다",
					"list": [
						{ "code": "008", "name": "화폐/금융자동화기기(디지털화폐 등)" },
						{ "code": "009", "name": "OLED(유기 발광 다이오드)" },
						{ "code": "012", "name": "반도체 장비" }
					],
					"return_code": 0
				}
				""");

			var result = await client.DomesticStock.Theme.GetInfostockThemeCodesAsync();
			var items = result.Data!.Items!.ToList();

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("ka10106"));
				Assert.That(handler.Body.Count, Is.EqualTo(0));
				Assert.That(items, Has.Count.EqualTo(3));
				Assert.That(items[2].ThemeCode, Is.EqualTo("012"));
				Assert.That(items[2].ThemeName, Is.EqualTo("반도체 장비"));
			});
		}

		[Test]
		public async Task GetInfostockThemeStocks_SendsCodeAndParsesList()
		{
			var (client, handler) = Create("""
				{ "return_msg": "정상적으로 처리되었습니다", "list": [ { "stk_cd": "010580" }, { "stk_cd": "042600" }, { "stk_cd": "0011A0" }, { "stk_cd": "493330" } ], "return_code": 0 }
				""");

			var result = await client.DomesticStock.Theme.GetInfostockThemeStocksAsync("064");

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("ka10107"));
				Assert.That(handler["code"], Is.EqualTo("064"));
				Assert.That(result.Data!.Items!.Select(x => x.StockCode), Is.EqualTo(new[] { "010580", "042600", "0011A0", "493330" }));
			});
		}
		#endregion

		#region StockInfo
		[Test]
		public async Task GetStockInfo_SendsOnlyStockCode()
		{
			var (client, handler) = Create("""{ "stk_cd": "005930", "stk_nm": "삼성전자", "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }""");

			var result = await client.DomesticStock.StockInfo.GetStockInfoAsync("005930");

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("ka10001"));
				Assert.That(handler.Body.Properties().Select(x => x.Name), Is.EqualTo(new[] { "stk_cd" }));
				Assert.That(handler["stk_cd"], Is.EqualTo("005930"));
				Assert.That(result.Data!.StockCode, Is.EqualTo("005930"));
			});
		}

		[TestCase(KiwoomStockInfoTransactionAmountCondition.All, "0")]
		[TestCase(KiwoomStockInfoTransactionAmountCondition.Over30M, "3")]
		[TestCase(KiwoomStockInfoTransactionAmountCondition.Over1B, "100")]
		[TestCase(KiwoomStockInfoTransactionAmountCondition.Over50B, "5000")]
		public async Task GetOpenChangeRates_SendsTransactionAmountCondition(KiwoomStockInfoTransactionAmountCondition condition, string expected)
		{
			var (client, handler) = Create(EmptyOk);

			await client.DomesticStock.StockInfo.GetOpenChangeRatesAsync(KiwoomStockInfoChangeSortType.Open, 0, KiwoomStockInfoMarketType.Kospi, true, KiwoomStockInfoStockCondition.All, KiwoomStockInfoCreditCondition.All, condition, KiwoomStockInfoChangeCondition.Top, KiwoomStockInfoStockExchangeType.Krx);

			Assert.Multiple(() =>
			{
				Assert.That(handler.ApiId, Is.EqualTo("ka10028"));
				Assert.That(handler["trde_prica_cnd"], Is.EqualTo(expected));
			});
		}
		#endregion

		#region Added response fields
		[Test]
		public async Task GetDailyStockPrices_ParsesKrxRegularCloseFields()
		{
			var (client, _) = Create("""
				{
					"daly_stkpc": [
						{
							"date": "20261104", "open_pric": "+226500", "high_pric": "+228000", "low_pric": "-208000", "close_pric": "+221500", "pred_rt": "+2000", "flu_rt": "+0.91",
							"trde_qty": "22248738", "amt_mn": "4802353", "crd_rt": "0.32", "ind": "+3260043", "orgn": "+770856", "for_qty": "--4519938", "frgn": "--3041505", "prm": "--2170948",
							"for_rt": "+46.06", "for_poss": "+46.06", "for_wght": "+46.06", "for_netprps": "--4519938", "orgn_netprps": "+770856", "ind_netprps": "+3260043", "crd_remn_rt": "0.32",
							"krx_after_pric": "-218000", "krx_after_pred_pre_sig": "5", "krx_after_pred_pre": "-1500", "krx_after_flu_rt": "-0.68"
						}
					],
					"return_code": 0,
					"return_msg": "정상적으로 처리되었습니다"
				}
				""");

			var result = await client.DomesticStock.MarketCondition.GetDailyStockPricesAsync("005930", new DateTime(2026, 11, 4), KiwoomMarketConditionAmountQuantityType2.Quantity);
			var item = result.Data!.Items!.Single();

			Assert.Multiple(() =>
			{
				Assert.That(item.KrxRegularClose!.Value, Is.EqualTo(218_000m));
				Assert.That(item.KrxRegularCloseChangeSign, Is.EqualTo("5"));
				Assert.That(item.KrxRegularCloseChange!.Value, Is.EqualTo(1_500m));
				Assert.That(item.KrxRegularCloseChangeRate!.Value, Is.EqualTo(0.68m));
				Assert.That(item.KrxRegularCloseChangeRate.Direction, Is.EqualTo("-"));
			});
		}

		[Test]
		public async Task GetStockInvestorInstitutionCharts_ParsesAccumulatedVolume()
		{
			var (client, _) = Create("""
				{ "stk_invsr_orgn_chart": [ { "dt": "20261209", "cur_prc": "+55000", "pred_pre": "+500", "acc_trde_prica": "1234567", "acc_trde_qty": "22248738", "ind_invsr": "+100" } ], "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }
				""");

			var result = await client.DomesticStock.Chart.GetStockInvestorInstitutionChartsAsync(new DateTime(2026, 12, 9), "005930", KiwoomChartAmountQuantityType.Amount, KiwoomChartTransactionType.Buy, KiwoomChartUnitType.One);

			Assert.That(result.Data!.Items!.Single().AccumulatedVolume, Is.EqualTo(22_248_738m));
		}

		[Test]
		public async Task UsStockDailyAndPeriodCharts_ParseBusinessDate()
		{
			const string json = """
				{ "result_list": [ { "cur_prc": "+250.10", "dt": "20261204", "bus_dt": "20261205" } ], "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }
				""";

			var (dailyClient, _) = Create(json);
			var daily = await dailyClient.UsStock.Chart.GetDailyChartsAsync(KiwoomUsStockChartExchangeType.Nasdaq, "AAPL");
			var (weeklyClient, _) = Create(json);
			var weekly = await weeklyClient.UsStock.Chart.GetWeeklyChartsAsync(KiwoomUsStockChartExchangeType.Nasdaq, "AAPL");

			Assert.Multiple(() =>
			{
				Assert.That(daily.Data!.Items!.Single().BusinessDate, Is.EqualTo(new DateTime(2026, 12, 5)));
				Assert.That(weekly.Data!.Items!.Single().BusinessDate, Is.EqualTo(new DateTime(2026, 12, 5)));
			});
		}

		[Test]
		public async Task UsStockDailyTradesAndPrices_ParseBusinessDate()
		{
			const string json = """
				{ "result_list": [ { "dt": "20261204", "cur_prc": "+250.10", "bus_dt": "20261205" } ], "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }
				""";

			var (tradesClient, _) = Create(json);
			var trades = await tradesClient.UsStock.MarketCondition.GetDailyTradesAsync(KiwoomUsStockMarketConditionExchangeType.Nasdaq, "AAPL");
			var (pricesClient, _) = Create(json);
			var prices = await pricesClient.UsStock.MarketCondition.GetDailyPricesAsync(KiwoomUsStockMarketConditionExchangeType.Nasdaq, "AAPL");

			Assert.Multiple(() =>
			{
				Assert.That(trades.Data!.Items!.Single().BusinessDate, Is.EqualTo(new DateTime(2026, 12, 5)));
				Assert.That(prices.Data!.Items!.Single().BusinessDate, Is.EqualTo(new DateTime(2026, 12, 5)));
			});
		}

		[Test]
		public void UsStockRealtimeTrade_ParsesRegularMarketFields()
		{
			var trade = JsonConvert.DeserializeObject<KiwoomUsStockWebSocketRealtimeTrade>("""
				{ "10": "+251.30", "290": "3", "50001": "20261208", "50900": "+250.10", "50901": "2", "50902": "+1.20", "50903": "+0.48" }
				""")!;

			Assert.Multiple(() =>
			{
				Assert.That(trade.MarketType, Is.EqualTo("3"));
				Assert.That(trade.BusinessDate, Is.EqualTo("20261208"));
				Assert.That(trade.RegularMarketClose!.Value, Is.EqualTo(250.10m));
				Assert.That(trade.RegularMarketChangeSign, Is.EqualTo("2"));
				Assert.That(trade.RegularMarketChange!.Value, Is.EqualTo(1.20m));
				Assert.That(trade.RegularMarketChangeRate!.Value, Is.EqualTo(0.48m));
			});
		}
		#endregion

		#region Exchange type response values (Issue #3)
		private static string ExchangeTypeResponse(string listKey) => $$"""
			{ "{{listKey}}": [ { "stex_tp": "KRX" }, { "stex_tp": "NXT" }, { "stex_tp": "통합" } ], "return_code": 0, "return_msg": "정상적으로 처리되었습니다" }
			""";

		[Test]
		public async Task GetStockTimeProgramTradeTrends_ParsesUnifiedExchangeType()
		{
			var (client, _) = Create(ExchangeTypeResponse("stk_tm_prm_trde_trnsn"));

			var result = await client.DomesticStock.MarketCondition.GetStockTimeProgramTradeTrendsAsync(new DateTime(2026, 12, 10), "005930_AL", KiwoomMarketConditionAmountQuantityType.Amount);

			Assert.That(result.Data!.Items!.Select(x => x.ExchangeType), Is.EqualTo(new KiwoomMarketConditionStockExchangeType?[]
			{
				KiwoomMarketConditionStockExchangeType.Krx,
				KiwoomMarketConditionStockExchangeType.Nxt,
				KiwoomMarketConditionStockExchangeType.Unified
			}));
		}

		[Test]
		public async Task GetStockDailyProgramTradeTrends_ParsesUnifiedExchangeType()
		{
			var (client, _) = Create(ExchangeTypeResponse("stk_daly_prm_trde_trnsn"));

			var result = await client.DomesticStock.MarketCondition.GetStockDailyProgramTradeTrendsAsync(new DateTime(2026, 12, 10), "005930_AL", KiwoomMarketConditionAmountQuantityType.Amount);

			Assert.That(result.Data!.Items!.Last().ExchangeType, Is.EqualTo(KiwoomMarketConditionStockExchangeType.Unified));
		}

		[Test]
		public async Task GetTrades_ParsesUnifiedExchangeType()
		{
			var (client, _) = Create(ExchangeTypeResponse("cntr_infr"));

			var result = await client.DomesticStock.StockInfo.GetTradesAsync("005930_AL");

			Assert.That(result.Data!.Items!.Last().ExchangeType, Is.EqualTo(KiwoomStockInfoStockExchangeType.Unified));
		}

		[Test]
		public async Task GetTodayPreviousDayTrades_ParsesUnifiedExchangeType()
		{
			var (client, _) = Create(ExchangeTypeResponse("tdy_pred_cntr"));

			var result = await client.DomesticStock.StockInfo.GetTodayPreviousDayTradesAsync("005930_AL", KiwoomStockInfoDayType2.Today, KiwoomStockInfoTickMinuteType.Tick, TimeSpan.Zero);

			Assert.That(result.Data!.Items!.Last().ExchangeType, Is.EqualTo(KiwoomStockInfoStockExchangeType.Unified));
		}

		[Test]
		public async Task GetEtfHourlyTrades_ParsesUnifiedExchangeType()
		{
			var (client, _) = Create(ExchangeTypeResponse("etftisl_cntr_array"));

			var result = await client.DomesticStock.Etf.GetHourlyTradesAsync("069500_AL");

			Assert.That(result.Data!.Items!.Last().StockExchangeType, Is.EqualTo(KiwoomEtfStockExchangeType.Unified));
		}

		[TestCase("\"KRX\"", KiwoomMarketConditionStockExchangeType.Krx)]
		[TestCase("\"nxt\"", KiwoomMarketConditionStockExchangeType.Nxt)]
		[TestCase("\" 통합 \"", KiwoomMarketConditionStockExchangeType.Unified)]
		[TestCase("\"3\"", KiwoomMarketConditionStockExchangeType.Unified)]
		[TestCase("2", KiwoomMarketConditionStockExchangeType.Nxt)]
		[TestCase("\"\"", null)]
		[TestCase("null", null)]
		[TestCase("\"UNKNOWN\"", null)]
		[TestCase("\"9\"", null)]
		public void ExchangeTypeConverter_ReadsKiwoomValues(string json, KiwoomMarketConditionStockExchangeType? expected)
		{
			var item = JsonConvert.DeserializeObject<KiwoomMarketConditionGetStockTimeProgramTradeTrendItem>($$"""{ "stex_tp": {{json}} }""")!;

			Assert.That(item.ExchangeType, Is.EqualTo(expected));
		}

		[Test]
		public void ExchangeTypeConverter_WritesKiwoomValues()
		{
			var json = JsonConvert.SerializeObject(new KiwoomMarketConditionGetStockTimeProgramTradeTrendItem { ExchangeType = KiwoomMarketConditionStockExchangeType.Unified });
			var roundTrip = JsonConvert.DeserializeObject<KiwoomMarketConditionGetStockTimeProgramTradeTrendItem>(json)!;

			Assert.Multiple(() =>
			{
				Assert.That(JObject.Parse(json)["stex_tp"]!.Value<string>(), Is.EqualTo("통합"));
				Assert.That(roundTrip.ExchangeType, Is.EqualTo(KiwoomMarketConditionStockExchangeType.Unified));
			});
		}
		#endregion
	}
}
