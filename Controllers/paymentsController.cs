using Microsoft.AspNetCore.Mvc;
using PayFlowAPI.Models;
using System.Text;
using Newtonsoft.Json;
using PayFlowAPI.Negocio;

namespace PayFlowAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class paymentsController : ControllerBase
    {
        public async Task<IActionResult> ProcessTransactionAsync([FromBody] PayFlowRequest transactionRequest)
        {
            var _httpClient = new HttpClient();
            RN_PAY oResponse = new RN_PAY();

            if (transactionRequest == null || transactionRequest.Amount <= 0)
            {
                return BadRequest("Dados da transação inválidos.");
            }
            if (transactionRequest.Amount < 100)
            {
                var response = FastPayResp(transactionRequest);
                string? responseBody;
                HttpResponseMessage? Msg;
                try
                {
                    Msg = response.Result;
                }
                catch (Exception ex)
                {
                    Msg = null;
                }
                if (Msg != null)
                {
                    responseBody = await Msg.Content.ReadAsStringAsync();
                    PayFlowResponse pfr = RespostaFastPay(transactionRequest, responseBody);
                    return Ok(pfr);
                }
                else
                {
                    response = SecurePayResp(transactionRequest);
                    try
                    {
                        Msg = response.Result;
                    }
                    catch (Exception ex)
                    {
                        Msg = null;
                    }
                    if (Msg != null)
                    {
                        Msg = response.Result;
                        responseBody = await Msg.Content.ReadAsStringAsync();
                        PayFlowResponse pfr = RespostaSecurePay(transactionRequest, responseBody);
                        return Ok(pfr);
                    }
                    else
                    {
                        return StatusCode((int)-1, "Não foi possível processar a transação.");
                    }
                }
            }
            else
            {
                var response = SecurePayResp(transactionRequest);
                string? responseBody;
                HttpResponseMessage? Msg;
                try
                {
                    Msg = response.Result;
                }
                catch (Exception ex)
                {
                    Msg = null;
                }
                if (Msg != null)
                {
                    Msg = response.Result;
                    responseBody = await Msg.Content.ReadAsStringAsync();
                    PayFlowResponse pfr = RespostaSecurePay(transactionRequest, responseBody);
                    return Ok(pfr);
                }
                else
                {
                    response = FastPayResp(transactionRequest);
                    try
                    {
                        Msg = response.Result;
                    }
                    catch (Exception ex)
                    {
                        Msg = null;
                    }
                    if (Msg != null)
                    {
                        Msg = response.Result;
                        responseBody = await Msg.Content.ReadAsStringAsync();
                        PayFlowResponse pfr = RespostaFastPay(transactionRequest, responseBody);
                        return Ok(pfr);
                    }
                    else
                    {
                        return StatusCode((int)-1, "Não foi possível processar a transação.");
                    }
                }
            }
        }
        private PayFlowResponse RespostaFastPay(PayFlowRequest transactionRequest, string responseBody)
        {
            RN_PAY oResponse = new RN_PAY();
            PayFlowResponse payFlowResponse;
            FastPayResponse? SPR = JsonConvert.DeserializeObject<FastPayResponse>(responseBody);
            payFlowResponse = oResponse.FastPayResp(transactionRequest, responseBody);
            return payFlowResponse;
        }
        private PayFlowResponse RespostaSecurePay(PayFlowRequest transactionRequest, string responseBody)
        {
            RN_PAY oResponse = new RN_PAY();
            PayFlowResponse payFlowResponse;
            SecurePayResponse? SPR = JsonConvert.DeserializeObject<SecurePayResponse>(responseBody);
            payFlowResponse = oResponse.SecurePayResp(transactionRequest, responseBody);
            return payFlowResponse;
        }
        public static async Task<HttpResponseMessage> FastPayResp(PayFlowRequest transactionRequest)
        {
            var _httpClient = new HttpClient();
            // Serializa a requisição para JSON
            FastPayRequest TR = new FastPayRequest
            {
                TransactionAmount = transactionRequest.Amount,
                Currency = transactionRequest.Currency,
                Description = "Compra via FastPay",
                Installments = 1,
                Payer = new Payer { Email = "cliente@teste.com" }
            };
            var json = JsonConvert.SerializeObject(TR);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Chama a outra WebAPI
            var response = await _httpClient.PostAsync("https://localhost:7278/api/transaction", content);
            return response;
        }
        public static async Task<HttpResponseMessage> SecurePayResp(PayFlowRequest transactionRequest)
        {
            var _httpClient = new HttpClient();
            // Serializa a requisição para JSON
            SecurePayRequest TR = new SecurePayRequest
            {
                AmountCents = (int)transactionRequest.Amount * 100,
                CurrencyCode = "BRL",
                ClientReference = "ORD-20251022"
            };
            var json = JsonConvert.SerializeObject(TR);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Chama a outra WebAPI
            var response = await _httpClient.PostAsync("https://localhost:7287/api/Transactions", content);
            return response;
        }
    }
}
