namespace gtfMockServer.Models;

public class saveMediSignRequestDto
{
    public string kiosk_no { get; set; }
    public string kiosk_type { get; set; }
    public string edi { get; set; }
    public string refund_type_code { get; set; }
    public string refund_way_code { get; set; }
    public string buy_serial_no { get; set; }
    public string number_of_slip { get; set; }
    public string sign_img { get; set; }
}

public class saveMediSignResponseDto
{
    public string rc { get; set; }
    public string rm { get; set; }
}