using PayFlowAPI.Models;
using Newtonsoft.Json;

namespace PayFlowAPI.Negocio
{
    public class RN_PAY
    {
        public PayFlowResponse FastPayResp(PayFlowRequest transactionRequest, string responseBody)
        {
            FastPayResponse? FPR = JsonConvert.DeserializeObject<FastPayResponse>(responseBody);
            PayFlowResponse payFlowResponse;
            payFlowResponse = new PayFlowResponse
            {
                ExternalId = string.Empty,
                Id = FPR.Id,
                Status = "approved",
                Provider = "FastPay",
                GrossAmount = transactionRequest.Amount,
                Fee = (transactionRequest.Amount * (decimal)0.0349)
            };
            payFlowResponse.NetAmount = payFlowResponse.GrossAmount - payFlowResponse.Fee;
            return payFlowResponse;
        }

        public PayFlowResponse SecurePayResp(PayFlowRequest transactionRequest, string responseBody)
        {
            SecurePayResponse? SPR = JsonConvert.DeserializeObject<SecurePayResponse>(responseBody);
            PayFlowResponse payFlowResponse;
            payFlowResponse = new PayFlowResponse
            {
                ExternalId = string.Empty,
                Id = SPR.TransactionId,
                Status = "approved",
                Provider = "SecurePay",
                GrossAmount = transactionRequest.Amount,
                Fee = (transactionRequest.Amount * (decimal)0.0299) + (decimal)0.4
            };
            payFlowResponse.NetAmount = payFlowResponse.GrossAmount - payFlowResponse.Fee;
            return payFlowResponse;
        }
    }
}
