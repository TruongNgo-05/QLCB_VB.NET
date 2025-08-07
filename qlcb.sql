CREATE DATABASE QLCHUYENBAY;
GO

USE QLCHUYENBAY;
GO

CREATE TABLE SANBAY (
    IDSB INT PRIMARY KEY IDENTITY(1,1),
    MASB NVARCHAR(10) UNIQUE NOT NULL,  
    TENSB NVARCHAR(100) NOT NULL,        
    THANHPHO NVARCHAR(100) NOT NULL,           
    QUOCGIA NVARCHAR(100) NOT NULL           
);
CREATE TABLE CHUYENBAY (
    IDCB INT PRIMARY KEY IDENTITY(1,1),
    MACB NVARCHAR(20) UNIQUE NOT NULL,  -- Mã chuyến bay
    MASBXP INT NOT NULL,            -- Mã sân bay xuất phát
    MASBD INT NOT NULL,              -- Mã sân bay đến
    TGXP DATETIME NOT NULL,            -- Thời gian xuất phát
    TGD DATETIME NOT NULL,              -- Thời gian đến
    TRANGTHAI NVARCHAR(50),                        -- Trạng thái chuyến bay
    FOREIGN KEY (MASBXP) REFERENCES SANBAY(IDSB),
    FOREIGN KEY (MASBD) REFERENCES SANBAY(IDSB)
);
CREATE TABLE HANHKHACH (
    IDHK INT PRIMARY KEY IDENTITY(1,1),
    TENHK NVARCHAR(100) NOT NULL,           -- Tên hành khách
    HOCHIEU NVARCHAR(50) NOT NULL,      -- Số hộ chiếu
    NS DATE NOT NULL,                 -- Ngày sinh
    QUOCTICH NVARCHAR(50) NOT NULL          -- Quốc tịch
);
CREATE TABLE VE (
    IDVE INT PRIMARY KEY IDENTITY(1,1),
    MAVE NVARCHAR(20) UNIQUE NOT NULL,  -- Mã số vé
    MACB INT NOT NULL,                      -- Mã chuyến bay
    MAHK INT NOT NULL,                   -- Mã hành khách
    SOGHE NVARCHAR(10),                    -- Số ghế
    NGAYDAT DATETIME NOT NULL,              -- Ngày đặt vé
    GIAVE DECIMAL(10, 2) NOT NULL,              -- Giá vé
    HANGVE NVARCHAR(50),                         -- Hạng vé 
    FOREIGN KEY (MACB) REFERENCES CHUYENBAY(IDCB),
    FOREIGN KEY (MAHK) REFERENCES HANHKHACH(IDHK)
);
INSERT INTO SANBAY(MASB,TENSB,THANHPHO,QUOCGIA)
VALUES ('SGN', 'Tân Sơn Nhất', 'Ho Chi Minh City', 'Vietnam'),
       ('HAN', 'Nội Bài', 'Hanoi', 'Vietnam'),
       ('LAX', 'Los Angeles International', 'Los Angeles', 'USA'),
       ('JFK', 'John F. Kennedy International', 'New York', 'USA');
INSERT INTO CHUYENBAY(MACB,MASBXP,MASBD,TGXP,TGD,TRANGTHAI)
VALUES ('VN123', 1, 2, '2024-09-10 08:00', '2024-09-10 10:00', 'On Time'),
       ('VN456', 2, 1, '2024-09-11 14:00', '2024-09-11 16:00', 'On Time');
INSERT INTO HANHKHACH(TENHK,HOCHIEU,NS,QUOCTICH)
VALUES ('NGO QUANG TRUONG', 'A123456789', '1990-01-01', 'Vietnam'),
       ('LE BA CHIEN', 'B987654321', '1985-06-15', 'USA');
INSERT INTO VE (MAVE,MACB,MAHK,SOGHE,NGAYDAT,GIAVE,HANGVE)
VALUES ('TKT001', 1, 1, '12A', GETDATE(), 150.00, 'Economy'),
       ('TKT002', 1, 2, '15C', GETDATE(), 200.00, 'Business');
