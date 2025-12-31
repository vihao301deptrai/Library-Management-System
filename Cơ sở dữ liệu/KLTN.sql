





select *
from DM_ChucNang


select *
from PhanQuyen


SELECT *
FROM ThuThu


USE [Library_GT]
GO

CREATE OR ALTER PROCEDURE [dbo].[sp_TimKiemPhieuPhat]
    @TuNgay DATE = NULL,
    @DenNgay DATE = NULL,
    @TuKhoa NVARCHAR(100) = NULL, -- Tìm theo Tên ĐG hoặc Mã ĐG
    @TrangThai INT = -1           -- -1: Tất cả, 0: Chưa trả, 1: Đã trả
AS
BEGIN
    SET NOCOUNT ON;

    -- Dùng CTE để tính tiền trước (Logic giống SP cũ nhưng bỏ phần lọc giá)
    WITH DataPhat AS (
        SELECT 
            pp.MaPP,
            pp.NgayTao,
            pp.TrangThaiThanhToan,
            ct.MaPM, ct.MaBS, ds.MaLoi, ds.TenLoi, ds.LOAILOI,
            dg.MaDG, dg.HoTen, sach.TenDS, bs.Barcode, PP.Matt, tt.HoTenTT,
            

            CASE 
                WHEN ds.LOAILOI = N'Theo Giá bìa' THEN ISNULL(nk.GiaNhap, 0)
                ELSE ds.MucPhat
            END AS SoTienPhat,

            ISNULL(nk.GiaNhap, 0) AS GiaNhapGoc

        FROM PhieuPhat pp
        JOIN ChiTietMuonTra ct ON ct.MaPM = pp.MaPM AND ct.MaBS = pp.MaBS
        JOIN DSLoiViPham ds ON ds.MaLoi = pp.MaLoi
        JOIN PhieuMuon pm ON pm.MaPM = ct.MaPM
        JOIN DocGia dg ON dg.MaDG = pm.MaDG
        JOIN BanSaoSach bs ON bs.MaBS = ct.MaBS
        JOIN DauSach sach ON sach.MaDS = bs.MaDS
        JOIN ThuThu tt ON tt.MaTT = pp.MaTT
        LEFT JOIN ChiTietNhapKho nk ON nk.MaPN = bs.MaPN AND nk.MaDS = bs.MaDS
    )
    
    -- Lọc dữ liệu
    SELECT * FROM DataPhat
    WHERE 
        -- 1. Lọc ngày
        (@TuNgay IS NULL OR CAST(NgayTao AS DATE) >= @TuNgay)
        AND (@DenNgay IS NULL OR CAST(NgayTao AS DATE) <= @DenNgay)
        
        -- 2. Lọc Từ khóa (Tên ĐG, Mã ĐG)
        AND (@TuKhoa IS NULL OR @TuKhoa = '' 
             OR HoTen LIKE N'%' + @TuKhoa + '%' 
             OR MaDG LIKE '%' + @TuKhoa + '%')

        -- 3. Lọc Trạng thái thanh toán
        AND (@TrangThai = -1 OR TrangThaiThanhToan = @TrangThai)

    ORDER BY MaPP DESC
END
GO


CREATE OR ALTER PROCEDURE [dbo].[sp_TimKiemPhieuNhap]
    @MaNCC char(7) = NULL,
    @TuNgay date = NULL,
    @DenNgay date = NULL,
    @GiaTu decimal(18,2) = NULL,
    @GiaDen decimal(18,2) = NULL
AS
BEGIN
    SELECT MaPN, MaTT, MaNCC, NgayNhap, TongSL, TongGiaTri 
    FROM PhieuNhapKho
    WHERE 
        -- 1. Tìm theo NCC (Nếu @MaNCC null thì bỏ qua)
        (@MaNCC IS NULL OR MaNCC = @MaNCC)
        
        -- 2. Tìm theo Ngày (Nếu null thì bỏ qua)
        AND (@TuNgay IS NULL OR NgayNhap >= @TuNgay)
        AND (@DenNgay IS NULL OR NgayNhap <= @DenNgay)

        -- 3. Tìm theo Giá tiền (Nếu null thì bỏ qua)
        AND (@GiaTu IS NULL OR TongGiaTri >= @GiaTu)
        AND (@GiaDen IS NULL OR TongGiaTri <= @GiaDen)

    ORDER BY MaPN DESC
END
GO




CREATE PROC [dbo].[sp_GetPhanQuyenByMaTT]
	@MaTT char(8)
AS
BEGIN
	SELECT 
		CN.MaCN, 
		CN.TenHienThi, 
		CN.NhomChucNang,
		ISNULL(PQ.CoQuyen, 0) as CoQuyen
	FROM DM_ChucNang CN
	LEFT JOIN PhanQuyen PQ ON CN.MaCN = PQ.MaCN AND PQ.MaTT = @MaTT
    ORDER BY CN.NhomChucNang, CN.MaCN
END
GO

CREATE PROC [dbo].[sp_SavePhanQuyen]
	@MaTT char(8),
	@MaCN nvarchar(50),
	@CoQuyen bit
AS
BEGIN
	-- Dùng MERGE: Nếu chưa có dòng này thì INSERT, có rồi thì UPDATE
	MERGE PhanQuyen AS T
	USING (SELECT @MaTT AS MaTT, @MaCN AS MaCN) AS S
	ON (T.MaTT = S.MaTT AND T.MaCN = S.MaCN)
	WHEN MATCHED THEN
		UPDATE SET CoQuyen = @CoQuyen
	WHEN NOT MATCHED THEN
		INSERT (MaTT, MaCN, CoQuyen) VALUES (@MaTT, @MaCN, @CoQuyen);
END

-- 6. SP Kiểm tra quyền (Quan trọng nhất - Dùng để Check khi Load Form)
CREATE PROC [dbo].[sp_CheckQuyen]
	@MaTT char(8),
	@MaCN nvarchar(50)
AS
BEGIN
    -- Nếu là Quản lý (Admin) thì luôn cho phép (Bỏ qua check)
    DECLARE @ChucVu nvarchar(50)
    SELECT @ChucVu = ChucVu FROM ThuThu WHERE MaTT = @MaTT
    
    IF @ChucVu = N'Quản lý' 
        SELECT 1 as KetQua -- Admin auto được quyền
    ELSE
    BEGIN
        -- Kiểm tra trong bảng phân quyền
	    IF EXISTS (SELECT 1 FROM PhanQuyen WHERE MaTT = @MaTT AND MaCN = @MaCN AND CoQuyen = 1)
            SELECT 1 as KetQua
        ELSE
            SELECT 0 as KetQua
    END
END
GO














CREATE PROCEDURE [dbo].[sp_DeletePhieuPhat]
    @MaPP CHAR(8)
AS
BEGIN
    SET NOCOUNT ON;

    -- Thực hiện xóa
    DELETE FROM PhieuPhat WHERE MaPP = @MaPP;
END
GO

drop table DM_ChucNang

select *
from dm_chucnang

INSERT INTO DM_ChucNang (MaCN, TenHienThi, NhomChucNang) VALUES 
('SACH_XEM', N'Truy cập Form Sách', N'Quản lý Sách'),
('SACH_THEM', N'Thêm Sách mới', N'Quản lý Sách'),
('SACH_SUA', N'Sửa Sách', N'Quản lý Sách'),
('SACH_XOA', N'Xóa Sách', N'Quản lý Sách'),

('KHO_XEM', N'Truy cập Quản lý Kho', N'Quản lý Kho')

CREATE TABLE [dbo].[PhanQuyen](
	[MaTT] [char](8) NOT NULL,         -- Ai?
	[MaCN] [nvarchar](50) NOT NULL,    -- Được làm gì?
	[CoQuyen] [bit] DEFAULT 0,         -- 1: Được, 0: Cấm
	PRIMARY KEY ([MaTT], [MaCN]),
	FOREIGN KEY ([MaTT]) REFERENCES [dbo].[ThuThu] ([MaTT]),
	FOREIGN KEY ([MaCN]) REFERENCES [dbo].[DM_ChucNang] ([MaCN])
)





 PROCEDURE [dbo].[sp_UpdatePhieuPhat]
    @MaPP CHAR(8),
    @MaLoi CHAR(8),
    @NgayTao DATE,
    @TrangThaiThanhToan BIT
AS
BEGIN
    UPDATE PhieuPhat
    SET 
        MaLoi = @MaLoi,
        NgayTao = @NgayTao,
        TrangThaiThanhToan = @TrangThaiThanhToan
    WHERE MaPP = @MaPP
END
GO


select *
from BanSaoSach



select *
from BanSaoSach bs join DauSach ds on ds.Mads = bs.MaDS
                    join ChiTietNhapKho ct on ct.MaDS = ds.MaDS
where bs.MaPN = ct.MaPN






ALTER PROCEDURE [dbo].[sp_BaoCao_TienPhat]
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SELECT 
        pp.MaPP, 
        ISNULL(dg.HoTen, N'Khách vãng lai') AS HoTen, -- Nếu không tìm thấy độc giả thì để mặc định
        pp.NgayTao, 
        ISNULL(Loi.TenLoi, N'Lỗi không xác định') AS TenLoi,
        
        -- LOGIC TÍNH TIỀN
        CASE 
            -- Cẩn thận: Chuỗi so sánh phải chính xác tuyệt đối cả dấu cách
            WHEN Loi.LOAILOI IS NOT NULL AND Loi.LOAILOI = N'Theo Giá bìa' THEN ISNULL(nk.GiaNhap, 0) 
            ELSE ISNULL(Loi.MucPhat, 0) 
        END AS SoTien

    FROM PhieuPhat pp
    -- Chuyển sang LEFT JOIN để nếu mất dấu vết mượn trả vẫn hiện phiếu phạt
    LEFT JOIN ChiTietMuonTra ct ON pp.MaPM = ct.MaPM AND pp.MaBS = ct.MaBS
    LEFT JOIN PhieuMuon pm ON ct.MaPM = pm.MaPM
    LEFT JOIN DocGia dg ON pm.MaDG = dg.MaDG
    LEFT JOIN DSLoiViPham Loi ON pp.MaLoi = Loi.MaLoi
    LEFT JOIN BanSaoSach bs ON pp.MaBS = bs.MaBS -- Link trực tiếp từ PP sang BS cho chắc
    LEFT JOIN ChiTietNhapKho nk ON bs.MaPN = nk.MaPN AND bs.MaDS = nk.MaDS
    
    WHERE pp.NgayTao BETWEEN @TuNgay AND @DenNgay
END

SELECT * FROM PhieuPhat 
-- Nhớ thay ngày cho đúng định dạng yyyy-MM-dd
WHERE NgayTao BETWEEN '2025-01-01' AND '2025-12-31'

  exec sp_BaoCao_MuonSach @TuNgay = '2025-01-01', @DenNgay = '2025-12-31'




  select bs.mabs, ds.MaDS, TenDS, count(*) as sl
  from ChiTietMuonTra ct join BanSaoSach bs on bs.MaBS = ct.MaBS
                    join DauSach ds on ds.MaDS = bs.MaDS
  group by bs.mabs, ds.MaDS, TenDS
  order by sl desc


  select count(*)
  from ChiTietMuonTra


  exec sp_BaoCao_NhapKho @TuNgay = '2025-01-01', @DenNgay = '2025-12-31'

 CREATE PROCEDURE [dbo].[sp_BaoCao_NhapKho]
    @TuNgay DATE,
    @DenNgay DATE
AS
BEGIN
    SELECT 
        pn.MaPN,
        pn.NgayNhap,
        ncc.TenNCC,
        tt.HoTenTT, -- Tên thủ thư nhập
        ds.TenDS,   -- Tên sách
        ct.SLNhap,
        ct.GiaNhap,
        (ct.SLNhap * ct.GiaNhap) AS ThanhTien -- Tính tổng tiền từng dòng
    FROM PhieuNhapKho pn
    JOIN ChiTietNhapKho ct ON pn.MaPN = ct.MaPN
    JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
    JOIN ThuThu tt ON pn.MaTT = tt.MaTT
    JOIN DauSach ds ON ct.MaDS = ds.MaDS
    WHERE pn.NgayNhap BETWEEN @TuNgay AND @DenNgay
    ORDER BY pn.NgayNhap DESC, pn.MaPN ASC
END
GO




























CREATE OR ALTER PROCEDURE [dbo].[sp_UpdateChiTietNhapKho_PriceOnly]
    @MaPN char(8),
    @MaDS char(6),
    @GiaNhapMoi decimal(18,2)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Chỉ cập nhật Giá Nhập trong ChiTietNhapKho
        UPDATE ChiTietNhapKho
        SET GiaNhap = @GiaNhapMoi
        WHERE MaPN = @MaPN AND MaDS = @MaDS;

        -- KHÔNG CẬP NHẬT BanSaoSach NỮA

        -- 2. Cập nhật lại Tổng Tiền cho Phiếu Nhập (Để Header hiển thị đúng)
        -- (Thực ra Trigger Update của bạn đã làm việc này rồi, 
        -- nhưng cập nhật thủ công ở đây cũng không sao để đảm bảo data realtime ngay lập tức)
        
        /* Nếu bạn đã có Trigger [TRG_CT_NK_Update_TongSL_TongGiaTri] hoạt động tốt 
           thì không cần đoạn code tính tổng dưới đây. 
           Tuy nhiên, để chắc chắn, tôi vẫn để logic tính lại ở đây.
        */
        
        DECLARE @TongGiaTri decimal(18,2)
        SELECT @TongGiaTri = SUM(SLNhap * GiaNhap) 
        FROM ChiTietNhapKho 
        WHERE MaPN = @MaPN
        
        UPDATE PhieuNhapKho 
        SET TongGiaTri = @TongGiaTri 
        WHERE MaPN = @MaPN

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO


exec sp_getallphieunhap


CREATE PROCEDURE [dbo].[sp_UpdateChiTietNhapKho]
    @MaPN char(8),
    @MaDS char(6),
    @GiaNhapMoi decimal(18,2),
    @MaKeMoi char(6)
AS
BEGIN
    BEGIN TRANSACTION;
    BEGIN TRY
        -- 1. Cập nhật Giá Nhập trong ChiTietNhapKho
        UPDATE ChiTietNhapKho
        SET GiaNhap = @GiaNhapMoi
        WHERE MaPN = @MaPN AND MaDS = @MaDS;

        -- 2. Cập nhật Kệ Sách cho tất cả Bản sao thuộc lô nhập này
        -- (Chỉ cập nhật những cuốn chưa bị chuyển kệ khác, hoặc cập nhật tất cả tùy nghiệp vụ)
        -- Ở đây ta cập nhật tất cả bản sao sinh ra từ phiếu này + đầu sách này
        UPDATE BanSaoSach
        SET MaKe = @MaKeMoi
        WHERE MaPN = @MaPN AND MaDS = @MaDS;

        -- 3. Cập nhật lại Tổng Tiền cho Phiếu Nhập (Vì giá thay đổi)
        DECLARE @TongGiaTri decimal(18,2)
        SELECT @TongGiaTri = SUM(SLNhap * GiaNhap) 
        FROM ChiTietNhapKho 
        WHERE MaPN = @MaPN
        
        UPDATE PhieuNhapKho 
        SET TongGiaTri = @TongGiaTri 
        WHERE MaPN = @MaPN

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO







create PROCEDURE [dbo].[sp_UpdatePhieuNhapKho]
    @MaPN char(8),
    @MaNCC char(7),
    @NgayNhap date 
AS
BEGIN
    UPDATE PhieuNhapKho
    SET MaNCC = @MaNCC,
        NgayNhap = @NgayNhap -- Cập nhật thêm cột này
    WHERE MaPN = @MaPN
END
GO


use Library_GT

select *
from PhieuNhapKho

exec sp_UpdatePhieuNhapKho @MaNCC = 'NCC0002',@Ngaynhap = '2023-10-08', @MaPN = 'PN000001'

CREATE PROCEDURE [dbo].[sp_XoaPhieuNhapRong]
    @MaPN char(8)
AS
BEGIN
    -- 1. Kiểm tra xem phiếu này đã có sách nào chưa (trong bảng ChiTietNhapKho)
    IF EXISTS (SELECT 1 FROM ChiTietNhapKho WHERE MaPN = @MaPN)
    BEGIN
        -- Nếu có sách rồi, tung ra lỗi để C# bắt được
        RAISERROR(N'Không thể xóa: Phiếu nhập này đã có chi tiết sách. Vui lòng xóa sách trong phiếu trước!', 16, 1);
        RETURN;
    END

    -- 2. Nếu chưa có sách (Phiếu rỗng), cho phép xóa
    DELETE FROM PhieuNhapKho WHERE MaPN = @MaPN
END
GO







USE [Library_GT]
GO

-- 1. SP Lấy thông tin chi tiết mượn và Giá sách gốc để tính tiền
CREATE PROCEDURE [dbo].[sp_GetThongTinGiaoDichPhat]
    @MaPM char(10),
    @MaBS char(8)
AS
BEGIN
    SELECT 
        ds.TenDS,
        bs.Barcode,
        dg.MaDG,
        dg.HoTen,
        ISNULL(nk.GiaNhap, 0) as GiaSach -- Lấy giá gốc để phạt nếu làm mất/hư
    FROM ChiTietMuonTra ct
    JOIN BanSaoSach bs ON bs.MaBS = ct.MaBS
    JOIN DauSach ds ON ds.MaDS = bs.MaDS
    JOIN PhieuMuon pm ON pm.MaPM = ct.MaPM
    JOIN DocGia dg ON dg.MaDG = pm.MaDG
    -- Join để lấy giá tiền
    LEFT JOIN ChiTietNhapKho nk ON nk.MaPN = bs.MaPN AND nk.MaDS = bs.MaDS
    WHERE ct.MaPM = @MaPM AND ct.MaBS = @MaBS
END
GO

-- 2. SP Tự động sinh mã Phiếu Phạt (PPxxxxxx)
CREATE PROCEDURE [dbo].[sp_TaoMaPhieuPhat]
AS
BEGIN
    DECLARE @MaxMa char(8)
    DECLARE @NewMa char(8)
    
    SELECT TOP 1 @MaxMa = MaPP FROM PhieuPhat ORDER BY MaPP DESC

    IF @MaxMa IS NULL
        SET @NewMa = 'PP000001'
    ELSE
    BEGIN
        DECLARE @Number int = CAST(SUBSTRING(@MaxMa, 3, 6) AS int) + 1
        SET @NewMa = 'PP' + RIGHT('000000' + CAST(@Number AS varchar(6)), 6)
    END
    
    SELECT @NewMa
END
GO

-- 3. SP Thêm Phiếu Phạt
CREATE PROCEDURE [dbo].[sp_ThemPhieuPhat]
    @MaPP char(8),
    @MaLoi char(8),
    @MaTT char(8),
    @MaPM char(10),
    @MaBS char(8),
    @NgayTao date,
    @TrangThaiThanhToan bit
    -- Lưu ý: Database bạn chưa có cột SoTienPhat trong bảng PhieuPhat
    -- Nếu muốn lưu lịch sử tiền, bạn cần Alter Table thêm cột SoTienPhat.
    -- Ở đây tôi insert theo cấu trúc chuẩn bạn gửi.
AS
BEGIN
    INSERT INTO PhieuPhat(MaPP, MaLoi, MaTT, MaPM, MaBS, NgayTao, TrangThaiThanhToan)
    VALUES (@MaPP, @MaLoi, @MaTT, @MaPM, @MaBS, @NgayTao, @TrangThaiThanhToan)
END
GO






CREATE PROC [dbo].[sp_GetDanhSachDePhat]
AS
BEGIN
    SELECT 
        ct.MaPM,
        ct.MaBS,
        ds.TenDS,
        dg.HoTen,
        ct.HanTra,
        ct.NgayTraThucTe,
        ct.TinhTrangMuon
    FROM ChiTietMuonTra ct
    JOIN PhieuMuon pm ON pm.MaPM = ct.MaPM
    JOIN DocGia dg ON dg.MaDG = pm.MaDG
    JOIN BanSaoSach bs ON bs.MaBS = ct.MaBS
    JOIN DauSach ds ON ds.MaDS = bs.MaDS
    -- Chỉ lấy những phiếu chưa hoàn tất trọn vẹn hoặc đang mượn
    -- Tùy logic thư viện, ở đây tôi lấy tất cả để bạn dễ test
    ORDER BY pm.NgayMuon DESC
END




select MaPP, NgayTao, TrangThaiThanhToan, ds.MaLoi, TenLoi, MucPhat, ct.MaPM, ct.MaBS, dg.MaDG, HoTen, Barcode, TenDS
from PhieuPhat pp join chitietmuontra ct on ct.mapm = pp.mapm and ct.mabs = pp.mabs
                   join DSLoiViPham ds on ds.MaLoi = pp.MaLoi
                    join PhieuMuon pm on pm.MaPM = ct.MaPM
                    join DocGia dg on dg.MaDG = pm.MaDG
                    join BanSaoSach bs on bs.MaBS = ct.MaBS
                    join DauSach sach on sach.MaDS = bs.MaDS
    

    select *
    from PhieuPhat


    select *
    from PhieuPhat

    exec sp_GetPhieuPhat_ChiTiet

   alter PROCEDURE [dbo].[sp_GetPhieuPhat_ChiTiet]
AS
BEGIN
    SELECT 
        pp.MaPP,
        pp.NgayTao,
        pp.TrangThaiThanhToan,
        
        --Thông tin mượn
        ct.MaPM,
        ct.MaBS,

        -- Thông tin lỗi
        ds.MaLoi,
        ds.TenLoi,
        ds.LOAILOI,
        
        -- Thông tin sách và độc giả
        dg.MaDG,
        dg.HoTen,
        sach.TenDS,
        bs.Barcode,

        --Thông tin thủ thư
        PP.Matt,
        tt.HoTenTT,

        -- LOGIC TÍNH TIỀN QUAN TRỌNG
        CASE 
            WHEN ds.LOAILOI = N'Theo Giá bìa' THEN nk.GiaNhap -- Nếu lỗi theo giá bìa -> Lấy giá nhập
            ELSE ds.MucPhat                                   -- Nếu lỗi cố định -> Lấy mức phạt quy định
        END AS SoTienPhat

    FROM PhieuPhat pp
    JOIN ChiTietMuonTra ct ON ct.MaPM = pp.MaPM AND ct.MaBS = pp.MaBS
    JOIN DSLoiViPham ds ON ds.MaLoi = pp.MaLoi
    JOIN PhieuMuon pm ON pm.MaPM = ct.MaPM
    JOIN DocGia dg ON dg.MaDG = pm.MaDG
    JOIN BanSaoSach bs ON bs.MaBS = ct.MaBS
    JOIN DauSach sach ON sach.MaDS = bs.MaDS
    join ThuThu tt on tt.MaTT = pp.MaTT
    -- Join bảng nhập kho để lấy giá sách gốc
    LEFT JOIN ChiTietNhapKho nk ON nk.MaPN = bs.MaPN AND nk.MaDS = bs.MaDS
    
    ORDER BY pp.NgayTao DESC
END



select *
from ChuyenNganh

select *
from NgonNgu

select *
from NXB

                                           exec sp_getdocgia


                                           select *
                                           from DauSach



CREATE PROCEDURE sp_ThemDauSach
    @MaDS char(6),
    @MaTG char(8),
    @MaNXB char(8),
    @MaNN char(6),
    @MaCN char(6),
    @TenDS nvarchar(100),
    @SoTrang int,
    @SluongBS int,
    @TomTat nvarchar(200),
    @KichThuoc nvarchar(20),
    @ISBN varchar(13)
AS
BEGIN
    INSERT INTO DauSach (MaDS, MaTG, MaNXB, MaNN, MaCN, TenDS, SoTrang, SluongBS, TomTat, KichThuoc, ISBN)
    VALUES (@MaDS, @MaTG, @MaNXB, @MaNN, @MaCN, @TenDS, @SoTrang, @SluongBS, @TomTat, @KichThuoc, @ISBN)
END

exec sp_getdocgia

exec sp_getthuthu

exec 


ALTER PROCEDURE [dbo].[sp_GetAllPhieuMuon]
AS
BEGIN
    SELECT 
        PM.*, -- Lấy tất cả cột cũ của PhieuMuon
        CASE 
            -- 1. Ưu tiên cao nhất: Kiểm tra có sách TRỄ HẠN không?
            -- (Điều kiện: Hạn trả < Hôm nay VÀ chưa trả, HOẶC Ngày trả thực tế > Hạn trả)
            WHEN EXISTS (
                SELECT 1 
                FROM ChiTietMuonTra CT 
                WHERE CT.MaPM = PM.MaPM 
                AND (
                    (CT.HanTra < CAST(GETDATE() AS DATE) AND CT.NgayTraThucTe IS NULL) 
                    OR 
                    (CT.NgayTraThucTe > CT.HanTra)
                )
            ) THEN N'Trễ hạn'
            
            -- 2. Ưu tiên nhì: Kiểm tra có đang mượn không?
            WHEN EXISTS (
                SELECT 1 
                FROM ChiTietMuonTra CT 
                WHERE CT.MaPM = PM.MaPM 
                AND CT.TinhTrangMuon = N'Đang mượn'
            ) THEN N'Đang mượn'
            
            -- 3. Còn lại là Đã trả hết
            ELSE N'Đã trả đầy đủ'
        END AS TrangThaiFilter -- <--- Cột này dùng để lọc trên C#
    FROM PhieuMuon PM
END
GO

exec sp_GetAllPhieuMuon






select *
from ChiTietNhapKho

