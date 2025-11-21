using gtfMockServer.Models;

namespace gtfMockServer.Mock;

public class KioskMockDataList
{
    // 1) 초기 정보 (Initial API)
    public List<(InitialRequestDto req, InitialResponseDto res)> initial_list { get; set; }

    // 2) 여권 기반 슬립 조회 (InquirySlip API)
    public List<(inquirySlipListRequestDto req, inquirySlipListResponseDto res)> inquirySlip_list { get; set; }

    // 3) 슬립 등록 (RegisterSlip API)
    public List<(registerSlipRequestDto req, registerSlipResponseDto res)> regSlip_list { get; set; }

    // 4) 환급 가능 여부 조회 (Possibility API)
    public List<(possibilityRequestDto req, possibilityResponseDto res)> possibility_list { get; set; }

    public KioskMockDataList()
    {
        // --------------------------------------------
        // 1) Initial (키오스크 기초 정보)
        // --------------------------------------------
        initial_list = new List<(InitialRequestDto req, InitialResponseDto res)>
        {
            (
                new InitialRequestDto { edi = "01", tml_id = "A1", shop_name = "테스트1" },
                new InitialResponseDto { rc = "0000", rm = "SUCCESS", kiosk_no = "N1", kiosk_type = "T1", refund_limit_amt = "100000" }
            ),
            (
                new InitialRequestDto { edi = "02", tml_id = "A2", shop_name = "테스트2" },
                new InitialResponseDto { rc = "0000", rm = "SUCCESS", kiosk_no = "N2", kiosk_type = "T2", refund_limit_amt = "200000" }
            )
        };


        // --------------------------------------------
        // 2) 여권 정보 기반 슬립 목록 조회
        // --------------------------------------------
        inquirySlip_list = new List<(inquirySlipListRequestDto req, inquirySlipListResponseDto res)>
        {
            (
                new inquirySlipListRequestDto
                {
                    kiosk_no = "N1",
                    kiosk_type = "T1",
                    name = "KAWASE YUI",
                    passport_no = "MJ2904780",
                    nationality_code = "JPN",
                    birthday = "030702",
                    passport_expirdate = "290117",
                    gender_code = "F",
                    input_way_code = "02"
                },
                new inquirySlipListResponseDto
                {
                    rc = "0000",
                    rm = "SUCCESS",
                    passport_serial_no = "P123456789"
                }
            )
        };


        // --------------------------------------------
        // 3) registerSlip (미리 작성한 코드 그대로 삽입)
        // --------------------------------------------
        regSlip_list = new List<(registerSlipRequestDto req, registerSlipResponseDto res)>
        {
            (
                new registerSlipRequestDto
                {
                    kiosk_no = "N1",
                    kiosk_type = "T1",
                    edi = "01",
                    refund_type_code = "02",
                    passport_no = "MJ2904780",
                    nationality_code = "KR",
                    passport_serial_no = "P123456789",
                    qr_data_type = "02",
                    qr_data = "99209288132510291546"
                },
                new registerSlipResponseDto
                {
                    rc = "0000",
                    rm = "SUCCESS",
                    passport_serial_no = "P123456789",
                    rows = "2",
                    slip_list = new List<registerSlipListResponseDto>
                    {
                        new registerSlipListResponseDto
                        {
                            buy_serial_no = "BS202501010001",
                            sell_date = "20250101",
                            sell_time = "142530",
                            total_buy_amt = "150000",
                            total_refund_amt = "12500",
                            qty = "3",
                            total_tax_amt = "25000",
                            slip_status_code = "01",
                            hotel_refund_yn = "N",
                            medi_refund_yn = "N"
                        },
                        new registerSlipListResponseDto
                        {
                            buy_serial_no = "BS202501010002",
                            sell_date = "20250101",
                            sell_time = "143015",
                            total_buy_amt = "280000",
                            total_refund_amt = "21000",
                            qty = "5",
                            total_tax_amt = "42000",
                            slip_status_code = "01",
                            hotel_refund_yn = "Y",
                            medi_refund_yn = "N"
                        }
                    }
                }
            )
        };


        // --------------------------------------------
        // 4) possibility (환급 가능 여부)
        // --------------------------------------------
        possibility_list = new List<(possibilityRequestDto req, possibilityResponseDto res)>
        {
            (
                new possibilityRequestDto
                {
                    kiosk_no = "N1",
                    kiosk_type = "T1",
                    edi = "01",
                    refund_type_code = "02",
                    refund_no = "RF123456",
                    buy_serial_no = "BS202501010001",
                    number_of_slip = "1"
                },
                new possibilityResponseDto
                {
                    rc = "0000",
                    rm = "SUCCESS",
                    refund_no = "RF123456",
                    buy_serial_no = "BS202501010001"
                }
            ),
            (
                new possibilityRequestDto
                {
                    kiosk_no = "N1",
                    kiosk_type = "T1",
                    edi = "01",
                    refund_type_code = "02",
                    refund_no = "RF999999",
                    buy_serial_no = "BS0000000000",
                    number_of_slip = "1"
                },
                new possibilityResponseDto
                {
                    rc = "9999",
                    rm = "NOT POSSIBLE",
                    refund_no = "RF999999",
                    buy_serial_no = "BS0000000000"
                }
            )
        };
    }
}
