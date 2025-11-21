using gtfMockServer.Models;
using gtfMockServer.Services;
using Microsoft.AspNetCore.Mvc;

namespace gtfMockServer.Controllers
{
    [ApiController]
    [Route("/")]
    public class ApiController : ControllerBase
    {
        private readonly IApiService _service;
        public ApiController(IApiService service)
        {
            _service = service;
        }

        // AP0001
        [HttpPost("operation/initial")]
        public ActionResult<InitialResponseDto> Initial([FromBody] InitialRequestDto req)
            => Ok(_service.Initial(req));

        // AP0002
        [HttpPost("trc/inquirySlipList")]
        public ActionResult<inquirySlipListResponseDto> InquirySlipList([FromBody] inquirySlipListRequestDto req)
            => Ok(_service.InquirySlipList(req));

        // AP0003
        [HttpPost("trc/registerSlip")]
        public ActionResult<registerSlipResponseDto> RegisterSlip([FromBody] registerSlipRequestDto req)
            => Ok(_service.RegisterSlip(req));

        // AP0004
        [HttpPost("trc/possibility")]
        public ActionResult<possibilityResponseDto> Possibility([FromBody] possibilityRequestDto req)
            => Ok(_service.Possibility(req));
        
        // AP0005
        [HttpPost("trc/rollback")]
        public ActionResult<rollbackResponseDto> Rollback([FromBody] rollbackRequestDto req)
            => Ok(_service.Rollback(req));

        // AP0006
        [HttpPost("refund/alipayConfirm")]
        public ActionResult<alipayConfirmResponseDto> AlipayConfirm([FromBody] alipayConfirmRequestDto req)
        {
            var users = _service.AlipayConfirm(req); // 서비스에서 List만 받음

            var listNo = users.Count; // 1~3
            var response = new Dictionary<string, object>
            {
                ["rc"] = "0000",
                ["rm"] = "정상조회",
                ["list_no"] = listNo.ToString()
            };

            if (listNo > 0)
            {
                response[$"list_{listNo}"] = users;
            }

            return Ok(response);
        }
            
        // AP0007
        [HttpPost("refund/alipayRefund")]
        public ActionResult<alipayRefundResponseDto> Rollback([FromBody] alipayRefundRequestDto req)
            => Ok(_service.AlipayRefund(req));

        // AP0008
        [HttpPost("refund/availability")]
        public ActionResult<availabilityResponseDto> Availability([FromBody] availabilityRequestDto req)
            => Ok(_service.Availability(req));
        
        // AP0009
        [HttpPost("trc/customsResult")]
        public ActionResult<customsResultResponseDto> CustomsResult([FromBody] customsResultRequestDto req)
            => Ok(_service.CustomsResult(req));
        
        // AP0010 
        [HttpPost("trc/customsCancel")]
        public ActionResult<customsCancelResponseDto> CustomsCancel([FromBody] customsCancelRequestDto req)
            => Ok(_service.CustomsCancel(req));
        
        // AP0011
        [HttpPost("refund/depositAmt")]
        public ActionResult<depositAmtResponseDto> DepositAmt([FromBody] depositAmtRequestDto req)
            => Ok(_service.DepositAmt(req));
        
        // AP0012 
        [HttpPost("refund/cardRefund")]
        public ActionResult<cardRefundResponseDto> CardRefund([FromBody] cardRefundRequestDto req)
            => Ok(_service.CardRefund(req));
        
        // AP0013
        [HttpPost("refund/saveMediSign")]
        public ActionResult<saveMediSignResponseDto> SaveMediSign([FromBody] saveMediSignRequestDto req)
            => Ok(_service.SaveMediSign(req));
        
        // AP0014
        [HttpPost("refund/wechatRefund")]
        public ActionResult<wechatRefundResponseDto> WechatRefund([FromBody] wechatRefundRequestDto req)
            => Ok(_service.WechatRefund(req));
    }
}
