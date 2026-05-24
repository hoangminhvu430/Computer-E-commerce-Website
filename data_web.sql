
-- =============================================
-- 1️⃣ THÊM DỮ LIỆU CHO BẢNG THƯƠNG HIỆU
-- =============================================
INSERT INTO ThuongHieu (TenThuongHieu)
VALUES 
(N'Dell'),
(N'HP'),
(N'Asus'),
(N'Acer'),
(N'Lenovo'),
(N'MSI');
GO

-- =============================================
-- 2️⃣ THÊM DỮ LIỆU CHO BẢNG SẢN PHẨM
-- =============================================
INSERT INTO SanPham (TenSanPham, MoTa, HinhAnh, Gia, MaThuongHieu)
VALUES
-- Dell
(N'Dell Inspiron 15', N'Laptop phổ thông hiệu năng ổn định', NULL, 15000000, 1),
(N'Dell XPS 13', N'Ultrabook cao cấp thiết kế mỏng nhẹ', NULL, 32000000, 1),
(N'Dell Vostro 3400', N'Laptop văn phòng bền bỉ, pin lâu', NULL, 17500000, 1),

-- HP
(N'HP Pavilion 14', N'Laptop học tập và làm việc văn phòng', NULL, 14000000, 2),
(N'HP Envy 13', N'Máy tính xách tay thời trang, hiệu năng mạnh mẽ', NULL, 26000000, 2),
(N'HP Victus 16', N'Laptop gaming hiệu năng cao với RTX 3050', NULL, 27000000, 2),

-- Asus
(N'Asus TUF Gaming F15', N'Laptop gaming mạnh mẽ với GPU RTX 3050', NULL, 22000000, 3),
(N'Asus Zenbook 14', N'Ultrabook cao cấp, màn OLED siêu đẹp', NULL, 28000000, 3),
(N'Asus Vivobook 15', N'Laptop sinh viên, thiết kế thanh lịch', NULL, 14500000, 3),

-- Acer
(N'Acer Aspire 5', N'Máy tính xách tay phổ thông cho sinh viên', NULL, 13000000, 4),
(N'Acer Nitro 5', N'Laptop gaming nổi tiếng với hiệu năng ổn định', NULL, 25000000, 4),
(N'Acer Swift 3', N'Laptop mỏng nhẹ, thời lượng pin dài', NULL, 17000000, 4),

-- Lenovo
(N'Lenovo IdeaPad 5', N'Laptop mỏng nhẹ, pin lâu, hiệu năng ổn định', NULL, 14500000, 5),
(N'Lenovo ThinkPad X1 Carbon', N'Laptop doanh nhân cao cấp, siêu bền', NULL, 36000000, 5),
(N'Lenovo Legion 5', N'Laptop gaming cao cấp với RTX 3060', NULL, 29000000, 5),

-- MSI
(N'MSI GF63 Thin', N'Laptop gaming nhẹ và mạnh', NULL, 21000000, 6),
(N'MSI Modern 14', N'Laptop học tập và làm việc nhẹ nhàng', NULL, 15500000, 6),
(N'MSI Stealth 15', N'Laptop gaming mỏng nhẹ, hiệu năng cao', NULL, 34000000, 6),
(N'MSI Prestige 14', N'Ultrabook dành cho dân sáng tạo nội dung', NULL, 30000000, 6),
(N'MSI Katana 15', N'Laptop gaming hiệu năng khủng, giá hợp lý', NULL, 26000000, 6);
GO

-- =============================================
-- 3️⃣ HÀNG TỒN (MỖI SẢN PHẨM 1 DÒNG)
-- =============================================
INSERT INTO HangTon (SanPhamId, SoLuong)
VALUES
(1, 25), (2, 10), (3, 18),
(4, 12), (5, 8), (6, 20),
(7, 30), (8, 16), (9, 25),
(10, 14), (11, 22), (12, 18),
(13, 26), (14, 9), (15, 15),
(16, 21), (17, 11), (18, 19),
(19, 7), (20, 13);
GO

