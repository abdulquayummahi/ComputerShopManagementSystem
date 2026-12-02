# Update history

Dates use Bangladesh time (UTC+6). The newest version is first.

## Version 2.1 - 2 December 2026

**Why:** The old design looked plain, the sample data was not realistic, and some text was cut off.

**What changed**
- New look for every page.
- Real product models with freely licensed photos.
- Small photos in the product, employee and sales tables.
- Sales history now shows the date, payment method and seller.
- Before and after pictures, and this update history.

**How**
- One file, `Theme.cs`, styles all the pages.
- The sample data was rebuilt with invented people and suppliers.
- The original 2025 code was run again to take the "before" pictures.

## Version 2.0 - 2 December 2026

**Why:** The original version had wrong totals, crashes, readable passwords and a database file that would not run as it was.

**What changed**
- Fixed VAT, discount, invoice, stock, supplier and phone errors.
- Passwords are stored as salted hashes.
- User input can no longer change database commands.
- The Change Password button works.
- Sales totals subtract discounts.
- Setup guide, sample data and screenshots added.

**How**
- Database commands now use parameters.
- A sale is saved as one transaction: all of it is saved, or none of it.
- The database file was rewritten so it runs on any SQL Server folder setup.
- 36 automatic checks were run on the real pages.

## Version 1.0 - 12 to 16 February 2025

**Why:** The first version of the project.

**What it had**
- Login for admins and employees.
- Pages for employees, products, suppliers, sales and sales history.
- A SQL Server database.

The original code is still in the [Git history](https://github.com/abdulquayummahi/ComputerShopManagementSystem/tree/99cb79b).
