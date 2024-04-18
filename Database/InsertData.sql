use Data_TinTuc_Mobifone
go
-- Nhập dữ liệu danh mục
insert into DanhMuc(TenDanhMuc, SoChuDe, HienThi) values (N'DỊCH VỤ DI ĐỘNG', 6, 0);
insert into DanhMuc(TenDanhMuc, SoChuDe, HienThi) values (N'HỖ TRỢ KHÁCH HÀNG', 5, 0);
insert into DanhMuc(TenDanhMuc, SoChuDe, HienThi) values (N'KHUYẾN MẠI', 4, 1);
insert into DanhMuc(TenDanhMuc, SoChuDe, HienThi) values (N'TUYỂN DỤNG', 5, 1);
go
-- nhập dữ liệu chủ đề
go
--Dịch vụ di động
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Loại Thuê Bao', 2, 0, 1, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Gói Cước', 0, 0, 1, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Gói Data', 0, 0, 1, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Dịch Vụ', 0, 0, 1, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HIenThi) values (N'Chọn Số', 0, 0,  1, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HIenThi) values (N'Dịch Vụ Quốc Tế', 0, 0, 1, 1);

-- Hỗ trợ khách hàng
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Kết Nối Dài Lâu', 0, 0, 2, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Câu Hỏi Thường Gặp', 0, 0, 2, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Gửi Phản Ánh', 0, 0, 2, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Tìm Kiếm Cửa Hàng', 0, 0, 2, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Chuyển Mạng Giữ Số', 0, 0,  2, 1);

-- Khuyễn mại
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Tin Khuyến Mại', 0, 0, 3, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Thông Tin Trúng Thưởng', 0, 0, 3, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Tra Cứu Mã/Giải Thưởng', 0, 0, 3, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Mobifone Shop', 0, 0, 3, 1);

-- Tuyển dụng
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Nhân Sự', 0, 0, 4, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Kế Toán', 0, 0, 4, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Nhân Viên Bán Hàng', 0, 0, 4, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Nhân Viên Hỗ Trợ', 0, 0, 4, 1);
insert into ChuDe(TenChuDe, SoBaiViet, LuotXem, MaDanhMuc, HienThi) values (N'Giữ Kho', 0, 0, 4, 1);

-- Nhập dữ liệu quyền
go
insert into Quyen(TenQuyen) values (N'Ban Quản Trị');
insert into Quyen(TenQuyen) values (N'Người Dùng');
go
-- Người dùng ban quản trị (admin)
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('admin', '123456', N'Ban Quản', N'Trị', 0, '02/05/1999', 0, default, 0, 0, 1);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('quantri', '123456', N'Quản', N'Trị', 0, '02/01/1995', 0, default, 0, 0, 1);

-- Người dùng thành viên
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('DoanY', '123456', N'Đoàn', N'Ý', 0, '07/07/2000', 0,default, 0, 0, 2);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('thang', '123456', N'Cao', N'Thắng', 0, '07/07/2000', 0,default, 0, 0, 2);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('nhung', '123456', N'Thùy', N'Nhung', 1, '12/11/1995', 0,default, 0, 0, 2);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('trang', '123456', N'Kiều', N'Trang', 1, '12/12/1982', 0,default, 0, 0, 2);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('AnhThang', '123456', N'Anh', N'Thắng', 0, '11/11/1979', 0,default, 0, 0, 2);
insert into NguoiDung(TaiKhoan, MatKhau, Ho, Ten, GioiTinh, NgaySinh, TrangThai, HinhAnh, DiemThanhTich, SoBaiViet, MaQuyen) 
values ('minh', '123456', N'Trần Ngọc', N'Minh', 0, '05/05/1992', 0,default, 0, 0, 2);
go
insert into ViPham(NoiDungViPham, TaiKhoan) values (N'Đăng bài viết sai chủ đề', 'minh');
insert into ViPham(NoiDungViPham, TaiKhoan) values (N'Bình luận bêu xấu admin', 'minh');
insert into ViPham(NoiDungViPham, TaiKhoan) values (N'Không hoạt động đóng góp ý kiến cho diễn đàn', 'thang');
insert into ViPham(NoiDungViPham, TaiKhoan) values (N'Đăng bài viết dùng từ genz, teencode', 'DoanY');
insert into ViPham(NoiDungViPham, TaiKhoan) values (N'Bình luận ảnh không liên quan đến chủ đề bài viết lập trình c', 'nhung');
go
-- Nhập dữ liệu cho bài viết
--insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
--values (N'TenBaiViet', N'NoiDung', '01/01/2021', '01/01/2021', 0, 5, 5, 20, 1, 'taikhoan');

--insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
--values (N'Mình code chức năng thêm mới bài viết nhưng bị lỗi không thêm được? Anh chị nào giúp em với ạ! ', N'NoiDung', '01/01/2021', '01/01/2021', 0, 5, 5, 20, 1, 'Minh')