alter PROC sp_themchitiet_va_bansao
    @MaPN char(8),
    @MaDS char(6),      -- Mã đầu sách (Ví dụ: B18005)
    @MaKe char(6),      -- Mã kệ sách
    @SLNhap int,        -- Số lượng (Ví dụ: 5)
    @GiaNhap decimal(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- 1. Thêm vào bảng Chi Tiết Nhập
    INSERT INTO ChiTietNhapKho(MaPN, MaDS, SLNhap, GiaNhap)
    VALUES (@MaPN, @MaDS, @SLNhap, @GiaNhap)

    -- 2. Cập nhật Tổng Tiền và Tổng SL cho Phiếu Nhập (Trigger tự động cũng được, nhưng update luôn ở đây cho chắc)
    UPDATE PhieuNhapKho
    SET TongSL = TongSL + @SLNhap,
        TongGiaTri = TongGiaTri + (@SLNhap * @GiaNhap)
    WHERE MaPN = @MaPN

    -- 3. VÒNG LẶP TẠO BẢN SAO (CUỐN SÁCH)
    DECLARE @i int = 1
    
    -- Biến để tính toán mã
    DECLARE @MaxMaBS char(8)
    DECLARE @NextMaBS char(8)
    DECLARE @MaxBarcodeNum int
    DECLARE @NextBarcode varchar(20)
    
    WHILE @i <= @SLNhap
    BEGIN
        -- A. Sinh MaBS tự động (Logic: Lấy mã lớn nhất + 1)
        -- Format: BS000001
        SELECT TOP 1 @MaxMaBS = MaBS FROM BanSaosach ORDER BY MaBS DESC
        
        IF @MaxMaBS IS NULL SET @NextMaBS = 'BS000001'
        ELSE
        BEGIN
            DECLARE @NumBS int = CAST(SUBSTRING(@MaxMaBS, 3, 6) AS int) + 1
            SET @NextMaBS = 'BS' + RIGHT('000000' + CAST(@NumBS AS varchar(6)), 6)
        END

        -- B. Sinh Barcode theo MaDS (Logic: MaDS-XX)
        -- Tìm số thứ tự lớn nhất hiện có của đầu sách này. Ví dụ B18005-01 -> Lấy số 1.
        -- Hàm RIGHT(...) lấy phần đuôi sau dấu gạch ngang
        
        SELECT @MaxBarcodeNum = MAX(CAST(RIGHT(Barcode, LEN(Barcode) - LEN(@MaDS) - 1) AS int))
        FROM BanSaosach
        WHERE MaDS = @MaDS

        IF @MaxBarcodeNum IS NULL SET @MaxBarcodeNum = 0
        
        -- Tạo barcode tiếp theo: Ví dụ B18005-02
        SET @NextBarcode = RTRIM(@MaDS) + '-' + RIGHT('00' + CAST((@MaxBarcodeNum + 1) AS varchar(2)), 2)

        -- C. Insert vào bảng BanSao
        INSERT INTO BanSaoSach(MaBS, MaDS, MaKe, TinhTrang, Barcode, MaPN)
        VALUES (@NextMaBS, @MaDS, @MaKe, N'Có sẵn', @NextBarcode, @MaPN)

        -- Tăng biến đếm
        SET @i = @i + 1
    END
END




exec get_ChiTietMuonTra @MaPM = 'PM25020201'


alter PROC sp_themphieunhap
    @MaPN char(8),
    @MaTT char(8),
    @MaNCC char(7),
    @NgayNhap date
AS
BEGIN
    -- Kiểm tra xem mã phiếu có bị trùng không (đề phòng)
    IF EXISTS (SELECT 1 FROM Phieunhapkho WHERE MaPN = @MaPN)
    BEGIN
        RETURN -1; -- Trả về -1 nếu trùng
    END

    -- Thêm mới phiếu nhập, mặc định TongSL và TongGiaTri là 0
    INSERT INTO PhieuNhapKho(MaPN, MaTT, MaNCC, NgayNhap, TongSL, TongGiaTri)
    VALUES (@MaPN, @MaTT, @MaNCC, @NgayNhap, 0, 0)
    
    RETURN 1; -- Trả về 1 nếu thành công
END

select *
from bansaosach




create proc sp_getallphieunhap
as
begin
select Mapn, matt,mancc,NgayNhap,TongSL,TongGiaTri
from PhieuNhapKho
end

exec sp_getallphieunhap


ALTER PROC sp_getallphieunhap
AS
BEGIN
    -- Sắp xếp giảm dần để thấy phiếu mới nhất lên đầu
    SELECT MaPN, MaTT, MaNCC, NgayNhap, TongSL, TongGiaTri 
    FROM PhieuNhapKho 
    ORDER BY NgayNhap DESC 
END
GO


EXEC sp_getallphieunhap

ALTER PROC sp_getchitietphieunhap (@MaPN char(8))
AS
BEGIN
    -- Join với bảng DauSach (hoặc Sach) để lấy tên sách hiển thị lên lưới
    SELECT a.MaPN, a.MaDS, b.TenDS, a.SLNhap, a.GiaNhap, (a.SLNhap * a.GiaNhap) AS ThanhTien
    FROM ChiTietNhapKho a
    JOIN DauSach b ON a.MaDS = b.MaDS -- Giả sử bảng sách tên là DauSach
    WHERE a.MaPN = @MaPN
END
GO


CREATE PROC sp_getcbbdausach
AS
BEGIN
    SELECT MaDS, TenDS FROM DauSach
END
GO





create proc sp_getchitietphieunhap (@MaPN char(8))
as
begin
select MaPN, MaDS, SLNhap, GiaNhap
from ChiTietNhapKho
where MaPN = 'PN000001'
end

exec sp_getchitietphieunhap @MaPN = 'PN000001'


CREATE PROC sp_themphieunhap
    @MaPN char(8),
    @MaTT char(8),
    @MaNCC char(7),
    @NgayNhap date
AS
BEGIN
    INSERT INTO PhieuNhapKho(MaPN, MaTT, MaNCC, NgayNhap, TongSL, TongGiaTri)
    VALUES (@MaPN, @MaTT, @MaNCC, @NgayNhap, 0, 0) -- Mặc định 0
END


select *
from ChiTietNhapKho 

select dg.MaDG
from DocGia dg join PhieuMuon pm on dg.MaDG= pm.MaDg
                   join ChiTietMuonTra ct on ct.MaPM = pm.MaPM
                   join PhieuPhat pp on pp.mabs = ct.MaBS and pp.mapm = ct.MaPM
where NgayTraThucTe is null or TrangThaiThanhToan = 0 or TrangThaiHoatDong = 0

select *
from phieumuon

update ThongSoLND
set SoLanGiaHan = '14'
where MaLoaiDG = 'L02'

select *
from dausach

SELECT MaLoaiDG, TenLoaiDG FROM LoaiDG

select *
from GiangVien

alter table giangvien
add constraint chk_GV_HH check (Hocham in (N'Thạc sĩ',N'Tiến sĩ',N'PGS. Tiến sĩ',N'Giáo sư'))

alter table docgia
alter column HSD date not null

ALTER TABLE DocGia
ADD TrangThaiHoatDong BIT NOT NULL DEFAULT 1

  ALTER TABLE DOCGIA
  ADD CONSTRAINT CHK_DG_GioiTinh Check (GioiTinh in (N'Nam',N'Nữ'))

  
  ALTER TABLE THUTHU
  ADD CONSTRAINT CHK_TT_GioiTinh Check (GioiTinh in (N'Nam',N'Nữ'))

  ALTER TABLE BANSAOSACH
  ADD CONSTRAINT CHK_TinhTrang Check (TinhTrang in (N'Có sẵn',N'Đang mượn',N'Hư hỏng', N'Mất'))

  alter table dausach
add constraint FK_DauSach_ChuyenNganh FOREIGN KEY (MACN) REFERENCES ChuyenNganh(MaCN) 

alter table dausach
drop constraint FK_DauSach_ChuyenNganh

ALTER TABLE DAUSACH
ALTER COLUMN MACN CHAR(6) NOT NULL

ALTER TABLE dbo.DauSach
ALTER COLUMN ISBN varchar(13) NOT NULL

								------------- RANG BUOC DU LIEU ---------------------
--============================ MIEN GIA TRI ========================
--1. 
ALTER TABLE DocGia
ADD CONSTRAINT CK_DocGia_Email CHECK (Email LIKE '%@%');

ALTER TABLE DocGia
ADD CONSTRAINT CK_TG_GioiTinh CHECK (gioitinh in (N'Nam', N'Nữ'));

ALTER TABLE DocGia
ADD CONSTRAINT CK_DocGia_SDT CHECK (LEN(SDT) BETWEEN 9 AND 12);

ALTER TABLE LoaiDG
ALTER COLUMN MaLoaiDG CHAR(3) NOT NULL;

ALTER TABLE LoaiDG
ADD CONSTRAINT UQ_LoaiDG_TenLoaiDG UNIQUE (TenLoaiDG);

ALTER TABLE ThongSoLND
ADD CONSTRAINT CK_ThongSoLND_SoSachToiDa CHECK (SoSachToiDa > 0),
    CONSTRAINT CK_ThongSoLND_TGMuonToida CHECK (TGMuonToida_Ngay > 0),
    CONSTRAINT CK_ThongSoLND_SoLanGiaHan CHECK (SoLanGiaHan > 0),
    CONSTRAINT CK_ThongSoLND_PhiPhat CHECK (PhiPhat >= 0);


    ALTER TABLE DauSach
ADD CONSTRAINT CK_DauSach_SoTrang CHECK (SoTrang > 0),
    CONSTRAINT CK_DauSach_GiaBia CHECK (GiaBia >= 0),
    CONSTRAINT CK_DauSach_ISBN_Length CHECK (LEN(ISBN) = 13),
    CONSTRAINT UQ_DauSach_ISBN UNIQUE (ISBN),
    CONSTRAINT CK_DauSach_KichThuoc CHECK (KichThuoc LIKE '[0-9]%x[0-9]%');

    ALTER TABLE BanSaoSach
ADD  CONSTRAINT UQ_BanSaoSach_Barcode UNIQUE (Barcode);

alter table bansaosach
drop constraint UQ__BanSaoSa__177800D3515CB647

ALTER TABLE KeSach
ADD CONSTRAINT CK_KeSach_SucChua CHECK (SucChua > 0);

ALTER TABLE PhieuMuon
ADD CONSTRAINT CK_PhieuMuon_NgayMuon CHECK (NgayMuon <= GETDATE()),
    CONSTRAINT CK_PhieuMuon_SoLuong CHECK (SoLuongMuon > 0);

    ALTER TABLE ChiTietMuonTra
    add CONSTRAINT CK_ChiTietMuonTra_TinhTrang CHECK (TinhTrangMuon IN (N'Đang mượn', N'Đã trả', N'Quá hạn chưa trả',N'Trả trễ hạn'));


    ADD CONSTRAINT CK_ChiTietMuonTra_SoNgayGiaHan CHECK (SoNgayGiaHan >= 0),


    alter table chitietmuontra
    drop constraint CK_ChiTietMuonTra_TinhTrang

    ALTER TABLE PhieuPhat
ADD CONSTRAINT CK_PhieuPhat_SoTien CHECK (SoTienPhat >= 0),
    CONSTRAINT CK_PhieuPhat_TrangThai CHECK (TrangThaiThanhToan IN (0, 1));

    ALTER TABLE NhaCungCap
ADD CONSTRAINT CK_NCC_Email CHECK (Email LIKE '%@%');

ALTER TABLE ChiTietNhapKho
ADD CONSTRAINT CK_CTNhapKho_SL CHECK (SLNhap > 0),
    CONSTRAINT CK_CTNhapKho_Gia CHECK (GiaNhap > 0);

    ALTER TABLE PhieuNhapKho
ADD CONSTRAINT CK_PNK_TongSL CHECK (TongSL >= 0),
    CONSTRAINT CK_PNK_TongGiaTri CHECK (TongGiaTri >= 0);

    ALTER TABLE USERS
ADD CONSTRAINT CK_Users_MK CHECK (LEN(MK) >= 6);

ALTER TABLE dbo.ChiTietMuonTra
ALTER COLUMN HanTra date NOT NULL;

ALTER TABLE dbo.ChiTietMuonTra
ALTER COLUMN SoNgayGiaHan int NOT NULL;

ALTER TABLE dbo.ChiTietMuonTra
ADD CONSTRAINT DF_ChiTietMuonTra_SoNgayGiaHan
DEFAULT 0 FOR SoNgayGiaHan;


ALTER TABLE ChiTietMuonTra
DROP CONSTRAINT DF_ChiTietMuonTra_SoNgayGiaHan

ALTER TABLE dbo.ChiTietMuonTra
ALTER COLUMN NgayTraThucTe date NOT NULL;

ALTER TABLE dbo.ChiTietMuonTra
ALTER COLUMN TinhTrangMuon nvarchar(20) NOT NULL;



----------------------- cài trigger ----------------------------
--1. Cập nhật tình trạng sách khi mượn --> Đang mượn
            CREATE TRIGGER Trg_CTMT_CapNhatDangMuon
			on CHITIETMUONTRA
			after insert
			as
				IF EXISTS (SELECT *  FROM inserted JOIN BanSaoSach on inserted.MaBS = BanSaosach.MaBS WHERE TinhTrang like N'Đang mượn')
					BEGIN
						PRINT N'Sách đang được mượn'
						rollback tran
					END
				ELSE 
				BEGIN
					UPDATE BanSaoSach
					SET TinhTrang = N'Đang mượn'
					FROM bansaosach join inserted on bansaoSach.MaBS = inserted.MaBS
					WHERE NgayTraThucTe is null
				END

  --  Trigger 2: Cập nhật tình trạng sách khi trả --> có sẵn
			CREATE TRIGGER Trg_UpdateSachKhiTra
			On chitietmuontra
			after update
			as
			 IF (UPDATE (NgayTraThucTe)) --Khi này sách được ghi nhận trả (ngaytrathute != null)
				BEGIN
					Update BanSaoSach
					set TinhTrang = N'Có sẵn'
					From BanSaoSach join inserted on BanSaoSach.MaBS= inserted.MaBS
					where NgayTraThucTe is not null
				END

	-- Trigger 3: Hạn trả và ngày trả thực tế phải lớn hơn ngày mượn
			CREATE TRIGGER Trg7_HanTraVaNgayMuon
			ON CHITIETMUONTRA
			FOR INSERT, UPDATE
			AS
					IF EXISTS (SELECT *
							  FROM inserted JOIN PhieuMuon ON PhieuMuon.MaPM = inserted.MaPM
							  WHERE HANTRA < NgayMuon OR NgayTraThucTe < NgayMuon)
					BEGIN
						PRINT N'Ngày trả thực tế hoặc hạn trả phải lớn hơn ngày mượn sách!'
						rollback tran
					END
                

                if exists

                use Library_GT
                
                
              
        
                

				-- Trg4: Tự động cập nhật số lượng bản sao trong đầu sách nếu thêm hoặc xóa 1 bản sao
		CREATE TRIGGER Trg5_CapNhatSLBanSao
		ON BANSAOSACH
		FOR INSERT, DELETE
		AS
		 IF EXISTS (SELECT * FROM inserted )
			BEGIN
				UPDATE DauSach
				SET SluongBS = SluongBS + (SELECT COUNT(*) from inserted WHERE MaDS = DauSach.MaDS)
				FROM DauSach JOIN inserted ON DauSach.MaDS = inserted.MaDS
			END
		 IF EXISTS (SELECT * FROM deleted)
			BEGIN
				UPDATE DauSach
				SET SluongBS = SluongBS - (SELECT COUNT(*) from deleted WHERE MaDS = DauSach.MaDS)				
				FROM DauSach JOIN deleted ON DauSach.MaDS =deleted.MaDS 
			END

		--Trigger chat sửa:
				CREATE TRIGGER Trg_CapNhatSoLuongBanSao
					ON BanSaoSach
					AFTER INSERT, DELETE
					AS
					BEGIN
						SET NOCOUNT ON;

						-- Tập hợp tất cả MaDS bị ảnh hưởng bởi INSERT hoặc DELETE
						DECLARE @MaDSTable TABLE (MaDS VARCHAR(6));

						INSERT INTO @MaDSTable (MaDS)
						SELECT MaDS FROM inserted
						UNION
						SELECT MaDS FROM deleted;

						-- Cập nhật lại SoLuong bằng cách đếm thực tế trong BanSaoSach
						UPDATE DS
						SET SluongBS = ISNULL(BSS.SoLuongThucTe, 0)
						FROM DauSach DS
						INNER JOIN @MaDSTable Temp ON DS.MaDS = Temp.MaDS
						LEFT JOIN (
							SELECT MaDS, COUNT(*) AS SoLuongThucTe
							FROM BanSaoSach
							GROUP BY MaDS
						) BSS ON DS.MaDS = BSS.MaDS;
					END

					-- Trigger 5:  cập nhật số lượng sách mượn trong phiếu mượn

					CREATE TRIGGER Trg_CapNhatSoLuongSachMuon
			ON ChiTietMuonTra
			AFTER INSERT, DELETE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Tập hợp tất cả MaPM bị ảnh hưởng bởi INSERT hoặc DELETE
				DECLARE @PhieuMuonTable TABLE (MaPM VARCHAR(10));

				INSERT INTO @PhieuMuonTable (MaPM)
				SELECT MaPM FROM inserted
				UNION
				SELECT MaPM FROM deleted;

				CREATE TRIGGER Trg_CapNhatTinhTrangMuon
										ON ChiTietMuonTra
										AFTER UPDATE
										AS
										BEGIN
											SET NOCOUNT ON;

											UPDATE ct
											SET TinhTrangMuon = 
												CASE 
													WHEN i.NgayTraThucTe IS NULL THEN N'Đang mượn'
													WHEN i.NgayTraThucTe = i.HanTra THEN N'Trả đúng hạn'
													WHEN i.NgayTraThucTe > i.HanTra THEN N'Trả trễ hạn'
													ELSE ct.TinhTrangMuon
												END
											FROM ChiTietMuonTra ct
											INNER JOIN Inserted i 
												ON ct.MaPM = i.MaPM AND ct.MaBS = i.MaBS;
										END

					-- Cập nhật lại SoLuongSachMuon trong bảng PhieuMuon
				UPDATE PM
				SET SoLuongSachMuon = ISNULL(CT.SoLuongThucTe, 0)
				FROM PhieuMuon PM
				INNER JOIN @PhieuMuonTable Temp ON PM.MaPM = Temp.MaPM
				LEFT JOIN (
					SELECT MaPM, COUNT(*) AS SoLuongThucTe
					FROM ChiTietMuonTra
					GROUP BY MaPM
				) CT ON PM.MaPM = CT.MaPM;
			END


				-- TRIGGER 6: Số lượng bản sao sách phải lớn hơn hoặc bằng  tổng số lượng group by trong bản sao
		CREATE TRIGGER Trg_KiemTraSoLuongBanSaoHopLe
			ON BanSaoSach
			AFTER INSERT, DELETE
			AS
			BEGIN
				SET NOCOUNT ON;

				-- Tập hợp tất cả MaDS bị ảnh hưởng
				DECLARE @MaDSs TABLE (MaDS varchar(6));
    
				INSERT INTO @MaDSs (MaDS)
				SELECT DISTINCT MaDS FROM inserted
				UNION
				SELECT DISTINCT MaDS FROM deleted;

				-- Kiểm tra ràng buộc với từng MaDS
				IF EXISTS (
					SELECT 1
					FROM @MaDSs ds
					JOIN (
						SELECT MaDS, COUNT(*) AS SoBanSao
						FROM BanSaoSach
						GROUP BY MaDS
					) bss ON ds.MaDS = bss.MaDS
					JOIN DauSach dsach ON dsach.MaDS = bss.MaDS
					WHERE bss.SoBanSao > dsach.SoLuong
				)
				BEGIN
					RAISERROR(N'Số lượng bản sao thực tế vượt quá số lượng khai báo trong bảng DauSach.', 16, 1);
					ROLLBACK TRANSACTION;
					RETURN;
				END
			END

			-- TRIGGER 7 : Cập nhật tình trạng mượn mới 
			CREATE TRIGGER [dbo].[Trg_CapNhatTinhTrangMuonMoi]
									ON [dbo].[ChiTietMuonTra]
									AFTER UPDATE
									AS
									BEGIN
										SET NOCOUNT ON;

										-- Cập nhật tình trạng mượn khi NgayTraThucTe được thay đổi
										UPDATE ct
										SET TinhTrangMuon = 
											CASE 
												WHEN i.NgayTraThucTe IS NULL THEN N'Đang mượn'
												WHEN i.NgayTraThucTe <= i.HanTra THEN N'Trả đúng hạn'
												WHEN i.NgayTraThucTe > i.HanTra THEN N'Trả trễ hạn'
												ELSE ct.TinhTrangMuon
											END
										FROM ChiTietMuonTra ct
										INNER JOIN Inserted i 
											ON ct.MaPM = i.MaPM AND ct.MaBanSao = i.MaBanSao
										WHERE i.NgayTraThucTe IS NOT NULL;  -- Chỉ xử lý khi có ngày trả thực tế
									END


									----trg8
									CREATE TRIGGER trg_UpdateHanSD
									ON DocGia
									AFTER INSERT
									AS
									BEGIN
										SET NOCOUNT ON;

										UPDATE D
										SET D.HSD = 
											CASE 
												WHEN D.MaLoaiDG = 'L01' THEN DATEFROMPARTS(CAST(LEFT(S.NienKhoa, 4) AS INT) + 6, 12, 31)
												WHEN D.MaLoaiDG = 'L02' THEN DATEADD(YEAR, 6, G.NamLV)
												ELSE '2026-12-31'
											END
										FROM DocGia D
										LEFT JOIN SinhVien S ON D.MaDG = S.MaDG
										LEFT JOIN GiangVien G ON D.MaDG = G.MaDG
										WHERE D.MaDG IN (SELECT MaDG FROM INSERTED);
									END;

							--- insert dữ liệu 
							INSERT INTO LoaiDG (MaLoaiDG, TenLoaiDG, Mota) VALUES
('L01', N'Sinh Viên', N'Độc giả là sinh viên của trường.'),
('L02', N'Giảng Viên', N'Độc giả là giảng viên/cán bộ của trường.');


INSERT INTO ThongSoLND (MaLoaiDG, SoSachToiDa, TGMuonToiDa_Ngay, PhiPhat, SoLanGiaHan) VALUES
('L01', 3, 14, 1500.00, 1), -- Sinh Viên: mượn tối đa 5 cuốn, 14 ngày
('L02', 5, 30, 2000.00, 2); -- Giảng Viên: mượn tối đa 10 cuốn, 30 ngày

alter table khoa
alter column MAkhoa char(6) not null


SET NOCOUNT ON;
TRUNCATE TABLE Khoa; -- Nếu bạn muốn xóa dữ liệu cũ trước khi chèn

INSERT INTO Khoa (MaKhoa, TenKhoa, Mota, PhongLV) VALUES
('CNT20001', N'Công nghệ Thông tin', N'Đào tạo chuyên ngành CNTT và Khoa học Máy tính.', N'A201'),
('KTE20010', N'Kinh tế và Quản trị', N'Đào tạo các ngành Kinh tế, Quản trị Kinh doanh.', N'B305'),
('XDD20025', N'Kỹ thuật Xây dựng', N'Đào tạo Kỹ sư Xây dựng và Cơ khí.', N'C101'),
('NNG21001', N'Ngoại ngữ', N'Đào tạo các chuyên ngành ngôn ngữ.', N'D402'),
('YDH21005', N'Y Dược học', N'Đào tạo các chuyên ngành Y, Dược.', N'E501'),
('KHT21015', N'Khoa học Tự nhiên', N'Đào tạo các ngành Toán, Lý, Hóa, Sinh.', N'F603'),
('MTB22001', N'Môi trường và Bảo tồn', N'Đào tạo các ngành Khoa học Môi trường.', N'G702'),
('TTC22008', N'Thể dục Thể thao', N'Đào tạo các ngành giáo dục thể chất.', N'H801'),
('HHS23001', N'Hóa học và Sinh học', N'Đào tạo các ngành hóa học và sinh học.', N'I902'),
('QLD23005', N'Quản lý Đất đai', N'Đào tạo chuyên ngành quản lý đất đai.', N'J103');

DECLARE @i INT = 11; -- Bắt đầu từ ID 11
DECLARE @MaKhoaPrefix CHAR(3);
DECLARE @NamThanhLap CHAR(2);
DECLARE @TenKhoa NVARCHAR(100);

WHILE @i <= 50
BEGIN
    -- Chọn Mã Khoa 3 ký tự và Năm ngẫu nhiên
    SELECT @MaKhoaPrefix =
        CASE @i % 5
            WHEN 0 THEN 'CKH' -- Cơ Khí
            WHEN 1 THEN 'DTV' -- Điện Tử Viễn Thông
            WHEN 2 THEN 'GTX' -- Giao Thông Vận Tải
            WHEN 3 THEN 'TTL' -- Triết Học
            ELSE 'VHO' -- Văn Hóa Học
        END;

    -- Năm ngẫu nhiên từ 20 đến 24
    SET @NamThanhLap = RIGHT(CAST(2020 + (@i % 5) AS VARCHAR(4)), 2); 
    
    -- Tên Khoa
    SET @TenKhoa = N'Khoa ' + @MaKhoaPrefix + ' - Bộ môn ' + RIGHT('00' + CAST(@i AS VARCHAR(3)), 3);

    -- Chèn dữ liệu với MaKhoa 8 ký tự: <Mã 3 Ký tự><YY><NNN>
    INSERT INTO Khoa (MaKhoa, TenKhoa, Mota, PhongLV) VALUES
    (
        @MaKhoaPrefix + @NamThanhLap + RIGHT('00' + CAST(@i AS VARCHAR(3)), 3),
        @TenKhoa,
        N'Mô tả chi tiết cho ' + @TenKhoa,
        N'Phòng ' + @MaKhoaPrefix + CAST(@i AS NVARCHAR(5))
    );
    
    SET @i = @i + 1;
END;
SET NOCOUNT OFF;

SELECT *
FROM Khoa


SET NOCOUNT ON;

-- KHUYẾN CÁO: Nếu bạn đã chèn dữ liệu, hãy chạy lệnh này trước để xóa toàn bộ dữ liệu cũ
-- TRUNCATE TABLE Khoa; 

-- Bảng tạm chứa 20 Mã viết tắt và Tên khoa cụ thể, có ý nghĩa hơn
IF OBJECT_ID('tempdb..#MaKhoaChuyenNghiep') IS NOT NULL DROP TABLE #MaKhoaChuyenNghiep;

CREATE TABLE #MaKhoaChuyenNghiep (ID INT IDENTITY(1,1), Prefix CHAR(3), TenKhoa NVARCHAR(100), MotaThem NVARCHAR(100));

INSERT INTO #MaKhoaChuyenNghiep (Prefix, TenKhoa, MotaThem) VALUES
('CNT', N'Khoa Công nghệ Phần mềm', N'Đào tạo phát triển ứng dụng và hệ thống.'),
('KTE', N'Khoa Quản trị Kinh doanh', N'Chuyên ngành Quản lý, Marketing và Khởi nghiệp.'),
('XDD', N'Khoa Kỹ thuật Xây dựng Dân dụng', N'Thiết kế và thi công công trình dân dụng.'),
('NNG', N'Khoa Ngôn ngữ Anh', N'Nghiên cứu và giảng dạy ngôn ngữ, văn hóa Anh.'),
('KHT', N'Khoa Khoa học Máy tính', N'Chuyên về thuật toán, AI và cấu trúc dữ liệu.'),
('CKH', N'Khoa Cơ khí Chế tạo', N'Công nghệ CAD/CAM/CNC và sản xuất.'),
('DTV', N'Khoa Điện tử Viễn thông', N'Thiết kế mạch, mạng truyền thông và IoT.'),
('GTX', N'Khoa Kỹ thuật Giao thông Vận tải', N'Quy hoạch và quản lý hệ thống giao thông.'),
('TTH', N'Khoa Triết học', N'Nghiên cứu lịch sử và hệ tư tưởng Triết học.'),
('VHO', N'Khoa Văn hóa học', N'Nghiên cứu các lĩnh vực văn hóa và xã hội.'),
('QLS', N'Khoa Quản lý Tài nguyên và Môi trường', N'Quản lý sử dụng đất và tài nguyên nước.'),
('HOC', N'Khoa Hóa học Ứng dụng', N'Nghiên cứu vật liệu mới và công nghiệp hóa chất.'),
('VLX', N'Khoa Vật lý Kỹ thuật', N'Ứng dụng các nguyên lý vật lý vào công nghệ.'),
('TTT', N'Khoa Toán học và Thống kê', N'Phân tích dữ liệu và mô hình hóa toán học.'),
('SNH', N'Khoa Sinh học và Công nghệ Sinh học', N'Nghiên cứu di truyền và công nghệ thực phẩm.'),
('LLC', N'Khoa Lý luận Chính trị', N'Nghiên cứu các môn Mác-Lênin và Tư tưởng Hồ Chí Minh.'),
('MTG', N'Khoa Mỹ thuật Công nghiệp', N'Thiết kế đồ họa, thời trang và nội thất.'),
('BCH', N'Khoa Bảo hộ Lao động', N'Quản lý an toàn, sức khỏe và môi trường.'),
('TDC', N'Khoa Thể dục Thể thao', N'Đào tạo huấn luyện viên và giáo viên thể chất.'),
('TCS', N'Khoa Tài chính - Ngân hàng', N'Phân tích đầu tư và quản lý rủi ro tài chính.');

-- Khởi tạo biến đếm và các biến dữ liệu
CREATE TABLE #MaKhoaChuyenNghiep (ID INT IDENTITY(1,1), Prefix CHAR(3), TenKhoa NVARCHAR(100), MotaThem NVARCHAR(100));
INSERT INTO #MaKhoaChuyenNghiep (Prefix, TenKhoa, MotaThem) VALUES
('CNT', N'Khoa Công nghệ Phần mềm', N'Đào tạo phát triển ứng dụng và hệ thống.'),
('KTE', N'Khoa Quản trị Kinh doanh', N'Chuyên ngành Quản lý, Marketing và Khởi nghiệp.'),
('XDD', N'Khoa Kỹ thuật Xây dựng Dân dụng', N'Thiết kế và thi công công trình dân dụng.'),
('NNG', N'Khoa Ngôn ngữ Anh', N'Nghiên cứu và giảng dạy ngôn ngữ, văn hóa Anh.'),
('KHT', N'Khoa Khoa học Máy tính', N'Chuyên về thuật toán, AI và cấu trúc dữ liệu.'),
('CKH', N'Khoa Cơ khí Chế tạo', N'Công nghệ CAD/CAM/CNC và sản xuất.'),
('DTV', N'Khoa Điện tử Viễn thông', N'Thiết kế mạch, mạng truyền thông và IoT.'),
('GTX', N'Khoa Kỹ thuật Giao thông Vận tải', N'Quy hoạch và quản lý hệ thống giao thông.'),
('TTH', N'Khoa Triết học', N'Nghiên cứu lịch sử và hệ tư tưởng Triết học.'),
('VHO', N'Khoa Văn hóa học', N'Nghiên cứu các lĩnh vực văn hóa và xã hội.'),
('QLS', N'Khoa Quản lý Tài nguyên và Môi trường', N'Quản lý sử dụng đất và tài nguyên nước.'),
('HOC', N'Khoa Hóa học Ứng dụng', N'Nghiên cứu vật liệu mới và công nghiệp hóa chất.'),
('VLX', N'Khoa Vật lý Kỹ thuật', N'Ứng dụng các nguyên lý vật lý vào công nghệ.'),
('TTT', N'Khoa Toán học và Thống kê', N'Phân tích dữ liệu và mô hình hóa toán học.'),
('SNH', N'Khoa Sinh học và Công nghệ Sinh học', N'Nghiên cứu di truyền và công nghệ thực phẩm.'),
('LLC', N'Khoa Lý luận Chính trị', N'Nghiên cứu các môn Mác-Lênin và Tư tưởng Hồ Chí Minh.'),
('MTG', N'Khoa Mỹ thuật Công nghiệp', N'Thiết kế đồ họa, thời trang và nội thất.'),
('BCH', N'Khoa Bảo hộ Lao động', N'Quản lý an toàn, sức khỏe và môi trường.'),
('TDC', N'Khoa Thể dục Thể thao', N'Đào tạo huấn luyện viên và giáo viên thể chất.'),
('TCS', N'Khoa Tài chính - Ngân hàng', N'Phân tích đầu tư và quản lý rủi ro tài chính.');


DELETE Khoa

-- Khởi tạo biến đếm và các biến dữ liệu
DECLARE @i INT = 1;
DECLARE @MaKhoa CHAR(8);
DECLARE @TenKhoa NVARCHAR(100);
DECLARE @Mota NVARCHAR(100);
DECLARE @PhongLV NVARCHAR(50);
DECLARE @Prefix CHAR(3);
DECLARE @TenKhoaGoc NVARCHAR(100);
DECLARE @MotaThemGoc NVARCHAR(100);
DECLARE @Year CHAR(2);

-- Vòng lặp tạo 50 dòng dữ liệu
WHILE @i <= 50
BEGIN
    -- Lấy Mã viết tắt và Tên Khoa từ bảng tạm theo chu kỳ 20
    SELECT 
        @Prefix = Prefix, 
        @TenKhoaGoc = TenKhoa,
        @MotaThemGoc = MotaThem
    FROM #MaKhoaChuyenNghiep
    WHERE ID = ((@i - 1) % 20) + 1; -- Lặp lại 20 khoa

    -- Tạo Năm (YY) ngẫu nhiên, tập trung vào các năm gần đây (21, 22, 23, 24)
    SET @Year = RIGHT(CAST(2021 + ROUND(RAND() * 3, 0) AS VARCHAR(4)), 2); 
    
    -- Tạo MaKhoa hoàn chỉnh: <Prefix><YY><NNN>
    SET @MaKhoa = @Prefix + @Year + RIGHT('00' + CAST(@i AS VARCHAR(3)), 3);

    -- Tên Khoa sẽ là Tên Khoa gốc + (ví dụ: Bộ môn) để tạo sự khác biệt nhỏ
    SET @TenKhoa = @TenKhoaGoc + 
        CASE 
            WHEN @i % 2 = 0 THEN N' (Cơ sở II)' 
            WHEN @i % 3 = 0 THEN N' - Bộ môn ' + CAST(@i AS NVARCHAR(5)) 
            ELSE N'' 
        END;

    -- Tạo Mô tả và Phòng làm việc
    SET @Mota = N'Chức năng: ' + @MotaThemGoc + N' (Mã: ' + @MaKhoa + N')';
    SET @PhongLV = N'Phòng ' + @Prefix + ' Lab ' + CAST((@i * 5) AS NVARCHAR(10));
    
    -- Chèn dữ liệu vào bảng Khoa
    INSERT INTO Khoa (MaKhoa, TenKhoa, Mota, PhongLV) VALUES
    (@MaKhoa, @TenKhoa, @Mota, @PhongLV);
    
    SET @i = @i + 1;
END;

-- Hiển thị 50 dòng vừa tạo
SELECT MaKhoa, TenKhoa, Mota, PhongLV
FROM Khoa;

-- Dọn dẹp bảng tạm
DROP TABLE #MaKhoaChuyenNghiep;

SET NOCOUNT OFF;


DELETE Khoa
INSERT INTO Khoa (MaKhoa, TenKhoa, Mota, PhongLV)
VALUES
('FK10001', N'Công nghệ thông tin', N'Đào tạo CNTT, phần mềm và mạng máy tính', N'Tầng 2 - Nhà A1'),
('FK10002', N'Cơ khí chế tạo', N'Đào tạo cơ khí và tự động hóa sản xuất', N'Tầng 3 - Nhà B1'),
('FK12001', N'Điện - Điện tử', N'Đào tạo kỹ sư điện, điện tử và viễn thông', N'Tầng 4 - Nhà A2'),
('FK12002', N'Kinh tế', N'Đào tạo quản trị kinh doanh và tài chính', N'Tầng 1 - Nhà B2'),
('FK13001', N'Công nghệ ô tô', N'Đào tạo kỹ thuật và quản lý ô tô', N'Tầng 2 - Nhà D1'),
('FK13002', N'Xây dựng dân dụng', N'Đào tạo kỹ sư xây dựng nhà ở và công trình', N'Tầng 3 - Nhà F1'),
('FK14001', N'Công nghệ sinh học', N'Nghiên cứu và ứng dụng công nghệ sinh học', N'Tầng 3 - Nhà E1'),
('FK14002', N'Ngôn ngữ Anh', N'Đào tạo ngôn ngữ và sư phạm tiếng Anh', N'Tầng 5 - Nhà C1'),
('FK15001', N'Kiến trúc', N'Đào tạo thiết kế kiến trúc và quy hoạch đô thị', N'Tầng 6 - Nhà F2'),
('FK15002', N'Mỹ thuật công nghiệp', N'Đào tạo thiết kế đồ họa và thời trang', N'Tầng 4 - Nhà G1'),
('FK15003', N'Toán - Tin ứng dụng', N'Đào tạo khoa học dữ liệu và thống kê', N'Tầng 5 - Nhà A3'),
('FK16001', N'Cơ điện tử', N'Đào tạo tích hợp cơ khí, điện và tự động hóa', N'Tầng 2 - Nhà D2'),
('FK16002', N'Công nghệ thực phẩm', N'Nghiên cứu, phát triển và quản lý chất lượng thực phẩm', N'Tầng 4 - Nhà E2'),
('FK16003', N'Môi trường', N'Đào tạo kỹ sư môi trường và quản lý tài nguyên', N'Tầng 1 - Nhà E3'),
('FK17001', N'Ngôn ngữ Nhật Bản', N'Đào tạo ngôn ngữ và văn hóa Nhật', N'Tầng 3 - Nhà C2'),
('FK17002', N'Ngôn ngữ Hàn Quốc', N'Đào tạo ngôn ngữ và văn hóa Hàn', N'Tầng 4 - Nhà C3'),
('FK17003', N'Ngôn ngữ Trung Quốc', N'Đào tạo ngôn ngữ và biên phiên dịch tiếng Trung', N'Tầng 5 - Nhà C4'),
('FK18001', N'Sư phạm Toán', N'Đào tạo giáo viên Toán học', N'Tầng 1 - Nhà S1'),
('FK18002', N'Sư phạm Ngữ văn', N'Đào tạo giáo viên Ngữ văn', N'Tầng 2 - Nhà S2'),
('FK18003', N'Sư phạm Lịch sử', N'Đào tạo giáo viên Lịch sử', N'Tầng 3 - Nhà S3'),
('FK19001', N'Sư phạm Địa lý', N'Đào tạo giáo viên Địa lý', N'Tầng 4 - Nhà S4'),
('FK19002', N'Thiết kế nội thất', N'Đào tạo thiết kế kiến trúc nội thất', N'Tầng 5 - Nhà H1'),
('FK19003', N'Luật', N'Đào tạo luật sư và chuyên viên pháp lý', N'Tầng 3 - Nhà B3'),
('FK20001', N'Quản trị du lịch', N'Đào tạo hướng dẫn viên và quản lý du lịch', N'Tầng 1 - Nhà H2'),
('FK20002', N'Quản lý giáo dục', N'Đào tạo cán bộ quản lý trong lĩnh vực giáo dục', N'Tầng 2 - Nhà H3'),
('FK20003', N'Thiết kế thời trang', N'Đào tạo thiết kế mẫu và xu hướng thời trang', N'Tầng 3 - Nhà G2'),
('FK20004', N'Thiết kế đồ họa', N'Đào tạo thiết kế quảng cáo và giao diện UI/UX', N'Tầng 4 - Nhà G3'),
('FK21001', N'An toàn thông tin', N'Đào tạo chuyên sâu về bảo mật hệ thống', N'Tầng 2 - Nhà A4'),
('FK21002', N'Hệ thống thông tin', N'Đào tạo quản trị cơ sở dữ liệu và ERP', N'Tầng 3 - Nhà A5'),
('FK21003', N'Công nghệ phần mềm', N'Đào tạo phát triển ứng dụng và hệ thống', N'Tầng 4 - Nhà A6'),
('FK21004', N'Khoa học máy tính', N'Nghiên cứu hệ thống và lập trình ứng dụng', N'Tầng 5 - Nhà A7'),
('FK21005', N'Mạng máy tính', N'Đào tạo an ninh mạng và quản trị hệ thống', N'Tầng 6 - Nhà A8'),
('FK22001', N'Công nghệ vật liệu', N'Nghiên cứu vật liệu mới và công nghiệp chế tạo', N'Tầng 4 - Nhà D3'),
('FK22002', N'Công nghệ robot', N'Nghiên cứu và chế tạo robot thông minh', N'Tầng 5 - Nhà D4'),
('FK22003', N'Công nghệ in ấn', N'Đào tạo kỹ thuật in và xuất bản', N'Tầng 6 - Nhà H4'),
('FK22004', N'Trí tuệ nhân tạo', N'Nghiên cứu AI và Machine Learning', N'Tầng 3 - Nhà A9'),
('FK22005', N'Khoa học dữ liệu', N'Đào tạo Data Scientist và Data Engineer', N'Tầng 2 - Nhà A10'),
('FK23001', N'Tài chính - Ngân hàng', N'Đào tạo chuyên viên tài chính, ngân hàng và đầu tư', N'Tầng 1 - Nhà B4'),
('FK23002', N'Quản trị nhân lực', N'Đào tạo nhân sự và hành chính doanh nghiệp', N'Tầng 2 - Nhà B5'),
('FK23003', N'Marketing', N'Đào tạo chuyên viên marketing và truyền thông', N'Tầng 3 - Nhà B6'),
('FK23004', N'Kế toán', N'Đào tạo chuyên viên kế toán và kiểm toán', N'Tầng 4 - Nhà B7'),
('FK23005', N'Thống kê kinh tế', N'Đào tạo thống kê và phân tích dữ liệu kinh doanh', N'Tầng 5 - Nhà B8'),
('FK24001', N'Công nghệ y sinh', N'Đào tạo kỹ sư ứng dụng công nghệ trong y học', N'Tầng 4 - Nhà E4'),
('FK24002', N'Khoa học vật liệu', N'Nghiên cứu và ứng dụng vật liệu mới', N'Tầng 3 - Nhà E5'),
('FK24003', N'Công nghệ nano', N'Nghiên cứu công nghệ nano ứng dụng', N'Tầng 5 - Nhà E6'),
('FK25001', N'Truyền thông đa phương tiện', N'Đào tạo thiết kế, báo chí và phim ảnh', N'Tầng 3 - Nhà A11'),
('FK25002', N'Logistics', N'Đào tạo quản lý chuỗi cung ứng và vận tải', N'Tầng 2 - Nhà B9'),
('FK25003', N'Công nghệ số và IoT', N'Nghiên cứu chuyển đổi số và Internet of Things', N'Tầng 4 - Nhà A12'),
('FK25004', N'Thiết kế game', N'Đào tạo thiết kế trò chơi và đồ họa tương tác', N'Tầng 5 - Nhà G4'),
('FK25005', N'Khoa học dữ liệu và AI', N'Đào tạo Data Scientist và AI Engineer', N'Tầng 6 - Nhà A13');


SELECT *
FROM LoaiDG



INSERT INTO Khoa (MaKhoa, TenKhoa, Mota, PhongLV)
VALUES
('FK201001', N'Công nghệ thông tin', N'Đào tạo CNTT, phần mềm và mạng máy tính', N'Tầng 2 - Nhà A1'),
('FK201002', N'Cơ khí chế tạo', N'Đào tạo cơ khí và tự động hóa sản xuất', N'Tầng 3 - Nhà B1'),
('FK201201', N'Điện - Điện tử', N'Đào tạo kỹ sư điện, điện tử và viễn thông', N'Tầng 4 - Nhà A2'),
('FK201202', N'Kinh tế', N'Đào tạo quản trị kinh doanh và tài chính', N'Tầng 1 - Nhà B2'),
('FK201301', N'Công nghệ ô tô', N'Đào tạo kỹ thuật và quản lý ô tô', N'Tầng 2 - Nhà D1'),
('FK201302', N'Xây dựng dân dụng', N'Đào tạo kỹ sư xây dựng nhà ở và công trình', N'Tầng 3 - Nhà F1'),
('FK201401', N'Công nghệ sinh học', N'Nghiên cứu và ứng dụng công nghệ sinh học', N'Tầng 3 - Nhà E1'),
('FK201402', N'Ngôn ngữ Anh', N'Đào tạo ngôn ngữ và sư phạm tiếng Anh', N'Tầng 5 - Nhà C1'),
('FK201501', N'Kiến trúc', N'Đào tạo thiết kế kiến trúc và quy hoạch đô thị', N'Tầng 6 - Nhà F2'),
('FK201502', N'Mỹ thuật công nghiệp', N'Đào tạo thiết kế đồ họa và thời trang', N'Tầng 4 - Nhà G1'),
('FK201503', N'Toán - Tin ứng dụng', N'Đào tạo khoa học dữ liệu và thống kê', N'Tầng 5 - Nhà A3'),
('FK201601', N'Cơ điện tử', N'Đào tạo tích hợp cơ khí, điện và tự động hóa', N'Tầng 2 - Nhà D2'),
('FK201602', N'Công nghệ thực phẩm', N'Nghiên cứu, phát triển và quản lý chất lượng thực phẩm', N'Tầng 4 - Nhà E2'),
('FK201603', N'Môi trường', N'Đào tạo kỹ sư môi trường và quản lý tài nguyên', N'Tầng 1 - Nhà E3'),
('FK201701', N'Ngôn ngữ Nhật Bản', N'Đào tạo ngôn ngữ và văn hóa Nhật', N'Tầng 3 - Nhà C2'),
('FK201702', N'Ngôn ngữ Hàn Quốc', N'Đào tạo ngôn ngữ và văn hóa Hàn', N'Tầng 4 - Nhà C3'),
('FK201703', N'Ngôn ngữ Trung Quốc', N'Đào tạo ngôn ngữ và biên phiên dịch tiếng Trung', N'Tầng 5 - Nhà C4'),
('FK201801', N'Sư phạm Toán', N'Đào tạo giáo viên Toán học', N'Tầng 1 - Nhà S1'),
('FK201802', N'Sư phạm Ngữ văn', N'Đào tạo giáo viên Ngữ văn', N'Tầng 2 - Nhà S2'),
('FK201803', N'Sư phạm Lịch sử', N'Đào tạo giáo viên Lịch sử', N'Tầng 3 - Nhà S3'),
('FK201901', N'Sư phạm Địa lý', N'Đào tạo giáo viên Địa lý', N'Tầng 4 - Nhà S4'),
('FK201902', N'Thiết kế nội thất', N'Đào tạo thiết kế kiến trúc nội thất', N'Tầng 5 - Nhà H1'),
('FK201903', N'Luật', N'Đào tạo luật sư và chuyên viên pháp lý', N'Tầng 3 - Nhà B3'),
('FK202001', N'Quản trị du lịch', N'Đào tạo hướng dẫn viên và quản lý du lịch', N'Tầng 1 - Nhà H2'),
('FK202002', N'Quản lý giáo dục', N'Đào tạo cán bộ quản lý trong lĩnh vực giáo dục', N'Tầng 2 - Nhà H3'),
('FK202003', N'Thiết kế thời trang', N'Đào tạo thiết kế mẫu và xu hướng thời trang', N'Tầng 3 - Nhà G2'),
('FK202004', N'Thiết kế đồ họa', N'Đào tạo thiết kế quảng cáo và giao diện UI/UX', N'Tầng 4 - Nhà G3'),
('FK202101', N'An toàn thông tin', N'Đào tạo chuyên sâu về bảo mật hệ thống', N'Tầng 2 - Nhà A4'),
('FK202102', N'Hệ thống thông tin', N'Đào tạo quản trị cơ sở dữ liệu và ERP', N'Tầng 3 - Nhà A5'),
('FK202103', N'Công nghệ phần mềm', N'Đào tạo phát triển ứng dụng và hệ thống', N'Tầng 4 - Nhà A6'),
('FK202104', N'Khoa học máy tính', N'Nghiên cứu hệ thống và lập trình ứng dụng', N'Tầng 5 - Nhà A7'),
('FK202105', N'Mạng máy tính', N'Đào tạo an ninh mạng và quản trị hệ thống', N'Tầng 6 - Nhà A8'),
('FK202201', N'Công nghệ vật liệu', N'Nghiên cứu vật liệu mới và công nghiệp chế tạo', N'Tầng 4 - Nhà D3'),
('FK202202', N'Công nghệ robot', N'Nghiên cứu và chế tạo robot thông minh', N'Tầng 5 - Nhà D4'),
('FK202203', N'Công nghệ in ấn', N'Đào tạo kỹ thuật in và xuất bản', N'Tầng 6 - Nhà H4'),
('FK202204', N'Trí tuệ nhân tạo', N'Nghiên cứu AI và Machine Learning', N'Tầng 3 - Nhà A9'),
('FK202205', N'Khoa học dữ liệu', N'Đào tạo Data Scientist và Data Engineer', N'Tầng 2 - Nhà A10'),
('FK202301', N'Tài chính - Ngân hàng', N'Đào tạo chuyên viên tài chính, ngân hàng và đầu tư', N'Tầng 1 - Nhà B4'),
('FK202302', N'Quản trị nhân lực', N'Đào tạo nhân sự và hành chính doanh nghiệp', N'Tầng 2 - Nhà B5'),
('FK202303', N'Marketing', N'Đào tạo chuyên viên marketing và truyền thông', N'Tầng 3 - Nhà B6'),
('FK202304', N'Kế toán', N'Đào tạo chuyên viên kế toán và kiểm toán', N'Tầng 4 - Nhà B7'),
('FK202305', N'Thống kê kinh tế', N'Đào tạo thống kê và phân tích dữ liệu kinh doanh', N'Tầng 5 - Nhà B8'),
('FK202401', N'Công nghệ y sinh', N'Đào tạo kỹ sư ứng dụng công nghệ trong y học', N'Tầng 4 - Nhà E4'),
('FK202402', N'Khoa học vật liệu', N'Nghiên cứu và ứng dụng vật liệu mới', N'Tầng 3 - Nhà E5'),
('FK202403', N'Công nghệ nano', N'Nghiên cứu công nghệ nano ứng dụng', N'Tầng 5 - Nhà E6'),
('FK202501', N'Truyền thông đa phương tiện', N'Đào tạo thiết kế, báo chí và phim ảnh', N'Tầng 3 - Nhà A11'),
('FK202502', N'Logistics', N'Đào tạo quản lý chuỗi cung ứng và vận tải', N'Tầng 2 - Nhà B9'),
('FK202503', N'Công nghệ số và IoT', N'Nghiên cứu chuyển đổi số và Internet of Things', N'Tầng 4 - Nhà A12'),
('FK202504', N'Thiết kế game', N'Đào tạo thiết kế trò chơi và đồ họa tương tác', N'Tầng 5 - Nhà G4'),
('FK202505', N'Khoa học dữ liệu và AI', N'Đào tạo Data Scientist và AI Engineer', N'Tầng 6 - Nhà A13');

alter table giangvien
add NamLV date not null


INSERT INTO DocGia (MaDG, HoTen, NgaySinh, GioiTinh, DiaChi, SDT, Email, MaLoaiDG, HSD, TrangThaiHoatDong)
VALUES
('ST000001', N'Lê Hữu Tâm', '2002-01-02', N'Nam', N'Quảng Bình', '0912000001', 'tam.le1@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000002', N'Bùi Văn Hương', '2004-10-19', N'Nam', N'TP. Hồ Chí Minh', '0912000002', 'huong.bui2@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000003', N'Hoàng Hữu Bình', '2002-05-12', N'Nữ', N'Huế', '0912000003', 'binh.hoang3@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000004', N'Đặng Minh Dũng', '2005-07-17', N'Nam', N'Quảng Ngãi', '0912000004', 'dung.ang4@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000005', N'Đặng Đức Hải', '2003-11-10', N'Nam', N'TP. Hồ Chí Minh', '0912000005', 'hai.ang5@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000006', N'Lê Quốc Hương', '2005-09-28', N'Nam', N'Hà Nội', '0912000006', 'huong.le6@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000007', N'Phan Như Bình', '2005-10-16', N'Nữ', N'Đà Nẵng', '0912000007', 'binh.phan7@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000008', N'Đặng Hữu Hòa', '2003-04-06', N'Nữ', N'Huế', '0912000008', 'hoa.ang8@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000009', N'Huỳnh Văn Tâm', '2003-06-10', N'Nữ', N'Huế', '0912000009', 'tam.huynh9@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000010', N'Võ Minh Lan', '2003-10-26', N'Nam', N'Quảng Bình', '0912000010', 'lan.vo10@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000011', N'Bùi Hữu Hương', '2002-03-23', N'Nữ', N'Quảng Ngãi', '0912000011', 'huong.bui11@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000012', N'Võ Thị Hải', '2002-03-10', N'Nam', N'Quảng Nam', '0912000012', 'hai.vo12@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000013', N'Đặng Văn Dũng', '2004-08-05', N'Nữ', N'TP. Hồ Chí Minh', '0912000013', 'dung.ang13@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000014', N'Phạm Thành An', '2002-01-02', N'Nữ', N'Quảng Nam', '0912000014', 'an.pham14@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000015', N'Hoàng Ngọc Bình', '2005-07-12', N'Nam', N'Quảng Nam', '0912000015', 'binh.hoang15@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000016', N'Phan Ngọc Hải', '2004-10-22', N'Nam', N'Hà Nội', '0912000016', 'hai.phan16@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000017', N'Đặng Thái Tú', '2003-11-16', N'Nữ', N'Huế', '0912000017', 'tu.ang17@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000018', N'Phan Thị Hòa', '2004-07-28', N'Nữ', N'Huế', '0912000018', 'hoa.phan18@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000019', N'Phạm Thị Vy', '2004-07-21', N'Nam', N'Quảng Bình', '0912000019', 'vy.pham19@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000020', N'Phạm Thái Bình', '2003-04-02', N'Nam', N'Quảng Ngãi', '0912000020', 'binh.pham20@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000021', N'Đặng Đức Lan', '2004-01-02', N'Nam', N'TP. Hồ Chí Minh', '0912000021', 'lan.ang21@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000022', N'Trần Thị Cường', '2005-08-24', N'Nam', N'Quảng Ngãi', '0912000022', 'cuong.tran22@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000023', N'Phạm Như Lan', '2003-07-14', N'Nữ', N'Huế', '0912000023', 'lan.pham23@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000024', N'Hoàng Đức Lan', '2002-02-20', N'Nữ', N'Đà Nẵng', '0912000024', 'lan.hoang24@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000025', N'Huỳnh Như Tâm', '2003-10-16', N'Nữ', N'Quảng Bình', '0912000025', 'tam.huynh25@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000026', N'Phạm Ngọc An', '2004-08-09', N'Nữ', N'Quảng Ngãi', '0912000026', 'an.pham26@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000027', N'Huỳnh Thành Tâm', '2004-05-03', N'Nữ', N'Quảng Ngãi', '0912000027', 'tam.huynh27@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000028', N'Bùi Minh Trang', '2005-10-03', N'Nữ', N'Đà Nẵng', '0912000028', 'trang.bui28@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000029', N'Lê Quốc Tú', '2005-08-19', N'Nam', N'Quảng Ngãi', '0912000029', 'tu.le29@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000030', N'Hoàng Như Trang', '2003-11-02', N'Nam', N'Quảng Nam', '0912000030', 'trang.hoang30@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000031', N'Bùi Minh Bình', '2003-07-14', N'Nam', N'Quảng Ngãi', '0912000031', 'binh.bui31@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000032', N'Phạm Ngọc Tâm', '2002-06-24', N'Nữ', N'Quảng Bình', '0912000032', 'tam.pham32@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000033', N'Trần Như Hải', '2005-01-09', N'Nữ', N'Quảng Bình', '0912000033', 'hai.tran33@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000034', N'Trần Như Lan', '2003-01-01', N'Nữ', N'TP. Hồ Chí Minh', '0912000034', 'lan.tran34@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000035', N'Huỳnh Văn An', '2002-12-09', N'Nam', N'Quảng Bình', '0912000035', 'an.huynh35@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000036', N'Phan Hữu Tâm', '2003-06-08', N'Nam', N'TP. Hồ Chí Minh', '0912000036', 'tam.phan36@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000037', N'Bùi Văn Tâm', '2003-06-22', N'Nam', N'Hà Nội', '0912000037', 'tam.bui37@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000038', N'Phan Thái Trang', '2003-11-16', N'Nữ', N'Đà Nẵng', '0912000038', 'trang.phan38@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000039', N'Phạm Thành Vy', '2005-05-23', N'Nam', N'Quảng Nam', '0912000039', 'vy.pham39@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000040', N'Võ Thái An', '2004-07-28', N'Nữ', N'Quảng Nam', '0912000040', 'an.vo40@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000041', N'Đặng Thái Vy', '2004-04-24', N'Nữ', N'TP. Hồ Chí Minh', '0912000041', 'vy.ang41@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000042', N'Phạm Văn Tú', '2005-08-28', N'Nam', N'Huế', '0912000042', 'tu.pham42@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000043', N'Võ Hữu Hòa', '2005-12-19', N'Nữ', N'Quảng Ngãi', '0912000043', 'hoa.vo43@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000044', N'Phan Hữu Tú', '2005-02-03', N'Nam', N'TP. Hồ Chí Minh', '0912000044', 'tu.phan44@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000045', N'Võ Thái Lan', '2004-07-24', N'Nam', N'Quảng Ngãi', '0912000045', 'lan.vo45@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000046', N'Võ Thị Bình', '2003-03-23', N'Nữ', N'Đà Nẵng', '0912000046', 'binh.vo46@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000047', N'Huỳnh Ngọc Tâm', '2002-12-23', N'Nam', N'Quảng Bình', '0912000047', 'tam.huynh47@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000048', N'Phạm Hữu Tâm', '2003-08-11', N'Nam', N'TP. Hồ Chí Minh', '0912000048', 'tam.pham48@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000049', N'Trần Như Hải', '2004-09-01', N'Nữ', N'Quảng Nam', '0912000049', 'hai.tran49@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000050', N'Phạm Như Lan', '2004-08-16', N'Nam', N'Đà Nẵng', '0912000050', 'lan.pham50@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000051', N'Phan Thị Tâm', '2004-07-10', N'Nữ', N'Đà Nẵng', '0912000051', 'tam.phan51@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000052', N'Nguyễn Văn Dũng', '2005-09-05', N'Nam', N'Huế', '0912000052', 'dung.nguyen52@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000053', N'Huỳnh Hữu Hải', '2004-06-16', N'Nam', N'Quảng Ngãi', '0912000053', 'hai.huynh53@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000054', N'Võ Thị Tâm', '2005-01-27', N'Nữ', N'Quảng Ngãi', '0912000054', 'tam.vo54@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000055', N'Đặng Thái Bình', '2004-10-24', N'Nữ', N'Đà Nẵng', '0912000055', 'binh.ang55@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000056', N'Võ Như Tú', '2005-12-17', N'Nam', N'TP. Hồ Chí Minh', '0912000056', 'tu.vo56@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000057', N'Võ Văn Trang', '2004-03-27', N'Nam', N'TP. Hồ Chí Minh', '0912000057', 'trang.vo57@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000058', N'Võ Thị An', '2003-01-20', N'Nam', N'Quảng Nam', '0912000058', 'an.vo58@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000059', N'Nguyễn Minh Tú', '2002-10-01', N'Nữ', N'Quảng Nam', '0912000059', 'tu.nguyen59@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000060', N'Hoàng Văn Lan', '2002-07-12', N'Nữ', N'TP. Hồ Chí Minh', '0912000060', 'lan.hoang60@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000061', N'Phan Thành Hải', '2002-05-10', N'Nữ', N'Đà Nẵng', '0912000061', 'hai.phan61@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000062', N'Võ Thành Cường', '2005-07-23', N'Nữ', N'Hà Nội', '0912000062', 'cuong.vo62@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000063', N'Lê Văn Hòa', '2002-11-05', N'Nam', N'Quảng Nam', '0912000063', 'hoa.le63@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000064', N'Võ Thị Hòa', '2005-01-23', N'Nữ', N'Quảng Bình', '0912000064', 'hoa.vo64@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000065', N'Đặng Ngọc Hương', '2002-09-15', N'Nữ', N'Quảng Ngãi', '0912000065', 'huong.ang65@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000066', N'Trần Quốc Hòa', '2005-06-05', N'Nam', N'Hà Nội', '0912000066', 'hoa.tran66@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000067', N'Hoàng Ngọc Hòa', '2003-02-04', N'Nam', N'Huế', '0912000067', 'hoa.hoang67@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000068', N'Võ Thái Lan', '2004-04-19', N'Nữ', N'Quảng Ngãi', '0912000068', 'lan.vo68@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000069', N'Lê Thành Tâm', '2003-07-17', N'Nữ', N'Quảng Bình', '0912000069', 'tam.le69@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000070', N'Bùi Văn Vy', '2005-04-18', N'Nữ', N'TP. Hồ Chí Minh', '0912000070', 'vy.bui70@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000071', N'Bùi Quốc Hương', '2005-07-04', N'Nam', N'Hà Nội', '0912000071', 'huong.bui71@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000072', N'Lê Thành An', '2003-03-19', N'Nữ', N'Đà Nẵng', '0912000072', 'an.le72@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000073', N'Trần Như Lan', '2003-08-25', N'Nam', N'TP. Hồ Chí Minh', '0912000073', 'lan.tran73@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000074', N'Lê Hữu Tâm', '2004-05-25', N'Nữ', N'Đà Nẵng', '0912000074', 'tam.le74@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000075', N'Phan Quốc Hải', '2005-08-15', N'Nam', N'Quảng Bình', '0912000075', 'hai.phan75@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000076', N'Lê Ngọc Vy', '2005-09-05', N'Nữ', N'Hà Nội', '0912000076', 'vy.le76@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000077', N'Hoàng Hữu Hòa', '2002-05-13', N'Nam', N'Quảng Bình', '0912000077', 'hoa.hoang77@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000078', N'Võ Thái Hòa', '2003-05-06', N'Nữ', N'Đà Nẵng', '0912000078', 'hoa.vo78@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000079', N'Lê Như Hương', '2004-11-21', N'Nam', N'TP. Hồ Chí Minh', '0912000079', 'huong.le79@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000080', N'Huỳnh Văn An', '2003-09-22', N'Nữ', N'Đà Nẵng', '0912000080', 'an.huynh80@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000081', N'Võ Thái Tú', '2005-11-13', N'Nam', N'Quảng Bình', '0912000081', 'tu.vo81@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000082', N'Bùi Thái An', '2003-06-01', N'Nữ', N'Quảng Ngãi', '0912000082', 'an.bui82@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000083', N'Huỳnh Thái Hải', '2004-11-16', N'Nữ', N'Quảng Ngãi', '0912000083', 'hai.huynh83@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000084', N'Phạm Văn Hải', '2004-08-18', N'Nam', N'Quảng Nam', '0912000084', 'hai.pham84@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000085', N'Đặng Đức An', '2003-12-05', N'Nữ', N'Hà Nội', '0912000085', 'an.ang85@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000086', N'Huỳnh Minh Hương', '2003-04-04', N'Nam', N'Quảng Nam', '0912000086', 'huong.huynh86@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000087', N'Hoàng Thành Vy', '2005-12-14', N'Nam', N'Quảng Ngãi', '0912000087', 'vy.hoang87@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000088', N'Nguyễn Thành Hòa', '2003-04-13', N'Nam', N'Quảng Bình', '0912000088', 'hoa.nguyen88@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000089', N'Phan Hữu Hòa', '2003-07-06', N'Nam', N'Quảng Bình', '0912000089', 'hoa.phan89@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000090', N'Bùi Thành Trang', '2002-06-17', N'Nam', N'Quảng Nam', '0912000090', 'trang.bui90@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000091', N'Trần Văn Dũng', '2003-10-04', N'Nữ', N'Đà Nẵng', '0912000091', 'dung.tran91@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000092', N'Phạm Quốc Trang', '2004-08-17', N'Nam', N'Quảng Bình', '0912000092', 'trang.pham92@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000093', N'Hoàng Đức Cường', '2004-10-19', N'Nữ', N'Đà Nẵng', '0912000093', 'cuong.hoang93@student.ufm.edu.vn', 'L01', '2028-12-31', 1),
('ST000094', N'Huỳnh Thành Trang', '2002-09-21', N'Nam', N'Huế', '0912000094', 'trang.huynh94@student.ufm.edu.vn', 'L01', '2026-12-31', 1),
('ST000095', N'Lê Hữu Tâm', '2005-02-21', N'Nữ', N'Đà Nẵng', '0912000095', 'tam.le95@student.ufm.edu.vn', 'L01', '2027-12-31', 1),
('ST000096', N'Trần Văn Vy', '2003-03-03', N'Nữ', N'Huế', '0912000096', 'vy.tran96@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000097', N'Đặng Minh Dũng', '2003-04-16', N'Nam', N'TP. Hồ Chí Minh', '0912000097', 'dung.ang97@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('ST000098', N'Huỳnh Như Hòa', '2004-09-06', N'Nam', N'Quảng Nam', '0912000098', 'hoa.huynh98@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000099', N'Phạm Ngọc Cường', '2004-02-14', N'Nam', N'Quảng Ngãi', '0912000099', 'cuong.pham99@student.ufm.edu.vn', 'L01', '2030-12-31', 1),
('ST000100', N'Huỳnh Thành Bình', '2003-02-10', N'Nữ', N'Đà Nẵng', '0912000100', 'binh.huynh100@student.ufm.edu.vn', 'L01', '2029-12-31', 1),
('LE000001', N'Bùi Thái Dũng', '1986-03-16', N'Nam', N'Quảng Nam', '0912000101', 'dung.bui101@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000002', N'Nguyễn Đức Hải', '1980-09-26', N'Nữ', N'Quảng Bình', '0912000102', 'hai.nguyen102@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000003', N'Đặng Hữu Hòa', '1993-04-19', N'Nam', N'Quảng Ngãi', '0912000103', 'hoa.ang103@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000004', N'Võ Ngọc Tú', '1985-04-21', N'Nữ', N'Huế', '0912000104', 'tu.vo104@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000005', N'Huỳnh Minh Tâm', '1992-12-05', N'Nữ', N'TP. Hồ Chí Minh', '0912000105', 'tam.huynh105@ufm.edu.vn', 'L02', '2022-12-31', 1),
('LE000006', N'Bùi Văn Tú', '1985-02-07', N'Nam', N'Đà Nẵng', '0912000106', 'tu.bui106@ufm.edu.vn', 'L02', '2018-12-31', 1),
('LE000007', N'Bùi Văn An', '1993-02-21', N'Nam', N'Hà Nội', '0912000107', 'an.bui107@ufm.edu.vn', 'L02', '2027-12-31', 1),
('LE000008', N'Hoàng Ngọc Dũng', '1980-08-17', N'Nam', N'Quảng Ngãi', '0912000108', 'dung.hoang108@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000009', N'Trần Thành Hòa', '1990-01-12', N'Nữ', N'Đà Nẵng', '0912000109', 'hoa.tran109@ufm.edu.vn', 'L02', '2018-12-31', 1),
('LE000010', N'Huỳnh Thành Tâm', '1995-02-07', N'Nữ', N'Quảng Nam', '0912000110', 'tam.huynh110@ufm.edu.vn', 'L02', '2016-12-31', 1),
('LE000011', N'Phạm Đức Bình', '1984-11-06', N'Nữ', N'Huế', '0912000111', 'binh.pham111@ufm.edu.vn', 'L02', '2018-12-31', 1),
('LE000012', N'Trần Thành Bình', '1989-05-08', N'Nữ', N'TP. Hồ Chí Minh', '0912000112', 'binh.tran112@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000013', N'Phạm Ngọc Hòa', '1992-03-28', N'Nữ', N'Đà Nẵng', '0912000113', 'hoa.pham113@ufm.edu.vn', 'L02', '2017-12-31', 1),
('LE000014', N'Hoàng Đức Bình', '1991-03-15', N'Nữ', N'Quảng Nam', '0912000114', 'binh.hoang114@ufm.edu.vn', 'L02', '2016-12-31', 1),
('LE000015', N'Trần Ngọc Hải', '1995-05-17', N'Nữ', N'Huế', '0912000115', 'hai.tran115@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000016', N'Phan Ngọc Tâm', '1990-06-09', N'Nam', N'TP. Hồ Chí Minh', '0912000116', 'tam.phan116@ufm.edu.vn', 'L02', '2028-12-31', 1),
('LE000017', N'Phan Văn Vy', '1994-03-11', N'Nữ', N'Quảng Ngãi', '0912000117', 'vy.phan117@ufm.edu.vn', 'L02', '2026-12-31', 1),
('LE000018', N'Trần Thành Tâm', '1987-01-22', N'Nữ', N'TP. Hồ Chí Minh', '0912000118', 'tam.tran118@ufm.edu.vn', 'L02', '2025-12-31', 1),
('LE000019', N'Đặng Thái Cường', '1991-08-14', N'Nữ', N'Quảng Nam', '0912000119', 'cuong.ang119@ufm.edu.vn', 'L02', '2022-12-31', 1),
('LE000020', N'Nguyễn Thái Vy', '1990-08-25', N'Nữ', N'Quảng Ngãi', '0912000120', 'vy.nguyen120@ufm.edu.vn', 'L02', '2026-12-31', 1),
('LE000021', N'Trần Như Hòa', '1987-05-09', N'Nam', N'Đà Nẵng', '0912000121', 'hoa.tran121@ufm.edu.vn', 'L02', '2028-12-31', 1),
('LE000022', N'Huỳnh Quốc Vy', '1991-02-05', N'Nữ', N'TP. Hồ Chí Minh', '0912000122', 'vy.huynh122@ufm.edu.vn', 'L02', '2022-12-31', 1),
('LE000023', N'Phan Minh Lan', '1985-02-12', N'Nữ', N'Đà Nẵng', '0912000123', 'lan.phan123@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000024', N'Nguyễn Như Vy', '1994-03-24', N'Nữ', N'TP. Hồ Chí Minh', '0912000124', 'vy.nguyen124@ufm.edu.vn', 'L02', '2026-12-31', 1),
('LE000025', N'Hoàng Đức Hải', '1981-05-26', N'Nữ', N'Quảng Nam', '0912000125', 'hai.hoang125@ufm.edu.vn', 'L02', '2017-12-31', 1),
('LE000026', N'Võ Thành Dũng', '1984-12-20', N'Nam', N'Quảng Bình', '0912000126', 'dung.vo126@ufm.edu.vn', 'L02', '2028-12-31', 1),
('LE000027', N'Hoàng Văn Cường', '1993-09-10', N'Nam', N'Huế', '0912000127', 'cuong.hoang127@ufm.edu.vn', 'L02', '2026-12-31', 1),
('LE000028', N'Phan Minh Dũng', '1987-07-01', N'Nam', N'Đà Nẵng', '0912000128', 'dung.phan128@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000029', N'Lê Đức Hương', '1986-11-08', N'Nữ', N'Quảng Ngãi', '0912000129', 'huong.le129@ufm.edu.vn', 'L02', '2017-12-31', 1),
('LE000030', N'Phạm Như Hòa', '1987-04-11', N'Nam', N'Huế', '0912000130', 'hoa.pham130@ufm.edu.vn', 'L02', '2021-12-31', 1),
('LE000031', N'Phan Đức Dũng', '1990-03-07', N'Nữ', N'Quảng Bình', '0912000131', 'dung.phan131@ufm.edu.vn', 'L02', '2016-12-31', 1),
('LE000032', N'Phan Văn Hương', '1981-04-12', N'Nữ', N'TP. Hồ Chí Minh', '0912000132', 'huong.phan132@ufm.edu.vn', 'L02', '2020-12-31', 1),
('LE000033', N'Phan Ngọc Lan', '1992-02-21', N'Nữ', N'Đà Nẵng', '0912000133', 'lan.phan133@ufm.edu.vn', 'L02', '2025-12-31', 1),
('LE000034', N'Trần Thái Bình', '1991-05-27', N'Nữ', N'Hà Nội', '0912000134', 'binh.tran134@ufm.edu.vn', 'L02', '2022-12-31', 1),
('LE000035', N'Đặng Ngọc An', '1991-12-26', N'Nữ', N'Hà Nội', '0912000135', 'an.ang135@ufm.edu.vn', 'L02', '2016-12-31', 1),
('LE000036', N'Phan Hữu Tâm', '1994-04-15', N'Nữ', N'Quảng Ngãi', '0912000136', 'tam.phan136@ufm.edu.vn', 'L02', '2023-12-31', 1),
('LE000037', N'Trần Ngọc Lan', '1981-04-08', N'Nữ', N'Huế', '0912000137', 'lan.tran137@ufm.edu.vn', 'L02', '2017-12-31', 1),
('LE000038', N'Trần Quốc Tâm', '1982-01-09', N'Nam', N'Huế', '0912000138', 'tam.tran138@ufm.edu.vn', 'L02', '2021-12-31', 1),
('LE000039', N'Nguyễn Thái Bình', '1984-10-16', N'Nam', N'Quảng Bình', '0912000139', 'binh.nguyen139@ufm.edu.vn', 'L02', '2025-12-31', 1),
('LE000040', N'Nguyễn Hữu Hải', '1989-10-17', N'Nữ', N'TP. Hồ Chí Minh', '0912000140', 'hai.nguyen140@ufm.edu.vn', 'L02', '2018-12-31', 1),
('LE000041', N'Phạm Thị Cường', '1995-04-10', N'Nam', N'Huế', '0912000141', 'cuong.pham141@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000042', N'Nguyễn Văn Hương', '1987-12-08', N'Nữ', N'Hà Nội', '0912000142', 'huong.nguyen142@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000043', N'Trần Thành Hòa', '1993-10-26', N'Nữ', N'Đà Nẵng', '0912000143', 'hoa.tran143@ufm.edu.vn', 'L02', '2025-12-31', 1),
('LE000044', N'Võ Thái Hải', '1984-04-19', N'Nam', N'Quảng Bình', '0912000144', 'hai.vo144@ufm.edu.vn', 'L02', '2016-12-31', 1),
('LE000045', N'Hoàng Đức Tâm', '1991-04-21', N'Nam', N'Hà Nội', '0912000145', 'tam.hoang145@ufm.edu.vn', 'L02', '2029-12-31', 1),
('LE000046', N'Huỳnh Văn Lan', '1987-06-01', N'Nam', N'Quảng Ngãi', '0912000146', 'lan.huynh146@ufm.edu.vn', 'L02', '2024-12-31', 1),
('LE000047', N'Trần Thị An', '1992-05-16', N'Nam', N'Quảng Bình', '0912000147', 'an.tran147@ufm.edu.vn', 'L02', '2028-12-31', 1),
('LE000048', N'Võ Ngọc Cường', '1985-04-20', N'Nữ', N'Huế', '0912000148', 'cuong.vo148@ufm.edu.vn', 'L02', '2019-12-31', 1),
('LE000049', N'Nguyễn Minh Dũng', '1990-05-16', N'Nữ', N'Hà Nội', '0912000149', 'dung.nguyen149@ufm.edu.vn', 'L02', '2026-12-31', 1),
('LE000050', N'Phạm Thị Vy', '1986-03-22', N'Nữ', N'Huế', '0912000150', 'vy.pham150@ufm.edu.vn', 'L02', '2028-12-31', 1);

select *
from ChuyenNganh


select *
from DauSach
where MaCN = 'CN0001'

select *
from DauSach

INSERT INTO DauSach (MaDS, MaTG, MaNXB, MaNN, MaCN, TenDS, SoTrang, SluongBS, TomTat, KichThuoc, GiaBia, ISBN)
VALUES
('B19001', 'TG000001', 'NXB0002', 'NN0002', 'CN0001', N'Công nghệ thông tin cơ bản', 157, 4, N'Tai lieu hoc tap ve công nghệ thông tin cơ bản phu hop cho sinh vien chuyen nganh công nghệ thông tin.', N'16x24cm', 101379, '9781000000001'),
('B20002', 'TG000002', 'NXB0003', 'NN0003', 'CN0001', N'Công nghệ thông tin nâng cao', 164, 5, N'Tai lieu hoc tap ve công nghệ thông tin nâng cao phu hop cho sinh vien chuyen nganh công nghệ thông tin.', N'17x25cm', 102758, '9781000000002'),
('B21003', 'TG000003', 'NXB0004', 'NN0004', 'CN0001', N'Phân tích công nghệ thông tin hiện đại', 171, 6, N'Tai lieu hoc tap ve phân tích công nghệ thông tin hiện đại phu hop cho sinh vien chuyen nganh công nghệ thông tin.', N'14x20cm', 104137, '9781000000003'),
('B22004', 'TG000004', 'NXB0005', 'NN0005', 'CN0002', N'Khoa học máy tính cơ bản', 178, 7, N'Tai lieu hoc tap ve khoa học máy tính cơ bản phu hop cho sinh vien chuyen nganh khoa học máy tính.', N'16x24cm', 105516, '9781000000004'),
('B23005', 'TG000005', 'NXB0006', 'NN0006', 'CN0002', N'Khoa học máy tính nâng cao', 185, 8, N'Tai lieu hoc tap ve khoa học máy tính nâng cao phu hop cho sinh vien chuyen nganh khoa học máy tính.', N'17x25cm', 106895, '9781000000005'),
('B24006', 'TG000006', 'NXB0007', 'NN0007', 'CN0002', N'Khoa học máy tính trong kỷ nguyên số', 192, 3, N'Tai lieu hoc tap ve khoa học máy tính trong kỷ nguyên số phu hop cho sinh vien chuyen nganh khoa học máy tính.', N'14x20cm', 108274, '9781000000006'),
('B25007', 'TG000007', 'NXB0008', 'NN0008', 'CN0003', N'Hệ thống thông tin cơ bản', 199, 4, N'Tai lieu hoc tap ve hệ thống thông tin cơ bản phu hop cho sinh vien chuyen nganh hệ thống thông tin.', N'16x24cm', 109653, '9781000000007'),
('B18008', 'TG000008', 'NXB0009', 'NN0009', 'CN0003', N'Hệ thống thông tin nâng cao', 206, 5, N'Tai lieu hoc tap ve hệ thống thông tin nâng cao phu hop cho sinh vien chuyen nganh hệ thống thông tin.', N'17x25cm', 111032, '9781000000008'),
('B19009', 'TG000009', 'NXB0010', 'NN0010', 'CN0003', N'Hệ thống thông tin trong doanh nghiệp', 213, 6, N'Tai lieu hoc tap ve hệ thống thông tin trong doanh nghiệp phu hop cho sinh vien chuyen nganh hệ thống thông tin.', N'14x20cm', 112411, '9781000000009'),
('B20010', 'TG000010', 'NXB0011', 'NN0011', 'CN0004', N'Kế toán cơ bản', 220, 7, N'Tai lieu hoc tap ve kế toán cơ bản phu hop cho sinh vien chuyen nganh kế toán.', N'16x24cm', 113790, '9781000000010'),
('B21011', 'TG000011', 'NXB0012', 'NN0012', 'CN0004', N'Kế toán nâng cao', 227, 8, N'Tai lieu hoc tap ve kế toán nâng cao phu hop cho sinh vien chuyen nganh kế toán.', N'17x25cm', 115169, '9781000000011'),
('B22012', 'TG000012', 'NXB0013', 'NN0013', 'CN0004', N'Phân tích kế toán hiện đại', 234, 3, N'Tai lieu hoc tap ve phân tích kế toán hiện đại phu hop cho sinh vien chuyen nganh kế toán.', N'14x20cm', 116548, '9781000000012'),
('B23013', 'TG000013', 'NXB0014', 'NN0014', 'CN0005', N'Tài chính cơ bản', 241, 4, N'Tai lieu hoc tap ve tài chính cơ bản phu hop cho sinh vien chuyen nganh tài chính.', N'16x24cm', 117927, '9781000000013'),
('B24014', 'TG000014', 'NXB0015', 'NN0015', 'CN0005', N'Tài chính nâng cao', 248, 5, N'Tai lieu hoc tap ve tài chính nâng cao phu hop cho sinh vien chuyen nganh tài chính.', N'17x25cm', 119306, '9781000000014'),
('B25015', 'TG000015', 'NXB0016', 'NN0016', 'CN0005', N'Tài chính trong kỷ nguyên số', 255, 6, N'Tai lieu hoc tap ve tài chính trong kỷ nguyên số phu hop cho sinh vien chuyen nganh tài chính.', N'14x20cm', 120685, '9781000000015'),
('B18016', 'TG000016', 'NXB0017', 'NN0017', 'CN0006', N'Ngân hàng cơ bản', 262, 7, N'Tai lieu hoc tap ve ngân hàng cơ bản phu hop cho sinh vien chuyen nganh ngân hàng.', N'16x24cm', 122064, '9781000000016'),
('B19017', 'TG000017', 'NXB0018', 'NN0018', 'CN0006', N'Quản trị rủi ro ngân hàng', 269, 8, N'Tai lieu hoc tap ve quản trị rủi ro ngân hàng phu hop cho sinh vien chuyen nganh ngân hàng.', N'17x25cm', 123443, '9781000000017'),
('B20018', 'TG000018', 'NXB0019', 'NN0019', 'CN0006', N'Nghiệp vụ ngân hàng hiện đại', 276, 3, N'Tai lieu hoc tap ve nghiệp vụ ngân hàng hiện đại phu hop cho sinh vien chuyen nganh ngân hàng.', N'14x20cm', 124822, '9781000000018'),
('B21019', 'TG000019', 'NXB0020', 'NN0020', 'CN0007', N'Marketing căn bản', 283, 4, N'Tai lieu hoc tap ve marketing căn bản phu hop cho sinh vien chuyen nganh marketing.', N'16x24cm', 126201, '9781000000019'),
('B22020', 'TG000020', 'NXB0021', 'NN0001', 'CN0007', N'Marketing kỹ thuật số', 290, 5, N'Tai lieu hoc tap ve marketing kỹ thuật số phu hop cho sinh vien chuyen nganh marketing.', N'17x25cm', 127580, '9781000000020'),
('B23021', 'TG000021', 'NXB0022', 'NN0002', 'CN0007', N'Chiến lược marketing hiện đại', 297, 6, N'Tai lieu hoc tap ve chiến lược marketing hiện đại phu hop cho sinh vien chuyen nganh marketing.', N'14x20cm', 128959, '9781000000021'),
('B24022', 'TG000022', 'NXB0023', 'NN0003', 'CN0008', N'Quản trị kinh doanh cơ bản', 304, 7, N'Tai lieu hoc tap ve quản trị kinh doanh cơ bản phu hop cho sinh vien chuyen nganh quản trị kinh doanh.', N'16x24cm', 130338, '9781000000022'),
('B25023', 'TG000023', 'NXB0024', 'NN0004', 'CN0008', N'Quản trị chiến lược', 311, 8, N'Tai lieu hoc tap ve quản trị chiến lược phu hop cho sinh vien chuyen nganh quản trị kinh doanh.', N'17x25cm', 131717, '9781000000023'),
('B18024', 'TG000024', 'NXB0025', 'NN0005', 'CN0008', N'Quản trị kinh doanh trong doanh nghiệp', 318, 3, N'Tai lieu hoc tap ve quản trị kinh doanh trong doanh nghiệp phu hop cho sinh vien chuyen nganh quản trị kinh doanh.', N'14x20cm', 133096, '9781000000024'),
('B19025', 'TG000025', 'NXB0026', 'NN0006', 'CN0009', N'Kinh tế quốc tế cơ bản', 325, 4, N'Tai lieu hoc tap ve kinh tế quốc tế cơ bản phu hop cho sinh vien chuyen nganh kinh tế quốc tế.', N'16x24cm', 134475, '9781000000025'),
('B20026', 'TG000026', 'NXB0027', 'NN0007', 'CN0009', N'Thương mại và toàn cầu hóa', 332, 5, N'Tai lieu hoc tap ve thương mại và toàn cầu hóa phu hop cho sinh vien chuyen nganh kinh tế quốc tế.', N'17x25cm', 135854, '9781000000026'),
('B21027', 'TG000027', 'NXB0028', 'NN0008', 'CN0009', N'Kinh tế quốc tế trong kỷ nguyên số', 339, 6, N'Tai lieu hoc tap ve kinh tế quốc tế trong kỷ nguyên số phu hop cho sinh vien chuyen nganh kinh tế quốc tế.', N'14x20cm', 137233, '9781000000027'),
('B22028', 'TG000028', 'NXB0029', 'NN0009', 'CN0010', N'Thương mại điện tử căn bản', 346, 7, N'Tai lieu hoc tap ve thương mại điện tử căn bản phu hop cho sinh vien chuyen nganh thương mại điện tử.', N'16x24cm', 138612, '9781000000028'),
('B23029', 'TG000029', 'NXB0030', 'NN0010', 'CN0010', N'Thanh toán điện tử và bảo mật', 353, 8, N'Tai lieu hoc tap ve thanh toán điện tử và bảo mật phu hop cho sinh vien chuyen nganh thương mại điện tử.', N'17x25cm', 139991, '9781000000029'),
('B24030', 'TG000030', 'NXB0031', 'NN0011', 'CN0010', N'Thương mại điện tử trong doanh nghiệp', 360, 3, N'Tai lieu hoc tap ve thương mại điện tử trong doanh nghiệp phu hop cho sinh vien chuyen nganh thương mại điện tử.', N'14x20cm', 141370, '9781000000030'),
('B25031', 'TG000031', 'NXB0032', 'NN0012', 'CN0011', N'Luật kinh tế Việt Nam', 367, 4, N'Tai lieu hoc tap ve luật kinh tế việt nam phu hop cho sinh vien chuyen nganh luật kinh tế.', N'16x24cm', 142749, '9781000000031'),
('B18032', 'TG000032', 'NXB0033', 'NN0013', 'CN0011', N'Hợp đồng thương mại', 374, 5, N'Tai lieu hoc tap ve hợp đồng thương mại phu hop cho sinh vien chuyen nganh luật kinh tế.', N'17x25cm', 144128, '9781000000032'),
('B19033', 'TG000033', 'NXB0034', 'NN0014', 'CN0011', N'Giải quyết tranh chấp kinh doanh', 381, 6, N'Tai lieu hoc tap ve giải quyết tranh chấp kinh doanh phu hop cho sinh vien chuyen nganh luật kinh tế.', N'14x20cm', 145507, '9781000000033'),
('B20034', 'TG000034', 'NXB0035', 'NN0015', 'CN0012', N'Kỹ năng tiếng Anh học thuật', 388, 7, N'Tai lieu hoc tap ve kỹ năng tiếng anh học thuật phu hop cho sinh vien chuyen nganh ngôn ngữ anh.', N'16x24cm', 146886, '9781000000034'),
('B21035', 'TG000035', 'NXB0036', 'NN0016', 'CN0012', N'Dịch thuật Anh - Việt', 395, 8, N'Tai lieu hoc tap ve dịch thuật anh - việt phu hop cho sinh vien chuyen nganh ngôn ngữ anh.', N'17x25cm', 148265, '9781000000035'),
('B22036', 'TG000036', 'NXB0037', 'NN0017', 'CN0012', N'Ngữ âm và ngữ điệu tiếng Anh', 402, 3, N'Tai lieu hoc tap ve ngữ âm và ngữ điệu tiếng anh phu hop cho sinh vien chuyen nganh ngôn ngữ anh.', N'14x20cm', 149644, '9781000000036'),
('B23037', 'TG000037', 'NXB0038', 'NN0018', 'CN0013', N'Tiếng Trung giao tiếp', 409, 4, N'Tai lieu hoc tap ve tiếng trung giao tiếp phu hop cho sinh vien chuyen nganh ngôn ngữ trung.', N'16x24cm', 151023, '9781000000037'),
('B24038', 'TG000038', 'NXB0039', 'NN0019', 'CN0013', N'Ngữ pháp tiếng Trung hiện đại', 416, 5, N'Tai lieu hoc tap ve ngữ pháp tiếng trung hiện đại phu hop cho sinh vien chuyen nganh ngôn ngữ trung.', N'17x25cm', 152402, '9781000000038'),
('B25039', 'TG000039', 'NXB0040', 'NN0020', 'CN0013', N'Dịch viết tiếng Trung', 423, 6, N'Tai lieu hoc tap ve dịch viết tiếng trung phu hop cho sinh vien chuyen nganh ngôn ngữ trung.', N'14x20cm', 153781, '9781000000039'),
('B18040', 'TG000040', 'NXB0041', 'NN0001', 'CN0014', N'Tiếng Nhật sơ cấp', 430, 7, N'Tai lieu hoc tap ve tiếng nhật sơ cấp phu hop cho sinh vien chuyen nganh ngôn ngữ nhật.', N'16x24cm', 155160, '9781000000040'),
('B19041', 'TG000041', 'NXB0042', 'NN0002', 'CN0014', N'Ngữ pháp tiếng Nhật nâng cao', 437, 8, N'Tai lieu hoc tap ve ngữ pháp tiếng nhật nâng cao phu hop cho sinh vien chuyen nganh ngôn ngữ nhật.', N'17x25cm', 156539, '9781000000041'),
('B20042', 'TG000042', 'NXB0043', 'NN0003', 'CN0014', N'Dịch thuật Nhật - Việt', 444, 3, N'Tai lieu hoc tap ve dịch thuật nhật - việt phu hop cho sinh vien chuyen nganh ngôn ngữ nhật.', N'14x20cm', 157918, '9781000000042'),
('B21043', 'TG000043', 'NXB0044', 'NN0004', 'CN0015', N'Tiếng Hàn giao tiếp', 451, 4, N'Tai lieu hoc tap ve tiếng hàn giao tiếp phu hop cho sinh vien chuyen nganh ngôn ngữ hàn.', N'16x24cm', 159297, '9781000000043'),
('B22044', 'TG000044', 'NXB0045', 'NN0005', 'CN0015', N'Ngữ pháp tiếng Hàn hiện đại', 458, 5, N'Tai lieu hoc tap ve ngữ pháp tiếng hàn hiện đại phu hop cho sinh vien chuyen nganh ngôn ngữ hàn.', N'17x25cm', 160676, '9781000000044'),
('B23045', 'TG000045', 'NXB0046', 'NN0006', 'CN0015', N'Dịch thuật Hàn - Việt', 465, 6, N'Tai lieu hoc tap ve dịch thuật hàn - việt phu hop cho sinh vien chuyen nganh ngôn ngữ hàn.', N'14x20cm', 162055, '9781000000045'),
('B24046', 'TG000046', 'NXB0047', 'NN0007', 'CN0016', N'Phương pháp giảng dạy hiện đại', 472, 7, N'Tai lieu hoc tap ve phương pháp giảng dạy hiện đại phu hop cho sinh vien chuyen nganh giáo dục học.', N'16x24cm', 163434, '9781000000046'),
('B25047', 'TG000047', 'NXB0048', 'NN0008', 'CN0016', N'Tâm lý học giáo dục', 479, 8, N'Tai lieu hoc tap ve tâm lý học giáo dục phu hop cho sinh vien chuyen nganh giáo dục học.', N'17x25cm', 164813, '9781000000047'),
('B18048', 'TG000048', 'NXB0049', 'NN0009', 'CN0016', N'Đánh giá trong giáo dục', 486, 3, N'Tai lieu hoc tap ve đánh giá trong giáo dục phu hop cho sinh vien chuyen nganh giáo dục học.', N'14x20cm', 166192, '9781000000048'),
('B19049', 'TG000049', 'NXB0050', 'NN0010', 'CN0017', N'Tâm lý học đại cương', 493, 4, N'Tai lieu hoc tap ve tâm lý học đại cương phu hop cho sinh vien chuyen nganh tâm lý học.', N'16x24cm', 167571, '9781000000049'),
('B20050', 'TG000050', 'NXB0001', 'NN0011', 'CN0017', N'Tâm lý học phát triển', 500, 5, N'Tai lieu hoc tap ve tâm lý học phát triển phu hop cho sinh vien chuyen nganh tâm lý học.', N'17x25cm', 168950, '9781000000050'),
('B21051', 'TG000051', 'NXB0002', 'NN0012', 'CN0017', N'Tâm lý học ứng dụng', 507, 6, N'Tai lieu hoc tap ve tâm lý học ứng dụng phu hop cho sinh vien chuyen nganh tâm lý học.', N'14x20cm', 170329, '9781000000051'),
('B22052', 'TG000052', 'NXB0003', 'NN0013', 'CN0018', N'Công tác xã hội với cộng đồng', 514, 7, N'Tai lieu hoc tap ve công tác xã hội với cộng đồng phu hop cho sinh vien chuyen nganh công tác xã hội.', N'16x24cm', 171708, '9781000000052'),
('B23053', 'TG000053', 'NXB0004', 'NN0014', 'CN0018', N'Kỹ năng tham vấn xã hội', 521, 8, N'Tai lieu hoc tap ve kỹ năng tham vấn xã hội phu hop cho sinh vien chuyen nganh công tác xã hội.', N'17x25cm', 173087, '9781000000053'),
('B24054', 'TG000054', 'NXB0005', 'NN0015', 'CN0018', N'Chính sách an sinh xã hội', 528, 3, N'Tai lieu hoc tap ve chính sách an sinh xã hội phu hop cho sinh vien chuyen nganh công tác xã hội.', N'14x20cm', 174466, '9781000000054'),
('B25055', 'TG000055', 'NXB0006', 'NN0016', 'CN0019', N'Khoa học môi trường cơ bản', 535, 4, N'Tai lieu hoc tap ve khoa học môi trường cơ bản phu hop cho sinh vien chuyen nganh khoa học môi trường.', N'16x24cm', 175845, '9781000000055'),
('B18056', 'TG000056', 'NXB0007', 'NN0017', 'CN0019', N'Quản lý môi trường', 542, 5, N'Tai lieu hoc tap ve quản lý môi trường phu hop cho sinh vien chuyen nganh khoa học môi trường.', N'17x25cm', 177224, '9781000000056'),
('B19057', 'TG000057', 'NXB0008', 'NN0018', 'CN0019', N'Môi trường và phát triển bền vững', 549, 6, N'Tai lieu hoc tap ve môi trường và phát triển bền vững phu hop cho sinh vien chuyen nganh khoa học môi trường.', N'14x20cm', 178603, '9781000000057'),
('B20058', 'TG000058', 'NXB0009', 'NN0019', 'CN0020', N'Quản trị du lịch', 556, 7, N'Tai lieu hoc tap ve quản trị du lịch phu hop cho sinh vien chuyen nganh quản trị du lịch.', N'16x24cm', 179982, '9781000000058'),
('B21059', 'TG000059', 'NXB0010', 'NN0020', 'CN0020', N'Lữ hành và hướng dẫn du lịch', 563, 8, N'Tai lieu hoc tap ve lữ hành và hướng dẫn du lịch phu hop cho sinh vien chuyen nganh quản trị du lịch.', N'17x25cm', 181361, '9781000000059'),
('B22060', 'TG000060', 'NXB0011', 'NN0001', 'CN0020', N'Du lịch bền vững', 570, 3, N'Tai lieu hoc tap ve du lịch bền vững phu hop cho sinh vien chuyen nganh quản trị du lịch.', N'14x20cm', 182740, '9781000000060'),
('B23061', 'TG000061', 'NXB0012', 'NN0002', 'CN0021', N'Thiết kế đồ họa căn bản', 577, 4, N'Tai lieu hoc tap ve thiết kế đồ họa căn bản phu hop cho sinh vien chuyen nganh thiết kế đồ họa.', N'16x24cm', 184119, '9781000000061'),
('B24062', 'TG000062', 'NXB0013', 'NN0003', 'CN0021', N'Thiết kế nhận diện thương hiệu', 584, 5, N'Tai lieu hoc tap ve thiết kế nhận diện thương hiệu phu hop cho sinh vien chuyen nganh thiết kế đồ họa.', N'17x25cm', 185498, '9781000000062'),
('B25063', 'TG000063', 'NXB0014', 'NN0004', 'CN0021', N'Xử lý hình ảnh số', 591, 6, N'Tai lieu hoc tap ve xử lý hình ảnh số phu hop cho sinh vien chuyen nganh thiết kế đồ họa.', N'14x20cm', 186877, '9781000000063'),
('B18064', 'TG000064', 'NXB0015', 'NN0005', 'CN0022', N'Khoa học dữ liệu căn bản', 598, 7, N'Tai lieu hoc tap ve khoa học dữ liệu căn bản phu hop cho sinh vien chuyen nganh khoa học dữ liệu.', N'16x24cm', 188256, '9781000000064'),
('B19065', 'TG000065', 'NXB0016', 'NN0006', 'CN0022', N'Phân tích dữ liệu với Python', 605, 8, N'Tai lieu hoc tap ve phân tích dữ liệu với python phu hop cho sinh vien chuyen nganh khoa học dữ liệu.', N'17x25cm', 189635, '9781000000065'),
('B20066', 'TG000066', 'NXB0017', 'NN0007', 'CN0022', N'Khai phá dữ liệu và ứng dụng', 612, 3, N'Tai lieu hoc tap ve khai phá dữ liệu và ứng dụng phu hop cho sinh vien chuyen nganh khoa học dữ liệu.', N'14x20cm', 191014, '9781000000066'),
('B21067', 'TG000067', 'NXB0018', 'NN0008', 'CN0023', N'Trí tuệ nhân tạo cơ bản', 619, 4, N'Tai lieu hoc tap ve trí tuệ nhân tạo cơ bản phu hop cho sinh vien chuyen nganh trí tuệ nhân tạo.', N'16x24cm', 192393, '9781000000067'),
('B22068', 'TG000068', 'NXB0019', 'NN0009', 'CN0023', N'Học máy và ứng dụng', 626, 5, N'Tai lieu hoc tap ve học máy và ứng dụng phu hop cho sinh vien chuyen nganh trí tuệ nhân tạo.', N'17x25cm', 193772, '9781000000068'),
('B23069', 'TG000069', 'NXB0020', 'NN0010', 'CN0023', N'AI trong doanh nghiệp', 633, 6, N'Tai lieu hoc tap ve ai trong doanh nghiệp phu hop cho sinh vien chuyen nganh trí tuệ nhân tạo.', N'14x20cm', 195151, '9781000000069'),
('B24070', 'TG000070', 'NXB0021', 'NN0011', 'CN0024', N'Quản lý công hiện đại', 640, 7, N'Tai lieu hoc tap ve quản lý công hiện đại phu hop cho sinh vien chuyen nganh quản lý công.', N'16x24cm', 196530, '9781000000070'),
('B25071', 'TG000071', 'NXB0022', 'NN0012', 'CN0024', N'Chính sách công và thực thi', 647, 8, N'Tai lieu hoc tap ve chính sách công và thực thi phu hop cho sinh vien chuyen nganh quản lý công.', N'17x25cm', 197909, '9781000000071'),
('B18072', 'TG000072', 'NXB0023', 'NN0013', 'CN0024', N'Quản trị địa phương', 654, 3, N'Tai lieu hoc tap ve quản trị địa phương phu hop cho sinh vien chuyen nganh quản lý công.', N'14x20cm', 199288, '9781000000072'),
('B19073', 'TG000073', 'NXB0024', 'NN0014', 'CN0025', N'Quan hệ công chúng căn bản', 661, 4, N'Tai lieu hoc tap ve quan hệ công chúng căn bản phu hop cho sinh vien chuyen nganh quan hệ công chúng.', N'16x24cm', 200667, '9781000000073'),
('B20074', 'TG000074', 'NXB0025', 'NN0015', 'CN0025', N'Tổ chức sự kiện và truyền thông', 668, 5, N'Tai lieu hoc tap ve tổ chức sự kiện và truyền thông phu hop cho sinh vien chuyen nganh quan hệ công chúng.', N'17x25cm', 202046, '9781000000074'),
('B21075', 'TG000075', 'NXB0026', 'NN0016', 'CN0025', N'Xử lý khủng hoảng truyền thông', 675, 6, N'Tai lieu hoc tap ve xử lý khủng hoảng truyền thông phu hop cho sinh vien chuyen nganh quan hệ công chúng.', N'14x20cm', 203425, '9781000000075'),
('B22076', 'TG000076', 'NXB0027', 'NN0017', 'CN0026', N'Quản trị nhân lực trong doanh nghiệp', 682, 7, N'Tai lieu hoc tap ve quản trị nhân lực trong doanh nghiệp phu hop cho sinh vien chuyen nganh quản trị nhân lực.', N'16x24cm', 204804, '9781000000076'),
('B23077', 'TG000077', 'NXB0028', 'NN0018', 'CN0026', N'Tuyển dụng và đào tạo', 689, 8, N'Tai lieu hoc tap ve tuyển dụng và đào tạo phu hop cho sinh vien chuyen nganh quản trị nhân lực.', N'17x25cm', 206183, '9781000000077'),
('B24078', 'TG000078', 'NXB0029', 'NN0019', 'CN0026', N'Đánh giá hiệu quả nhân sự', 696, 3, N'Tai lieu hoc tap ve đánh giá hiệu quả nhân sự phu hop cho sinh vien chuyen nganh quản trị nhân lực.', N'14x20cm', 207562, '9781000000078'),
('B25079', 'TG000079', 'NXB0030', 'NN0020', 'CN0027', N'Nguyên lý kinh tế học', 153, 4, N'Tai lieu hoc tap ve nguyên lý kinh tế học phu hop cho sinh vien chuyen nganh kinh tế học.', N'16x24cm', 208941, '9781000000079'),
('B18080', 'TG000080', 'NXB0031', 'NN0001', 'CN0027', N'Kinh tế học vi mô', 160, 5, N'Tai lieu hoc tap ve kinh tế học vi mô phu hop cho sinh vien chuyen nganh kinh tế học.', N'17x25cm', 210320, '9781000000080'),
('B19081', 'TG000081', 'NXB0032', 'NN0002', 'CN0027', N'Kinh tế học vĩ mô', 167, 6, N'Tai lieu hoc tap ve kinh tế học vĩ mô phu hop cho sinh vien chuyen nganh kinh tế học.', N'14x20cm', 211699, '9781000000081'),
('B20082', 'TG000082', 'NXB0033', 'NN0003', 'CN0028', N'Thống kê ứng dụng', 174, 7, N'Tai lieu hoc tap ve thống kê ứng dụng phu hop cho sinh vien chuyen nganh thống kê.', N'16x24cm', 213078, '9781000000082'),
('B21083', 'TG000083', 'NXB0034', 'NN0004', 'CN0028', N'Xác suất thống kê', 181, 8, N'Tai lieu hoc tap ve xác suất thống kê phu hop cho sinh vien chuyen nganh thống kê.', N'17x25cm', 214457, '9781000000083'),
('B22084', 'TG000084', 'NXB0035', 'NN0005', 'CN0028', N'Phân tích số liệu trong kinh tế', 188, 3, N'Tai lieu hoc tap ve phân tích số liệu trong kinh tế phu hop cho sinh vien chuyen nganh thống kê.', N'14x20cm', 215836, '9781000000084'),
('B23085', 'TG000085', 'NXB0036', 'NN0006', 'CN0029', N'Văn học Việt Nam hiện đại', 195, 4, N'Tai lieu hoc tap ve văn học việt nam hiện đại phu hop cho sinh vien chuyen nganh văn học.', N'16x24cm', 217215, '9781000000085'),
('B24086', 'TG000086', 'NXB0037', 'NN0007', 'CN0029', N'Phê bình văn học', 202, 5, N'Tai lieu hoc tap ve phê bình văn học phu hop cho sinh vien chuyen nganh văn học.', N'17x25cm', 218594, '9781000000086'),
('B25087', 'TG000087', 'NXB0038', 'NN0008', 'CN0029', N'Văn học thế giới chọn lọc', 209, 6, N'Tai lieu hoc tap ve văn học thế giới chọn lọc phu hop cho sinh vien chuyen nganh văn học.', N'14x20cm', 219973, '9781000000087'),
('B18088', 'TG000088', 'NXB0039', 'NN0009', 'CN0030', N'Lịch sử Việt Nam cận đại', 216, 7, N'Tai lieu hoc tap ve lịch sử việt nam cận đại phu hop cho sinh vien chuyen nganh lịch sử.', N'16x24cm', 221352, '9781000000088'),
('B19089', 'TG000089', 'NXB0040', 'NN0010', 'CN0030', N'Lịch sử thế giới cổ đại', 223, 8, N'Tai lieu hoc tap ve lịch sử thế giới cổ đại phu hop cho sinh vien chuyen nganh lịch sử.', N'17x25cm', 222731, '9781000000089'),
('B20090', 'TG000090', 'NXB0041', 'NN0011', 'CN0030', N'Phương pháp nghiên cứu lịch sử', 230, 3, N'Tai lieu hoc tap ve phương pháp nghiên cứu lịch sử phu hop cho sinh vien chuyen nganh lịch sử.', N'14x20cm', 224110, '9781000000090'),
('B21091', 'TG000091', 'NXB0042', 'NN0012', 'CN0031', N'Chính trị học đại cương', 237, 4, N'Tai lieu hoc tap ve chính trị học đại cương phu hop cho sinh vien chuyen nganh chính trị học.', N'16x24cm', 225489, '9781000000091'),
('B22092', 'TG000092', 'NXB0043', 'NN0013', 'CN0031', N'Hệ thống chính trị Việt Nam', 244, 5, N'Tai lieu hoc tap ve hệ thống chính trị việt nam phu hop cho sinh vien chuyen nganh chính trị học.', N'17x25cm', 226868, '9781000000092'),
('B23093', 'TG000093', 'NXB0044', 'NN0014', 'CN0031', N'Quan hệ quốc tế hiện đại', 251, 6, N'Tai lieu hoc tap ve quan hệ quốc tế hiện đại phu hop cho sinh vien chuyen nganh chính trị học.', N'14x20cm', 228247, '9781000000093'),
('B24094', 'TG000094', 'NXB0045', 'NN0015', 'CN0032', N'Truyền thông đa phương tiện', 258, 7, N'Tai lieu hoc tap ve truyền thông đa phương tiện phu hop cho sinh vien chuyen nganh truyền thông đa phương tiện.', N'16x24cm', 229626, '9781000000094'),
('B25095', 'TG000095', 'NXB0046', 'NN0016', 'CN0032', N'Sản xuất nội dung số', 265, 8, N'Tai lieu hoc tap ve sản xuất nội dung số phu hop cho sinh vien chuyen nganh truyền thông đa phương tiện.', N'17x25cm', 231005, '9781000000095'),
('B18096', 'TG000096', 'NXB0047', 'NN0017', 'CN0032', N'Biên tập truyền hình', 272, 3, N'Tai lieu hoc tap ve biên tập truyền hình phu hop cho sinh vien chuyen nganh truyền thông đa phương tiện.', N'14x20cm', 232384, '9781000000096'),
('B19097', 'TG000097', 'NXB0048', 'NN0018', 'CN0033', N'Xã hội học đại cương', 279, 4, N'Tai lieu hoc tap ve xã hội học đại cương phu hop cho sinh vien chuyen nganh xã hội học.', N'16x24cm', 233763, '9781000000097'),
('B20098', 'TG000098', 'NXB0049', 'NN0019', 'CN0033', N'Xã hội học đô thị', 286, 5, N'Tai lieu hoc tap ve xã hội học đô thị phu hop cho sinh vien chuyen nganh xã hội học.', N'17x25cm', 235142, '9781000000098'),
('B21199', 'TG000099', 'NXB0050', 'NN0020', 'CN0033', N'Phương pháp nghiên cứu xã hội', 293, 6, N'Tai lieu hoc tap ve phương pháp nghiên cứu xã hội phu hop cho sinh vien chuyen nganh xã hội học.', N'14x20cm', 236521, '9781000000099'),
('B22100', 'TG000100', 'NXB0001', 'NN0001', 'CN0034', N'Luật dân sự Việt Nam', 300, 7, N'Tai lieu hoc tap ve luật dân sự việt nam phu hop cho sinh vien chuyen nganh luật dân sự.', N'16x24cm', 237900, '9781000000100'),
('B23101', 'TG000101', 'NXB0002', 'NN0002', 'CN0034', N'Hợp đồng dân sự', 307, 8, N'Tai lieu hoc tap ve hợp đồng dân sự phu hop cho sinh vien chuyen nganh luật dân sự.', N'17x25cm', 239279, '9781000000101'),
('B24102', 'TG000102', 'NXB0003', 'NN0003', 'CN0034', N'Thừa kế và quyền sở hữu', 314, 3, N'Tai lieu hoc tap ve thừa kế và quyền sở hữu phu hop cho sinh vien chuyen nganh luật dân sự.', N'14x20cm', 240658, '9781000000102'),
('B25103', 'TG000103', 'NXB0004', 'NN0004', 'CN0035', N'Luật hình sự Việt Nam', 321, 4, N'Tai lieu hoc tap ve luật hình sự việt nam phu hop cho sinh vien chuyen nganh luật hình sự.', N'16x24cm', 242037, '9781000000103'),
('B18104', 'TG000104', 'NXB0005', 'NN0005', 'CN0035', N'Tố tụng hình sự', 328, 5, N'Tai lieu hoc tap ve tố tụng hình sự phu hop cho sinh vien chuyen nganh luật hình sự.', N'17x25cm', 243416, '9781000000104'),
('B19105', 'TG000105', 'NXB0006', 'NN0006', 'CN0035', N'Phòng chống tội phạm', 335, 6, N'Tai lieu hoc tap ve phòng chống tội phạm phu hop cho sinh vien chuyen nganh luật hình sự.', N'14x20cm', 244795, '9781000000105'),
('B20106', 'TG000106', 'NXB0007', 'NN0007', 'CN0036', N'Quản lý logistics', 342, 7, N'Tai lieu hoc tap ve quản lý logistics phu hop cho sinh vien chuyen nganh logistics.', N'16x24cm', 246174, '9781000000106'),
('B21107', 'TG000107', 'NXB0008', 'NN0008', 'CN0036', N'Khai thác vận tải và phân phối', 349, 8, N'Tai lieu hoc tap ve khai thác vận tải và phân phối phu hop cho sinh vien chuyen nganh logistics.', N'17x25cm', 247553, '9781000000107'),
('B22108', 'TG000108', 'NXB0009', 'NN0009', 'CN0036', N'Logistics trong thương mại quốc tế', 356, 3, N'Tai lieu hoc tap ve logistics trong thương mại quốc tế phu hop cho sinh vien chuyen nganh logistics.', N'14x20cm', 248932, '9781000000108');

select *
from TacGia

select *
from DauSach
WHERE MACN = 'CN0039'

alter table bansaosach
alter column barcode char(9) not null



    ALTER TABLE BanSaoSach
ADD  CONSTRAINT UQ_BanSaoSach_Barcode UNIQUE (Barcode);

alter table bansaosach
drop constraint UQ_BanSaoSach_Barcode

alter table kesach
alter column sothutu int not null

INSERT INTO KeSach (MaKe, TenKe, SucChua, ViTriDay, SoThuTu, GhiChu)
VALUES
('KE0001', N'Kệ Công nghệ thông tin', 120, 'T1-A1', 1, N'Khu vực Khoa Công nghệ thông tin'),
('KE0002', N'Kệ Khoa học máy tính', 120, 'T1-A2', 2, N'Khu vực Khoa Công nghệ thông tin'),
('KE0003', N'Kệ Hệ thống thông tin', 120, 'T1-A3', 3, N'Khu vực Khoa Công nghệ thông tin'),
('KE0004', N'Kệ Khoa học dữ liệu', 120, 'T1-A4', 4, N'Khu vực Khoa Công nghệ thông tin'),
('KE0005', N'Kệ Trí tuệ nhân tạo', 120, 'T1-A5', 5, N'Khu vực Khoa Công nghệ thông tin'),

('KE0006', N'Kệ Kế toán', 100, 'T1-B1', 6, N'Khu vực Khoa Kinh tế'),
('KE0007', N'Kệ Tài chính', 100, 'T1-B2', 7, N'Khu vực Khoa Kinh tế'),
('KE0008', N'Kệ Ngân hàng', 100, 'T1-B3', 8, N'Khu vực Khoa Kinh tế'),
('KE0009', N'Kệ Marketing', 100, 'T1-B4', 9, N'Khu vực Khoa Kinh tế'),
('KE0010', N'Kệ Quản trị kinh doanh', 100, 'T1-B5', 10, N'Khu vực Khoa Kinh tế'),

('KE0011', N'Kệ Kinh tế quốc tế', 110, 'T2-C1', 11, N'Khu vực Khoa Kinh tế'),
('KE0012', N'Kệ Quản trị nhân lực', 110, 'T2-C2', 12, N'Khu vực Khoa Kinh tế'),
('KE0013', N'Kệ Quản lý công', 110, 'T2-C3', 13, N'Khu vực Khoa Hành chính – Quản lý công'),
('KE0014', N'Kệ Chuỗi cung ứng', 110, 'T2-C4', 14, N'Khu vực Khoa Logistics & Supply Chain'),
('KE0015', N'Kệ Thống kê', 110, 'T2-C5', 15, N'Khu vực Khoa Thống kê – Phân tích'),

('KE0016', N'Kệ Luật học', 100, 'T2-D1', 16, N'Khu vực Khoa Luật'),
('KE0017', N'Kệ Luật dân sự', 100, 'T2-D2', 17, N'Khu vực Khoa Luật'),
('KE0018', N'Kệ Luật kinh tế', 100, 'T2-D3', 18, N'Khu vực Khoa Luật'),
('KE0019', N'Kệ Luật hình sự', 100, 'T2-D4', 19, N'Khu vực Khoa Luật'),
('KE0020', N'Kệ Chính trị học', 100, 'T2-D5', 20, N'Khu vực Khoa Khoa học Chính trị'),

('KE0021', N'Kệ Lịch sử', 100, 'T3-E1', 21, N'Khu vực Khoa Khoa học Xã hội'),
('KE0022', N'Kệ Văn học', 100, 'T3-E2', 22, N'Khu vực Khoa Khoa học Xã hội'),
('KE0023', N'Kệ Tâm lý học', 100, 'T3-E3', 23, N'Khu vực Khoa Khoa học Xã hội'),
('KE0024', N'Kệ Xã hội học', 100, 'T3-E4', 24, N'Khu vực Khoa Khoa học Xã hội'),
('KE0025', N'Kệ Công tác xã hội', 100, 'T3-E5', 25, N'Khu vực Khoa Khoa học Xã hội'),

('KE0026', N'Kệ Giáo dục học', 120, 'T3-F1', 26, N'Khu vực Khoa Sư phạm'),
('KE0027', N'Kệ Ngôn ngữ Anh', 120, 'T3-F2', 27, N'Khu vực Khoa Ngoại ngữ'),
('KE0028', N'Kệ Ngôn ngữ Trung', 120, 'T3-F3', 28, N'Khu vực Khoa Ngoại ngữ'),
('KE0029', N'Kệ Ngôn ngữ Nhật', 120, 'T3-F4', 29, N'Khu vực Khoa Ngoại ngữ'),
('KE0030', N'Kệ Ngôn ngữ Hàn', 120, 'T3-F5', 30, N'Khu vực Khoa Ngoại ngữ'),

('KE0031', N'Kệ Thương mại điện tử', 110, 'T4-G1', 31, N'Khu vực Khoa Kinh tế số'),
('KE0032', N'Kệ Quản trị du lịch', 110, 'T4-G2', 32, N'Khu vực Khoa Du lịch'),
('KE0033', N'Kệ Truyền thông đa phương tiện', 110, 'T4-G3', 33, N'Khu vực Khoa Truyền thông'),
('KE0034', N'Kệ Quan hệ công chúng', 110, 'T4-G4', 34, N'Khu vực Khoa Truyền thông'),
('KE0035', N'Kệ Kinh tế học bền vững', 110, 'T4-G5', 35, N'Khu vực Khoa Phát triển bền vững'),

('KE0036', N'Kệ Khoa học môi trường', 130, 'T4-H1', 36, N'Khu vực Khoa Môi trường'),
('KE0037', N'Kệ Quản lý đất đai', 130, 'T4-H2', 37, N'Khu vực Khoa Môi trường'),
('KE0038', N'Kệ Công nghệ thực phẩm', 130, 'T4-H3', 38, N'Khu vực Khoa Công nghệ thực phẩm'),
('KE0039', N'Kệ Cơ khí', 130, 'T4-H4', 39, N'Khu vực Khoa Cơ khí'),
('KE0040', N'Kệ Tự động hóa', 130, 'T4-H5', 40, N'Khu vực Khoa Cơ điện'),

('KE0041', N'Kệ Điện - Điện tử', 120, 'T5-I1', 41, N'Khu vực Khoa Điện – Điện tử'),
('KE0042', N'Kệ Kiến trúc', 120, 'T5-I2', 42, N'Khu vực Khoa Kiến trúc'),
('KE0043', N'Kệ Xây dựng', 120, 'T5-I3', 43, N'Khu vực Khoa Xây dựng'),
('KE0044', N'Kệ Khoa học vật liệu', 120, 'T5-I4', 44, N'Khu vực Khoa Kỹ thuật vật liệu'),
('KE0045', N'Kệ Thiết kế đồ họa', 120, 'T5-I5', 45, N'Khu vực Khoa Mỹ thuật công nghiệp'),

('KE0046', N'Kệ Khoa học dữ liệu nâng cao', 130, 'T5-J1', 46, N'Khu vực Khoa Công nghệ thông tin'),
('KE0047', N'Kệ Cơ khí hiện đại', 130, 'T5-J2', 47, N'Khu vực Khoa Cơ khí'),
('KE0048', N'Kệ Kinh tế quốc tế nâng cao', 130, 'T5-J3', 48, N'Khu vực Khoa Kinh tế'),
('KE0049', N'Kệ Văn hóa toàn cầu', 130, 'T5-J4', 49, N'Khu vực Khoa Văn hóa học'),
('KE0050', N'Kệ Nghiên cứu liên ngành', 130, 'T5-J5', 50, N'Khu vực Tư liệu tổng hợp');

select *
from DauSach

-- Thiết lập biến đếm chung cho MaBS (từ 1 đến 714)
DECLARE @MaBS_Counter INT = 11;

-- *** MaDS: B18005 | SLuongBS: 5 | MaKe: KE0002 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18005', 'KE0002', '2025-09-10', N'Có sẵn', 'B18005-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18005', 'KE0002', '2025-05-01', N'Có sẵn', 'B18005-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18005', 'KE0002', '2024-11-20', N'Đang mượn', 'B18005-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18005', 'KE0002', '2023-03-15', N'Hư hỏng', 'B18005-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18005', 'KE0002', '2025-01-28', N'Có sẵn', 'B18005-05'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18006 | SLuongBS: 9 | MaKe: KE0002 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2025-08-01', N'Có sẵn', 'B18006-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2025-07-15', N'Có sẵn', 'B18006-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2025-06-20', N'Có sẵn', 'B18006-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2024-10-05', N'Đang mượn', 'B18006-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2023-05-19', N'Hư hỏng', 'B18006-05'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2024-03-01', N'Có sẵn', 'B18006-06'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2025-02-10', N'Có sẵn', 'B18006-07'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2023-01-25', N'Mất', 'B18006-08'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18006', 'KE0002', '2024-08-18', N'Có sẵn', 'B18006-09'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18010 | SLuongBS: 8 | MaKe: KE0006 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2025-10-01', N'Có sẵn', 'B18010-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2025-03-20', N'Có sẵn', 'B18010-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2024-05-10', N'Đang mượn', 'B18010-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2025-07-01', N'Có sẵn', 'B18010-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2024-01-05', N'Có sẵn', 'B18010-05'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2025-02-14', N'Có sẵn', 'B18010-06'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2023-04-12', N'Hư hỏng', 'B18010-07'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18010', 'KE0006', '2025-06-25', N'Có sẵn', 'B18010-08'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18026 | SLuongBS: 3 | MaKe: KE0018 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18026', 'KE0018', '2025-04-15', N'Có sẵn', 'B18026-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18026', 'KE0018', '2024-12-01', N'Đang mượn', 'B18026-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18026', 'KE0018', '2025-08-20', N'Có sẵn', 'B18026-03'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18028 | SLuongBS: 4 | MaKe: KE0027 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18028', 'KE0027', '2025-05-25', N'Có sẵn', 'B18028-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18028', 'KE0027', '2024-04-04', N'Có sẵn', 'B18028-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18028', 'KE0027', '2023-06-09', N'Hư hỏng', 'B18028-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18028', 'KE0027', '2025-01-11', N'Có sẵn', 'B18028-04'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18042 | SLuongBS: 3 | MaKe: KE0023 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18042', 'KE0023', '2024-10-10', N'Đang mượn', 'B18042-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18042', 'KE0023', '2025-08-08', N'Có sẵn', 'B18042-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18042', 'KE0023', '2025-02-28', N'Có sẵn', 'B18042-03'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18050 | SLuongBS: 4 | MaKe: KE0032 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18050', 'KE0032', '2025-04-22', N'Có sẵn', 'B18050-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18050', 'KE0032', '2023-01-01', N'Mất', 'B18050-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18050', 'KE0032', '2024-06-15', N'Có sẵn', 'B18050-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18050', 'KE0032', '2025-09-05', N'Có sẵn', 'B18050-04'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18052 | SLuongBS: 6 | MaKe: KE0045 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2025-10-10', N'Có sẵn', 'B18052-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2025-03-01', N'Có sẵn', 'B18052-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2024-08-28', N'Đang mượn', 'B18052-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2024-05-15', N'Có sẵn', 'B18052-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2025-06-05', N'Có sẵn', 'B18052-05'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18052', 'KE0045', '2023-02-18', N'Hư hỏng', 'B18052-06'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18068 | SLuongBS: 10 | MaKe: KE0035 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-01-01', N'Có sẵn', 'B18068-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-03-05', N'Có sẵn', 'B18068-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-08-15', N'Có sẵn', 'B18068-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2024-09-01', N'Đang mượn', 'B18068-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-04-20', N'Có sẵn', 'B18068-05'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2024-02-14', N'Có sẵn', 'B18068-06'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2023-05-01', N'Hư hỏng', 'B18068-07'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-07-07', N'Có sẵn', 'B18068-08'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2024-07-25', N'Có sẵn', 'B18068-09'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18068', 'KE0035', '2025-09-29', N'Có sẵn', 'B18068-10'); SET @MaBS_Counter = @MaBS_Counter + 1;

-- *** MaDS: B18070 | SLuongBS: 8 | MaKe: KE0015 ***
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2025-04-01', N'Có sẵn', 'B18070-01'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2025-06-19', N'Có sẵn', 'B18070-02'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2024-03-22', N'Có sẵn', 'B18070-03'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2024-11-12', N'Đang mượn', 'B18070-04'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2025-07-28', N'Có sẵn', 'B18070-05'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2025-09-08', N'Có sẵn', 'B18070-06'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2023-02-05', N'Hư hỏng', 'B18070-07'); SET @MaBS_Counter = @MaBS_Counter + 1;
INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
('BS' + FORMAT(@MaBS_Counter, '000000'), 'B18070', 'KE0015', '2024-05-27', N'Có sẵn', 'B18070-08'); SET @MaBS_Counter = @MaBS_Counter + 1;



CREATE TABLE #TempDS (
    ID INT IDENTITY(1,1),
    MaDS CHAR(6) NOT NULL,
    SLuongBS INT NOT NULL,
    MaKe CHAR(6) NOT NULL
);
drop table #TempDS