-- =============================================
-- 4️⃣ TRẠNG THÁI ĐƠN HÀNG
-- =============================================
INSERT INTO TrangThaiDonHang (TenTrangThaiDonHang)
VALUES
(N'Chờ xác nhận'),
(N'Đang giao hàng'),
(N'Hoàn thành'),
(N'Đã hủy');
GO

-- =============================================
-- 5️⃣ GIỎ HÀNG
-- =============================================
INSERT INTO GioHang (MaNguoiDung, DaXoa)
VALUES
('user01', 0),
('user02', 0);
GO

-- =============================================
-- 6️⃣ CHI TIẾT GIỎ HÀNG
-- =============================================
INSERT INTO ChiTietGioHang (Soluong, MaGioHang, MaSanPham, DonGia)
VALUES
(1, 1, 1, 15000000),
(2, 1, 3, 17500000),
(1, 1, 7, 22000000),
(3, 2, 10, 13000000),
(1, 2, 16, 21000000);
GO

-- =============================================
-- 7️⃣ ĐƠN HÀNG
-- =============================================
INSERT INTO DonHang (MaNguoiDung, NgayTaoDonHang, MaTrangThaiDonHang, DaXoa, Name, Email, MobileNumber, Address, PaymentMethod, IsPaid)
VALUES
('user01', GETDATE(), 1, 0, N'Nguyễn Văn A', 'vana@example.com', '0987123456', N'123 Nguyễn Trãi, Hà Nội', N'Thanh toán khi nhận hàng', 0),
('user02', GETDATE(), 3, 0, N'Lê Thị B', 'lethib@example.com', '0978456789', N'456 Lê Lợi, TP.HCM', N'Chuyển khoản', 1);
GO

-- =============================================
-- 8️⃣ CHI TIẾT ĐƠN HÀNG
-- =============================================
INSERT INTO ChiTietDonHang (MaDonHang, MaSanPham, SoLuong, DonGia)
VALUES
(1, 1, 1, 15000000),
(1, 7, 1, 22000000),
(2, 5, 2, 26000000),
(2, 16, 1, 21000000);
GO

-- =============================================
-- THÊM CHI TIẾT CHO 20 SẢN PHẨM
-- =============================================
INSERT INTO ChiTietSanPham (MaSanPham, CPU, RAM, OCung, CardDoHoa, ManHinh, HeDieuHanh, CongKetNoi, Pin, MoTaThem)
VALUES
-- 1. Dell Inspiron 15
(1, N'Intel Core i5-1135G7', N'8GB DDR4', N'512GB SSD', N'Intel Iris Xe', N'15.6" FHD', N'Windows 11 Home', N'USB 3.2, HDMI, WiFi 6', N'3-cell 41Wh', N'Laptop phổ thông cho học tập và công việc văn phòng cơ bản.'),

-- 2. Dell XPS 13
(2, N'Intel Core i7-1185G7', N'16GB LPDDR4x', N'1TB SSD', N'Intel Iris Xe', N'13.4" FHD+ InfinityEdge', N'Windows 11 Pro', N'Thunderbolt 4, WiFi 6', N'4-cell 52Wh', N'Thiết kế siêu mỏng nhẹ, viền màn hình gần như không viền.'),

-- 3. Dell Vostro 3400
(3, N'Intel Core i5-1135G7', N'8GB DDR4', N'256GB SSD + 1TB HDD', N'Intel UHD Graphics', N'14" FHD', N'Windows 11 Home', N'USB 3.0, HDMI, SD card', N'3-cell 42Wh', N'Bền bỉ, phù hợp doanh nghiệp nhỏ.'),

-- 4. HP Pavilion 14
(4, N'AMD Ryzen 5 5500U', N'8GB DDR4', N'512GB SSD', N'AMD Radeon Graphics', N'14" FHD IPS', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'3-cell 43Wh', N'Thiết kế trẻ trung, hiệu năng tốt cho sinh viên.'),

