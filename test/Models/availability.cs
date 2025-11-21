namespace gtfMockServer.Models;

public class availabilityRequestDto
{
    public string kiosk_no { get; set; }
    public string kiosk_type { get; set; }
    public string edi { get; set; }
    public string refund_no { get; set; }
    public string refund_type_code { get; set; }
    public string card_no { get; set; }
}

public class availabilityResponseDto
{
    public string rc { get; set; }
    public string rm { get; set; }
}