INSERT INTO #TempDS (MaDS, SLuongBS, MaKe) VALUES
('B18071', 5, 'KE0002'), ('B18006', 9, 'KE0002'), ('B18010', 8, 'KE0006'), ('B18026', 3, 'KE0018'),
('B18072', 4, 'KE0027'), ('B18042', 3, 'KE0023'), ('B18050', 4, 'KE0032'), ('B18052', 6, 'KE0045'),
('B18092', 10, 'KE0035'), ('B18070', 8, 'KE0015'), ('B18071', 5, 'KE0022'), ('B18072', 9, 'KE0022'),
('B18074', 6, 'KE0021'), ('B18077', 7, 'KE0020'), ('B18092', 9, 'KE0014'), ('B18095', 6, 'KE0038'),
('B18107', 5, 'KE0041'), ('B19001', 6, 'KE0001'), ('B19008', 9, 'KE0003'), ('B19011', 9, 'KE0007'),
('B19018', 10, 'KE0009'), ('B19019', 7, 'KE0009'), ('B19036', 5, 'KE0030'), ('B19037', 6, 'KE0030'),
('B19056', 10, 'KE0004'), ('B19059', 10, 'KE0013'), ('B19069', 9, 'KE0015'), ('B19079', 8, 'KE0033'),
('B19082', 5, 'KE0024'), ('B19084', 6, 'KE0024'), ('B19085', 8, 'KE0017'), ('B19086', 5, 'KE0017'),
('B19105', 4, 'KE0039'), ('B20013', 3, 'KE0007'), ('B20015', 9, 'KE0008'), ('B20035', 5, 'KE0029'),
('B20040', 5, 'KE0026'), ('B20043', 10, 'KE0023'), ('B20044', 7, 'KE0025'), ('B20051', 8, 'KE0045'),
('B20055', 9, 'KE0004'), ('B20061', 5, 'KE0034'), ('B20063', 8, 'KE0034'), ('B20098', 4, 'KE0037'),
('B20106', 5, 'KE0041'), ('B21021', 3, 'KE0010'), ('B21022', 9, 'KE0011'), ('B21029', 9, 'KE0027'),
('B21032', 9, 'KE0028'), ('B21038', 3, 'KE0030'), ('B21041', 10, 'KE0023'), ('B21045', 10, 'KE0025'),
('B21076', 7, 'KE0020'), ('B21089', 7, 'KE0014'), ('B21099', 8, 'KE0042'), ('B21103', 5, 'KE0039'),
('B21104', 4, 'KE0039'), ('B22002', 5, 'KE0001'), ('B22016', 4, 'KE0008'), ('B22047', 8, 'KE0036'),
('B22060', 6, 'KE0013'), ('B22066', 10, 'KE0012'), ('B22088', 7, 'KE0019'), ('B23003', 10, 'KE0001'),
('B23007', 3, 'KE0003'), ('B23014', 5, 'KE0008'), ('B23024', 6, 'KE0031'), ('B23046', 3, 'KE0036'),
('B23057', 5, 'KE0005'), ('B23058', 10, 'KE0005'), ('B23062', 10, 'KE0034'), ('B23065', 10, 'KE0012'),
('B23067', 10, 'KE0035'), ('B23091', 8, 'KE0014'), ('B23093', 4, 'KE0014'), ('B23100', 9, 'KE0042'),
('B24004', 8, 'KE0002'), ('B24009', 4, 'KE0006'), ('B24017', 9, 'KE0009'), ('B24020', 3, 'KE0010'),
('B24027', 8, 'KE0018'), ('B24039', 10, 'KE0026'), ('B24049', 5, 'KE0032'), ('B24053', 7, 'KE0045'),
('B24054', 6, 'KE0004'), ('B24064', 5, 'KE0012'), ('B24073', 3, 'KE0021'), ('B24081', 7, 'KE0033'),
('B24083', 10, 'KE0024'), ('B24087', 5, 'KE0019'), ('B24090', 9, 'KE0014'), ('B25012', 5, 'KE0007'),
('B25023', 7, 'KE0011'), ('B25025', 6, 'KE0031'), ('B25030', 3, 'KE0027'), ('B25031', 7, 'KE0028'),
('B25033', 4, 'KE0028'), ('B25034', 9, 'KE0029'), ('B25048', 10, 'KE0032'), ('B25075', 3, 'KE0021'),
('B25078', 3, 'KE0020'), ('B25080', 10, 'KE0033'), ('B25094', 3, 'KE0038'), ('B25096', 3, 'KE0038'),
('B25097', 8, 'KE0037'), ('B25101', 4, 'KE0043'), ('B25102', 9, 'KE0043'), ('B25108', 5, 'KE0040');

