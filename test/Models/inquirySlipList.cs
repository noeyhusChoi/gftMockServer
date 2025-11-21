namespace gtfMockServer.Models
{
    public class inquirySlipListRequestDto
    {
        public string kiosk_no { get; set; }
        public string kiosk_type { get; set; }
        public string name { get; set; }
        public string passport_no { get; set; }
        public string nationality_code { get; set; }
        public string birthday { get; set; }
        public string passport_expirdate { get; set; }
        public string gender_code { get; set; }
        public string input_way_code { get; set; }
    }

    public class inquirySlipListResponseDto
    {
        public string rc { get; set; }
        public string rm { get; set; }
        public string passport_serial_no { get; set; }
    }
}