go
insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
values (
N'Thư mời quan tâm truyền thông, quảng cáo sản phẩm, dịch vụ, gói cước, CTKM… trên hệ thống Google năm 2024', 
N'<p><strong>K&iacute;nh gửi</strong>: Qu&yacute; C&ocirc;ng ty</p>

<p><strong>Tổng c&ocirc;ng ty Viễn th&ocirc;ng MobiFone</strong>&nbsp;c&oacute; nhu cầu truyền th&ocirc;ng, quảng c&aacute;o c&aacute;c sản phẩm, dịch vụ, g&oacute;i cước, chương tr&igrave;nh khuyến mại,&hellip; tr&ecirc;n hệ thống Google trong năm 2024.</p>

<p>Ch&uacute;ng t&ocirc;i rất mong qu&yacute; c&ocirc;ng ty ch&agrave;o gi&aacute; cho mặt h&agrave;ng với c&aacute;c nội dung sau:</p>

<p><strong>1. Y&ecirc;u cầu c&ocirc;ng việc:</strong></p>

<ul>
	<li>X&acirc;y dựng kế hoạch quảng c&aacute;o ph&ugrave; hợp với đối tượng, nội dung v&agrave; mục ti&ecirc;u của từng chiến dịch.</li>
	<li>Tối ưu đối tượng mục ti&ecirc;u: Sử dụng dữ liệu người d&ugrave;ng v&agrave; chọn đối tượng mục ti&ecirc;u ph&ugrave; hợp với chiến dịch tr&ecirc;n c&aacute;c nền tảng.</li>
	<li>Thiết kế banner, bi&ecirc;n tập nội dung tối ưu cho từng nền tảng v&agrave; ph&ugrave; hợp với nội dung chiến dịch/đối tượng mục ti&ecirc;u.</li>
	<li>Tối ưu từ kh&oacute;a, nội dung adtext để chiến dịch đạt hiệu quả cao nhất.</li>
	<li>Vị tr&iacute; của quảng c&aacute;o ở ph&iacute;a tr&ecirc;n trang t&igrave;m kiếm (đối với quảng c&aacute;o Google Search).</li>
	<li>Banner phải đặt tr&ecirc;n b&aacute;o điện tử nằm trong top 500 website tại Việt Nam theo xếp hạng của c&aacute;c trang thống k&ecirc; uy t&iacute;n (similarweb, alexa&hellip;) v&agrave; phải l&agrave; trang ch&iacute;nh thống, c&oacute; giấy ph&eacute;p hoạt động, kh&ocirc;ng c&oacute; nội dung kh&ocirc;ng ph&ugrave; hợp hoặc phản cảm.</li>
</ul>

<p><strong>2. Nội dung b&aacute;o gi&aacute;:</strong></p>

<table border="1" cellpadding="0" cellspacing="0">
	<tbody>
		<tr>
			<td rowspan="2">
			<p><strong>STT</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>HẠNG MỤC</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>Y&Ecirc;U CẦU</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>ĐƠN VỊ T&Iacute;NH</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>SỐ LƯỢNG</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>ĐƠN GI&Aacute; (VNĐ)</strong></p>
			</td>
			<td rowspan="2">
			<p><strong>TH&Agrave;NH TIỀN (VNĐ)</strong></p>
			</td>
			<td>
			<p>&nbsp;</p>
			</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>
			<p>1</p>
			</td>
			<td>
			<p>Google Lookup</p>
			</td>
			<td>
			<p>- Quảng c&aacute;o xuất hiện tr&ecirc;n trang t&igrave;m kiếm của Google (<a href="https://www.google.com/">https://www.google.com/</a>;&nbsp;<a href="https://www.google.com.vn/">https://www.google.com.vn/</a></p>
			</td>
			<td>
			<p>Click</p>
			</td>
			<td>
			<p>300.000</p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>
			<p>2</p>
			</td>
			<td>
			<p>Google Banner Network</p>
			</td>
			<td>
			<p>- Banner hiển thị tr&ecirc;n cả PC v&agrave; Mobile, tr&ecirc;n c&aacute;c website ch&iacute;nh thống</p>
			</td>
			<td>
			<p>Click</p>
			</td>
			<td>
			<p>195.000</p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>
			<p>3</p>
			</td>
			<td>
			<p>Google Re-Engage</p>
			</td>
			<td>
			<p>-Tiếp cận kh&aacute;ch h&agrave;ng đ&atilde; từng tiếp cận website</p>
			</td>
			<td>
			<p>Click</p>
			</td>
			<td>
			<p>85.000</p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>&nbsp;</td>
			<td colspan="2">
			<p><strong>TỔNG</strong></p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>&nbsp;</td>
			<td colspan="2">
			<p><strong>VAT (8%)</strong></p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
		<tr>
			<td>&nbsp;</td>
			<td colspan="2">
			<p><strong>TỔNG Đ&Atilde; BAO GỒM VAT</strong></p>
			</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
			<td>&nbsp;</td>
		</tr>
	</tbody>
</table>

<p><strong>3. Thời gian gửi b&aacute;o gi&aacute;</strong>: Chậm nhất đến hết 5 ng&agrave;y kể từ ng&agrave;y đăng.</p>

<p><strong>4. Địa chỉ nhận b&aacute;o gi&aacute;:&nbsp;</strong>Ban Truyền th&ocirc;ng, Tổng c&ocirc;ng ty Viễn th&ocirc;ng MobiFone - Số 01 phố Phạm Văn Bạch, phường Y&ecirc;n H&ograve;a, quận Cầu Giấy, th&agrave;nh phố H&agrave; Nội, Việt Nam, Điện thoại :&nbsp; 024.37823104.</p>
',
'08/04/2024',
'08/04/2024',
0, 
5, 
3, 
20, 
15, 
'DoanY');
insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
values (
N'Trọn gói Data - Thả ga gom quà', 
N'<p><em>Trong th&aacute;ng 3 n&agrave;y, MyPoint triển khai&nbsp;si&ecirc;u khuyến mại: t&iacute;ch ngay 5% gi&aacute; trị g&oacute;i cước, nhận phiếu qu&agrave; tặng tới 50K khi đăng k&yacute;&nbsp;tại MyPoint.</em></p>

<p>Tiếp nối c&aacute;c chương tr&igrave;nh khuyến mại đặc sắc từ th&aacute;ng 2, MyPoint tiếp tục triển khai chương tr&igrave;nh t&iacute;ch điểm g&oacute;i cước v&agrave; tặng phiếu giảm gi&aacute; Shopee, B&aacute;ch H&oacute;a Xanh cho kh&aacute;ch h&agrave;ng đăng k&yacute; g&oacute;i cước tr&ecirc;n MyPoint - Ứng dụng t&iacute;ch điểm đổi qu&agrave; do MobiFone đồng s&aacute;ng lập.</p>

<p><img alt="" src="https://api.mobifone.vn/images/notifications/1711016142270_3505x324.png" />&nbsp;</p>

<p>Theo đ&oacute;, đẩy th&ecirc;m những gi&aacute; trị gia tăng cho dịch vụ viễn th&ocirc;ng, MobiFone triển khai c&aacute;c chương tr&igrave;nh khuyến mại g&oacute;i cước thường xuy&ecirc;n h&agrave;ng th&aacute;ng. Trong th&aacute;ng 3, kh&aacute;ch h&agrave;ng mua g&oacute;i cước tr&ecirc;n ứng dụng MyPoint sẽ được nhận ưu đ&atilde;i: T&iacute;ch 5% điểm MyPoint tr&ecirc;n gi&aacute; trị g&oacute;i cước MXH120, KC90, PT70, V90. Tặng 30.000Đ - 50.000Đ Voucher Shopee/ B&aacute;ch H&oacute;a Xanh cho kh&aacute;ch h&agrave;ng may mắn khi đăng k&yacute; bất kỳ g&oacute;i cước d&agrave;i hạn tr&ecirc;n MyPoint.<br />
Điểm MyPoint c&oacute; thể được sử dụng linh hoạt để đổi d&ugrave;ng như tiền mặt cho c&aacute;c dịch vụ viễn th&ocirc;ng hoặc voucher giảm gi&aacute; triền trực tiếp tr&ecirc;n h&oacute;a đơn từ hơn 300 thương hiệu đối t&aacute;c (1 điểm MyPoint = 1 VNĐ). Ngo&agrave;i ra, kh&aacute;ch h&agrave;ng c&oacute; thể dễ d&agrave;ng t&iacute;ch lũy điểm MyPoint từ việc nạp thẻ, mua sắm online.</p>

<p>Chương tr&igrave;nh &aacute;p dụng từ ng&agrave;y 14/03 - 25/03/2024.&nbsp;</p>

<p>H&igrave;nh thức đăng k&yacute; g&oacute;i cước: PTE [khoảng c&aacute;ch] T&Ecirc;N G&Oacute;I CƯỚC gửi 9084. V&iacute; dụ: Đăng k&yacute; g&oacute;i cước KC90, soạn c&uacute; ph&aacute;p: PTE KC90 gửi 9084.</p>

<p>Ứng dụng MyPoint:&nbsp;<a href="https://bit.ly/webMyPoint">https://bit.ly/webMyPoint</a>.&nbsp;</p>

<p>Hotline: 1900 599863</p>
',
'09/04/2024',
'09/04/2024',
0, 
5, 
3, 
20, 
14, 
'DoanY');
insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
values (
N'MobiFone bổ sung thêm 03 sân golf cho Hội Viên', 
N'<p>Với hệ thống gần 40 s&acirc;n golf trải d&agrave;i khắp Việt Nam, hội vi&ecirc;n Kết Nối D&agrave;i L&acirc;u c&oacute; thể dễ d&agrave;ng tiếp cận của ưu đ&atilde;i của chương tr&igrave;nh. Từ năm 2024, MobiFone tiếp tục bổ sung th&ecirc;m ưu đ&atilde;i tại 3 s&acirc;n golf d&agrave;nh cho Hội vi&ecirc;n cao cấp Kết Nối D&agrave;i L&acirc;u.</p>

<p><strong>Dragon Golf Links</strong>&nbsp;được x&acirc;y dựng ở khu vực &ldquo;đắc địa&rdquo; trong quần thể&nbsp;khu du lịch Đồi Rồng. Nằm ở ph&iacute;a Nam b&aacute;n đảo Đồ Sơn, s&acirc;n golf Đồi Rồng tận dụng được vẻ đẹp &ldquo;sơn thủy hữu t&igrave;nh&rdquo; hiếm c&oacute; kh&ocirc;ng thể sao ch&eacute;p. Ph&iacute;a Đ&ocirc;ng v&agrave; ph&iacute;a T&acirc;y được bao bọc bởi c&aacute;nh rừng ngập mặn xanh tươi. Lưng tựa v&agrave;o n&uacute;i Rồng uy nghi, h&ugrave;ng vĩ. Từ tr&ecirc;n cao nh&igrave;n xuống, s&acirc;n golf như Rồng bay uốn lượn đang ki&ecirc;u h&atilde;nh vươn m&igrave;nh hướng ra biển lớn.&nbsp;</p>

<p><strong>B&agrave; N&agrave; Hills Golf Club</strong>&nbsp;được thiết kế bởi g&ocirc;n thủ huyền thoại Luke Donald v&agrave; quản l&yacute; bởi tập đo&agrave;n IMG, nằm tọa lạc ngay dưới ch&acirc;n N&uacute;i B&agrave; N&agrave;, Duy&ecirc;n hải miền Trung Việt Nam v&agrave; chỉ c&aacute;ch trung t&acirc;m th&agrave;nh phố Đ&agrave; Nẵng 30 ph&uacute;t di chuyển. S&acirc;n g&ocirc;n xuất sắc n&agrave;y nằm giữa những d&atilde;y n&uacute;i tr&ugrave;ng điệp, l&agrave; s&acirc;n g&ocirc;n 18 hố với số gậy ti&ecirc;u chuẩn 72. B&agrave; N&agrave; Hills Golf Club mang đến cảm gi&aacute;c chinh phục, h&acirc;n hoan v&agrave; h&aacute;o hức cho mọi g&ocirc;n thủ. Với 5 điểm ph&aacute;t b&oacute;ng kh&aacute;c nhau, B&agrave; N&agrave; Hills Golf Club l&agrave; s&acirc;n chơi l&yacute; tưởng cho c&aacute;c g&ocirc;n thủ ở mọi cấp độ</p>

<p>Tồn tại hơn 27 năm, c&oacute; thể n&oacute;i&nbsp;<strong>s&acirc;n golf S&ocirc;ng B&eacute;</strong>&nbsp;l&agrave; một trong những s&acirc;n golf l&acirc;u đời nhất tại B&igrave;nh Dương. Kh&ocirc;ng chỉ vậy, đ&acirc;y c&ograve;n l&agrave; s&acirc;n golf đầu ti&ecirc;n được Hiệp hội Golf Mỹ v&agrave; Hiệp hội Golf Singapore c&ocirc;ng nhận đạt chuẩn quốc tế đầu ti&ecirc;n của Việt Nam. Những hố c&aacute;t, rừng c&acirc;y v&agrave; b&atilde;i cỏ nhấp nh&ocirc; với c&aacute;c golfer m&agrave; n&oacute;i ch&iacute;nh l&agrave; một th&aacute;ch thức mang t&iacute;nh chinh phục. Đặc biệt l&agrave; s&acirc;n Desert Course độc lạ v&agrave; cực đẹp được c&aacute;c golfer chuy&ecirc;n nghiệp đ&aacute;nh gi&aacute; rất cao. Từ sự hiện đại, đạt chuẩn quốc tế đến thi&ecirc;n nhi&ecirc;n h&agrave;i h&ograve;a đ&atilde; tạo n&ecirc;n một khung cảnh v&ocirc; c&ugrave;ng ấn tượng, đ&aacute;ng để trải nghiệm.</p>

<p>Hội vi&ecirc;n&nbsp;<strong>hạng V&agrave;ng v&agrave; Kim cương</strong>&nbsp;của MobiFone khi đến với&nbsp;c&aacute;c s&acirc;n golf tr&ecirc;n n&oacute;i ri&ecirc;ng v&agrave; hệ thống hơn 30 s&acirc;n golf n&oacute;i chung của MobiFone&nbsp;sẽ được hưởng ưu đ&atilde;i đặc biệt giảm gi&aacute; 500.000 đồng/ một lần đ&aacute;nh&nbsp;golf, tổng số&nbsp;lần hưởng ưu đ&atilde;i l&ecirc;n đến 12 lần/năm.</p>

<p>Hội vi&ecirc;n chỉ cần nhắn tin&nbsp;<strong>LK_GOLF_Email</strong>&nbsp;của Hội vi&ecirc;n gửi đến&nbsp;<strong>9237</strong>&nbsp;hoặc sử dụng tiện &iacute;ch tr&ecirc;n ứng dụng&nbsp;<strong>My MobiFone</strong>&nbsp;lấy m&atilde; giao dịch điện tử&nbsp;<strong>e-code</strong>&nbsp;để hưởng những ưu đ&atilde;i.</p>

<p>Để biết th&ecirc;m chi tiết, Qu&yacute; Hội vi&ecirc;n li&ecirc;n hệ tổng đ&agrave;i 18001090 để được hỗ trợ.</p>

<table border="0" cellpadding="0" cellspacing="0">
	<tbody>
		<tr>
			<td><img alt="" src="https://api.mobifone.vn/images/notifications/1706002938157_Dragon_Golf_Links.jpg" /></td>
			<td><img alt="" src="https://api.mobifone.vn/images/notifications/1706003003107_BanaHills_Golf.png" /></td>
			<td><img alt="" src="https://api.mobifone.vn/images/notifications/1706003154267_Songbe_Golf.png" /></td>
		</tr>
	</tbody>
</table>
',
'09/04/2024',
'09/04/2024',
0, 
5, 
3, 
20, 
13, 
'DoanY');
insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
values (
N'Đăng ký thẻ Lotusmiles, nhận vô vàn quà tặng', 
N'<p>Mang đến nhiều ưu đ&atilde;i cho Hội vi&ecirc;n Kết nối d&agrave;i l&acirc;u, MobiFone hợp t&aacute;c với h&atilde;ng h&agrave;ng kh&ocirc;ng quốc gia Vietnam Airlines triển khai chương tr&igrave;nh &ldquo;Đăng k&yacute; thẻ Lotusmiles, nhận v&ocirc; v&agrave;n qu&agrave; tặng&rdquo;</p>

<p>Hội vi&ecirc;n chương tr&igrave;nh Kết nối d&agrave;i l&acirc;u c&oacute; thể đăng k&yacute; thẻ kh&aacute;ch h&agrave;ng thường xuy&ecirc;n Lotusmiles sẽ nhận ngay 1.000 điểm thưởng, đặc biệt đăng k&yacute; v&agrave;o thứ 6 sẽ được nh&acirc;n đ&ocirc;i số điểm thưởng. Ngo&agrave;i việc t&iacute;ch lũy dặm để thăng hạng, hưởng ưu đ&atilde;i hấp dẫn cho Hội vi&ecirc;n Lotusmiles, Hội vi&ecirc;n c&ograve;n c&oacute; thể d&ugrave;ng điểm t&iacute;ch lũy để đổi lấy c&aacute;c sản phẩm hấp dẫn tại LotusMall. Với kho qu&agrave; phong ph&uacute; đa dạng, Hội vi&ecirc;n dễ d&agrave;ng lựa chọn cho m&igrave;nh một sản phẩm ph&ugrave; hợp.</p>

<p>Việc đăng k&yacute; thật dễ d&agrave;ng với một c&uacute; nhấp chuột.</p>

<p>Đăng k&yacute; bằng tiếng Việt</p>

<p><a href="https://enrolllotusmiles.vietnamairlines.com/registrationweb/vi/account/enrollment?enrollSource=MIE">https://enrolllotusmiles.vietnamairlines.com/registrationweb/vi/account/enrollment?enrollSource=MIE</a></p>

<p>Đăng k&yacute; bằng tiếng Anh</p>

<p><a href="https://enrolllotusmiles.vietnamairlines.com/registrationweb/en/account/enrollment?enrollSource=MIE">https://enrolllotusmiles.vietnamairlines.com/registrationweb/en/account/enrollment?enrollSource=MIE</a></p>

<p>Ngo&agrave;i chương tr&igrave;nh n&oacute;i tr&ecirc;n MobiFone c&ograve;n hợp t&aacute;c với VNA để mang lại nhiều ưu đ&atilde;i hấp dẫn, đặc biệt cho Hội vi&ecirc;n li&ecirc;n kết giữa hai chương tr&igrave;nh. Chi tiết xem&nbsp;<a href="https://www.mobifone.vn/ho-tro-khach-hang/chi-tiet-uu-dai/97">tại đ&acirc;y</a></p>
',
'09/04/2024',
'09/04/2024',
0, 
5, 
3, 
20, 
12, 
'DoanY');
insert into BaiViet (TenBaiViet, NoiDungBaiViet, NgayDang, NgayCapNhat, TrangThai, LuotThich, BinhLuan, LuotXem, MaChuDe, TaiKhoan)
values (
N'Săn vé The Masked Singer Vietnam cùng My MobiFone', 
N'<p><strong>1. THỜI GIAN DIỄN RA CHƯƠNG TR&Igrave;NH</strong>:&nbsp;Bắt đầu từ&nbsp;<strong>00h00&#39; đến 23h59&#39;</strong>&nbsp;<strong>ng&agrave;y 12/12/2023</strong></p>

<p><strong>2. ĐỐI TƯỢNG THAM GIA</strong></p>

<p>&Aacute;p dụng c&aacute;c thu&ecirc; bao trả trước v&agrave; trả sau đang hoạt động hai chiều của mạng MobiFone, đăng k&yacute; th&agrave;nh c&ocirc;ng g&oacute;i cước&nbsp;<strong><a href="https://www.mobifone.vn/dich-vu-di-dong/chi-tiet-goi-cuoc/mfv250-MFV250">MFV250</a></strong>&nbsp;tr&ecirc;n ứng dụng MyMobiFone hoặc website mobifone.vn trong thời gian khuyến mại.</p>

<p>Kh&ocirc;ng &aacute;p dụng c&aacute;c thu&ecirc; bao mạng MVNO, Saymee, C&aacute;n bộ, c&ocirc;ng nh&acirc;n vi&ecirc;n của Tổng c&ocirc;ng ty Viễn th&ocirc;ng MobiFone; C&aacute;c thu&ecirc; bao li&ecirc;n lạc nghiệp vụ&nbsp;</p>

<p><strong>3. GIẢI THƯỞNG</strong></p>

<table border="1" cellpadding="0" cellspacing="0">
	<tbody>
		<tr>
			<td>
			<pre>
<strong>STT</strong></pre>
			</td>
			<td>
			<pre>
<strong>Nội dung giải thưởng</strong></pre>
			</td>
			<td>
			<pre>
<strong>Trị gi&aacute; giải thưởng</strong>
<strong>(VNĐ)</strong></pre>
			</td>
			<td>
			<pre>
<strong>Số giải</strong></pre>
			</td>
			<td>
			<pre>
<strong>Th&agrave;nh tiền</strong>
<strong>(VNĐ)</strong></pre>
			</td>
		</tr>
		<tr>
			<td>
			<p>1</p>
			</td>
			<td>
			<p>Cặp v&eacute; (02 v&eacute;) tham dự chương tr&igrave;nh The Mask Singer Allstar concert 2023 &ndash; Hạng v&eacute; Silver 1</p>
			</td>
			<td>
			<p>2.400.000</p>
			</td>
			<td>
			<p>31</p>
			</td>
			<td>
			<p>74.400.000</p>
			</td>
		</tr>
		<tr>
			<td colspan="3">
			<p><strong>Tổng cộng</strong></p>
			</td>
			<td>
			<p><strong>31</strong></p>
			</td>
			<td>
			<p><strong>74.400.000</strong></p>
			</td>
		</tr>
	</tbody>
</table>

<p>- Giải thưởng kh&ocirc;ng c&oacute; gi&aacute; trị quy đổi th&agrave;nh tiền mặt.</p>

<p><strong>4. KẾT QUẢ B&Igrave;NH CHỌN V&Agrave; KẾT QUẢ TRAO GIẢI</strong></p>

<p>Kết quả sẽ được cập nhật tr&ecirc;n website&nbsp;<a href="https://www.mobifone.vn/">www.mobifone.vn</a>, ứng dụng MyMobiFone.</p>

<p><em><strong>Kết quả trao giải:&nbsp;</strong></em></p>

<table border="1" cellpadding="1" cellspacing="1">
	<tbody>
		<tr>
			<td><strong>Xếp hạng</strong></td>
			<td><strong>Số thu&ecirc; bao</strong></td>
			<td><strong>Thời gian đăng k&yacute;</strong></td>
		</tr>
		<tr>
			<td>1</td>
			<td>0784832xxx</td>
			<td>2023-12-12 00:00:14</td>
		</tr>
		<tr>
			<td>2</td>
			<td>0933611xxx</td>
			<td>2023-12-12 00:02:50</td>
		</tr>
		<tr>
			<td>3</td>
			<td>0708071xxx</td>
			<td>2023-12-12 00:06:32</td>
		</tr>
		<tr>
			<td>4</td>
			<td>0707966xxx</td>
			<td>2023-12-12 00:14:42</td>
		</tr>
		<tr>
			<td>5</td>
			<td>0937068xxx</td>
			<td>2023-12-12 07:42:44</td>
		</tr>
		<tr>
			<td>6</td>
			<td>0903189xxx</td>
			<td>2023-12-12 08:05:11</td>
		</tr>
		<tr>
			<td>7</td>
			<td>0866558xxx</td>
			<td>2023-12-12 08:21:03</td>
		</tr>
		<tr>
			<td>8</td>
			<td>0908585xxx</td>
			<td>2023-12-12 08:43:14</td>
		</tr>
		<tr>
			<td>9</td>
			<td>0934454xxx</td>
			<td>2023-12-12 09:07:06</td>
		</tr>
		<tr>
			<td>10</td>
			<td>0909006xxx</td>
			<td>2023-12-12 09:19:24</td>
		</tr>
		<tr>
			<td>11</td>
			<td>0902706xxx</td>
			<td>2023-12-12 09:52:33</td>
		</tr>
		<tr>
			<td>12</td>
			<td>0909965xxx</td>
			<td>2023-12-12 09:56:12</td>
		</tr>
		<tr>
			<td>13</td>
			<td>0936349xxx</td>
			<td>2023-12-12 10:25:04</td>
		</tr>
		<tr>
			<td>14</td>
			<td>0903445xxx</td>
			<td>2023-12-12 10:30:10</td>
		</tr>
		<tr>
			<td>15</td>
			<td>0901353xxx</td>
			<td>2023-12-12 10:33:00</td>
		</tr>
		<tr>
			<td>16</td>
			<td>0904686xxx</td>
			<td>2023-12-12 10:40:53</td>
		</tr>
		<tr>
			<td>17</td>
			<td>0932237xxx</td>
			<td>2023-12-12 10:52:07</td>
		</tr>
		<tr>
			<td>18</td>
			<td>0776326xxx</td>
			<td>2023-12-12 10:52:17</td>
		</tr>
		<tr>
			<td>19</td>
			<td>0707050xxx</td>
			<td>2023-12-12 11:05:30</td>
		</tr>
		<tr>
			<td>20</td>
			<td>0901180xxx</td>
			<td>2023-12-12 11:07:47</td>
		</tr>
		<tr>
			<td>21</td>
			<td>0936972xxx</td>
			<td>2023-12-12 11:48:32</td>
		</tr>
		<tr>
			<td>22</td>
			<td>0939934xxx</td>
			<td>2023-12-12 11:49:45</td>
		</tr>
		<tr>
			<td>23</td>
			<td>0762081xxx</td>
			<td>2023-12-12 12:12:56</td>
		</tr>
		<tr>
			<td>24</td>
			<td>0903121xxx</td>
			<td>2023-12-12 12:14:33</td>
		</tr>
		<tr>
			<td>25</td>
			<td>0936471xxx</td>
			<td>2023-12-12 12:19:30</td>
		</tr>
		<tr>
			<td>26</td>
			<td>0898992xxx</td>
			<td>2023-12-12 12:20:52</td>
		</tr>
		<tr>
			<td>27</td>
			<td>0906830xxx</td>
			<td>2023-12-12 12:23:32</td>
		</tr>
		<tr>
			<td>28</td>
			<td>0903061xxx</td>
			<td>2023-12-12 12:31:41</td>
		</tr>
		<tr>
			<td>29</td>
			<td>0934670xxx</td>
			<td>2023-12-12 12:57:51</td>
		</tr>
		<tr>
			<td>30</td>
			<td>0903756xxx</td>
			<td>2023-12-12 13:17:06</td>
		</tr>
		<tr>
			<td>31</td>
			<td>0794471xxx</td>
			<td>2023-12-12 13:28:57</td>
		</tr>
	</tbody>
</table>

<p><strong>5. HƯỚNG DẪN THAM GIA CHƯƠNG TR&Igrave;NH</strong></p>

<p><strong><em>C&aacute;ch thức x&aacute;c định tr&uacute;ng thưởng:</em></strong></p>

<p>Dữ liệu x&aacute;c định tr&uacute;ng thưởng l&agrave; dữ liệu ghi nhận tr&ecirc;n hệ thống MobiFone.</p>

<p>Thời gian x&eacute;t thưởng&nbsp;từ 00:00:00 đến 23:59:59 ng&agrave;y 12/12/2023&nbsp;&aacute;p dụng với c&aacute;c giao dịch mua g&oacute;i cước&nbsp;<strong><a href="https://www.mobifone.vn/dich-vu-di-dong/chi-tiet-goi-cuoc/mfv250-MFV250">MFV250</a></strong>&nbsp;th&agrave;nh c&ocirc;ng tr&ecirc;n ứng dụng MyMobiFone, website MobiFone Portal (<a href="http://www.mobifone.vn/">www.mobifone.vn</a>).</p>

<p><strong><em>C&aacute;c ti&ecirc;u ch&iacute; x&aacute;c định tr&uacute;ng thưởng: Với dữ liệu mỗi ng&agrave;y, hệ thống x&eacute;t thưởng v&agrave; xếp hạng lần lượt theo c&aacute;c ti&ecirc;u ch&iacute; sau:</em></strong></p>

<ul>
	<li>Thời gian ho&agrave;n th&agrave;nh giao dịch&nbsp;sớm nhất.</li>
	<li>Thu&ecirc; bao c&oacute; thời gian gắn kết với MobiFone l&acirc;u nhất.</li>
</ul>

<p><strong><em>Lưu &yacute;:</em></strong>&nbsp;C&aacute;c ti&ecirc;u ch&iacute; được x&eacute;t theo độ ưu ti&ecirc;n lần lượt, với 1 ti&ecirc;u ch&iacute; nếu c&aacute;c thu&ecirc; bao c&oacute; c&ugrave;ng gi&aacute; trị x&eacute;t, hệ thống sẽ x&eacute;t v&agrave; xếp hạng dựa tr&ecirc;n ti&ecirc;u ch&iacute; tiếp theo.</p>

<p>Hệ thống sẽ tổng kết v&agrave; lựa chọn x&eacute;t trao giải cho 31&nbsp;thu&ecirc; bao được xếp hạng cao nhất trong thời gian khuyến mại.</p>

<p>Nghi&ecirc;m cấm những trường hợp lợi dụng lỗi dịch vụ, gian lận v&agrave; sử dụng phần mềm để g&acirc;y rối, điều chỉnh hoặc can thiệp v&agrave;o kết quả của chương tr&igrave;nh. Nếu ph&aacute;t hiện ra người tham gia gian lận hoặc c&oacute; dấu hiệu gian lận, MobiFone c&oacute; quyền từ chối kết quả của người tham gia đ&oacute; m&agrave; kh&ocirc;ng cần b&aacute;o trước.</p>

<p><strong>6. TH&Ocirc;NG B&Aacute;O TR&Uacute;NG THƯỞNG</strong></p>

<p>Thời hạn, c&aacute;ch thức, nội dung th&ocirc;ng b&aacute;o tr&uacute;ng thưởng cho kh&aacute;ch h&agrave;ng: Khi kết th&uacute;c chương tr&igrave;nh, sau khi được x&aacute;c minh v&agrave; x&aacute;c nhận bởi MobiFone, hệ thống sẽ gửi th&ocirc;ng b&aacute;o qua SMS đến c&aacute;c thu&ecirc; bao tr&uacute;ng thưởng.</p>

<p>Th&ocirc;ng tin kết quả chương tr&igrave;nh được đăng tải c&ocirc;ng khai tr&ecirc;n website mobifone.vn v&agrave; l&agrave; kết quả cuối c&ugrave;ng của chương tr&igrave;nh.</p>

<p><strong>7. THỜI GIAN ĐỊA ĐIỂM, C&Aacute;CH THỨC V&Agrave; THỦ TỤC TRAO THƯỞNG</strong></p>

<p>Địa điểm trao thưởng, c&aacute;ch thức trao thưởng: Hệ thống gửi SMS m&atilde; v&eacute; điện tử dạng QR code trực tiếp đến thu&ecirc; bao khi kết th&uacute;c chương tr&igrave;nh.</p>

<p>Thời hạn kết th&uacute;c trao thưởng: thời gian gửi m&atilde; QR từ 13/12/2023 đến 14/12/2023.</p>

<p>Tr&aacute;ch nhiệm của kh&aacute;ch h&agrave;ng tr&uacute;ng thưởng đối với chi ph&iacute; ph&aacute;t sinh khi nhận thưởng,<br />
thuế thu nhập kh&ocirc;ng thường xuy&ecirc;n:</p>

<ul>
	<li>Kh&aacute;ch h&agrave;ng kh&ocirc;ng phải đ&oacute;ng bất kỳ chi ph&iacute; n&agrave;o li&ecirc;n quan đến nhận thưởng từ MobiFone.</li>
	<li>Kh&aacute;ch h&agrave;ng c&oacute; thể phải nộp thuế thu nhập kh&ocirc;ng thường xuy&ecirc;n, ph&iacute; v&agrave; lệ ph&iacute; nếu c&oacute; theo quy định của Ph&aacute;p luật.</li>
	<li>Kh&aacute;ch h&agrave;ng chịu chi ph&iacute; li&ecirc;n quan đến di chuyển, cư tr&uacute; khi tham dự sự kiện</li>
</ul>

<p>Mọi th&ocirc;ng tin chi tiết vui l&ograve;ng li&ecirc;n hệ hotline&nbsp;9090.</p>
',
'09/04/2024',
'09/04/2024',
0, 
5, 
3, 
20, 
12, 
'DoanY');
go
-- Nhập phần bình luận
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Sai căn bản rồi. Đọc thêm tài liệu về aspnet httpget, httppost để hiểu hơn cơ chế mvc', '11/01/2022', 1, 'nhung');
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Thiếu dấu chấm phẩy dòng 20 nha bạn', '11/01/2022', 1, 'trang');
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Mình thấy code vậy là đúng rồi, bạn chạy debug để xem lỗi ở dòng nào cho chắc ăn', '11/01/2022', 1, 'thang');
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Bài viết rất hay', '11/01/2022', 2, 'nhung');
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Cảm ơn bạn. Đúng phần mình sắp học môn này trên trường', '11/01/2022', 2, 'trang');
insert into BinhLuan (NoiDungBinhLuan, NgayBinhLuan, MaBaiViet, TaiKhoan) values (N'Bài viết hữu ích', '11/01/2022', 2, 'thang');