select *
from #TempDS

SELECT *
FROM DauSach

-- KHAI BÁO TẤT CẢ CÁC BIẾN Ở ĐẦU SCRIPT
-- Khởi tạo MaBS_Counter từ 61 (vì 10 đầu sách đầu có 60 bản sao)
DECLARE @MaBS_Counter INT = 61;

DECLARE @CurrentID INT = 1;
DECLARE @TotalDS INT;

-- Biến lưu trữ thông tin đầu sách hiện tại
DECLARE @MaDS CHAR(6);
DECLARE @SLuongBS INT;
DECLARE @MaKe CHAR(6);

-- Biến cho việc chèn dữ liệu
DECLARE @CopyNumber INT;
DECLARE @TinhTrang NVARCHAR(50);
DECLARE @NgayNhapKho DATE;
DECLARE @RandomValue INT;
DECLARE @MaBS CHAR(8);
DECLARE @Barcode CHAR(9);

-- 1. TẠO BẢNG TẠM #TempDS VÀ CHÈN DỮ LIỆU ĐẦU SÁCH CÒN LẠI
-- Nếu bảng tạm tồn tại, hãy xóa nó trước (để tránh lỗi khi chạy lại)
IF OBJECT_ID('tempdb..#TempDS') IS NOT NULL
    DROP TABLE #TempDS;

