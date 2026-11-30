# Inventory System Programming To-Do

The checklist reflects `main` at commit `1b19de8`. The build passed with 11 warnings and 0 errors. Mark a task complete after implementing it and verifying the result with a test MySQL database.

Both assignments touch [Login.cs](../Login.cs), [Services/StockService.cs](../Services/StockService.cs), and [Services/StockMovementService.cs](../Services/StockMovementService.cs). Coordinate changes before merging. Assignment 1 owns login validation and stock movement behavior. Assignment 2 owns the manager route and screen queries.

## Assignment 1 — Login, staff, and admin (7 tasks)

- [ ] **Fix login validation**

  The email check shows an error for a valid email, and both validation branches continue to authentication. Apply the same username rule as user creation and stop the submit when validation fails.

  **Files**\
  [Login.cs](../Login.cs), [Shared/ValidationUtils.cs](../Shared/ValidationUtils.cs)

  **Manual check**\
  Invalid input stops at validation. Valid credentials open the correct Admin, Manager, or Staff form.

- [ ] **Complete the staff Stock Out flow**

  `LoadRecords` is empty. Load the outgoing movement log on open, refresh it after saving, and show the save outcome. Validate available stock where the write happens so simultaneous submissions cannot oversell.

  **Files**\
  [Forms/Staff/StockControls/StockOutControl.cs](../Forms/Staff/StockControls/StockOutControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  A valid issue appears once in the log. An issue above the available quantity creates no movement.

- [ ] **Finish the staff Stock In log and clear action**

  The log loads all movement types. Scope the log to incoming records. Reset quantity and selection safely, including an empty product list.

  **Files**\
  [Forms/Staff/StockControls/StockInControl.cs](../Forms/Staff/StockControls/StockInControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  An outgoing record stays out of the log. Clear works with zero products, and a successful receipt updates the log immediately.

- [ ] **Save the selected product and the signed-in staff member on movements**

  Both forms look products up by display name and omit `CreatedBy`. Bind selections to `ProductId` and pass the authenticated `UserId`.

  **Files**\
  [Login.cs](../Login.cs), [Forms/Staff/StaffForm.cs](../Forms/Staff/StaffForm.cs), [Forms/Staff/StockControls/StockInControl.cs](../Forms/Staff/StockControls/StockInControl.cs), [Forms/Staff/StockControls/StockOutControl.cs](../Forms/Staff/StockControls/StockOutControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  Products with the same name save under the selected ID, and both movement types record the signed-in staff member.

- [ ] **Correct the staff dashboard's daily count and refresh**

  `CountByCreatedAtRange` currently reads the first value from `SELECT *`. Count rows for the current calendar day. Refresh the totals and replace the transaction rows to avoid duplicates.

  **Files**\
  [Forms/Staff/StaffDashboardControl.cs](../Forms/Staff/StaffDashboardControl.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  Yesterday's movements stay out of today's count, and repeated Refresh clicks keep one row per movement.

- [ ] **Implement the staff Stock History ledger and filters**

  Load, Search, Clear, and the product search event are empty. Load real movement rows newest first and apply the product, category, movement type, and creator filters. Keep pages in a consistent order.

  **Files**\
  [Forms/Staff/StockControls/StockHistoryControl.cs](../Forms/Staff/StockControls/StockHistoryControl.cs), [Forms/Staff/StockControls/StockHistoryControl.Designer.cs](../Forms/Staff/StockControls/StockHistoryControl.Designer.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  Combined filters show matching rows and Clear restores the default ledger. Older movements with no creator still display.

- [ ] **Resolve the unused create-user form**

  Admin currently adds users through `UserEditDialog`. `CreateUserForm` hardcodes Admin and active status, and Cancel is empty. Consolidate on the existing dialog or finish the standalone form if it is needed.

  **Files**\
  [Forms/Admin/CreateUserForm.cs](../Forms/Admin/CreateUserForm.cs), [Forms/Admin/CreateUserForm.Designer.cs](../Forms/Admin/CreateUserForm.Designer.cs), [Forms/Admin/AdminForm.cs](../Forms/Admin/AdminForm.cs), [Forms/Admin/UserEditDialog.cs](../Forms/Admin/UserEditDialog.cs)

  **Manual check**\
  The active Add User flow saves the selected role and status. Cancel closes the dialog without saving.

## Assignment 2 — Manager screens and data lookups (6 tasks)

- [ ] **Fix single-record and multi-product reads before using them in screens**

  `StockService.Get` and `SupplierService.Get` map a reader before advancing it. `ProductService.GetAllByProductId` sends the whole ID list as one parameter in an `IN` clause.

  **Files**\
  [Services/StockService.cs](../Services/StockService.cs), [Services/SupplierService.cs](../Services/SupplierService.cs), [Services/ProductService.cs](../Services/ProductService.cs)

  **Manual check**\
  Single-record reads return the requested row or a clear missing-record result. Multi-product reads handle zero, one, and several IDs.

- [ ] **Connect manager navigation from login**

  Login opens `ManagerForm`, whose tabs and product actions lack behavior. The alternate `newManagerForm` also has empty navigation handlers. Decide which form to use, wire its screens and Logout, and account for the Stock, Suppliers, Categories, Units, and Reports tabs it exposes.

  **Files**\
  [Login.cs](../Login.cs), [Forms/Manager/ManagerForm.cs](../Forms/Manager/ManagerForm.cs), [Forms/Manager/ManagerForm.Designer.cs](../Forms/Manager/ManagerForm.Designer.cs), [Forms/Manager/newManagerForm.cs](../Forms/Manager/newManagerForm.cs), [Forms/Manager/newManagerForm.Designer.cs](../Forms/Manager/newManagerForm.Designer.cs)

  **Manual check**\
  A manager can reach every supported screen and return to Login.

- [ ] **Populate the manager dashboard**

  Replace the designer totals with live data. Populate the inventory overview and recent activity, then wire Quick Actions and View All.

  **Files**\
  [Forms/Manager/ManagerDashboard.cs](../Forms/Manager/ManagerDashboard.cs), [Forms/Manager/ManagerDashboard.Designer.cs](../Forms/Manager/ManagerDashboard.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs), [Services/StockService.cs](../Services/StockService.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  Totals and recent activity match known test records, and the shortcuts open the appropriate manager screens.

- [ ] **Implement manager product management**

  `ProductManagement` only initializes its controls and `ManagerAddProduct` is an empty form. Load and search products, bind category/unit/supplier choices, and wire Add, Edit, and Deactivate. If Delete stays available, handle products that already have stock movement history.

  **Files**\
  [Forms/Manager/ProductManagement.cs](../Forms/Manager/ProductManagement.cs), [Forms/Manager/ProductManagement.Designer.cs](../Forms/Manager/ProductManagement.Designer.cs), [Forms/Manager/ManagerAddProduct.cs](../Forms/Manager/ManagerAddProduct.cs), [Forms/Manager/ManagerAddProduct.Designer.cs](../Forms/Manager/ManagerAddProduct.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs)

  **Manual check**\
  Edits persist after reopening, duplicate SKUs show an error, and deactivation preserves movement history.

- [ ] **Load live data in Inventory Monitoring**

  The load handler is empty. Populate the stock summary, grid, trend, and alerts. Wire search, category and stock-status filters, Refresh, and View All Notifications. Use a consistent low-stock rule across screens. Products store `ReorderLevel` and Staff uses a fixed threshold.

  **Files**\
  [Forms/Manager/InventoryMonitoring.cs](../Forms/Manager/InventoryMonitoring.cs), [Forms/Manager/InventoryMonitoring.Designer.cs](../Forms/Manager/InventoryMonitoring.Designer.cs), [Services/ProductService.cs](../Services/ProductService.cs), [Services/StockService.cs](../Services/StockService.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  A test movement changes the relevant stock level, totals, and alerts after refresh, and filter combinations return the right items.

- [ ] **Implement inventory reports and exports**

  The report shows fixed totals and Generate, Export Excel, and Export PDF are unwired. Connect report type, date range, and category to the report table, totals, and chart. Export the generated results.

  **Files**\
  [Forms/Manager/InventoryReports.cs](../Forms/Manager/InventoryReports.cs), [Forms/Manager/InventoryReports.Designer.cs](../Forms/Manager/InventoryReports.Designer.cs), [Services/StockMovementService.cs](../Services/StockMovementService.cs)

  **Manual check**\
  The on-screen report and both exports agree for the same filters. An invalid date range shows a validation message.
