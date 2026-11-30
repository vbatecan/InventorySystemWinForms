# Inventory System Programming To-Do Breakdown

Use this file to track implementation steps. The two assignments and their shared files are listed in the [programming checklist](PROGRAMMING_TODO.md). Mark each step complete as you work through it.

## Assignment 1 — Login, staff, and admin

### Fix login validation

[Login.cs](../Login.cs), [Shared/ValidationUtils.cs](../Shared/ValidationUtils.cs)

- [ ] Apply the same username trimming and required-field check in `Login` as in `UserEditDialog`.
- [x] Use the account username for sign-in.
- [x] Stop submission on an invalid password before calling `AuthenticationService.Login`.
- [ ] Verify rejected input and a successful sign-in for each role with the checked-in database schema.

The checked-in schema allows only Admin and Staff in `Users.UserRole`.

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
- [ ] Test with two products that share a name and verify the saved product and creator IDs.

### Correct the staff dashboard's daily count and refresh

[Forms/Staff/StaffDashboardControl.cs](../Forms/Staff/StaffDashboardControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [ ] Change the movement count query to return the number of matching rows.
- [ ] Use the start of today and the start of tomorrow as the date range.
- [ ] Clear the existing transaction rows before loading the latest results. Refresh both totals and rows.
- [ ] Test records near midnight and repeated use of Refresh.

### Implement the staff Stock History ledger and filters

[Forms/Staff/StockControls/StockHistoryControl.cs](../Forms/Staff/StockControls/StockHistoryControl.cs), [Forms/Staff/StockControls/StockHistoryControl.Designer.cs](../Forms/Staff/StockControls/StockHistoryControl.Designer.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [ ] Define the ledger columns and bind them to persisted movement records.
- [ ] Load the product, category, movement type, and creator filter options.
- [ ] Build a query that combines active filters and orders records newest first with a stable tie-breaker.
- [ ] Wire Search and Clear. Reset the filters and any paging position when clearing.
- [ ] Test combined filters, no matches, and legacy records with no creator.

### Resolve the unused create-user form

[Forms/Admin/CreateUserForm.cs](../Forms/Admin/CreateUserForm.cs), [Forms/Admin/CreateUserForm.Designer.cs](../Forms/Admin/CreateUserForm.Designer.cs), [Forms/Admin/AdminForm.cs](../Forms/Admin/AdminForm.cs), [Forms/Admin/UserEditDialog.cs](../Forms/Admin/UserEditDialog.cs)

- [ ] Confirm whether the standalone `CreateUserForm` is still needed. Keep the active Admin entry point working.
- [x] Connect the standalone form's role and active-status inputs and implement Cancel.
- [ ] Verify the active Add User dialog saves each selected role and status and that Cancel creates no record.

## Assignment 2 — Manager screens and data lookups

### Fix single-record and multi-product reads before using them in screens

[Services/StockService.cs](../Services/StockService.cs), [Services/SupplierService.cs](../Services/SupplierService.cs), [Services/ProductService.cs](../Services/ProductService.cs)

- [ ] Advance each data reader before mapping a stock movement or supplier.
- [x] Return the existing missing-record error when no matching row is found.
- [ ] Bind the product IDs as individual query parameters and handle an empty list.
- [ ] Test found and missing single records and product lists with zero, one, and several IDs.

### Connect manager navigation from login

[Login.cs](../Login.cs), [Forms/Manager/ManagerForm.cs](../Forms/Manager/ManagerForm.cs), [Forms/Manager/ManagerForm.Designer.cs](../Forms/Manager/ManagerForm.Designer.cs), [Forms/Manager/newManagerForm.cs](../Forms/Manager/newManagerForm.cs), [Forms/Manager/newManagerForm.Designer.cs](../Forms/Manager/newManagerForm.Designer.cs)

- [ ] Choose the manager shell and map the screens it needs to expose.
- [x] Open `ManagerForm` on its Dashboard tab from the Manager login route.
- [ ] Connect the dashboard, product management, monitoring, and reports navigation. Resolve the placement of Stock, Suppliers, Categories, and Units in the chosen shell.
- [ ] Implement Logout and restore the Login window.
- [ ] Sign in as a manager and verify each route and the return to Login.

### Populate the manager dashboard

[Forms/Manager/ManagerDashboard.cs](../Forms/Manager/ManagerDashboard.cs), [Forms/Manager/ManagerDashboard.Designer.cs](../Forms/Manager/ManagerDashboard.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs), [Services/StockService.cs](../Services/StockService.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [ ] Use database queries to populate product, stock, low-stock, and movement totals.
- [ ] Load the inventory overview and recent activity from persisted records.
- [ ] Wire Add Product, Edit Product, Search Inventory, View Reports, and View All.
- [ ] Verify the totals and links against sample records.

### Implement manager product management

[Forms/Manager/ProductManagement.cs](../Forms/Manager/ProductManagement.cs), [Forms/Manager/ProductManagement.Designer.cs](../Forms/Manager/ProductManagement.Designer.cs), [Forms/Manager/ManagerAddProduct.cs](../Forms/Manager/ManagerAddProduct.cs), [Forms/Manager/ManagerAddProduct.Designer.cs](../Forms/Manager/ManagerAddProduct.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs)

- [ ] Load the product grid and populate the category, unit, and supplier selectors.
- [ ] Wire product search and selected-row details.
- [ ] Connect the Add action to the product editor. Validate SKU, lookup selections, prices, and reorder level before saving.
- [ ] Wire Edit and Deactivate, then refresh the selected product and grid after each change.
- [ ] If Delete stays available, handle products with movement history and give a clear error when deletion is blocked.
- [ ] Test create, duplicate SKU, edit, deactivate, and reopening the screen.

### Load live data in Inventory Monitoring

[Forms/Manager/InventoryMonitoring.cs](../Forms/Manager/InventoryMonitoring.cs), [Forms/Manager/InventoryMonitoring.Designer.cs](../Forms/Manager/InventoryMonitoring.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs), [Services/StockService.cs](../Services/StockService.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [ ] Agree on a low-stock rule and use it consistently with the staff dashboard.
- [ ] Query actual stock balances and populate the summary counts and inventory grid.
- [ ] Wire product search, category and stock-status filters, and Refresh.
- [ ] Populate the trend and replace the sample notifications with stock and movement data. Wire View All Notifications.
- [ ] Add a sample movement and verify counts, filters, trend, and alerts after refresh.

### Implement inventory reports and exports

[Forms/Manager/InventoryReports.cs](../Forms/Manager/InventoryReports.cs), [Forms/Manager/InventoryReports.Designer.cs](../Forms/Manager/InventoryReports.Designer.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

- [ ] Populate the report type and category choices and connect the date range fields.
- [ ] Validate the filters and query the report data for the selected period and category.
- [ ] Use the generated data to update the totals, detail grid, and chart.
- [ ] Wire Excel and PDF to export the same generated results shown on screen.
- [ ] Test both exports, a report with no results, and an invalid date range.
