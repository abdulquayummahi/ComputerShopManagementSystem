-- Step 2 (optional): adds sample data.
-- Products are real models. Prices are rounded and for demonstration (see docs/PRODUCTS.md). People, suppliers, emails and phone numbers are invented
-- (example.com emails and 555-01xx phone numbers are reserved for examples).
-- Demo logins:  admin / Admin@123     E-01 to E-06 / Employee@123
-- Change these passwords if you use the app for real.
USE [QuantumBitsComputerShopManagementSystem];
GO
SET NOCOUNT ON;
IF EXISTS (SELECT 1 FROM dbo.UserInformation)
BEGIN
    PRINT 'The database already has users, so no sample data was added.';
    RETURN;
END

INSERT INTO dbo.UserInformation VALUES
('admin', 'Shop Manager', 'admin', '100000.6cmNBZ3/dB+KVRoU6oxhkA==.f6TMx98scpil89xkIDCluCqF/MlaqjOnSgFJNTLSPtE=', 'Default.png'),
('E-01', 'Arif Hasan', 'employee', '100000.dO7EGrbK7cFbGJhMWJtwTg==.FHiglY2GS5daDY2B8bBsHR9UPzbM69eMUX4SFxB89xk=', 'E-01.png'),
('E-02', 'Nadia Rahman', 'employee', '100000.IJg8t46r0Rmip8UxSgz83A==.pRU82hrJ9Yv2IYnvftc3ef7O8Ki47AW7ypF5q1Iic+8=', 'E-02.png'),
('E-03', 'Tanvir Ahmed', 'employee', '100000.4RPOxbAZ120izJA/0L2pxg==.XlP7lkb0uQdvKpFkD3mSCctOpvmOCZD9QvrxKzaYoSI=', 'E-03.png'),
('E-04', 'Sadia Islam', 'employee', '100000.2n/hz4QtgC0HeOQiw+Calw==.Im9lQys1YccbMpjL7jh2aa1jxo/HVt0GcMNSI/UYR1w=', 'E-04.png'),
('E-05', 'Rafi Chowdhury', 'employee', '100000.cIhiKhYIfx1Tu8DO9cthLw==.oDCLzNShgon7PYRd4CswXwvlE/sOIGyz4WRypSSC+9U=', 'E-05.png'),
('E-06', 'Maya Karim', 'employee', '100000.s9t4fI96+mQQet6XBAs8xw==.kDsngzc0jPd9KbT6KViwxj4FtOkcXao7oQ/ORBKQPIA=', 'E-06.png');

INSERT INTO dbo.EmployeeDetails VALUES
('E-01', 'Arif Hasan', 'arif.hasan@example.com', '12025550101', 'Male', '2023-03-12', '24 Lake View Road, Uttara', 'E-01.png'),
('E-02', 'Nadia Rahman', 'nadia.rahman@example.com', '12025550102', 'Female', '2023-08-01', '7 Garden Street, Dhanmondi', 'E-02.png'),
('E-03', 'Tanvir Ahmed', 'tanvir.ahmed@example.com', '12025550103', 'Male', '2024-01-15', '15 Station Road, Mirpur', 'E-03.png'),
('E-04', 'Sadia Islam', 'sadia.islam@example.com', '12025550104', 'Female', '2024-06-10', '32 Park Avenue, Banani', 'E-04.png'),
('E-05', 'Rafi Chowdhury', 'rafi.chowdhury@example.com', '12025550105', 'Male', '2025-02-03', '9 Hill Road, Mohammadpur', 'E-05.png'),
('E-06', 'Maya Karim', 'maya.karim@example.com', '12025550106', 'Female', '2025-09-21', '18 River Side, Gulshan', 'E-06.png');

INSERT INTO dbo.SupplierInformation VALUES
('S-01', 'Northwind Tech Distribution', 'sales.northwind@example.com', '12025550121', '12 Trade Center, Motijheel'),
('S-02', 'BluePeak Components', 'orders.bluepeak@example.com', '12025550122', '45 Computer Market, Agargaon'),
('S-03', 'Silverline IT Wholesale', 'hello.silverline@example.com', '12025550123', '8 Commerce Road, Tejgaon'),
('S-04', 'Pixel Harbor Supplies', 'help.pixelharbor@example.com', '12025550124', '27 Market Street, Chattogram'),
('S-05', 'CoreBridge Electronics', 'contact.corebridge@example.com', '12025550125', '3 Digital Plaza, Sylhet');