CREATE TABLE #TempDS (
    ID INT IDENTITY(1,1),
    MaDS CHAR(6) NOT NULL,
    SLuongBS INT NOT NULL,
    MaKe CHAR(6) NOT NULL
);

-- Chèn DỮ LIỆU CÒN LẠI (từ B18071 trở đi)
INSERT INTO #TempDS (MaDS, SLuongBS, MaKe) VALUES
('B18071', 5, 'KE0022'), ('B18072', 9, 'KE0022'), ('B18074', 6, 'KE0021'), ('B18077', 7, 'KE0020'), 
('B18092', 9, 'KE0014'), ('B18095', 6, 'KE0038'), ('B18107', 5, 'KE0041'), ('B19001', 6, 'KE0001'), 
('B19008', 9, 'KE0003'), ('B19011', 9, 'KE0007'), ('B19018', 10, 'KE0009'), ('B19019', 7, 'KE0009'), 
('B19036', 5, 'KE0030'), ('B19037', 6, 'KE0030'), ('B19056', 10, 'KE0004'), ('B19059', 10, 'KE0013'), 
('B19069', 9, 'KE0015'), ('B19079', 8, 'KE0033'), ('B19082', 5, 'KE0024'), ('B19084', 6, 'KE0024'), 
('B19085', 8, 'KE0017'), ('B19086', 5, 'KE0017'), ('B19105', 4, 'KE0039'), ('B20013', 3, 'KE0007'), 
('B20015', 9, 'KE0008'), ('B20035', 5, 'KE0029'), ('B20040', 5, 'KE0026'), ('B20043', 10, 'KE0023'), 
('B20044', 7, 'KE0025'), ('B20051', 8, 'KE0045'), ('B20055', 9, 'KE0004'), ('B20061', 5, 'KE0034'), 
('B20063', 8, 'KE0034'), ('B20098', 4, 'KE0037'), ('B20106', 5, 'KE0041'), ('B21021', 3, 'KE0010'), 
('B21022', 9, 'KE0011'), ('B21029', 9, 'KE0027'), ('B21032', 9, 'KE0028'), ('B21038', 3, 'KE0030'), 
('B21041', 10, 'KE0023'), ('B21045', 10, 'KE0025'), ('B21076', 7, 'KE0020'), ('B21089', 7, 'KE0014'), 
('B21099', 8, 'KE0042'), ('B21103', 5, 'KE0039'), ('B21104', 4, 'KE0039'), ('B22002', 5, 'KE0001'), 
('B22016', 4, 'KE0008'), ('B22047', 8, 'KE0036'), ('B22060', 6, 'KE0013'), ('B22066', 10, 'KE0012'), 
('B22088', 7, 'KE0019'), ('B23003', 10, 'KE0001'), ('B23007', 3, 'KE0003'), ('B23014', 5, 'KE0008'), 
('B23024', 6, 'KE0031'), ('B23046', 3, 'KE0036'), ('B23057', 5, 'KE0005'), ('B23058', 10, 'KE0005'), 
('B23062', 10, 'KE0034'), ('B23065', 10, 'KE0012'), ('B23067', 10, 'KE0035'), ('B23091', 8, 'KE0014'), 
('B23093', 4, 'KE0014'), ('B23100', 9, 'KE0042'), ('B24004', 8, 'KE0002'), ('B24009', 4, 'KE0006'), 
('B24017', 9, 'KE0009'), ('B24020', 3, 'KE0010'), ('B24027', 8, 'KE0018'), ('B24039', 10, 'KE0026'), 
('B24049', 5, 'KE0032'), ('B24053', 7, 'KE0045'), ('B24054', 6, 'KE0004'), ('B24064', 5, 'KE0012'), 
('B24073', 3, 'KE0021'), ('B24081', 7, 'KE0033'), ('B24083', 10, 'KE0024'), ('B24087', 5, 'KE0019'), 
('B24090', 9, 'KE0014'), ('B25012', 5, 'KE0007'), ('B25023', 7, 'KE0011'), ('B25025', 6, 'KE0031'), 
('B25030', 3, 'KE0027'), ('B25031', 7, 'KE0028'), ('B25033', 4, 'KE0028'), ('B25034', 9, 'KE0029'), 
('B25048', 10, 'KE0032'), ('B25075', 3, 'KE0021'), ('B25078', 3, 'KE0020'), ('B25080', 10, 'KE0033'), 
('B25094', 3, 'KE0038'), ('B25096', 3, 'KE0038'), ('B25097', 8, 'KE0037'), ('B25101', 4, 'KE0043'), 
('B25102', 9, 'KE0043'), ('B25108', 5, 'KE0040');

