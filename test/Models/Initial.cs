namespace gtfMockServer.Models
{
    public class InitialRequestDto
    {
        public string edi { get; set; }
        public string tml_id { get; set; }
        public string shop_name { get; set; }
    }

    public class InitialResponseDto
    {
        public string rc { get; set; }
        public string rm { get; set; }
        public string kiosk_no { get; set; }
        public string kiosk_type { get; set; }
        public string refund_limit_amt { get; set; }
    }
}
