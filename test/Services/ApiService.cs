using gtfMockServer.Mock;
using gtfMockServer.Models;

namespace gtfMockServer.Services
{
    public interface IApiService
    {
        // AP0001
        InitialResponseDto Initial(InitialRequestDto req);

        // AP0002
        inquirySlipListResponseDto InquirySlipList(inquirySlipListRequestDto req);

        // AP0003
        registerSlipResponseDto RegisterSlip(registerSlipRequestDto req);

        // AP0004
        possibilityResponseDto Possibility(possibilityRequestDto req);

        // AP0005
        rollbackResponseDto Rollback(rollbackRequestDto req);

        // AP0006
        List<AlipayUserInfo> AlipayConfirm(alipayConfirmRequestDto req);

        // AP0007
        alipayRefundResponseDto AlipayRefund(alipayRefundRequestDto req);

        // AP0008
        availabilityResponseDto Availability(availabilityRequestDto req);

        // AP0009
        customsResultResponseDto CustomsResult(customsResultRequestDto req);

        // AP0010
        customsCancelResponseDto CustomsCancel(customsCancelRequestDto req);

        // AP0011
        depositAmtResponseDto DepositAmt(depositAmtRequestDto req);

        // AP0012
        cardRefundResponseDto CardRefund(cardRefundRequestDto req);

        // AP0013
        saveMediSignResponseDto SaveMediSign(saveMediSignRequestDto req);

        // AP0014
        wechatRefundResponseDto WechatRefund(wechatRefundRequestDto req);
    }

    public class ApiService : IApiService
    {
        private readonly KioskMockDataList _mock;
        public ApiService(KioskMockDataList mock)
        {
            _mock = mock;
        }

        public InitialResponseDto Initial(InitialRequestDto req)
        {
            var match = _mock.initial_list.FirstOrDefault(x =>
                        x.req.edi == req.edi &&
                        x.req.tml_id == req.tml_id &&
                        x.req.shop_name == req.shop_name
 );

            return match.res ?? new InitialResponseDto
            {
                rc = "9999",
                rm = "조회오류",
                kiosk_no = "",
                kiosk_type = "",
                refund_limit_amt = ""
            };
        }

        public inquirySlipListResponseDto InquirySlipList(inquirySlipListRequestDto req)
        {
            var match = _mock.inquirySlip_list.FirstOrDefault(x =>
                        x.req.kiosk_type == req.kiosk_type &&
                        x.req.birthday == req.birthday &&
                        x.req.passport_expirdate == req.passport_expirdate &&
                        x.req.gender_code == req.gender_code &&
                        x.req.input_way_code == req.input_way_code
                        );

            return match.res ?? new inquirySlipListResponseDto
            {
                rc = "9999",
                rm = "조회 오류",
                passport_serial_no = ""
            };
        }

        public registerSlipResponseDto RegisterSlip(registerSlipRequestDto req)
        {
            var match = _mock.regSlip_list.FirstOrDefault(x =>
                        x.req.kiosk_no == req.kiosk_no &&
                        x.req.kiosk_type == req.kiosk_type &&
                        x.req.edi == req.edi &&
                        x.req.refund_type_code == req.refund_type_code &&
                        x.req.passport_serial_no == req.passport_serial_no &&
                        x.req.passport_no == req.passport_no &&
                        x.req.nationality_code == req.nationality_code
                        );

            return match.res ?? new registerSlipResponseDto
            {
                rc = "9999",
                rm = "조회 오류",
                passport_serial_no = "",
                rows = "0",
            };
        }

        public possibilityResponseDto Possibility(possibilityRequestDto req)
        {
            // TODO: 실제 로직/DB/검증 구현
            return new possibilityResponseDto
            {
                rc = "0000",
                rm = "정상조회",
                refund_no = "TEMP_NO",
                buy_serial_no = "TEMP_NO"
            };

        }

        public rollbackResponseDto Rollback(rollbackRequestDto req)
        {
            return new rollbackResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        public List<AlipayUserInfo> AlipayConfirm(alipayConfirmRequestDto req)
        {
            return new List<AlipayUserInfo>
            {
                new AlipayUserInfo() { alipay_login_id = "", alipay_user_id = "", alipay_user_name = "" },
                new AlipayUserInfo() { alipay_login_id = "", alipay_user_id = "", alipay_user_name = "" }
            };
        }

        public alipayRefundResponseDto AlipayRefund(alipayRefundRequestDto req)
        {
            return new alipayRefundResponseDto
            {
                rc = "0000",
                rm = "정상조회",
                refund_no = "TEMP_NO",
                total_alipay_refund_amt = "TEMP_AMT"
            };
        }

        public availabilityResponseDto Availability(availabilityRequestDto req)
        {
            return new availabilityResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        // AP0009
        public customsResultResponseDto CustomsResult(customsResultRequestDto req)
        {
            return new customsResultResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        // AP0010
        public customsCancelResponseDto CustomsCancel(customsCancelRequestDto req)
        {
            return new customsCancelResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        // AP0011
        public depositAmtResponseDto DepositAmt(depositAmtRequestDto req)
        {
            return new depositAmtResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        // AP0012
        public cardRefundResponseDto CardRefund(cardRefundRequestDto req)
        {
            return new cardRefundResponseDto
            {
                rc = "0000",
                rm = "정상조회",
                refund_no = "null"
            };
        }

        // AP0013
        public saveMediSignResponseDto SaveMediSign(saveMediSignRequestDto req)
        {
            if (req.edi == "string")
            {
                return new saveMediSignResponseDto
                {
                    rc = "0001",
                    rm = "오류",
                };
            }

            return new saveMediSignResponseDto
            {
                rc = "0000",
                rm = "정상조회",
            };
        }

        // AP0014
        public wechatRefundResponseDto WechatRefund(wechatRefundRequestDto req)
        {
            return new wechatRefundResponseDto
            {
                rc = "0000",
                rm = "정상조회",
                refund_no = "null",
                total_wechat_refund_amt = "null"
            };
        }
    }
}