-- Lấy tổng số đầu sách để làm điều kiện dừng vòng lặp
SET @TotalDS = (SELECT COUNT(*) FROM #TempDS);

-- 2. VÒNG LẶP CHÍNH ĐỂ TẠO DỮ LIỆU BAN SAO SÁCH
BEGIN TRANSACTION;
BEGIN TRY

    -- Bắt đầu vòng lặp qua từng đầu sách
    WHILE @CurrentID <= @TotalDS
    BEGIN
        -- Lấy thông tin đầu sách hiện tại
        SELECT 
            @MaDS = MaDS, 
            @SLuongBS = SLuongBS, 
            @MaKe = MaKe 
        FROM #TempDS 
        WHERE ID = @CurrentID;

        -- Khởi tạo lại biến đếm bản sao cho đầu sách này
        SET @CopyNumber = 1;
        
        -- Bắt đầu vòng lặp để tạo các bản sao cho đầu sách này
        WHILE @CopyNumber <= @SLuongBS
        BEGIN
            -- 1. Phân bổ Tình Trạng và Ngày Nhập Kho (sử dụng NEWID() để tạo ngẫu nhiên)
            SET @RandomValue = ABS(CHECKSUM(NEWID())) % 100;

            IF @RandomValue < 70 -- ~70%: Có sẵn (Ngày mới)
            BEGIN
                SET @TinhTrang = N'Có sẵn';
                -- 670 ngày từ 2024-01-01 (đến 2025-10-31)
                SET @NgayNhapKho = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 670, '2024-01-01'); 
            END
            ELSE IF @RandomValue < 85 -- ~15%: Đang mượn (Ngày cũ hơn 1 chút)
            BEGIN
                SET @TinhTrang = N'Đang mượn';
                -- 730 ngày từ 2023-01-01 (đến 2024-12-31)
                SET @NgayNhapKho = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 730, '2023-01-01'); 
            END
            ELSE IF @RandomValue < 95 -- ~10%: Hư hỏng (Ngày cũ)
            BEGIN
                SET @TinhTrang = N'Hư hỏng';
                -- 546 ngày từ 2023-01-01 (đến 2024-06-30) - sách cũ hơn
                SET @NgayNhapKho = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 546, '2023-01-01');
            END
            ELSE -- ~5%: Mất (Ngày cũ)
            BEGIN
                SET @TinhTrang = N'Mất';
                -- 546 ngày từ 2023-01-01 (đến 2024-06-30) - sách cũ hơn
                SET @NgayNhapKho = DATEADD(DAY, ABS(CHECKSUM(NEWID())) % 546, '2023-01-01');
            END

            -- 2. Tạo Mã Bản Sao (MaBS) và Barcode
            SET @MaBS = 'BS' + FORMAT(@MaBS_Counter, '000000');
            SET @Barcode = @MaDS + '-' + FORMAT(@CopyNumber, '00');
            
            -- 3. Thực hiện INSERT vào bảng dbo.BanSaoSach (Đã dùng N'...' cho TinhTrang)
            INSERT INTO dbo.BanSaoSach (MaBS, MaDS, MaKe, NgayNhapKho, TinhTrang, Barcode) VALUES
            (@MaBS, @MaDS, @MaKe, @NgayNhapKho, @TinhTrang, @Barcode);

            -- Tăng biến đếm
            SET @MaBS_Counter = @MaBS_Counter + 1;
            SET @CopyNumber = @CopyNumber + 1;
        END

        -- Chuyển sang đầu sách tiếp theo
        SET @CurrentID = @CurrentID + 1;
    END

    -- Nếu mọi thứ thành công, thực hiện Commit Transaction
    COMMIT TRANSACTION;
    SELECT N'✅ HOÀN TẤT: Đã chèn thành công ' + CAST(@MaBS_Counter - 61 AS NVARCHAR(10)) + N' bản sao (từ BS000061) vào bảng dbo.BanSaoSach.';

END TRY
BEGIN CATCH
    -- Nếu có lỗi, thực hiện Rollback Transaction và báo lỗi
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW; -- Hiển thị lỗi gốc
    SELECT N'❌ THẤT BẠI: Đã xảy ra lỗi. Dữ liệu chưa được ghi nhận.';

END CATCH

-- 3. DỌN DẸP BẢNG TẠM
DROP TABLE #TempDS;


select *
from BanSaoSach

ALTER TABLE lichsutruycap
alter column MaDoiTuong VARCHAR(20) NOT NULL

alter table users
drop constraint FK_USERS_MATT

alter table users
ALTER COLUMN MATT CHAR(8) NOT NULL

ALTER TABLE USERS
ADD CONSTRAINT FK_USERS_MATT FOREIGN KEY (MATT) REFERENCES THUTHU(MATT)  

delete ThuThu

delete USERS

-- KHAI BÁO BIẾN ĐỂ TẠO DỮ LIỆU CHUNG
DECLARE @i INT = 1;
DECLARE @MaTT CHAR(8);
DECLARE @TenTK NVARCHAR(20);
DECLARE @GioiTinh NVARCHAR(10);
DECLARE @ChucVu NVARCHAR(50);
DECLARE @HoTen NVARCHAR(100);
DECLARE @NamSinh INT;
DECLARE @NgaySinh DATE;
DECLARE @Email VARCHAR(50);
DECLARE @SDT VARCHAR(12);

-- Biến đếm riêng cho Quản lý (ql001, ql002...) và Nhân viên (nv001, nv002...)
DECLARE @QL_Counter INT = 1;
DECLARE @NV_Counter INT = 1;

-- Mật khẩu chung đã được mã hóa (Giả sử SHA256 của '123456')
DECLARE @MKHash NVARCHAR(100) = N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AF3E23DE1180A22C6136C9'; 

-- Bắt đầu vòng lặp tạo 50 Thủ Thư
WHILE @i <= 50
BEGIN
    -- 1. XÁC ĐỊNH CHỨC VỤ VÀ TÊN TÀI KHOẢN (5 Quản lý, 45 Nhân viên)
    -- Giả định TT000001 đến TT000005 là Quản lý
    IF @i <= 5 
        BEGIN 
            SET @ChucVu = N'Quản lý'; 
            SET @TenTK = N'ql' + RIGHT('00' + CAST(@QL_Counter AS VARCHAR(3)), 3); -- ql001, ql002...
            SET @QL_Counter = @QL_Counter + 1;
        END
    ELSE
        BEGIN 
            SET @ChucVu = N'Nhân viên'; 
            SET @TenTK = N'nv' + RIGHT('00' + CAST(@NV_Counter AS VARCHAR(3)), 3); -- nv001, nv002...
            SET @NV_Counter = @NV_Counter + 1;
        END

    -- 2. TẠO MÃ THỦ THƯ (TT-XXXXXX)
    SET @MaTT = 'TT' + RIGHT('000000' + CAST(@i AS VARCHAR(5)), 5); -- TT-00001, TT-00002...
    
    -- 3. PHÂN BỔ CÁC GIÁ TRỊ KHÁC
    SET @GioiTinh = CASE WHEN @i % 2 = 1 THEN N'Nam' ELSE N'Nữ' END;
    
    IF @GioiTinh = N'Nam' 
        SET @HoTen = N'Nguyễn Văn A' + RIGHT('0' + CAST(@i AS VARCHAR(2)), 2);
    ELSE 
        SET @HoTen = N'Trần Thị B' + RIGHT('0' + CAST(@i AS VARCHAR(2)), 2);
        
    SET @NamSinh = 1975 + (@i % 20); -- Sinh năm từ 1975 đến 1994
    SET @NgaySinh = DATEFROMPARTS(@NamSinh, 1 + (@i % 12), 1 + (@i % 28));
    SET @Email = LOWER(@TenTK) + '@thuviencntt.edu.vn';
    SET @SDT = '090123' + RIGHT('0000' + CAST(@i AS VARCHAR(4)), 4);
    
    -- 4. INSERT DỮ LIỆU VÀO dbo.ThuThu
    INSERT INTO dbo.ThuThu (MaTT, HoTenTT, NgaySinh, GioiTinh, DiaChi, Email, SDT, ChucVu)
    VALUES (@MaTT, @HoTen, @NgaySinh, @GioiTinh, N'Số ' + CAST(@i AS NVARCHAR(5)) + N' Đường Trần Hưng Đạo', @Email, @SDT, @ChucVu);

    -- 5. INSERT DỮ LIỆU VÀO dbo.USERS (LIÊN KẾT TÀI KHOẢN VỚI THỦ THƯ)
    INSERT INTO dbo.USERS (TenTK, MK, MaTT)
    VALUES (@TenTK, @MKHash, @MaTT);

    SET @i = @i + 1;
END

SELECT N'✅ HOÀN TẤT: Đã chèn 50 Thủ Thư (TT-00001 đến TT-00050) và 50 Tài khoản tương ứng (ql001-ql005, nv001-nv045).';
GO

select *
from ThuThu

select *
from USERS


delete from LichSuTruyCap

-- KHAI BÁO BIẾN
DECLARE @ls_i INT = 1;
DECLARE @MaLS CHAR(10);
DECLARE @RandomTK NVARCHAR(20);
DECLARE @RandomMaTT CHAR(8);
DECLARE @RandomAction INT;
DECLARE @ThoiGian DATETIME;
DECLARE @HanhDong NVARCHAR(200);
DECLARE @BangTacDong NVARCHAR(100);
DECLARE @MaDoiTuong VARCHAR(20);

-- Các giá trị giả định (giả sử có 50 Thủ thư, 500 Độc giả, và Mã Bản Sao từ 61 đến 714)
DECLARE @TT_Count INT = 50;
DECLARE @DG_Count INT = 500;
DECLARE @BS_Start INT = 61;
DECLARE @BS_End INT = 714;


-- Bắt đầu vòng lặp tạo 50 dòng lịch sử
WHILE @ls_i <= 50
BEGIN
    -- 1. LẤY TÀI KHOẢN NGẪU NHIÊN
    SELECT TOP 1 
        @RandomTK = TenTK, 
        @RandomMaTT = MaTT 
    FROM dbo.USERS 
    ORDER BY NEWID();

    -- Giả lập thời gian truy cập trong khoảng 2 tháng gần nhất (1500 giờ)
    DECLARE @RandomHours INT = ABS(CHECKSUM(NEWID())) % 1500;
    DECLARE @RandomSeconds INT = ABS(CHECKSUM(NEWID())) % 86400;
    SET @ThoiGian = DATEADD(SECOND, @RandomSeconds, DATEADD(HOUR, -@RandomHours, GETDATE()));

    -- 2. TẠO MÃ LỊCH SỬ VÀ PHÂN BỔ HÀNH ĐỘNG
    SET @MaLS = 'LS' + RIGHT('000000000' + CAST(@ls_i AS VARCHAR(9)), 9);
    SET @RandomAction = ABS(CHECKSUM(NEWID())) % 100;

    -- 3. ĐỊNH NGHĨA HÀNH ĐỘNG, BẢNG VÀ ĐỐI TƯỢNG DỰA TRÊN RÀNG BUỘC MỚI
    
    IF @RandomTK LIKE 'ql%' -- Hành động của Quản lý (ql001-ql005)
    BEGIN
        IF @RandomAction < 15 -- 15%: Đăng nhập/Đăng xuất
        BEGIN
            SET @BangTacDong = N'dbo.USERS';
            SET @MaDoiTuong = @RandomMaTT;
            SET @HanhDong = CASE WHEN @RandomAction < 7 THEN N'Đăng nhập' ELSE N'Đăng xuất' END;
        END
        ELSE -- 85%: Thao tác CRUD trên Thủ thư (Nhân sự)
        BEGIN
            SET @BangTacDong = N'dbo.ThuThu';
            DECLARE @TargetTT CHAR(8) = 'TT-' + RIGHT('00000' + CAST(1 + (ABS(CHECKSUM(NEWID())) % @TT_Count) AS VARCHAR(5)), 5);
            SET @MaDoiTuong = @TargetTT;
            
            IF @RandomAction < 60
                SET @HanhDong = N'Cập nhật';
            ELSE IF @RandomAction < 90
                SET @HanhDong = N'Thêm';
            ELSE
                SET @HanhDong = N'Xóa'; -- Ít xảy ra
        END
    END

    ELSE -- Hành động của Nhân viên (nv001-nv045)
    BEGIN
        IF @RandomAction < 10 -- 10%: Đăng nhập/Đăng xuất
        BEGIN
            SET @BangTacDong = N'dbo.USERS';
            SET @MaDoiTuong = @RandomMaTT;
            SET @HanhDong = CASE WHEN @RandomAction < 5 THEN N'Đăng nhập' ELSE N'Đăng xuất' END;
        END
        ELSE IF @RandomAction < 55 -- 45%: Xử lý mượn/trả (dbo.PhieuMuon)
        BEGIN
            SET @BangTacDong = N'dbo.PhieuMuon'; 
            DECLARE @RandomDGID VARCHAR(8) = 'DG' + RIGHT('00000' + CAST(1 + (ABS(CHECKSUM(NEWID())) % @DG_Count) AS VARCHAR(5)), 5);
            SET @MaDoiTuong = @RandomDGID;
            SET @HanhDong = CASE WHEN @RandomAction < 35 THEN N'Ghi nhận mượn' ELSE N'Ghi nhận trả' END;
        END
        ELSE IF @RandomAction < 85 -- 30%: Thao tác CRUD trên sách (dbo.BanSaoSach)
        BEGIN
            SET @BangTacDong = N'dbo.BanSaoSach';
            DECLARE @RandomBSID INT = @BS_Start + (ABS(CHECKSUM(NEWID())) % (@BS_End - @BS_Start + 1));
            SET @MaDoiTuong = 'BS' + RIGHT('0000000' + CAST(@RandomBSID AS VARCHAR(7)), 7); 
            
            IF @RandomAction < 70
                SET @HanhDong = N'Cập nhật';
            ELSE
                SET @HanhDong = N'Thêm';
        END
        ELSE -- 10%: Thao tác CRUD trên độc giả (dbo.DocGia)
        BEGIN
            SET @BangTacDong = N'dbo.DocGia';
            DECLARE @TargetDG CHAR(8) = 'DG' + RIGHT('00000' + CAST(1 + (ABS(CHECKSUM(NEWID())) % @DG_Count) AS VARCHAR(5)), 5);
            SET @MaDoiTuong = @TargetDG;
            
            SET @HanhDong = CASE WHEN @RandomAction < 93 THEN N'Cập nhật' ELSE N'Thêm' END; 
        END
    END

    -- 4. INSERT DỮ LIỆU
    INSERT INTO dbo.LichSuTruyCap (MaLS, TenTK, MaND, ThoiGian, HanhDong, BangTacDong, MaDoiTuong)
    VALUES (@MaLS, @RandomTK, N'ThuThu', @ThoiGian, @HanhDong, @BangTacDong, @MaDoiTuong);

    SET @ls_i = @ls_i + 1;
END

SELECT N'✅ HOÀN TẤT: Đã giả lập 50 dòng Lịch Sử Truy Cập với ràng buộc giá trị Hành Động.';
GO


select *
from ThuThu

ALTER TABLE DSLOIVIPHAM
ALTER COLUMN MUCPHAT FLOAT NOT NULL

select *
from LichSuTruyCap


ALTER TABLE dbo.LichSuTruyCap
ADD CONSTRAINT CK_LichSuTruyCap_HanhDong
CHECK (HanhDong IN (N'Đăng nhập', N'Đăng xuất', N'Thêm', N'Cập nhật', N'Xóa', N'Ghi nhận mượn', N'Ghi nhận trả'));

INSERT INTO DSLoiViPham (MaLoi, TenLoi, MucPhat)
VALUES
('LVP01', N'Trả sách trễ 1 ngày', 5000),
('LVP02', N'Trả sách trễ 2-3 ngày', 10000),
('LVP03', N'Trả sách trễ 4-7 ngày', 20000),
('LVP04', N'Trả sách trễ trên 7 ngày', 50000),
('LVP05', N'Mất bìa sách', 15000),
('LVP06', N'Mất trang sách', 20000),
('LVP07', N'Làm rách sách', 25000),
('LVP08', N'Làm ướt sách', 30000),
('LVP09', N'Gấp góc trang sách', 5000),
('LVP10', N'Ghi chú, vẽ bậy trong sách', 15000),
('LVP11', N'Làm dơ hoặc dính bẩn sách', 10000),
('LVP12', N'Mượn sách nhưng không trả', 100000),
('LVP13', N'Trả sai đầu sách', 30000),
('LVP14', N'Trả nhầm bản sao khác', 20000),
('LVP15', N'Không mang thẻ khi mượn', 5000),
('LVP16', N'Sử dụng thẻ người khác để mượn', 40000),
('LVP17', N'Giả mạo thông tin thẻ độc giả', 100000),
('LVP18', N'Tự ý mang sách ra khỏi thư viện', 80000),
('LVP19', N'Tự ý thay đổi thông tin phiếu mượn', 40000),
('LVP20', N'Làm hư mã vạch sách', 15000),
('LVP21', N'Làm rơi mất mã vạch', 10000),
('LVP22', N'Trả sách không đúng quầy quy định', 5000),
('LVP23', N'Trả sách không kèm phiếu mượn', 5000),
('LVP24', N'Mượn quá số lượng quy định', 20000),
('LVP25', N'Không gia hạn đúng hạn', 10000),
('LVP26', N'Làm cong gáy sách', 10000),
('LVP27', N'Làm rách túi gáy', 5000),
('LVP28', N'Làm hư tem an ninh', 20000),
('LVP29', N'Không trả đúng vị trí trên kệ', 5000),
('LVP30', N'Làm mất đĩa CD kèm sách', 40000),
('LVP31', N'Làm xước đĩa CD kèm sách', 15000),
('LVP32', N'Không trả kèm tài liệu phụ', 20000),
('LVP33', N'Phá hoại cơ sở vật chất thư viện', 80000),
('LVP34', N'Làm ồn trong khu đọc', 5000),
('LVP35', N'Sử dụng điện thoại gây ảnh hưởng', 5000),
('LVP36', N'Không tuân thủ hướng dẫn thủ thư', 5000),
('LVP37', N'Trả sách không đúng định dạng (bản photo)', 20000),
('LVP38', N'Giữ sách quá 30 ngày', 100000),
('LVP39', N'Mượn khi thẻ hết hạn', 10000),
('LVP40', N'Làm mất thẻ thư viện', 20000),
('LVP41', N'Không thanh toán phí phạt cũ', 5000),
('LVP42', N'Tự ý sao chép tài liệu bị cấm', 50000),
('LVP43', N'Đánh tráo mã sách', 60000),
('LVP44', N'Mượn sách cho người khác mà không báo', 15000),
('LVP45', N'Khóa tài khoản do vi phạm nội quy', 0),
('LVP46', N'Vào khu vực hạn chế không phép', 20000),
('LVP47', N'Làm mất tạp chí thư viện', 25000),
('LVP48', N'Làm hư gáy tạp chí', 10000),
('LVP49', N'Làm gãy gáy tài liệu cứng', 15000),
('LVP50', N'Không ký xác nhận khi mượn', 5000),
('LVP51', N'Làm mất tài liệu tham khảo', 60000),
('LVP52', N'Làm hư tài liệu số', 30000),
('LVP53', N'Sử dụng sai mục đích tài liệu mượn', 15000),
('LVP54', N'Không hoàn trả phụ kiện mượn kèm', 10000),
('LVP55', N'Làm sai quy trình mượn trả', 5000);

ALTER TABLE DSLOIVIPHAM
ADD LOAILOI NVARCHAR(50) NOT NULL DEFAULT N'Cố định'

alter table dsloivipham
drop constraint CHK_LOAILOI_DSLOIVIPHAM

alter table dsloivipham
add constraint CHK_LOAILOI_DSLOIVIPHAM CHECK (LOAILOI IN (N'Cố định', N'Theo Giá bìa'))

alter table dsloivipham
alter column mucphat float null

drop trigger Trg_TinhTienPhat_PP
CREATE TRIGGER Trg_TinhTienPhat_PP
ON PhieuPhat
AFTER INSERT
AS
BEGIN
    UPDATE pp
    SET SoTienPhat = 
        CASE 
            WHEN dlv.LoaiLoi = N'Theo Giá bìa'
                THEN ds.GiaBia
            ELSE dlv.MucPhat
        END
    FROM PhieuPhat pp
    JOIN inserted i ON pp.MaPP = i.MaPP
    JOIN DSLoiViPham dlv ON i.MaLoi = dlv.MaLoi
    JOIN BanSaoSach bs ON i.MaBS = bs.MaBS
    JOIN DauSach ds ON bs.MaDS = ds.MaDS;
END;

update DSLoiViPham
set MucPhat = null
where loailoi = N'Theo giá bìa'
select *
from DSLoiViPham

-- KHAI BÁO BIẾN
DECLARE @i INT = 1;
DECLARE @MaLoi CHAR(8); 
DECLARE @TenLoi NVARCHAR(150);
DECLARE @MucPhat FLOAT;

-- Bắt đầu vòng lặp tạo 55 dòng Lỗi Vi Phạm
WHILE @i <= 55
BEGIN
    -- 1. TẠO MÃ LỖI (LVPXX)
    SET @MaLoi = 'LVP' + RIGHT('0' + CAST(@i AS VARCHAR(2)), 2); -- LVP01, LVP02, ..., LVP55
    
    -- 2. PHÂN BỔ TÊN LỖI VÀ MỨC PHẠT
    
    -- Nhóm 1: Lỗi Trễ hạn (25 lỗi)
    IF @i >= 1 AND @i <= 25 
    BEGIN
        SET @TenLoi = N'Trễ hạn ' + CAST(@i AS NVARCHAR(5)) + N' ngày';
        SET @MucPhat = 1000.0 * @i; -- Phạt 1.000 VNĐ/ngày
    END
    
    -- Nhóm 2: Lỗi Hư hỏng sách (20 lỗi)
    ELSE IF @i >= 26 AND @i <= 45
    BEGIN
        DECLARE @HuuHongLevel INT = (@i - 25);
        IF @HuuHongLevel <= 10 -- 10 lỗi hư hỏng nhẹ
        BEGIN
            SET @TenLoi = N'Sách bị ướt/bẩn nhẹ (Lần ' + CAST(@HuuHongLevel AS NVARCHAR(5)) + N')';
            SET @MucPhat = 50000.0 + (10000.0 * (@HuuHongLevel - 1)); -- 50.000 VNĐ -> 140.000 VNĐ
        END
        ELSE -- 10 lỗi hư hỏng nặng
        BEGIN
            SET @HuuHongLevel = @HuuHongLevel - 10;
            SET @TenLoi = N'Sách bị rách gáy/mất trang (Lần ' + CAST(@HuuHongLevel AS NVARCHAR(5)) + N')';
            SET @MucPhat = 200000.0 + (50000.0 * (@HuuHongLevel - 1)); -- 200.000 VNĐ -> 650.000 VNĐ
        END
    END
    
    -- Nhóm 3: Lỗi Làm mất sách (10 lỗi)
    ELSE -- @i >= 46 và @i <= 55
    BEGIN
        DECLARE @MatSachLevel INT = (@i - 45);
        IF @MatSachLevel <= 5 -- 5 lỗi mất sách phổ thông/giáo trình
        BEGIN
            SET @TenLoi = N'Mất sách phổ thông/giáo trình (Lần ' + CAST(@MatSachLevel AS NVARCHAR(5)) + N')';
            SET @MucPhat = 350000.0 + (50000.0 * (@MatSachLevel - 1)); -- 350.000 VNĐ -> 550.000 VNĐ
        END
        ELSE -- 5 lỗi mất sách chuyên ngành/quý hiếm
        BEGIN
            SET @MatSachLevel = @MatSachLevel - 5;
            SET @TenLoi = N'Mất sách chuyên ngành/quý hiếm (Lần ' + CAST(@MatSachLevel AS NVARCHAR(5)) + N')';
            SET @MucPhat = 1000000.0 + (250000.0 * (@MatSachLevel - 1)); -- 1.000.000 VNĐ -> 2.000.000 VNĐ
        END
    END

    -- 3. INSERT DỮ LIỆU VÀO dbo.DSLoiViPham
    INSERT INTO dbo.DSLoiViPham (MaLoi, TenLoi, MucPhat)
    VALUES (@MaLoi, @TenLoi, @MucPhat);

    SET @i = @i + 1;
