namespace gtfMockServer.Models;

public class alipayConfirmRequestDto
{
    public string kiosk_no{ get; set; }
    public string kiosk_type{ get; set; }
    public string edi{ get; set; }
    public string refund_type_code{ get; set; }
    public string refund_way_code{ get; set; }
    public string alipay_send_type{ get; set; }
    public string alipay_id{ get; set; }
}

public class alipayConfirmResponseDto
{
        public string rc{ get; set; }
        public string rm{ get; set; }
        public string list_no{ get; set; }
        public List<AlipayUserInfo> list_1{ get; set; }
        public List<AlipayUserInfo> list_2{ get; set; }
        public List<AlipayUserInfo> list_3{ get; set; }
}

public class AlipayUserInfo
{
	public string alipay_user_name { get; set; }
	public string alipay_user_id { get; set; }
	public string alipay_login_id { get; set; }
}