-- 5. HP Envy 13
(5, N'Intel Core i7-1165G7', N'16GB LPDDR4x', N'512GB SSD', N'Intel Iris Xe', N'13.3" FHD Touch', N'Windows 11 Home', N'Thunderbolt 4, WiFi 6', N'4-cell 51Wh', N'Chất liệu nhôm cao cấp, màn hình cảm ứng.'),

-- 6. HP Victus 16
(6, N'AMD Ryzen 7 5800H', N'16GB DDR4', N'512GB SSD', N'NVIDIA RTX 3050 4GB', N'16.1" FHD 144Hz', N'Windows 11 Home', N'USB-C, HDMI 2.1, WiFi 6', N'4-cell 70Wh', N'Tản nhiệt tốt, chơi game mượt mà.'),

-- 7. Asus TUF Gaming F15
(7, N'Intel Core i5-11400H', N'16GB DDR4', N'512GB SSD', N'NVIDIA RTX 3050 4GB', N'15.6" FHD 144Hz', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'4-cell 56Wh', N'Độ bền quân sự MIL-STD-810H.'),

-- 8. Asus Zenbook 14
(8, N'AMD Ryzen 7 5800U', N'16GB LPDDR4x', N'1TB SSD', N'AMD Radeon', N'14" OLED FHD', N'Windows 11 Home', N'Thunderbolt 4, HDMI, WiFi 6E', N'4-cell 63Wh', N'Màn hình OLED 100% DCI-P3, siêu sắc nét.'),

-- 9. Asus Vivobook 15
(9, N'Intel Core i3-1115G4', N'8GB DDR4', N'256GB SSD', N'Intel UHD Graphics', N'15.6" FHD', N'Windows 11 Home', N'USB-C, HDMI, MicroSD', N'3-cell 37Wh', N'Thiết kế thanh lịch, phù hợp sinh viên.'),

-- 10. Acer Aspire 5
(10, N'AMD Ryzen 5 5500U', N'8GB DDR4', N'512GB SSD', N'AMD Radeon Graphics', N'15.6" FHD IPS', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'3-cell 48Wh', N'Giá rẻ, hiệu năng ổn định.'),

-- 11. Acer Nitro 5
(11, N'Intel Core i7-11800H', N'16GB DDR4', N'512GB SSD', N'NVIDIA RTX 3060 6GB', N'15.6" FHD 144Hz', N'Windows 11 Home', N'USB-C, HDMI 2.1, Killer WiFi', N'4-cell 57Wh', N'Tản nhiệt CoolBoost, chơi game mạnh mẽ.'),

-- 12. Acer Swift 3
(12, N'AMD Ryzen 7 5700U', N'16GB LPDDR4x', N'1TB SSD', N'AMD Radeon', N'14" FHD IPS', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'3-cell 48Wh', N'Siêu nhẹ chỉ 1.2kg, pin 12 tiếng.'),

-- 13. Lenovo IdeaPad 5
(13, N'AMD Ryzen 5 5600U', N'16GB DDR4', N'512GB SSD', N'AMD Radeon', N'15.6" FHD IPS', N'Windows 11 Home', N'USB-C, HDMI, SD card', N'4-cell 57Wh', N'Bàn phím có đèn nền, âm thanh Dolby.'),

-- 14. Lenovo ThinkPad X1 Carbon
(14, N'Intel Core i7-1185G7', N'32GB LPDDR4x', N'1TB SSD', N'Intel Iris Xe', N'14" WQUXGA Touch', N'Windows 11 Pro', N'Thunderbolt 4, HDMI, WiFi 6', N'4-cell 57Wh', N'Siêu bền, bàn phím tốt nhất phân khúc.'),

-- 15. Lenovo Legion 5
(15, N'AMD Ryzen 7 5800H', N'16GB DDR4', N'1TB SSD', N'NVIDIA RTX 3060 6GB', N'15.6" FHD 165Hz', N'Windows 11 Home', N'USB-C, HDMI 2.1, WiFi 6', N'4-cell 80Wh', N'Tản nhiệt Coldfront 3.0, RGB 4 vùng.'),