INSERT INTO dbo.ProductInformation VALUES
('P-01', 'AMD Ryzen 9 9950X Processor', 'AMD', 'Northwind Tech Distribution', 'Processor (CPU)', 560, 649, 10, 5, 'P-01.jpg'),
('P-02', 'Gigabyte GeForce RTX 4070 AERO OC 12G', 'Gigabyte', 'BluePeak Components', 'Graphics Card (GPU)', 520, 599, 8, 5, 'P-02.jpg'),
('P-03', 'Corsair Vengeance 32GB DDR5-6000 CL36', 'Corsair', 'BluePeak Components', 'Memory (RAM)', 88, 110, 35, 5, 'P-03.jpg'),
('P-04', 'Logitech MX Keys Wireless Keyboard', 'Logitech', 'Pixel Harbor Supplies', 'Keyboard', 85, 110, 25, 0, 'P-04.jpg'),
('P-05', 'Bose QuietComfort 35 II Headphones', 'Bose', 'Pixel Harbor Supplies', 'Headphones', 285, 349, 12, 5, 'P-05.jpg'),
('P-06', 'Samsung 990 PRO 4TB NVMe SSD', 'Samsung', 'Silverline IT Wholesale', 'Storage Drive (HDD/SSD)', 290, 345, 20, 5, 'P-06.jpg'),
('P-07', 'MSI X470 GAMING PLUS MAX', 'MSI', 'Northwind Tech Distribution', 'Motherboard', 105, 130, 12, 5, 'P-07.jpg'),
('P-08', 'Logitech MX Master 3S Mouse', 'Logitech', 'Pixel Harbor Supplies', 'Mouse', 78, 100, 40, 5, 'P-08.jpg'),
('P-09', 'WD Elements SE 1TB Portable Drive', 'Western Digital', 'Silverline IT Wholesale', 'External Storage (HDD/SSD)', 48, 60, 30, 5, 'P-09.jpg'),
('P-10', 'Noctua NH-D15 with Black Fans', 'Noctua', 'BluePeak Components', 'Cooling System (Air/Liquid)', 90, 115, 15, 5, 'P-10.jpg'),
('P-11', 'Apple MacBook Air 13-inch M2 (2022)', 'Apple', 'CoreBridge Electronics', 'Laptop', 1040, 1199, 6, 5, 'P-11.jpg'),
('P-12', 'Logitech C920 HD Pro Webcam', 'Logitech', 'CoreBridge Electronics', 'Webcam', 60, 80, 18, 5, 'P-12.jpg');

INSERT INTO dbo.Sales VALUES
(1, 'P-01', 'AMD Ryzen 9 9950X Processor', 'AMD', 'Northwind Tech Distribution', 'Processor (CPU)', 649, 1, 5, 681, 560, 89, 6.66, 'Cash', '2026-11-03', 'Arif Hasan'),
(1, 'P-07', 'MSI X470 GAMING PLUS MAX', 'MSI', 'Northwind Tech Distribution', 'Motherboard', 130, 1, 5, 136, 105, 25, 6.66, 'Cash', '2026-11-03', 'Arif Hasan'),
(1, 'P-03', 'Corsair Vengeance 32GB DDR5-6000 CL36', 'Corsair', 'BluePeak Components', 'Memory (RAM)', 110, 2, 5, 231, 88, 44, 6.68, 'Cash', '2026-11-03', 'Arif Hasan'),
(2, 'P-11', 'Apple MacBook Air 13-inch M2 (2022)', 'Apple', 'CoreBridge Electronics', 'Laptop', 1199, 1, 5, 1258, 1040, 159, 0.0, 'Card', '2026-11-07', 'Nadia Rahman'),
(2, 'P-08', 'Logitech MX Master 3S Mouse', 'Logitech', 'Pixel Harbor Supplies', 'Mouse', 100, 1, 5, 105, 78, 22, 0.0, 'Card', '2026-11-07', 'Nadia Rahman'),
(3, 'P-09', 'WD Elements SE 1TB Portable Drive', 'Western Digital', 'Silverline IT Wholesale', 'External Storage (HDD/SSD)', 60, 2, 5, 126, 48, 24, 10.0, 'MFS', '2026-11-12', 'Tanvir Ahmed'),
(4, 'P-02', 'Gigabyte GeForce RTX 4070 AERO OC 12G', 'Gigabyte', 'BluePeak Components', 'Graphics Card (GPU)', 599, 1, 5, 628, 520, 79, 15.0, 'Card', '2026-11-18', 'Sadia Islam'),
(4, 'P-10', 'Noctua NH-D15 with Black Fans', 'Noctua', 'BluePeak Components', 'Cooling System (Air/Liquid)', 115, 1, 5, 120, 90, 25, 15.0, 'Card', '2026-11-18', 'Sadia Islam'),
(5, 'P-06', 'Samsung 990 PRO 4TB NVMe SSD', 'Samsung', 'Silverline IT Wholesale', 'Storage Drive (HDD/SSD)', 345, 3, 5, 1086, 290, 165, 0.0, 'Cash', '2026-11-24', 'Arif Hasan'),
(5, 'P-04', 'Logitech MX Keys Wireless Keyboard', 'Logitech', 'Pixel Harbor Supplies', 'Keyboard', 110, 1, 0, 110, 85, 25, 0.0, 'Cash', '2026-11-24', 'Arif Hasan'),
(6, 'P-05', 'Bose QuietComfort 35 II Headphones', 'Bose', 'Pixel Harbor Supplies', 'Headphones', 349, 1, 5, 366, 285, 64, 2.5, 'MFS', '2026-11-29', 'Rafi Chowdhury'),
(6, 'P-12', 'Logitech C920 HD Pro Webcam', 'Logitech', 'CoreBridge Electronics', 'Webcam', 80, 1, 5, 84, 60, 20, 2.5, 'MFS', '2026-11-29', 'Rafi Chowdhury');
GO