END

SELECT N'✅ HOÀN TẤT: Đã chèn 55 dòng dữ liệu Lỗi Vi Phạm (chỉ liên quan đến sách) vào bảng dbo.DSLoiViPham (MaLoi từ LVP01 đến LVP55).';
GO

SELECT *
FROM DocGia

select *
from thuthu

select *
from ThongSoLND

select *
from DSLoiViPham

select *
from ThongSoLND

alter table thongsolnd
drop column phiphat

select *
from docgia

select *
from thuthu

select *
from thongsolnd

create trigger Trg_PM_SoSachToiDa
on phieumuon
after insert, update
as
if exists (select *
            from inserted i join docgia D on i.madG =D.MADG
             JOIN LOAIDG L ON D.MALOAIDG = L.MALOAIDG
             JOIN THONGSOLND T ON T.MALOAIDG = L.MALOAIDG
             WHERE SOLUONGMUON > sosachtoida)
 BEGIN 
 PRINT N'Số lượng mượn vượt quá mức tối đa'
 rollback tran
 end

 select *
 from ThongSoLND

 select *
 from PhieuMuon

 select *
 from ChiTietMuonTra join PhieuMuon on PhieuMuon.MaPM = ChiTietMuonTra.MaPM

 update ChiTietMuonTra
 set SoNgayGiaHan = 0
 where mapm = 'PM25020101' and MaBS = 'BS000001'

 SELECT *
 FROM ThongSoLND

  drop trigger Trg_CTMT_CapnhatHanTra

 CREATE TRIGGER Trg_CTMT_CapnhatHanTra
 on chitietmuontra
 after update 
 as
    if exists (select *
               from inserted)
    update ChiTietMuonTra
    set HanTra = dateadd(day, 
            T.TGMuonToida_Ngay + (c.SoNgayGiaHan * 7),
            P.NgayMuon)
   from inserted i join ChiTietMuonTra c on c.MaPM = i.MaPM and c.MaBS = i.MaBS 
        join PhieuMuon p on p.MaPM = i.MaPM 
        join DocGia d on p.MaDG = d.MaDG
        join LoaiDG l on d.MaLoaiDG = l.MaLoaiDG
        join ThongSoLND t on t.MaLoaiDG = l.MaLoaiDG

        drop trigger Trg_CTMT_CapnhatHanTra


























 select *
 from BanSaoSach
 where TinhTrang = N'có sẵn'

 insert into ChiTietMuonTra (MapM,MABS, HANTRA,TinhTrangMuon)
 values ('PM25020101','BS000001','2025-2-1',0,null,N'Đang mượn')

  insert into ChiTietMuonTra (MapM,MABS,SoNgayGiaHan, HANTRA,TinhTrangMuon)
 values ('PM25020101','BS000007',0,'2025-2-1',N'Đang mượn')





 select *
 from BanSaoSach


select sum(soluongmuon)
from phieumuon

INSERT INTO PhieuMuon (MaPM, MaDG, MaTT, NgayMuon, SoLuongMuon) VALUES
-- Mượn trong Tháng 02/2025
('PM25020101', 'ST000078', 'TT00006', '2025-02-01', 3),
('PM25020201', 'LE000015', 'TT00008', '2025-02-02', 4),
('PM25020301', 'ST000021', 'TT00010', '2025-02-03', 2),
('PM25020302', 'LE000040', 'TT00001', '2025-02-03', 5),
('PM25020501', 'ST000045', 'TT00012', '2025-02-05', 3),
('PM25020701', 'LE000029', 'TT00014', '2025-02-07', 1),
('PM25020801', 'ST000088', 'TT00016', '2025-02-08', 2),
('PM25021001', 'LE000003', 'TT00018', '2025-02-10', 3),
('PM25021201', 'ST000062', 'TT00020', '2025-02-12', 1),
('PM25021202', 'LE000033', 'TT00022', '2025-02-12', 5),
('PM25021401', 'ST000010', 'TT00024', '2025-02-14', 3),
('PM25021601', 'LE000005', 'TT00026', '2025-02-16', 2),
('PM25021801', 'ST000034', 'TT00028', '2025-02-18', 1),
('PM25022001', 'LE000048', 'TT00030', '2025-02-20', 4),
('PM25022201', 'ST000056', 'TT00032', '2025-02-22', 3),
('PM25022401', 'LE000009', 'TT00034', '2025-02-24', 5),
('PM25022601', 'ST000099', 'TT00036', '2025-02-26', 2),
('PM25022801', 'LE000020', 'TT00038', '2025-02-28', 4),

-- Mượn trong Tháng 03/2025 (18 ngày x 1 PM, 9 ngày x 2 PM)
('PM25030101', 'ST000043', 'TT00040', '2025-03-01', 1),
('PM25030201', 'LE000011', 'TT00042', '2025-03-02', 3),
('PM25030301', 'ST000023', 'TT00044', '2025-03-03', 3),
('PM25030302', 'LE000025', 'TT00046', '2025-03-03', 5),
('PM25030401', 'ST000046', 'TT00048', '2025-03-04', 2),
('PM25030601', 'LE000049', 'TT00050', '2025-03-06', 4),
('PM25030701', 'ST000089', 'TT00002', '2025-03-07', 1),
('PM25030702', 'LE000001', 'TT00004', '2025-03-07', 3),
('PM25030801', 'ST000064', 'TT00006', '2025-03-08', 3),
('PM25030901', 'LE000036', 'TT00008', '2025-03-09', 5),
('PM25031001', 'ST000012', 'TT00010', '2025-03-10', 2),
('PM25031101', 'LE000017', 'TT00012', '2025-03-11', 4),
('PM25031201', 'ST000035', 'TT00014', '2025-03-12', 1),
('PM25031301', 'LE000041', 'TT00016', '2025-03-13', 3),
('PM25031401', 'ST000057', 'TT00018', '2025-03-14', 3),
('PM25031402', 'LE000002', 'TT00020', '2025-03-14', 5),
('PM25031501', 'ST000079', 'TT00022', '2025-03-15', 2),
('PM25031601', 'LE000037', 'TT00024', '2025-03-16', 4),
('PM25031701', 'ST000100', 'TT00026', '2025-03-17', 1),
('PM25031801', 'LE000019', 'TT00028', '2025-03-18', 3),
('PM25031901', 'ST000003', 'TT00030', '2025-03-19', 3),
('PM25031902', 'LE000044', 'TT00032', '2025-03-19', 5),
('PM25032001', 'ST000024', 'TT00034', '2025-03-20', 2),
('PM25032101', 'LE000004', 'TT00036', '2025-03-21', 4),
('PM25032201', 'ST000047', 'TT00038', '2025-03-22', 1),
('PM25032301', 'LE000045', 'TT00040', '2025-03-23', 3),
('PM25032302', 'ST000090', 'TT00042', '2025-03-23', 3),
('PM25032401', 'LE000021', 'TT00044', '2025-03-24', 5),
('PM25032501', 'ST000065', 'TT00046', '2025-03-25', 2),
('PM25032601', 'LE000038', 'TT00048', '2025-03-26', 4),
('PM25032701', 'ST000014', 'TT00050', '2025-03-27', 1),
('PM25032702', 'LE000006', 'TT00002', '2025-03-27', 3),
('PM25032801', 'ST000036', 'TT00004', '2025-03-28', 3),
('PM25032901', 'LE000023', 'TT00006', '2025-03-29', 5),
('PM25033001', 'ST000058', 'TT00008', '2025-03-30', 2),
('PM25033101', 'LE000046', 'TT00010', '2025-03-31', 4),

-- Mượn trong Tháng 04/2025 (18 ngày x 1 PM, 9 ngày x 2 PM)
('PM25040101', 'ST000080', 'TT00012', '2025-04-01', 1),
('PM25040102', 'LE000007', 'TT00014', '2025-04-01', 3),
('PM25040201', 'ST000004', 'TT00016', '2025-04-02', 3),
('PM25040301', 'LE000039', 'TT00018', '2025-04-03', 5),
('PM25040401', 'ST000026', 'TT00020', '2025-04-04', 2),
('PM25040501', 'LE000024', 'TT00022', '2025-04-05', 4),
('PM25040601', 'ST000048', 'TT00024', '2025-04-06', 1),
('PM25040701', 'LE000047', 'TT00026', '2025-04-07', 3),
('PM25040702', 'ST000091', 'TT00028', '2025-04-07', 3),
('PM25040901', 'LE000008', 'TT00030', '2025-04-09', 5),
('PM25041001', 'ST000066', 'TT00032', '2025-04-10', 2),
('PM25041101', 'LE000026', 'TT00034', '2025-04-11', 4),
('PM25041201', 'ST000015', 'TT00036', '2025-04-12', 1),
('PM25041301', 'LE000049', 'TT00038', '2025-04-13', 3),
('PM25041401', 'ST000038', 'TT00040', '2025-04-14', 3),
('PM25041402', 'LE000010', 'TT00042', '2025-04-14', 5),
('PM25041501', 'ST000060', 'TT00044', '2025-04-15', 2),
('PM25041601', 'LE000027', 'TT00046', '2025-04-16', 4),
('PM25041701', 'ST000081', 'TT00048', '2025-04-17', 1),
('PM25041801', 'LE000050', 'TT00050', '2025-04-18', 3),
('PM25041901', 'ST000005', 'TT00002', '2025-04-19', 3),
('PM25041902', 'LE000012', 'TT00004', '2025-04-19', 5),
('PM25042001', 'ST000027', 'TT00006', '2025-04-20', 2),
('PM25042101', 'LE000028', 'TT00008', '2025-04-21', 4),
('PM25042201', 'ST000049', 'TT00010', '2025-04-22', 1),
('PM25042301', 'LE000001', 'TT00012', '2025-04-23', 3),
('PM25042401', 'ST000092', 'TT00014', '2025-04-24', 3),
('PM25042501', 'LE000030', 'TT00016', '2025-04-25', 5),
('PM25042502', 'ST000067', 'TT00018', '2025-04-25', 2),
('PM25042601', 'LE000013', 'TT00020', '2025-04-26', 4),
('PM25042801', 'ST000016', 'TT00022', '2025-04-28', 1),
('PM25042901', 'LE000031', 'TT00024', '2025-04-29', 3),
('PM25043001', 'ST000039', 'TT00026', '2025-04-30', 3),

-- Mượn trong Tháng 05/2025 (15 ngày x 1 PM, 7 ngày x 2 PM)
('PM25050101', 'LE000014', 'TT00028', '2025-05-01', 5),
('PM25050102', 'ST000061', 'TT00030', '2025-05-01', 2),
('PM25050201', 'LE000032', 'TT00032', '2025-05-02', 4),
('PM25050401', 'ST000083', 'TT00034', '2025-05-04', 1),
('PM25050501', 'LE000015', 'TT00036', '2025-05-05', 3),
('PM25050601', 'ST000006', 'TT00038', '2025-05-06', 3),
('PM25050701', 'LE000033', 'TT00040', '2025-05-07', 5),
('PM25050702', 'ST000028', 'TT00042', '2025-05-07', 2),
('PM25050901', 'LE000016', 'TT00044', '2025-05-09', 4),
('PM25051001', 'ST000050', 'TT00046', '2025-05-10', 1),
('PM25051101', 'LE000034', 'TT00048', '2025-05-11', 3),
('PM25051201', 'ST000093', 'TT00050', '2025-05-12', 3),
('PM25051301', 'LE000017', 'TT00002', '2025-05-13', 5),
('PM25051302', 'ST000069', 'TT00004', '2025-05-13', 2),
('PM25051501', 'LE000035', 'TT00006', '2025-05-15', 4),
('PM25051601', 'ST000017', 'TT00008', '2025-05-16', 1),
('PM25051701', 'LE000018', 'TT00010', '2025-05-17', 3),
('PM25051801', 'ST000040', 'TT00012', '2025-05-18', 3),
('PM25051901', 'LE000036', 'TT00014', '2025-05-19', 5),
('PM25051902', 'ST000062', 'TT00016', '2025-05-19', 2),
('PM25052101', 'LE000019', 'TT00018', '2025-05-21', 4),
('PM25052201', 'ST000084', 'TT00020', '2025-05-22', 1),
('PM25052301', 'LE000037', 'TT00022', '2025-05-23', 3),
('PM25052401', 'ST000007', 'TT00024', '2025-05-24', 3),
('PM25052501', 'LE000020', 'TT00026', '2025-05-25', 5),
('PM25052502', 'ST000029', 'TT00028', '2025-05-25', 2),
('PM25052701', 'LE000038', 'TT00030', '2025-05-27', 4),
('PM25052801', 'ST000051', 'TT00032', '2025-05-28', 1),
('PM25052901', 'LE000021', 'TT00034', '2025-05-29', 3),
('PM25053001', 'ST000094', 'TT00036', '2025-05-30', 3),
('PM25053101', 'LE000039', 'TT00038', '2025-05-31', 5),
('PM25053102', 'ST000063', 'TT00040', '2025-05-31', 2),

-- Mượn trong Tháng 06/2025
('PM25060101', 'LE000022', 'TT00042', '2025-06-01', 4),
('PM25060301', 'ST000018', 'TT00044', '2025-06-03', 1),
('PM25060501', 'LE000040', 'TT00046', '2025-06-05', 3),
('PM25060701', 'ST000041', 'TT00048', '2025-06-07', 3),
('PM25060901', 'LE000023', 'TT00050', '2025-06-09', 5),
('PM25061101', 'ST000085', 'TT00002', '2025-06-11', 2),
('PM25061301', 'LE000041', 'TT00004', '2025-06-13', 4),
('PM25061501', 'ST000008', 'TT00006', '2025-06-15', 1),
('PM25061701', 'LE000024', 'TT00008', '2025-06-17', 3),
('PM25061702', 'ST000030', 'TT00010', '2025-06-17', 3),
('PM25062001', 'LE000042', 'TT00012', '2025-06-20', 5),
('PM25062301', 'ST000052', 'TT00014', '2025-06-23', 2),
('PM25062302', 'LE000025', 'TT00016', '2025-06-23', 4),
('PM25062601', 'ST000095', 'TT00018', '2025-06-26', 1),
('PM25062901', 'LE000043', 'TT00020', '2025-06-29', 3),

-- Mượn trong Tháng 07/2025
('PM25070201', 'ST000070', 'TT00022', '2025-07-02', 3),
('PM25070501', 'LE000026', 'TT00024', '2025-07-05', 5),
('PM25070801', 'ST000019', 'TT00026', '2025-07-08', 2),
('PM25071101', 'LE000044', 'TT00028', '2025-07-11', 4),
('PM25071401', 'ST000042', 'TT00030', '2025-07-14', 1),
('PM25071701', 'LE000027', 'TT00032', '2025-07-17', 3),
('PM25072001', 'ST000086', 'TT00034', '2025-07-20', 3),
('PM25072002', 'LE000045', 'TT00036', '2025-07-20', 5),
('PM25072301', 'ST000009', 'TT00038', '2025-07-23', 2),
('PM25072601', 'LE000028', 'TT00040', '2025-07-26', 4),
('PM25072901', 'ST000031', 'TT00042', '2025-07-29', 1),
('PM25072902', 'LE000046', 'TT00044', '2025-07-29', 3),

-- Mượn trong Tháng 08/2025
('PM25080101', 'ST000053', 'TT00046', '2025-08-01', 3),
('PM25080401', 'LE000029', 'TT00048', '2025-08-04', 5),
('PM25080701', 'ST000096', 'TT00050', '2025-08-07', 2),
('PM25081001', 'LE000047', 'TT00001', '2025-08-10', 4),
('PM25081301', 'ST000071', 'TT00003', '2025-08-13', 1),
('PM25081302', 'LE000030', 'TT00005', '2025-08-13', 3),
('PM25081601', 'ST000020', 'TT00007', '2025-08-16', 3),
('PM25081901', 'LE000048', 'TT00009', '2025-08-19', 5),
('PM25082201', 'ST000043', 'TT00011', '2025-08-22', 2),
('PM25082501', 'LE000031', 'TT00013', '2025-08-25', 4),
('PM25082502', 'ST000087', 'TT00015', '2025-08-25', 1),
('PM25082801', 'LE000049', 'TT00017', '2025-08-28', 3),
('PM25083101', 'ST000011', 'TT00019', '2025-08-31', 3),

-- Mượn trong Tháng 09/2025
('PM25090301', 'LE000032', 'TT00021', '2025-09-03', 5),
('PM25090601', 'ST000033', 'TT00023', '2025-09-06', 2),
('PM25090901', 'LE000050', 'TT00025', '2025-09-09', 4),
('PM25090902', 'ST000055', 'TT00027', '2025-09-09', 1),
('PM25091201', 'LE000033', 'TT00029', '2025-09-12', 3),
('PM25091501', 'ST000098', 'TT00031', '2025-09-15', 3),
('PM25091801', 'LE000034', 'TT00033', '2025-09-18', 5),
('PM25092101', 'ST000072', 'TT00035', '2025-09-21', 2),
('PM25092401', 'LE000035', 'TT00037', '2025-09-24', 4),
('PM25092701', 'ST000021', 'TT00039', '2025-09-27', 1),
('PM25093001', 'LE000036', 'TT00041', '2025-09-30', 3),

-- Mượn trong Tháng 10/2025
('PM25100301', 'ST000044', 'TT00043', '2025-10-03', 3),
('PM25100601', 'LE000037', 'TT00045', '2025-10-06', 5),
('PM25100901', 'ST000088', 'TT00047', '2025-10-09', 2),
('PM25101201', 'LE000038', 'TT00049', '2025-10-12', 4),
('PM25101501', 'ST000012', 'TT00050', '2025-10-15', 1),
('PM25101801', 'LE000039', 'TT00001', '2025-10-18', 3),
('PM25101802', 'ST000034', 'TT00002', '2025-10-18', 3),
('PM25102101', 'LE000040', 'TT00003', '2025-10-21', 5),
('PM25102401', 'ST000056', 'TT00004', '2025-10-24', 2),
('PM25102701', 'LE000041', 'TT00005', '2025-10-27', 4),
('PM25103001', 'ST000090', 'TT00006', '2025-10-30', 1),

-- Mượn trong Tháng 11/2025 (đến ngày 14/11)
('PM25110201', 'LE000042', 'TT00007', '2025-11-02', 3),
('PM25110501', 'ST000078', 'TT00008', '2025-11-05', 3),
('PM25110801', 'LE000043', 'TT00009', '2025-11-08', 5),
('PM25111101', 'ST000001', 'TT00010', '2025-11-11', 2),
('PM25111401', 'LE000044', 'TT00011', '2025-11-14', 4);

select *
from ChiTietMuonTra



DECLARE @Today DATE = CAST(GETDATE() AS DATE);

;WITH PM AS
(
    SELECT 
        MaPM,
        NgayMuon,
        ROW_NUMBER() OVER (ORDER BY NgayMuon) AS rn_pm
    FROM PhieuMuon
),
BS AS
(
    SELECT TOP (557)
        MaBS,
        ROW_NUMBER() OVER (ORDER BY MaBS) AS rn_bs
    FROM BanSaoSach
),
Pair AS
(
    SELECT
        b.MaBS,
        b.rn_bs,
        p.MaPM,
        p.NgayMuon
    FROM BS b
    JOIN PM p
        ON p.rn_pm = ((b.rn_bs - 1) % (SELECT COUNT(*) FROM PM)) + 1
),
Calc AS
(
    SELECT
        MaPM,
        MaBS,
        rn_bs,
        NgayMuon,

        -- Chỉ cho phép 0 hoặc 1 lần gia hạn
        SoNgayGiaHan = CASE WHEN rn_bs % 3 = 0 THEN 1 ELSE 0 END
    FROM Pair
),
FinalData AS
(
    SELECT
        c.MaPM,
        c.MaBS,
        c.NgayMuon,
        c.SoNgayGiaHan,
        HanTra = DATEADD(DAY, 14 + c.SoNgayGiaHan * 7, c.NgayMuon),

        NgayTraThucTe =
            CASE 
                ---------------------------------------------------
                -- NHÓM 1: Phiếu mượn cũ (cách > 120 ngày)
                ---------------------------------------------------
                WHEN DATEDIFF(DAY, c.NgayMuon, @Today) > 120 THEN
                    CASE 
                        WHEN c.rn_bs % 2 = 0 
                            THEN DATEADD(DAY, 20, c.NgayMuon)   -- trả trễ
                        ELSE
                            DATEADD(DAY, 7, c.NgayMuon)        -- trả đúng/sớm
                    END

                ---------------------------------------------------
                -- NHÓM 2: Phiếu mượn gần đây (≤ 120 ngày)
                ---------------------------------------------------
                WHEN c.rn_bs % 4 = 1 THEN DATEADD(DAY, 5, c.NgayMuon)    -- trả đúng
                WHEN c.rn_bs % 4 = 2 THEN DATEADD(DAY, 25, c.NgayMuon)   -- trả trễ
                WHEN c.rn_bs % 4 = 3 THEN NULL                            -- đang mượn
                WHEN c.rn_bs % 4 = 0 THEN NULL                            -- quá hạn chưa trả

                ELSE NULL
            END
    FROM Calc c
),
FinalWithStatus AS
(
    SELECT
        MaPM,
        MaBS,
        HanTra,
        NgayTraThucTe,
        SoNgayGiaHan,

        TinhTrangMuon =
            CASE
                WHEN NgayTraThucTe IS NULL AND HanTra >= @Today
                    THEN N'Đang mượn'

                WHEN NgayTraThucTe IS NULL AND HanTra < @Today
                    THEN N'Quá hạn chưa trả'

                WHEN NgayTraThucTe <= HanTra
                    THEN N'Đã trả'

                WHEN NgayTraThucTe > HanTra
                    THEN N'Trả trễ hạn'

                ELSE N'Đang mượn'
            END
    FROM FinalData
)

INSERT INTO ChiTietMuonTra (MaPM, MaBS, HanTra, NgayTraThucTe, SoNgayGiaHan, TinhTrangMuon)
SELECT 
    MaPM,
    MaBS,
    HanTra,
    NgayTraThucTe,
    SoNgayGiaHan,
    TinhTrangMuon
FROM FinalWithStatus;

select *
from ChiTietMuonTra

select *
from PhieuMuon

select *
from ChiTietMuonTra
where TinhTrangMuon = N'Đang mượn'


select *
from BanSaoSach
where TinhTrang = N'Đang mượn'

update BanSaoSach
set TinhTrang = N'Có sẵn'
from BanSaoSach 
where TinhTrang =N'Đang mượn' and MaBS not in (
                            select MaBS
                            from ChiTietMuonTra
                            where TinhTrangMuon = N'Đang mượn')



select *
from BanSaoSach

                   -- B180xx
UPDATE BanSaoSach SET MaPN = 'PN000001' WHERE MaDS = 'B18005';
UPDATE BanSaoSach SET MaPN = 'PN000001' WHERE MaDS = 'B18006';

UPDATE BanSaoSach SET MaPN = 'PN000002' WHERE MaDS = 'B18010';
UPDATE BanSaoSach SET MaPN = 'PN000002' WHERE MaDS = 'B18026';

UPDATE BanSaoSach SET MaPN = 'PN000003' WHERE MaDS = 'B18028';
UPDATE BanSaoSach SET MaPN = 'PN000003' WHERE MaDS = 'B18042';

UPDATE BanSaoSach SET MaPN = 'PN000004' WHERE MaDS = 'B18050';
UPDATE BanSaoSach SET MaPN = 'PN000004' WHERE MaDS = 'B18052';

-- B190xx
UPDATE BanSaoSach SET MaPN = 'PN000005' WHERE MaDS = 'B18068';
UPDATE BanSaoSach SET MaPN = 'PN000005' WHERE MaDS = 'B18070';

UPDATE BanSaoSach SET MaPN = 'PN000006' WHERE MaDS = 'B18071';
UPDATE BanSaoSach SET MaPN = 'PN000006' WHERE MaDS = 'B18072';

UPDATE BanSaoSach SET MaPN = 'PN000007' WHERE MaDS = 'B18074';
UPDATE BanSaoSach SET MaPN = 'PN000007' WHERE MaDS = 'B18077';

UPDATE BanSaoSach SET MaPN = 'PN000008' WHERE MaDS = 'B18092';
UPDATE BanSaoSach SET MaPN = 'PN000008' WHERE MaDS = 'B18095';

UPDATE BanSaoSach SET MaPN = 'PN000009' WHERE MaDS = 'B18107';
UPDATE BanSaoSach SET MaPN = 'PN000009' WHERE MaDS = 'B19001';

UPDATE BanSaoSach SET MaPN = 'PN000010' WHERE MaDS = 'B19008';
UPDATE BanSaoSach SET MaPN = 'PN000010' WHERE MaDS = 'B19011';

UPDATE BanSaoSach SET MaPN = 'PN000011' WHERE MaDS = 'B19018';
UPDATE BanSaoSach SET MaPN = 'PN000011' WHERE MaDS = 'B19019';

UPDATE BanSaoSach SET MaPN = 'PN000012' WHERE MaDS = 'B19036';
UPDATE BanSaoSach SET MaPN = 'PN000012' WHERE MaDS = 'B19037';

UPDATE BanSaoSach SET MaPN = 'PN000013' WHERE MaDS = 'B19056';
UPDATE BanSaoSach SET MaPN = 'PN000013' WHERE MaDS = 'B19059';

UPDATE BanSaoSach SET MaPN = 'PN000014' WHERE MaDS = 'B19069';
UPDATE BanSaoSach SET MaPN = 'PN000014' WHERE MaDS = 'B19079';

UPDATE BanSaoSach SET MaPN = 'PN000015' WHERE MaDS = 'B19082';
UPDATE BanSaoSach SET MaPN = 'PN000015' WHERE MaDS = 'B19084';

UPDATE BanSaoSach SET MaPN = 'PN000016' WHERE MaDS = 'B19085';
UPDATE BanSaoSach SET MaPN = 'PN000016' WHERE MaDS = 'B19086';

UPDATE BanSaoSach SET MaPN = 'PN000017' WHERE MaDS = 'B19105';
UPDATE BanSaoSach SET MaPN = 'PN000017' WHERE MaDS = 'B20013';

-- B200xx
UPDATE BanSaoSach SET MaPN = 'PN000018' WHERE MaDS = 'B20015';
UPDATE BanSaoSach SET MaPN = 'PN000018' WHERE MaDS = 'B20035';

UPDATE BanSaoSach SET MaPN = 'PN000019' WHERE MaDS = 'B20040';
UPDATE BanSaoSach SET MaPN = 'PN000019' WHERE MaDS = 'B20043';

UPDATE BanSaoSach SET MaPN = 'PN000020' WHERE MaDS = 'B20044';
UPDATE BanSaoSach SET MaPN = 'PN000020' WHERE MaDS = 'B20051';

UPDATE BanSaoSach SET MaPN = 'PN000021' WHERE MaDS = 'B20055';
UPDATE BanSaoSach SET MaPN = 'PN000021' WHERE MaDS = 'B20061';

UPDATE BanSaoSach SET MaPN = 'PN000022' WHERE MaDS = 'B20063';
UPDATE BanSaoSach SET MaPN = 'PN000022' WHERE MaDS = 'B20098';

UPDATE BanSaoSach SET MaPN = 'PN000023' WHERE MaDS = 'B20106';
UPDATE BanSaoSach SET MaPN = 'PN000023' WHERE MaDS = 'B21021';

-- B210xx
UPDATE BanSaoSach SET MaPN = 'PN000024' WHERE MaDS = 'B21022';
UPDATE BanSaoSach SET MaPN = 'PN000024' WHERE MaDS = 'B21029';

UPDATE BanSaoSach SET MaPN = 'PN000025' WHERE MaDS = 'B21032';
UPDATE BanSaoSach SET MaPN = 'PN000025' WHERE MaDS = 'B21038';

UPDATE BanSaoSach SET MaPN = 'PN000026' WHERE MaDS = 'B21041';
UPDATE BanSaoSach SET MaPN = 'PN000026' WHERE MaDS = 'B21045';

UPDATE BanSaoSach SET MaPN = 'PN000027' WHERE MaDS = 'B21076';
UPDATE BanSaoSach SET MaPN = 'PN000027' WHERE MaDS = 'B21089';

UPDATE BanSaoSach SET MaPN = 'PN000028' WHERE MaDS = 'B21099';
UPDATE BanSaoSach SET MaPN = 'PN000028' WHERE MaDS = 'B21103';

UPDATE BanSaoSach SET MaPN = 'PN000029' WHERE MaDS = 'B21104';
UPDATE BanSaoSach SET MaPN = 'PN000029' WHERE MaDS = 'B22002';

-- B220xx
UPDATE BanSaoSach SET MaPN = 'PN000030' WHERE MaDS = 'B22016';
UPDATE BanSaoSach SET MaPN = 'PN000030' WHERE MaDS = 'B22047';

UPDATE BanSaoSach SET MaPN = 'PN000031' WHERE MaDS = 'B22060';
UPDATE BanSaoSach SET MaPN = 'PN000031' WHERE MaDS = 'B22066';

UPDATE BanSaoSach SET MaPN = 'PN000032' WHERE MaDS = 'B22088';
UPDATE BanSaoSach SET MaPN = 'PN000032' WHERE MaDS = 'B23003';

-- B230xx
UPDATE BanSaoSach SET MaPN = 'PN000033' WHERE MaDS = 'B23007';
UPDATE BanSaoSach SET MaPN = 'PN000033' WHERE MaDS = 'B23014';

UPDATE BanSaoSach SET MaPN = 'PN000034' WHERE MaDS = 'B23024';
UPDATE BanSaoSach SET MaPN = 'PN000034' WHERE MaDS = 'B23046';

UPDATE BanSaoSach SET MaPN = 'PN000035' WHERE MaDS = 'B23057';
UPDATE BanSaoSach SET MaPN = 'PN000035' WHERE MaDS = 'B23058';