-- 16. MSI GF63 Thin
(16, N'Intel Core i5-11400H', N'8GB DDR4', N'512GB SSD', N'NVIDIA RTX 3050 4GB', N'15.6" FHD 144Hz', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'3-cell 51Wh', N'Mỏng nhẹ, dễ mang theo.'),

-- 17. MSI Modern 14
(17, N'AMD Ryzen 5 5500U', N'8GB DDR4', N'512GB SSD', N'AMD Radeon', N'14" FHD', N'Windows 11 Home', N'USB-C, HDMI, MicroSD', N'3-cell 39Wh', N'Thiết kế tối giản, màu bạc sang trọng.'),

-- 18. MSI Stealth 15
(18, N'Intel Core i7-11800H', N'16GB DDR4', N'1TB SSD', N'NVIDIA RTX 3070 8GB', N'15.6" FHD 240Hz', N'Windows 11 Home', N'Thunderbolt 4, HDMI, WiFi 6E', N'4-cell 99.9Wh', N'Siêu mỏng 16.15mm, hiệu năng khủng.'),

-- 19. MSI Prestige 14
(19, N'Intel Core i7-1185G7', N'16GB LPDDR4x', N'1TB SSD', N'NVIDIA MX450 2GB', N'14" FHD', N'Windows 11 Home', N'Thunderbolt 4, HDMI, WiFi 6', N'3-cell 52Wh', N'Dành cho creator, màu sắc chính xác.'),

-- 20. MSI Katana 15
(20, N'Intel Core i7-12650H', N'16GB DDR4', N'512GB SSD', N'NVIDIA RTX 3050 Ti 4GB', N'15.6" FHD 144Hz', N'Windows 11 Home', N'USB-C, HDMI, WiFi 6', N'4-cell 53.5Wh', N'Giá hợp lý, hiệu năng chơi game tốt.');
GO

INSERT INTO GoiBaoTri (TenGoi, ThoiHanThang, Gia, MoTa)
VALUES
(N'Gói bảo trì cơ bản', 6, 500000, N'Vệ sinh máy, kiểm tra phần cứng cơ bản'),
(N'Gói bảo trì nâng cao', 12, 900000, N'Vệ sinh máy, tối ưu hệ thống, cài đặt phần mềm'),
(N'Gói bảo trì toàn diện', 24, 1500000, N'Bảo trì phần cứng + phần mềm định kỳ, hỗ trợ tận nơi');
GO

INSERT INTO DangKyBaoTri (MaDonHang, MaSanPham, MaGoiBaoTri, NgayBatDau, NgayKetThuc)
VALUES
(1, 1, 1, '2025-01-01', '2025-07-01'),
(2, 2, 2, '2025-02-15', '2026-02-15');
GO

INSERT INTO LichSuBaoTri (MaDK, NgayBaoTri, NoiDung, ChiPhi)
VALUES
(1, '2025-02-01', N'Vệ sinh máy, kiểm tra nhiệt độ', 100000),
(1, '2025-05-01', N'Vệ sinh quạt và tra keo tản nhiệt', 150000),

(2, '2025-04-20', N'Tối ưu phần mềm, quét virus', 120000),
(2, '2025-09-20', N'Vệ sinh máy và kiểm tra SSD', 140000);
Go


create procedure Usp_GetTopNSellingSanPhamsByDate
    @startDate datetime,
    @endDate datetime
as
begin
    SET NOCOUNT ON;

    with UnitSold as
    (
        select ctDH.MaSanPham, SUM(ctDH.SoLuong) as TotalUnitSold 
        from [DonHang] dh
        join ChiTietDonHang ctDH on dh.MaDonHang = ctDH.MaDonHang
        where dh.IsPaid = 1 and dh.DaXoa = 0 
              and dh.NgayTaoDonHang between @startDate and @endDate
        group by ctDH.MaSanPham
    )
    select top 5 
        sp.TenSanPham,
        sp.MoTa,
        sp.[HinhAnh],
        us.TotalUnitSold
    from UnitSold us
    join [SanPham] sp on us.MaSanPham = sp.MaSanPham
    order by us.TotalUnitSold desc
end

go
update [DonHang] set IsPaid=1

