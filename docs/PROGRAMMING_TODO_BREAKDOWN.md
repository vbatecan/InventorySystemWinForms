# Inventory System Programming To-Do Breakdown

Use this file to track implementation steps. The two assignments and their shared files are listed in the [programming checklist](PROGRAMMING_TODO.md). Mark each step complete as you work through it.

## Assignment 1 — Login, staff, and admin

### Fix login validation

[Login.cs](../Login.cs), [Shared/ValidationUtils.cs](../Shared/ValidationUtils.cs)

- [ ] Apply the same username trimming and required-field check in `Login` as in `UserEditDialog`.
- [x] Use the account username for sign-in.
- [x] Stop submission on an invalid password before calling `AuthenticationService.Login`.
- [x] Test rejected passwords and incorrect credentials, and verify valid Admin, Manager, and Staff sign-ins with the checked-in database schema.
- [ ] Reject inactive accounts during sign-in.

### Complete the staff Stock Out flow

[Forms/Staff/StockControls/StockOutControl.cs](../Forms/Staff/StockControls/StockOutControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [x] Implement `LoadRecords` with an outgoing-only movement query and bind the results to the log.
- [x] Call the loader when opening the screen and after a successful Stock Out.
- [x] Validate the quantity against available stock before inserting the movement.
- [x] Show the save result and keep entered values available after a failed save.
- [x] Test a valid issue and an issue above available stock.

The agreed flow checks stock and then inserts the movement. Two simultaneous saves can both pass the check.

### Finish the staff Stock In log and clear action

[Forms/Staff/StockControls/StockInControl.cs](../Forms/Staff/StockControls/StockInControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [x] Load only incoming movements into the Stock In log.
- [x] Reset quantity, text fields, and product selection without assuming the list has items.
- [x] Refresh the log after a successful save.
- [x] Test an empty product list and a database containing both incoming and outgoing movements.

### Save the selected product and the signed-in staff member on movements

[Login.cs](../Login.cs), [Forms/Staff/StaffForm.cs](../Forms/Staff/StaffForm.cs), [Forms/Staff/StockControls/StockInControl.cs](../Forms/Staff/StockControls/StockInControl.cs), [Forms/Staff/StockControls/StockOutControl.cs](../Forms/Staff/StockControls/StockOutControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [x] Pass the authenticated user's ID from Login to the staff form and its two stock controls.
- [x] Bind both product selectors to product IDs and display the product names.
- [x] Pass the selected product ID and user ID into each movement write.
- [x] Test with two products that share a name and verify the saved product and creator IDs.

### Correct the staff dashboard's daily count and refresh

[Forms/Staff/StaffDashboardControl.cs](../Forms/Staff/StaffDashboardControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [x] Change the movement count query to return the number of matching rows.
- [x] Use the start of today and the start of tomorrow as the date range.
- [x] Clear the existing transaction rows before loading the latest results. Refresh both totals and rows.
- [x] Test records near midnight and repeated use of Refresh.

### Implement the staff Stock History ledger and filters

[Forms/Staff/StockControls/StockHistoryControl.cs](../Forms/Staff/StockControls/StockHistoryControl.cs), [Forms/Staff/StockControls/StockHistoryControl.Designer.cs](../Forms/Staff/StockControls/StockHistoryControl.Designer.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [x] Define the ledger columns and bind them to persisted movement records.
- [x] Provide product search and load category, movement type, and creator filter options.
- [x] Build a query that combines active filters and orders records newest first with a stable tie-breaker.
- [x] Wire Search and Clear. Reset the filters and any paging position when clearing.
- [x] Test combined filters, no matches, and legacy records with no creator.

### Resolve the unused create-user form

[Forms/Admin/CreateUserForm.cs](../Forms/Admin/CreateUserForm.cs), [Forms/Admin/CreateUserForm.Designer.cs](../Forms/Admin/CreateUserForm.Designer.cs), [Forms/Admin/AdminForm.cs](../Forms/Admin/AdminForm.cs), [Forms/Admin/UserEditDialog.cs](../Forms/Admin/UserEditDialog.cs)

- [x] Keep `UserEditDialog` as the active Add User dialog. The standalone `CreateUserForm` has no active caller.
- [x] Connect the standalone form's role and active-status inputs and implement Cancel.
- [x] Verify the active Add User dialog saves each selected role and status and that Cancel creates no record.

## Assignment 2 — Manager screens and data lookups

### Fix single-record and multi-product reads before using them in screens

[Services/StockService.cs](../Services/StockService.cs), [Services/SupplierService.cs](../Services/SupplierService.cs), [Services/ProductService.cs](../Services/ProductService.cs)

- [x] Advance each data reader before mapping a stock movement or supplier.
- [x] Return the existing missing-record error when no matching row is found.
- [x] Bind the product IDs as individual query parameters and handle an empty list.
- [x] Test found and missing single records and product lists with zero, one, and several IDs.

### Connect manager navigation from login

[Login.cs](../Login.cs), [Forms/Manager/ManagerForm.cs](../Forms/Manager/ManagerForm.cs), [Forms/Manager/ManagerForm.Designer.cs](../Forms/Manager/ManagerForm.Designer.cs)

- [x] Use `ManagerForm` as the manager shell with the same side navigation as Admin and Staff.
- [x] Open the Dashboard view from the Manager login route.
- [x] Connect Dashboard, Product Management, Inventory Monitoring, and Inventory Reports. Show Suppliers, Categories, and Units in their own read-only views.
- [x] Implement Logout and restore the Login window.
- [x] Sign in as a manager and verify each route and the return to Login.

For an existing database with the original Admin and Staff roles, run [Enable Manager Role.sql](../db/Enable%20Manager%20Role.sql) once. New databases created from the checked-in schema already support the Manager role.

### Populate the manager dashboard

[Forms/Manager/ManagerDashboard.cs](../Forms/Manager/ManagerDashboard.cs), [Forms/Manager/ManagerDashboard.Designer.cs](../Forms/Manager/ManagerDashboard.Designer.cs), [Services/InventoryService.cs](../Services/InventoryService.cs)

- [x] Use database queries to populate product, stock, low-stock, and movement totals.
- [x] Load the inventory overview and recent activity from persisted records.
- [x] Wire Add Product, Edit Product, Search Inventory, View Reports, and View All.
- [x] Verify the totals and links against sample records.

### Implement manager product management

[Forms/Manager/ProductManagement.cs](../Forms/Manager/ProductManagement.cs), [Forms/Manager/ProductManagement.Designer.cs](../Forms/Manager/ProductManagement.Designer.cs), [Forms/Manager/ManagerAddProduct.cs](../Forms/Manager/ManagerAddProduct.cs), [Forms/Manager/ManagerAddProduct.Designer.cs](../Forms/Manager/ManagerAddProduct.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs)

- [x] Load the product grid and populate the category, unit, and supplier selectors.
- [x] Wire product search and selected-row details.
- [x] Connect the Add action to the product editor. Validate SKU, lookup selections, prices, and reorder level before saving.
- [x] Wire Edit and Deactivate, then refresh the selected product and grid after each change.
- [x] Use Deactivate in Product Management and preserve the product's movement history.
- [x] Test create, duplicate SKU, edit, deactivate, and reopening the screen.

### Load live data in Inventory Monitoring

[Forms/Manager/InventoryMonitoring.cs](../Forms/Manager/InventoryMonitoring.cs), [Forms/Manager/InventoryMonitoring.Designer.cs](../Forms/Manager/InventoryMonitoring.Designer.cs), [Services/InventoryService.cs](../Services/InventoryService.cs)

- [x] Share the Staff Dashboard's below-20 stock threshold. Zero and negative balances display as Out of Stock.
- [x] Query actual stock balances and populate the summary counts and inventory grid.
- [x] Wire product search, category and stock-status filters, and Refresh.
- [x] Populate the trend and notifications from stock and movement records. Wire View All Notifications.
- [x] Add a sample movement and verify counts, filters, trend, and alerts after refresh.

### Implement inventory reports and exports

[Forms/Manager/InventoryReports.cs](../Forms/Manager/InventoryReports.cs), [Forms/Manager/InventoryReports.Designer.cs](../Forms/Manager/InventoryReports.Designer.cs), [Services/ReportExportService.cs](../Services/ReportExportService.cs)

- [x] Populate the report type and category choices and connect the date range fields.
- [x] Validate the filters and query the report data for the selected period and category.
- [x] Use the generated data to update the totals, detail grid, and chart.
- [x] Wire Excel and PDF to export the same generated results shown on screen.
- [x] Test both exports, a report with no results, and an invalid date range.

Verified the Assignment 2 workflows with temporary MariaDB data. The report checks compared on-screen results with the Excel workbook and PDF.
