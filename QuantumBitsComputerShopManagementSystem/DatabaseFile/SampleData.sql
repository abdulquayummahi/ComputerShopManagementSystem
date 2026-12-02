-- Step 2 (optional): adds made-up sample data. Every person, phone number and email here is fake.
-- Demo logins:  admin / Admin@123     E-01 / Employee@123     E-02 / Employee@123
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
('admin', 'Demo Admin',    'admin',    '100000.015ctHVQ0SCUSM3FaaprcA==.AwrGJ/wsIUElqb53HEt/uzwKNtZnrSSgANDUyK1kJMg=', 'Default.png'),
('E-01',  'Demo Employee', 'employee', '100000.AlD8v8t1A5ub2Qv5FMgpAw==.UzveGoO9ZjY4+RfxeviIoRjgqTpgeBVMhwhK+wJ+70k=', 'E-02.png'),
('E-02',  'Sample Seller', 'employee', '100000.hV3aH7gRh2IC1xSqwwIajw==.5yzu+8UegYhOM+93oAex96FbR0ofgAYIX9+lpk4IRMg=', 'E-03.png');

INSERT INTO dbo.EmployeeDetails VALUES
('E-01', 'Demo Employee', 'employee1@example.com', '00000000001', 'Male',   '2025-01-10', '1 Example Street', 'E-02.png'),
('E-02', 'Sample Seller', 'employee2@example.com', '00000000002', 'Female', '2025-02-01', '2 Example Street', 'E-03.png');

INSERT INTO dbo.SupplierInformation VALUES
('S-01', 'Example Tech Supply',  'supply@example.com', '00000000011', '10 Sample Road'),
('S-02', 'Demo Parts Wholesale', 'parts@example.com',  '00000000012', '20 Sample Road');

INSERT INTO dbo.ProductInformation VALUES
('P-01', 'Core i5 Desktop PC',  'Intel',   'Example Tech Supply',  'Desktop',              500,  600, 12,  5, 'Default.png'),
('P-02', 'RTX 3090 Ti',         'NVIDIA',  'Example Tech Supply',  'Graphics Card (GPU)', 1000, 1200,  5, 10, 'P-02.jpg'),
('P-03', '16GB DDR4 Memory',    'Corsair', 'Demo Parts Wholesale', 'Memory (RAM)',          40,   55, 40,  5, 'Default.png'),
('P-04', 'Mechanical Keyboard', 'Logitech','Demo Parts Wholesale', 'Keyboard',              60,   85, 25,  0, 'Default.png'),
('P-05', 'Wireless Headphones', 'HyperX',  'Demo Parts Wholesale', 'Headphones',            70,   99, 18,  5, 'Default.png');

INSERT INTO dbo.Sales VALUES
(1, 'P-03', '16GB DDR4 Memory',    'Corsair', 'Demo Parts Wholesale', 'Memory (RAM)',        55, 2, 5, 115, 40,  30,  5.00, 'Cash', '2025-02-10', 'Demo Employee'),
(1, 'P-04', 'Mechanical Keyboard', 'Logitech','Demo Parts Wholesale', 'Keyboard',            85, 1, 0,  85, 60,  25,  5.00, 'Cash', '2025-02-10', 'Demo Employee'),
(2, 'P-01', 'Core i5 Desktop PC',  'Intel',   'Example Tech Supply',  'Desktop',            600, 1, 5, 630, 500, 100, 0.00, 'Card', '2025-02-12', 'Sample Seller');
GO
