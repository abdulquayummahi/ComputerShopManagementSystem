# Quantum Bits Computer Shop Management System

A Windows desktop app for running a small computer shop. It keeps track of employees, products, suppliers and sales.

Built with **C#**, **Windows Forms (.NET Framework 4.8)** and **SQL Server**.

> **First made in February 2025. Updated in December 2026.**
> See [what changed and why](#project-timeline), or the [before and after pictures](#before-and-after).

## Contents

- [Project timeline](#project-timeline)
- [Before and after](#before-and-after)
- [Who uses it](#who-uses-it)
- [Screenshots](#screenshots)
- [Set it up](#set-it-up)
- [Demo logins](#demo-logins)
- [How a sale works](#how-a-sale-works)
- [Project files](#project-files)
- [Database tables](#database-tables)
- [Common problems](#common-problems)
- [What was improved](#what-was-improved)
- [Ideas for later](#ideas-for-later)

## Project timeline

```mermaid
flowchart LR
    A["Version 1.0<br/>12-16 Feb 2025<br/>First version"] --> B["Version 2.0<br/>2 Dec 2026<br/>Fixes and security"]
    B --> C["Version 2.1<br/>2 Dec 2026<br/>New design and data"]
```

| Version | When | Why | How |
| --- | --- | --- | --- |
| **1.0** | 12 to 16 February 2025 | To build the first version | C#, Windows Forms and SQL Server |
| **2.0** | 2 December 2026 | Totals were wrong, the app could crash, and passwords could be read | Rewrote the database code, protected passwords and tested the pages |
| **2.1** | 2 December 2026 | The design looked plain and the sample data was not realistic | One shared style for all pages, real products and licensed photos |

The full list is in the [update history](CHANGELOG.md).

## Before and after

Both sides show the same sample data. The left side is the original 2025 code, run again in December 2026. Click a picture to see it larger.

| Problem in 2025 | Now |
| --- | --- |
| The same cart came to **$633** because VAT was calculated wrongly | It correctly comes to **$1,342** |
| Everyone's password was shown in the employee table | Passwords are protected and hidden |
| Opening a product lost its supplier | The supplier is kept |
| Sales totals ignored discounts | Discounts are subtracted |
| The Supplier page had no Supplier button | The button is there |

### Login

![Login: 2025 on the left, 2026 on the right](docs/comparison/01-login.png)

### Employees

![Employees: 2025 on the left, 2026 on the right](docs/comparison/02-employees.png)

### Products

![Products: 2025 on the left, 2026 on the right](docs/comparison/04-products.png)

### Sales

![Sales: 2025 on the left, 2026 on the right](docs/comparison/09-sales.png)

### Sales history

![Sales history: 2025 on the left, 2026 on the right](docs/comparison/08-sales-history.png)

### Suppliers

![Suppliers: 2025 on the left, 2026 on the right](docs/comparison/06-suppliers.png)

<details>
<summary><b>Show the update windows</b></summary>

![Update employee: 2025 on the left, 2026 on the right](docs/comparison/03-update-employee.png)

![Update product: 2025 on the left, 2026 on the right](docs/comparison/05-update-product.png)

![Update supplier: 2025 on the left, 2026 on the right](docs/comparison/07-update-supplier.png)

</details>

## Who uses it

| User | What they can do |
| --- | --- |
| **Admin** | Add, search, change and delete employees, products and suppliers. See the sales history and totals. |
| **Employee** | Search products, fill a cart, give a discount and complete a sale. |

Both can change their own password.

## Screenshots

These show the newest version (2.1).

The products are real models with demonstration prices. See [product sources and photo credits](docs/PRODUCTS.md). All people, suppliers and contact details are made up.

### 1. Login

The app opens the admin or employee pages, depending on who signs in.

![Login page](docs/screenshots/01-login.png)

### Admin pages

#### 2. Employees

Add, search or delete employees. Double-click a row to change it.

![Employee page](docs/screenshots/02-employees.png)

#### 3. Update employee

Leave the password box empty to keep the old password.

![Update employee page](docs/screenshots/03-update-employee.png)

#### 4. Products

Manage products, prices, stock and VAT.

![Product page](docs/screenshots/04-products.png)

#### 5. Update product

![Update product page](docs/screenshots/05-update-product.png)

#### 6. Suppliers

![Supplier page](docs/screenshots/06-suppliers.png)

#### 7. Update supplier

![Update supplier page](docs/screenshots/07-update-supplier.png)

#### 8. Sales history

Search sales or pick dates. The totals at the top change to match.

![Sales history page](docs/screenshots/08-sales-history.png)

### Employee page

#### 9. Sales

Pick products, set a discount, choose a payment method and confirm. MFS means mobile financial service.

![Sales page](docs/screenshots/09-sales.png)

### Both users

#### 10. Change password

![Change password window](docs/screenshots/10-change-password.png)

## Set it up

### You need

- Windows
- Visual Studio with the **.NET desktop development** workload and the **.NET Framework 4.8** targeting pack
- SQL Server (the free Express edition works)
- SQL Server Management Studio (SSMS)

### Steps

1. **Download the project.**

   ```powershell
   git clone https://github.com/abdulquayummahi/ComputerShopManagementSystem.git
   ```

2. **Create the database.** In SSMS, open and run these files from `QuantumBitsComputerShopManagementSystem/DatabaseFile`, in this order:
   1. `QuantumBitsComputerShopManagementSystem.sql` creates the tables.
   2. `SampleData.sql` adds sample data and the demo logins.

3. **Build the app.** Open `QuantumBitsComputerShopManagementSystem.sln` in Visual Studio and press **Ctrl + Shift + B**. The first build creates a file called `connectionStrings.config`.

4. **Check the server name.** The default is `.\SQLEXPRESS`. If yours is different, change `Data Source` in `connectionStrings.config`. Git ignores this file, so your settings stay on your PC.

5. **Run it.** Press **F5**.

> **Have an older copy of the database?** The tables have changed. Back up and rename or remove the old database before step 2.

## Demo logins

| User | User ID | Password |
| --- | --- | --- |
| Admin | `admin` | `Admin@123` |
| Employee | `E-01` | `Employee@123` |
| Employee | `E-02` to `E-06` | `Employee@123` |

These are for trying the app only. Change them before real use.

## How a sale works

```mermaid
flowchart LR
    A[Pick products] --> B[Add VAT and discount]
    B --> C[Choose payment]
    C --> D{Enough stock?}
    D -- Yes --> E[Save sale and lower stock]
    D -- No --> F[Save nothing and show a message]
```

- Price with VAT = `price × quantity + VAT`
- Total = `prices with VAT − discount`
- Revenue in this app means `(retail price − buying price) × quantity`
- On the Sales History page, **Total Sale** and **Total Revenue** have discounts subtracted. Each table row shows its amounts before the discount.

## Project files

| File or folder | Job |
| --- | --- |
| `Form*.cs` | The pages of the app |
| `DataAccess.cs` | Talks to the database |
| `PasswordHasher.cs` | Protects passwords |
| `ImageStore.cs` | Saves and loads photos |
| `Theme.cs` | Gives every page the same look |
| `DatabaseFile/` | Scripts that create the database |
| `ImageEmployee/`, `ImageProduct/` | Sample pictures |
| `connectionStrings.example.config` | Example database settings |
| `docs/screenshots/` | Pictures of the newest version |
| `docs/comparison/` | Before and after pictures |
| `docs/PRODUCTS.md` | Product sources and photo credits |
| `CHANGELOG.md` | What changed, when and why |

New photos are saved next to the built app, not in the source folders.

## Database tables

| Table | What it stores |
| --- | --- |
| `UserInformation` | Login IDs, roles and protected passwords |
| `EmployeeDetails` | Employee contact details |
| `SupplierInformation` | Supplier contact details |
| `ProductInformation` | Products, prices, stock and VAT |
| `Sales` | Every item sold, grouped by invoice number |

## Common problems

| Problem | Fix |
| --- | --- |
| "A network-related error" | Check that SQL Server is running and that `Data Source` is right. |
| "Cannot open database" | Run the first SQL file. |
| "Invalid Username or Password" | Run `SampleData.sql`, then use a demo login. |
| Changed settings have no effect | Build again so the new settings are copied. |

## What was improved

**Security**
- User input can no longer change database commands (SQL injection).
- Passwords are stored as salted hashes and are no longer shown in the employee list.
- Database settings stay out of Git.

**Fixed errors**
- VAT totals were wrong, and items with 0% VAT were counted as free.
- The first sale failed when there were no earlier invoices.
- Sales history totals ignored discounts.
- An empty or very large discount crashed the app.
- The Supplier button on the Product page opened the wrong page.
- Updating a product could erase its supplier.
- Phone numbers lost their leading 0.
- A failed sale or employee save could leave half-saved data.

**New or better**
- The Change Password button now works.
- A sale checks the stock again before it is saved.
- Press Enter to log in.
- The cart has column headings.
- New design with clearer tables, colors and buttons.
- Product and employee tables show small photos.
- Sales history shows the date, payment method and seller.
- Sample data makes setup easier.

## Ideas for later

- Print or save invoices as PDF
- Warn when stock is low
- Handle returns and refunds
- Change photos from the update pages
- Show sales charts
- Lock an account after many wrong passwords
