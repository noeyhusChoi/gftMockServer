namespace gtfMockServer.Models
{
    public class registerSlipRequestDto
    {
        public string kiosk_no { get; set; }
        public string kiosk_type { get; set; }
        public string edi { get; set; }
        public string refund_type_code { get; set; }
        public string passport_no { get; set; }
        public string nationality_code { get; set; }
        public string passport_serial_no { get; set; }
        public string qr_data_type { get; set; }
        public string qr_data { get; set; }
    }

    public class registerSlipResponseDto
    {
        public string rc { get; set; }
        public string rm { get; set; }
        public string passport_serial_no { get; set; }
        public string rows { get; set; }

        public List<registerSlipListResponseDto> slip_list { get; set; } = new List<registerSlipListResponseDto>();

    }

    public class registerSlipListResponseDto
    {
        public string buy_serial_no { get; set; }
        public string sell_date { get; set; }
        public string sell_time { get; set; }
        public string total_buy_amt { get; set; }
        public string total_refund_amt { get; set; }
        public string qty { get; set; }
        public string total_tax_amt { get; set; }
        public string slip_status_code { get; set; }
        public string hotel_refund_yn { get; set; }
        public string medi_refund_yn { get; set; }
    }
}