UPDATE BanSaoSach SET MaPN = 'PN000036' WHERE MaDS = 'B23062';
UPDATE BanSaoSach SET MaPN = 'PN000036' WHERE MaDS = 'B23065';

UPDATE BanSaoSach SET MaPN = 'PN000037' WHERE MaDS = 'B23067';
UPDATE BanSaoSach SET MaPN = 'PN000037' WHERE MaDS = 'B23091';

UPDATE BanSaoSach SET MaPN = 'PN000038' WHERE MaDS = 'B23093';
UPDATE BanSaoSach SET MaPN = 'PN000038' WHERE MaDS = 'B23100';

-- B240xx
UPDATE BanSaoSach SET MaPN = 'PN000039' WHERE MaDS = 'B24004';
UPDATE BanSaoSach SET MaPN = 'PN000039' WHERE MaDS = 'B24009';

UPDATE BanSaoSach SET MaPN = 'PN000040' WHERE MaDS = 'B24017';
UPDATE BanSaoSach SET MaPN = 'PN000040' WHERE MaDS = 'B24020';

UPDATE BanSaoSach SET MaPN = 'PN000041' WHERE MaDS = 'B24027';
UPDATE BanSaoSach SET MaPN = 'PN000041' WHERE MaDS = 'B24039';

UPDATE BanSaoSach SET MaPN = 'PN000042' WHERE MaDS = 'B24049';
UPDATE BanSaoSach SET MaPN = 'PN000042' WHERE MaDS = 'B24053';

UPDATE BanSaoSach SET MaPN = 'PN000043' WHERE MaDS = 'B24054';
UPDATE BanSaoSach SET MaPN = 'PN000043' WHERE MaDS = 'B24064';

UPDATE BanSaoSach SET MaPN = 'PN000044' WHERE MaDS = 'B24073';
UPDATE BanSaoSach SET MaPN = 'PN000044' WHERE MaDS = 'B24081';

UPDATE BanSaoSach SET MaPN = 'PN000045' WHERE MaDS = 'B24083';
UPDATE BanSaoSach SET MaPN = 'PN000045' WHERE MaDS = 'B24087';

UPDATE BanSaoSach SET MaPN = 'PN000046' WHERE MaDS = 'B24090';
UPDATE BanSaoSach SET MaPN = 'PN000046' WHERE MaDS = 'B25012';

-- B250xx
UPDATE BanSaoSach SET MaPN = 'PN000047' WHERE MaDS = 'B25023';
UPDATE BanSaoSach SET MaPN = 'PN000047' WHERE MaDS = 'B25025';

UPDATE BanSaoSach SET MaPN = 'PN000048' WHERE MaDS = 'B25030';
UPDATE BanSaoSach SET MaPN = 'PN000048' WHERE MaDS = 'B25031';

UPDATE BanSaoSach SET MaPN = 'PN000049' WHERE MaDS = 'B25033';
UPDATE BanSaoSach SET MaPN = 'PN000049' WHERE MaDS = 'B25034';

UPDATE BanSaoSach SET MaPN = 'PN000050' WHERE MaDS = 'B25048';
UPDATE BanSaoSach SET MaPN = 'PN000050' WHERE MaDS = 'B25075';

UPDATE BanSaoSach SET MaPN = 'PN000051' WHERE MaDS = 'B25078';
UPDATE BanSaoSach SET MaPN = 'PN000051' WHERE MaDS = 'B25080';

UPDATE BanSaoSach SET MaPN = 'PN000052' WHERE MaDS = 'B25094';
UPDATE BanSaoSach SET MaPN = 'PN000052' WHERE MaDS = 'B25096';

UPDATE BanSaoSach SET MaPN = 'PN000053' WHERE MaDS = 'B25097';
UPDATE BanSaoSach SET MaPN = 'PN000053' WHERE MaDS = 'B25101';

UPDATE BanSaoSach SET MaPN = 'PN000054' WHERE MaDS = 'B25102';
UPDATE BanSaoSach SET MaPN = 'PN000054' WHERE MaDS = 'B25108';
         


         select *
         from PhieuNhapKho


         select sum(TongSL)
         from PhieuNhapKho

         select *
         from PhieuNhapKho pk join ChiTietNhapKho ck on ck.MaPN = pk.MaPN
         where ck.MaPN = 'PN000001'

         drop view vw_bangtam

         EXEC vw_bangtam

         create view vw_bangtam
         as
         select MaPN, sum (SLNhap) as Slnhap1
         from ChiTietNhapKho
         group by MaPN
                          


select *
from vw_bangtam


select sum(TongSL)
from PhieuNhapKho

update PhieuNhapKho
set TongSL = Slnhap1
from PhieuNhapKho p join vw_bangtam v on v.MaPN = p.MaPN

select *
from PhieuNhapKho p join vw_bangtam v on v.MaPN = p.MaPN


select sum(SluongBS)
from DauSach


select sum(SLNhap)
from ChiTietNhapKho


select *
from ChiTietNhapKho


select *
from DSLoiViPham


select *
from ChiTietMuonTra

alter table phieuphat
add constraint FK_PP_MaPM foreign key (MaPM) references Chitietmuontra(MaPM)

ALTER TABLE Chitietmuontra
ADD CONSTRAINT PK_Chitietmuontra PRIMARY KEY (MaPM, MaBS);




ALTER TABLE PhieuPhat
ADD CONSTRAINT FK_PP_CTM
FOREIGN KEY (MaPM, MaBS)
REFERENCES Chitietmuontra(MaPM, MaBS);





INSERT INTO PhieuPhat (MaPP, MaPM, MaBS, MaTT, NgayTao, MaLoi) VALUES
('PP000001','PM25020101','BS000001','TT00027','2025-02-09','LVP01'),
('PP000002','PM25020101','BS000187','TT00034','2025-02-09','LVP01'),
('PP000003','PM25020101','BS000373','TT00040','2025-02-09','LVP01'),

('PP000004','PM25020201','BS000002','TT00025','2025-02-23','LVP02'),
('PP000005','PM25020201','BS000188','TT00029','2025-02-23','LVP02'),
('PP000006','PM25020201','BS000374','TT00039','2025-02-23','LVP02'),

('PP000007','PM25020301','BS000003','TT00033','2025-02-11','LVP01'),
('PP000008','PM25020301','BS000189','TT00028','2025-02-11','LVP01'),
('PP000009','PM25020301','BS000375','TT00042','2025-02-11','LVP01'),

('PP000010','PM25020302','BS000004','TT00021','2025-02-24','LVP03'),
('PP000011','PM25020302','BS000190','TT00044','2025-02-24','LVP03'),
('PP000012','PM25020302','BS000376','TT00050','2025-02-24','LVP03'),

('PP000013','PM25020501','BS000005','TT00032','2025-02-13','LVP01'),
('PP000014','PM25020501','BS000191','TT00031','2025-02-13','LVP01'),
('PP000015','PM25020501','BS000377','TT00048','2025-02-13','LVP01'),

('PP000016','PM25020701','BS000006','TT00043','2025-02-28','LVP01'),
('PP000017','PM25020701','BS000192','TT00022','2025-02-28','LVP01'),
('PP000018','PM25020701','BS000378','TT00046','2025-02-28','LVP01'),

('PP000019','PM25020801','BS000007','TT00037','2025-02-16','LVP01'),
('PP000020','PM25020801','BS000193','TT00026','2025-02-16','LVP01'),
('PP000021','PM25020801','BS000379','TT00041','2025-02-16','LVP01'),

('PP000022','PM25021001','BS000008','TT00024','2025-03-03','LVP03'),
('PP000023','PM25021001','BS000194','TT00038','2025-03-03','LVP03'),
('PP000024','PM25021001','BS000380','TT00049','2025-03-03','LVP03'),

('PP000025','PM25021201','BS000009','TT00033','2025-02-20','LVP01'),
('PP000026','PM25021201','BS000195','TT00045','2025-02-20','LVP01'),
('PP000027','PM25021201','BS000381','TT00020','2025-02-20','LVP01'),

('PP000028','PM25021202','BS000010','TT00047','2025-03-05','LVP02'),
('PP000029','PM25021202','BS000196','TT00036','2025-03-05','LVP02'),
('PP000030','PM25021202','BS000382','TT00023','2025-03-05','LVP02'),

('PP000031','PM25021401','BS000011','TT00025','2025-02-22','LVP01'),
('PP000032','PM25021401','BS000197','TT00044','2025-02-22','LVP01'),
('PP000033','PM25021401','BS000383','TT00040','2025-02-22','LVP01'),

('PP000034','PM25021601','BS000012','TT00030','2025-03-09','LVP01'),
('PP000035','PM25021601','BS000198','TT00024','2025-03-09','LVP01'),
('PP000036','PM25021601','BS000384','TT00035','2025-03-09','LVP01');


delete from PhieuPhat
INSERT INTO PhieuPhat (MaPP, MaPM, MaBS, MaTT, NgayTao, MaLoi, TrangThaiThanhToan) VALUES
('PP000001','PM25020101','BS000001','TT00027','2025-02-09','LVP01',0),
('PP000002','PM25020101','BS000187','TT00034','2025-02-09','LVP01',1),
('PP000003','PM25020101','BS000373','TT00040','2025-02-09','LVP01',0),

('PP000004','PM25020201','BS000002','TT00025','2025-02-23','LVP02',0),
('PP000005','PM25020201','BS000188','TT00029','2025-02-23','LVP02',0),
('PP000006','PM25020201','BS000374','TT00039','2025-02-23','LVP02',1),

('PP000007','PM25020301','BS000003','TT00033','2025-02-11','LVP01',0),
('PP000008','PM25020301','BS000189','TT00028','2025-02-11','LVP01',1),
('PP000009','PM25020301','BS000375','TT00042','2025-02-11','LVP01',0),

('PP000010','PM25020302','BS000004','TT00021','2025-02-24','LVP03',0),
('PP000011','PM25020302','BS000190','TT00044','2025-02-24','LVP03',1),
('PP000012','PM25020302','BS000376','TT00050','2025-02-24','LVP03',0),

('PP000013','PM25020501','BS000005','TT00032','2025-02-13','LVP01',0),
('PP000014','PM25020501','BS000191','TT00031','2025-02-13','LVP01',0),
('PP000015','PM25020501','BS000377','TT00048','2025-02-13','LVP01',1),

('PP000016','PM25020701','BS000006','TT00043','2025-02-28','LVP01',0),
('PP000017','PM25020701','BS000192','TT00022','2025-02-28','LVP01',1),
('PP000018','PM25020701','BS000378','TT00046','2025-02-28','LVP01',0),

('PP000019','PM25020801','BS000007','TT00037','2025-02-16','LVP01',0),
('PP000020','PM25020801','BS000193','TT00026','2025-02-16','LVP01',1),
('PP000021','PM25020801','BS000379','TT00041','2025-02-16','LVP01',0),

('PP000022','PM25021001','BS000008','TT00024','2025-03-03','LVP03',0),
('PP000023','PM25021001','BS000194','TT00038','2025-03-03','LVP03',0),
('PP000024','PM25021001','BS000380','TT00049','2025-03-03','LVP03',1),

('PP000025','PM25021201','BS000009','TT00033','2025-02-20','LVP01',0),
('PP000026','PM25021201','BS000195','TT00045','2025-02-20','LVP01',1),
('PP000027','PM25021201','BS000381','TT00020','2025-02-20','LVP01',0),

('PP000028','PM25021202','BS000010','TT00047','2025-03-05','LVP02',0),
('PP000029','PM25021202','BS000196','TT00036','2025-03-05','LVP02',1),
('PP000030','PM25021202','BS000382','TT00023','2025-03-05','LVP02',0),

('PP000031','PM25021401','BS000011','TT00025','2025-02-22','LVP01',0),
('PP000032','PM25021401','BS000197','TT00044','2025-02-22','LVP01',0),
('PP000033','PM25021401','BS000383','TT00040','2025-02-22','LVP01',1),

('PP000034','PM25021601','BS000012','TT00030','2025-03-09','LVP01',0),
('PP000035','PM25021601','BS000198','TT00024','2025-03-09','LVP01',1),
('PP000036','PM25021601','BS000384','TT00035','2025-03-09','LVP01',0),

('PP000037','PM25021801','BS000013','TT00041','2025-03-12','LVP03',0),
('PP000038','PM25021801','BS000199','TT00023','2025-03-12','LVP03',1),
('PP000039','PM25021801','BS000385','TT00049','2025-03-12','LVP03',0),

select *
from thuthu 



('PP000040','PM25022001','BS000014','TT00032','2025-03-28','LVP01',0);


select *
from PhieuPhat

INSERT INTO Phieuphat (MaPP, MaPM, MaBS, MaLoi, MaTT, NgayTao, TrangThaiThanhToan) VALUES
    ('PP000061', 'PM25040601', 'BS000061', 'LVP01', 'TT00030', '2025-04-27', 1),
    ('PP000062', 'PM25040701', 'BS000062', 'LVP39', 'TT00025', '2025-05-01', 1),
    ('PP000063', 'PM25040702', 'BS000063', 'LVP51', 'TT00021', '2025-04-29', 1),
    ('PP000064', 'PM25040901', 'BS000064', 'LVP28', 'TT00026', '2025-05-02', 1),
    ('PP000065', 'PM25041001', 'BS000065', 'LVP37', 'TT00050', '2025-04-28', 1),
    ('PP000066', 'PM25041101', 'BS000066', 'LVP25', 'TT00028', '2025-05-01', 1),
    ('PP000067', 'PM25041201', 'BS000067', 'LVP10', 'TT00043', '2025-04-30', 1),
    ('PP000068', 'PM25041301', 'BS000068', 'LVP09', 'TT00034', '2025-05-05', 1),
    ('PP000069', 'PM25041401', 'BS000069', 'LVP24', 'TT00027', '2025-05-05', 1),
    ('PP000070', 'PM25041402', 'BS000070', 'LVP27', 'TT00033', '2025-05-05', 1),
    ('PP000071', 'PM25041501', 'BS000071', 'LVP54', 'TT00037', '2025-05-06', 1),
    ('PP000072', 'PM25041601', 'BS000072', 'LVP29', 'TT00021', '2025-05-08', 1),
    ('PP000073', 'PM25041701', 'BS000073', 'LVP01', 'TT00037', '2025-05-01', 1),
    ('PP000074', 'PM25041801', 'BS000074', 'LVP51', 'TT00039', '2025-05-12', 1),
    ('PP000075', 'PM25041901', 'BS000075', 'LVP11', 'TT00025', '2025-05-10', 1),
    ('PP000076', 'PM25041902', 'BS000076', 'LVP23', 'TT00042', '2025-05-13', 1),
    ('PP000077', 'PM25042001', 'BS000077', 'LVP25', 'TT00030', '2025-05-05', 1),
    ('PP000078', 'PM25042101', 'BS000078', 'LVP51', 'TT00037', '2025-05-11', 1),
    ('PP000079', 'PM25042201', 'BS000079', 'LVP28', 'TT00043', '2025-05-09', 1),
    ('PP000080', 'PM25042301', 'BS000080', 'LVP39', 'TT00035', '2025-05-15', 1),
    ('PP000081', 'PM25042401', 'BS000081', 'LVP10', 'TT00026', '2025-05-09', 0),
    ('PP000082', 'PM25042501', 'BS000082', 'LVP04', 'TT00028', '2025-05-20', 0),
    ('PP000083', 'PM25042502', 'BS000083', 'LVP16', 'TT00043', '2025-05-19', 0),
    ('PP000084', 'PM25042601', 'BS000084', 'LVP10', 'TT00037', '2025-05-22', 0),
    ('PP000085', 'PM25042801', 'BS000085', 'LVP29', 'TT00041', '2025-05-18', 0),
    ('PP000086', 'PM25042901', 'BS000086', 'LVP07', 'TT00036', '2025-05-24', 0),
    ('PP000087', 'PM25043001', 'BS000087', 'LVP07', 'TT00044', '2025-05-30', 0),
    ('PP000088', 'PM25050101', 'BS000088', 'LVP29', 'TT00050', '2025-05-31', 0),
    ('PP000089', 'PM25050102', 'BS000089', 'LVP19', 'TT00049', '2025-05-27', 0),
    ('PP000090', 'PM25050201', 'BS000090', 'LVP03', 'TT00031', '2025-05-28', 0),
    ('PP000091', 'PM25050401', 'BS000091', 'LVP07', 'TT00021', '2025-05-30', 0),
    ('PP000092', 'PM25050501', 'BS000092', 'LVP38', 'TT00033', '2025-06-03', 0),
    ('PP000093', 'PM25050601', 'BS000093', 'LVP09', 'TT00048', '2025-05-30', 0),
    ('PP000094', 'PM25050701', 'BS000094', 'LVP26', 'TT00049', '2025-06-05', 0),
    ('PP000095', 'PM25050702', 'BS000095', 'LVP05', 'TT00034', '2025-06-03', 0),
    ('PP000096', 'PM25050901', 'BS000096', 'LVP38', 'TT00038', '2025-06-02', 0),
    ('PP000097', 'PM25051001', 'BS000097', 'LVP30', 'TT00046', '2025-06-01', 0),
    ('PP000098', 'PM25051101', 'BS000098', 'LVP51', 'TT00028', '2025-06-08', 0),
    ('PP000099', 'PM25051201', 'BS000099', 'LVP24', 'TT00030', '2025-06-05', 0),
    ('PP000100', 'PM25051301', 'BS000100', 'LVP01', 'TT00020', '2025-06-10', 0),
    ('PP000101', 'PM25051302', 'BS000101', 'LVP28', 'TT00033', '2025-06-07', 0),
    ('PP000102', 'PM25051501', 'BS000102', 'LVP41', 'TT00031', '2025-06-08', 0),
    ('PP000103', 'PM25051601', 'BS000103', 'LVP07', 'TT00040', '2025-06-06', 0),
    ('PP000104', 'PM25051701', 'BS000104', 'LVP54', 'TT00030', '2025-06-08', 0),
    ('PP000105', 'PM25051801', 'BS000105', 'LVP12', 'TT00029', '2025-06-17', 0),
    ('PP000106', 'PM25051901', 'BS000106', 'LVP48', 'TT00036', '2025-06-09', 1),
    ('PP000107', 'PM25051902', 'BS000107', 'LVP01', 'TT00034', '2025-06-11', 0),
    ('PP000108', 'PM25052101', 'BS000108', 'LVP52', 'TT00027', '2025-06-20', 1),
    ('PP000109', 'PM25052201', 'BS000109', 'LVP02', 'TT00021', '2025-06-12', 1),
    ('PP000110', 'PM25052301', 'BS000110', 'LVP05', 'TT00029', '2025-06-21', 0),
    ('PP000111', 'PM25052401', 'BS000111', 'LVP03', 'TT00046', '2025-06-22', 1),
    ('PP000112', 'PM25052501', 'BS000112', 'LVP25', 'TT00043', '2025-06-23', 0),
    ('PP000113', 'PM25052502', 'BS000113', 'LVP07', 'TT00022', '2025-06-19', 0),
    ('PP000114', 'PM25052701', 'BS000114', 'LVP40', 'TT00024', '2025-06-25', 1),
    ('PP000115', 'PM25052801', 'BS000115', 'LVP06', 'TT00033', '2025-06-23', 0),
    ('PP000116', 'PM25052901', 'BS000116', 'LVP53', 'TT00037', '2025-06-19', 1),
    ('PP000117', 'PM25053001', 'BS000117', 'LVP07', 'TT00050', '2025-06-18', 0),
    ('PP000118', 'PM25053101', 'BS000118', 'LVP07', 'TT00043', '2025-06-25', 0),
    ('PP000119', 'PM25053102', 'BS000119', 'LVP19', 'TT00039', '2025-06-20', 1),
    ('PP000120', 'PM25060101', 'BS000120', 'LVP14', 'TT00041', '2025-06-28', 1),
    ('PP000121', 'PM25060301', 'BS000121', 'LVP33', 'TT00035', '2025-06-24', 1),
    ('PP000122', 'PM25060501', 'BS000122', 'LVP55', 'TT00021', '2025-06-23', 0),
    ('PP000123', 'PM25060701', 'BS000123', 'LVP54', 'TT00028', '2025-06-24', 0),
    ('PP000124', 'PM25060901', 'BS000124', 'LVP50', 'TT00024', '2025-07-06', 1),
    ('PP000125', 'PM25061101', 'BS000125', 'LVP11', 'TT00043', '2025-07-05', 0),
    ('PP000126', 'PM25061301', 'BS000126', 'LVP28', 'TT00037', '2025-06-30', 0),
    ('PP000127', 'PM25061501', 'BS000127', 'LVP45', 'TT00048', '2025-07-04', 0),
    ('PP000128', 'PM25061701', 'BS000128', 'LVP54', 'TT00031', '2025-07-13', 0),
    ('PP000129', 'PM25061702', 'BS000129', 'LVP28', 'TT00024', '2025-07-04', 0),
    ('PP000130', 'PM25062001', 'BS000130', 'LVP51', 'TT00047', '2025-07-07', 1);


SELECT 
    dg.MaDG,
    dg.HoTen,
    dg.NgaySinh,
    dg.GioiTinh,
    dg.DiaChi,
    dg.SDT,
    dg.Email,
    dg.MaLoaiDG,

    sv.Lop,
    sv.NienKhoa,
    sv.MaKhoa AS MaKhoa_SV,

    gv.HocHam,
    gv.ViTri,
    gv.MaKhoa AS MaKhoa_GV,
    gv.NamLV
FROM DocGia dg
LEFT JOIN SinhVien sv ON dg.MaDG = sv.MaDG
LEFT JOIN GiangVien gv ON dg.MaDG = gv.MaDG;


SELECT 
    dg.MaDG,
    dg.HoTen,
    dg.NgaySinh,
    dg.GioiTinh,
    dg.SDT,
    dg.Email,
    dg.MaLoaiDG,

    CASE 
        WHEN sv.MaDG IS NOT NULL 
             THEN N'Sinh viên'
        WHEN gv.MaDG IS NOT NULL 
             THEN N'Giảng viên'
        ELSE N'Khác'
    END AS LoaiDocGia,

    CASE 
        WHEN sv.MaDG IS NOT NULL THEN 
            N'Lớp: ' + sv.Lop + 
            N', Niên khóa: ' + sv.NienKhoa +
            N', Khoa: ' + sv.MaKhoa
        WHEN gv.MaDG IS NOT NULL THEN 
            N'Học hàm: ' + gv.HocHam +
            N', Vị trí: ' + gv.ViTri +
            N', Khoa: ' + gv.MaKhoa
        ELSE N''
    END AS ThongTinBoSung

FROM DocGia dg
LEFT JOIN SinhVien sv ON dg.MaDG = sv.MaDG
LEFT JOIN GiangVien gv ON dg.MaDG = gv.MaDG;




exec sp_getdocgia

SELECT
    dg.MaDG,
    ld.TenLoaiDG,
    dg.HoTen,
    dg.GioiTinh,
    dg.DiaChi,
    dg.SDT,
    dg.Email,
    dg.HSD,
    dg.TrangThaiHoatDong,
    -- Thuộc tính Sinh Viên
    sv.Lop,
    sv.NienKhoa,
    k_sv.TenKhoa AS TenKhoa_SV, -- Tên Khoa (chỉ dành cho Sinh viên)
    -- Thuộc tính Giảng Viên
    gv.HocHam,
    gv.ViTri,
    gv.NamLV,
    k_gv.TenKhoa AS TenKhoa_GV, -- Tên Khoa (chỉ dành cho Giảng viên)
    -- Cột chung (dùng cho hiển thị trên DataGridView)
    ISNULL(k_sv.TenKhoa, k_gv.TenKhoa) AS TenKhoa_Chung,
    -- Mã loại (dùng cho binding ComboBox và logic UI)
    dg.MaLoaiDG 
FROM
    dbo.DocGia dg
INNER JOIN 
    dbo.LoaiDG ld ON dg.MaLoaiDG = ld.MaLoaiDG
LEFT JOIN 
    dbo.SinhVien sv ON dg.MaDG = sv.MaDG
LEFT JOIN 
    dbo.GiangVien gv ON dg.MaDG = gv.MaDG
-- Join Khoa cho Sinh viên
LEFT JOIN 
    dbo.Khoa k_sv ON sv.MaKhoa = k_sv.MaKhoa 
-- Join Khoa cho Giảng viên
LEFT JOIN 
    dbo.Khoa k_gv ON gv.MaKhoa = k_gv.MaKhoa 
ORDER BY
    dg.MaDG

    update DocGia
    set DiaChi = N'Ngũ Hành Sơn, Đã Nẵng'
    where madg = 'ST000101'

    select *
    from DocGia

    exec sp_getdocgia

    create proc sp_getds
    as 
    begin
    select *
    from dausach ds join TacGia t on ds.MaTG = t.MaTG
                    join ChuyenNganh cn on ds.MaCN = cn.MaCN
                    join NXB n on ds.MaNXB = n.MaNXB
                    join NgonNgu nn on ds.MaNN = nn.mann
    end

    exec sp_GetAllDauSach

   exec sp_GetAllDauSach

alter PROCEDURE sp_GetAllDauSach
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DS.MaDS,
        DS.TenDS,
        TG.TenTG,          -- Lấy Tên Tác giả từ MaTG
        NXB.TenNXB,        -- Lấy Tên NXB từ MaNXB
        NN.TenNN,          -- Lấy Tên Ngôn ngữ từ MaNN
        CN.TenCN,          -- Lấy Tên Chuyên ngành từ MaCN
        DS.SoTrang,
        DS.KichThuoc,
        DS.ISBN,
        DS.TomTat,
        DS.SLuongBS       -- Số lượng bản sao (cột này nằm trong DauSach)
        
    FROM 
        DauSach DS
    LEFT JOIN 
        TacGia TG ON DS.MaTG = TG.MaTG
    LEFT JOIN 
        NXB ON DS.MaNXB = NXB.MaNXB
    LEFT JOIN 
        NgonNgu NN ON DS.MaNN = NN.MaNN
    LEFT JOIN 
        ChuyenNganh CN ON DS.MaCN = CN.MaCN
    ORDER BY DS.MaDS;
END
GO


select *
from DauSach

alter table dausach
drop column giabia

alter table dausach
alter column tomtat nvarchar(200) null

alter PROCEDURE sp_GetBanSaoByMaDS
    @MaDS CHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        BS.MaBS,
        BS.Barcode,
        BS.TinhTrang,
        BS.MaKe,
        KS.TenKe,          -- Lấy Tên Kệ từ MaKe                                   -- Vị trí Dãy trên Kệ
        BS.MaPN,
        p.NgayNhap                    -- Mã Phiếu Nhập (để biết bản sao này từ đâu ra)
    FROM 
        BanSaoSach BS
    JOIN 
        DauSach DS ON BS.MaDS = DS.MaDS  -- (Có thể dùng WHERE trực tiếp nếu MaDS đã có sẵn)
    LEFT JOIN 
        KeSach KS ON BS.MaKe = KS.MaKe
    left join PhieuNhapKho p on bs.MaPN = p.MaPN
    WHERE 
        BS.MaDS = @MaDS
    ORDER BY BS.MaBS;
END
GO


exec sp_GetBanSaoByMaDS @MaDS = 'B18005'



-- =============================================
-- Mô tả: Cập nhật thông tin chi tiết của một Đầu sách
-- =============================================
CREATE PROCEDURE sp_UpdateDauSach
    @MaDS CHAR(6),
    @TenDS NVARCHAR(100),
    @SoTrang INT,
    @SLuongBS INT,         -- Giữ nguyên tên cột trong bảng DauSach
    @TomTat NVARCHAR(200),
    @KichThuoc NVARCHAR(20),
    @ISBN VARCHAR(13),
    @MaTG CHAR(8),         -- Khóa ngoại Tác giả
    @MaNXB CHAR(8),        -- Khóa ngoại NXB
    @MaNN CHAR(6),         -- Khóa ngoại Ngôn ngữ
    @MaCN CHAR(6)          -- Khóa ngoại Chuyên ngành
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra Đầu sách có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM DauSach WHERE MaDS = @MaDS)
    BEGIN
        RAISERROR(N'Lỗi: Không tìm thấy Mã Đầu sách cần cập nhật.', 16, 1)
        RETURN
    END

    BEGIN TRY
        UPDATE DauSach
        SET 
            TenDS = @TenDS,
            SoTrang = @SoTrang,
            -- KHÔNG cập nhật SLuongBS trực tiếp ở đây, vì nó nên được quản lý qua nhập/xuất kho.
            -- Tuy nhiên, nếu bạn muốn cho phép sửa thủ công số lượng tồn (KHÔNG NÊN TRONG THỰC TẾ), bạn có thể mở dòng dưới.
            -- SLuongBS = @SLuongBS, 
            TomTat = @TomTat,
            KichThuoc = @KichThuoc,
            ISBN = @ISBN,
            MaTG = @MaTG,
            MaNXB = @MaNXB,
            MaNN = @MaNN,
            MaCN = @MaCN
        WHERE MaDS = @MaDS;
    END TRY
    BEGIN CATCH
        -- Ném lại lỗi (ví dụ: lỗi khóa ngoại không hợp lệ)
        THROW;
    END CATCH
END
GO



-- =============================================
-- Mô tả: Xóa Đầu sách và tất cả Bản sao, sau khi kiểm tra ràng buộc
-- =============================================
CREATE PROCEDURE sp_DeleteDauSach
    @MaDS CHAR(6)
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. KIỂM TRA RÀNG BUỘC PHỨC TẠP
    -- Kiểm tra nếu có Bản sao của Đầu sách này đang được mượn/chưa trả trong ChiTietMuonTra
    IF EXISTS (
        SELECT 1 
        FROM BanSaoSach BSS
        JOIN ChiTietMuonTra CTMT ON BSS.MaBS = CTMT.MaBS
        WHERE BSS.MaDS = @MaDS 
    )
    BEGIN
        RAISERROR(N'Không thể xóa. Sách này có Bản sao đang trong giao dịch mượn/trả.', 16, 1)
        RETURN
    END
    
    -- 2. THỰC THI XÓA (Sử dụng Transaction để đảm bảo tính toàn vẹn)
    BEGIN TRANSACTION;

    BEGIN TRY
        -- Xóa các Bản sao liên quan trước (do ràng buộc khóa ngoại)
        DELETE FROM BanSaoSach WHERE MaDS = @MaDS;
        
        -- Xóa Đầu sách
        DELETE FROM DauSach WHERE MaDS = @MaDS;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        -- Ném lại lỗi hệ thống
        THROW;
    END CATCH
END
GO



Select *
from thuthu



exec sp_GetAllDauSach


