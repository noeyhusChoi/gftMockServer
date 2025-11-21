namespace gtfMockServer.Models;

public class wechatRefundRequestDto
{
    public string kiosk_no { get; set; }
    public string kiosk_type { get; set; }
    public string edi { get; set; }
    public string refund_type_code { get; set; }
    public string refund_way_code { get; set; }
    public string refund_no { get; set; }
    public string buy_serial_no { get; set; }
    public string number_of_slip { get; set; }
    public string wechat_mini_barcode { get; set; }
}

public class wechatRefundResponseDto
{
    public string rc { get; set; }
    public string rm { get; set; }
    public string refund_no { get; set; }
    public string total_wechat_refund_amt { get; set; }
}