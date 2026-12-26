CREATE DATABASE IF NOT EXISTS `QuanLySanPham` CHARACTER SET utf8mb4;
USE `QuanLySanPham`;

CREATE TABLE IF NOT EXISTS `__EFMigrationsHistory` (
    `MigrationId` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `ProductVersion` varchar(32) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK___EFMigrationsHistory` PRIMARY KEY (`MigrationId`)
) CHARACTER SET=utf8mb4;

START TRANSACTION;

ALTER DATABASE CHARACTER SET utf8mb4;

CREATE TABLE `LoaiHangs` (
    `MaLoai` int NOT NULL AUTO_INCREMENT,
    `TenLoai` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `MoTa` varchar(255) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_LoaiHangs` PRIMARY KEY (`MaLoai`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `TaiKhoans` (
    `TenDN` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `MatKhau` varchar(100) CHARACTER SET utf8mb4 NOT NULL,
    `HoTen` varchar(100) CHARACTER SET utf8mb4 NULL,
    `QuyenHan` varchar(20) CHARACTER SET utf8mb4 NOT NULL,
    CONSTRAINT `PK_TaiKhoans` PRIMARY KEY (`TenDN`)
) CHARACTER SET=utf8mb4;

CREATE TABLE `SanPhams` (
    `MaSP` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `TenSP` varchar(150) CHARACTER SET utf8mb4 NOT NULL,
    `DonGia` decimal(18,2) NOT NULL,
    `SoLuong` int NOT NULL,
    `DonVi` varchar(20) CHARACTER SET utf8mb4 NULL,
    `MaLoai` int NOT NULL,
    CONSTRAINT `PK_SanPhams` PRIMARY KEY (`MaSP`),
    CONSTRAINT `FK_SanPhams_LoaiHangs_MaLoai` FOREIGN KEY (`MaLoai`) REFERENCES `LoaiHangs` (`MaLoai`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `PhieuNhaps` (
    `MaPN` int NOT NULL AUTO_INCREMENT,
    `NgayNhap` datetime(6) NOT NULL,
    `TenDN` varchar(50) CHARACTER SET utf8mb4 NOT NULL,
    `GhiChu` varchar(255) CHARACTER SET utf8mb4 NULL,
    CONSTRAINT `PK_PhieuNhaps` PRIMARY KEY (`MaPN`),
    CONSTRAINT `FK_PhieuNhaps_TaiKhoans_TenDN` FOREIGN KEY (`TenDN`) REFERENCES `TaiKhoans` (`TenDN`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

CREATE TABLE `ChiTietPhieuNhaps` (
    `MaPN` int NOT NULL,
    `MaSP` varchar(10) CHARACTER SET utf8mb4 NOT NULL,
    `SoLuong` int NOT NULL,
    `DonGiaNhap` decimal(18,2) NOT NULL,
    CONSTRAINT `PK_ChiTietPhieuNhaps` PRIMARY KEY (`MaPN`, `MaSP`),
    CONSTRAINT `FK_ChiTietPhieuNhaps_PhieuNhaps_MaPN` FOREIGN KEY (`MaPN`) REFERENCES `PhieuNhaps` (`MaPN`) ON DELETE CASCADE,
    CONSTRAINT `FK_ChiTietPhieuNhaps_SanPhams_MaSP` FOREIGN KEY (`MaSP`) REFERENCES `SanPhams` (`MaSP`) ON DELETE RESTRICT
) CHARACTER SET=utf8mb4;

INSERT INTO `LoaiHangs` (`MaLoai`, `MoTa`, `TenLoai`)
VALUES (1, 'Nước ngọt, nước suối, sữa', 'Đồ uống'),
(2, 'Bánh, kẹo, snack', 'Bánh kẹo'),
(3, 'Nước mắm, dầu ăn, đường', 'Gia vị');

INSERT INTO `TaiKhoans` (`TenDN`, `HoTen`, `MatKhau`, `QuyenHan`)
VALUES ('admin', 'Quản trị viên', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'Admin'),
('nhanvien', 'Nhân viên kho', '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', 'NhanVien');

INSERT INTO `SanPhams` (`MaSP`, `DonGia`, `DonVi`, `MaLoai`, `SoLuong`, `TenSP`)
VALUES ('SP001', 10000.0, 'Chai', 1, 120, 'Coca Cola lon 330ml'),
('SP002', 5000.0, 'Chai', 1, 8, 'Nước suối Aquafina 500ml'),
('SP003', 32000.0, 'Hộp', 1, 40, 'Sữa tươi Vinamilk 1L'),
('SP004', 55000.0, 'Hộp', 2, 25, 'Bánh Chocopie hộp 12'),
('SP005', 6000.0, 'Gói', 2, 5, 'Snack Oishi 40g'),
('SP006', 38000.0, 'Chai', 3, 30, 'Nước mắm Nam Ngư 500ml'),
('SP007', 52000.0, 'Chai', 3, 3, 'Dầu ăn Neptune 1L');

CREATE INDEX `IX_ChiTietPhieuNhaps_MaSP` ON `ChiTietPhieuNhaps` (`MaSP`);

CREATE INDEX `IX_PhieuNhaps_TenDN` ON `PhieuNhaps` (`TenDN`);

CREATE INDEX `IX_SanPhams_MaLoai` ON `SanPhams` (`MaLoai`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261209122205_KhoiTao', '8.0.11');

COMMIT;

