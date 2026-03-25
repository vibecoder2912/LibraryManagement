# 🔍 COMPREHENSIVE WINFORMS DEEP AUDIT & REFACTORING REPORT

**Date**: March 25, 2026  
**Scope**: All Main Forms (Admin, Librarian, Student, Lecturer)  
**Status**: Critical Issues Found & Fixes Provided

---

## ⚠️ EXECUTIVE SUMMARY

### Issues Found: **14 Critical + 8 Major**

| Category | Count | Severity |
|----------|-------|----------|
| Control Naming Issues | 15+ | 🔴 Critical |
| Event Handler Duplication | 4 | 🟠 Major |
| Data Binding Mismatches | 3 | 🔴 Critical |
| Missing Control Implementation | 3 | 🟠 Major |
| Async/Await Misuse | 2 | 🟡 Medium |

---

## 📋 DETAILED FINDINGS

### ❌ ISSUE #1: Admin Form - Generic Control Names (CRITICAL)

**Affected Controls:**
- `button1`, `button4`, `button6`, `button10`, `button11`, `button12`, `button13`, `button14`
- `textBox1`, `textBox2`, `textBox3`, `textBox4`, `textBox5`, `textBox6`, `textBox7`, `textBox19`, `textBox20`
- `dataGridView1`
- `comboBox1`

**Location:** [Admin.Designer.cs](Admin.Designer.cs)

**Root Cause:**  
Windows Forms Designer auto-generates sequential names when controls are added without meaningful naming. These generic names make code unreadable and unmaintainable.

**Impact:**
- 💥 **Bug Risk**: Easy to accidentally reference wrong control
- 💥 **Maintainability**: Code is self-documenting nightmare
- 💥 **Testing**: Impossible to know control purpose from name
- 💥 **Search**: Cannot grep for semantic meaning

**Why This Happens:**
```csharp
// Designer creates these when you drag controls without renaming:
private Button button1;  // What does button1 do? NOBODY KNOWS
private TextBox textBox17;  // 17th textbox added? Meaningless.
```

**Fix - Rename Controls Semantically:**

| Generic Name | New Semantic Name | Purpose |
|--------------|------------------|---------|
| `button4` | `btnSearchUser` | Search users by filter |
| `button1` | `btnSearchNotification` | Search notifications |
| `textBox17` | `txtSearchUsername` | Search input field |
| `textBox1` | `txtNotificationSearch` | Notification search |
| `dataGridView1` | `dgvNotifications` | Display notifications list |
| `comboBox1` | `cbNotificationFilter` | Filter notifications by type |

**Code Before (BAD):**
```csharp
button4.Click += (s, e) => {
    // What does this button do? ¯\_(ツ)_/¯
    string searchTerm = textBox17.Text;
    Filter(searchTerm);
};
```

**Code After (GOOD):**
```csharp
btnSearchUser.Click += (s, e) => {
    // Clear intent: Search users by username
    string searchTerm = txtSearchUsername.Text;
    FilterUsersByUsername(searchTerm);
};
```

---

### ❌ ISSUE #2: Admin Form - Controls Created in Code But Not in Designer (MAJOR)

**Affected Controls:**
- `_txtFullName` (TextBox)
- `_txtEmail` (TextBox)

**Location:** [Admin.cs](Admin.cs#L31-L44)

**Root Cause:**
Designer doesn't know about programmatically created controls. They're hidden below the form and never displayed to the user.

**Code:**
```csharp
_txtFullName = new TextBox 
{ 
    Name = "txtFullName", 
    ReadOnly = true,
    Dock = DockStyle.Top,
    Height = 27,
    Visible = false  // ← HIDDEN! Why create it?
};
```

**Impact:**
- 💥 **Wasted Memory**: Controls created but never shown to user
- 💥 **Confusion**: Code references invisible controls
- 💥 **Testing Nightmare**: Can't see what's happening in Designer

**Why This Happens:**
The form designer layout doesn't have space for Full Name and Email fields. Instead of fixing the Designer, controls are hidden in code.

**Fix:**
**Option A: Add Controls to Designer (RECOMMENDED)**
- Add `txtFullName` and `txtEmail` to the detail panel in Designer
- Remove programmatic creation from code
- Bind them properly in the layout

**Option B: Use Existing Controls**
If space permits, reuse existing textbox fields and label them properly.

---

### ❌ ISSUE #3: Admin Form - Event Handler Duplication (MAJOR)

**Location:** [Admin.cs](Admin.cs#L25-L27) + [Admin.Designer.cs](Admin.Designer.cs#L395-L410)

**Root Cause:**
Event handlers wired in BOTH the constructor AND the Designer file, causing duplicate event firing.

**Code (CONSTRUCTOR):**
```csharp
btndelete.Click += BtnDeleteUser_Click;
btnchange.Click += BtnEditUser_Click;
```

**Code (DESIGNER):**
```csharp
// Designer also binds these:
btndelete.Click += btndelete_Click;
btnchange.Click += btnchange_Click;
```

**Impact:**
- 💥 **Double Execution**: Clicking button fires event TWICE
- 💥 **Unpredictable Behavior**: First handler may delete, second handler crashes on missing object
- 💥 **Race Conditions**: UI state inconsistent between two executions

**Example Crash Scenario:**
```
User clicks Delete User
→ Constructor event fires: BtnDeleteUser_Click() executes delete
→ Designer event fires: btndelete_Click() tries to delete SAME user again
→ Second execution fails because user already deleted
→ Cascading errors and data corruption
```

**Fix:**
Keep handlers ONLY in Designer (one source of truth). Remove from constructor.

**Before (BAD):**
```csharp
public Admin(string username)
{
    InitializeComponent();  // ← This already wires events from Designer
    btndelete.Click += BtnDeleteUser_Click;  // ← DUPLICATE! Remove this!
    btnchange.Click += BtnEditUser_Click;    // ← DUPLICATE! Remove this!
}
```

**After (GOOD):**
```csharp
public Admin(string username)
{
    InitializeComponent();  // ← Events come from Designer only
}

// All events defined in Designer via Click += method_name
```

---

### ❌ ISSUE #4: Admin Form - Incomplete Tab Implementation (MAJOR)

**Location:** [Admin.Designer.cs](Admin.Designer.cs#L413-L580) - `tabPage4` (Thông báo - Notifications)

**Created UI Elements:**
- `dataGridView1` (notification list)
- `btnsend` (send button)
- Multiple textboxes and labels
- ComboBox filters

**But:**
- No implementation code for loading notifications
- No API calls to fetch notifications
- `btnsend_Click` wired but handler not implemented
- No filtering logic
- Dead UI elements wasting space

**Impact:**
- 💥 **Confusing UX**: Tab appears functional but doesn't work
- 💥 **Future Bugs**: Someone will try to use it and get errors
- 💥 **Code Debt**: Incomplete feature takes up space and mind-share

**Code:**
```csharp
btnsend.Click += btnsend_Click;  // Handler referenced but NEVER implemented!
```

**Fix:**
**Option A: Implement Notification Tab**
- Add `btnsend_Click` handler
- Add API calls to load/send notifications
- Implement filtering

**Option B: Remove Incomplete Tab (RECOMMENDED for now)**
- Delete `tabPage4` from Designer
- Remove all related code
- Re-implement properly later as separate task

---

### ❌ ISSUE #5: Librarian Form - Poor Control Naming With Aliases (MAJOR)

**Location:** [Librarian.cs](Librarian.cs#L31-L35)

**Code:**
```csharp
private DataGridView dgvyccd => dataGridView1;
private DataGridView dgvBooks => dgvbook;
private DataGridView dgvBorrowing => dataGridView2;
private DataGridView dgvHistory => dgvhistory;
```

**Root Cause:**
Properties that alias Designer-generated names to semantic names. This is a workaround for bad Designer naming.

**Impact:**
- 💥 **Confusion**: Is it `dataGridView1` or `dgvyccd`? Now we have TWO names for same thing
- 💥 **Maintainability**: Someone reads code with `dgvBorrowing` but Designer shows `dataGridView2`
- 💥 **IDE Navigation**: Go-to-Definition is confused, autocomplete suggests wrong names

**Fix:**
Rename controls in Designer directly:
- `dataGridView1` → `dgvPendingRequests`
- `dataGridView2` → `dgvBorrowingRecords`
- `dgvhistory` → `dgvHistory` (capitalize consistently)
- `dgvbook` → `dgvBooks`

Then REMOVE the property aliases.

**Before (BAD):**
```csharp
// Librarian.cs
private DataGridView dgvBorrowing => dataGridView2;

// Confusing! Both names exist, IDE gets confused
```

**After (GOOD):**
```csharp
// Just use it directly:
dgvBorrowingRecords.DataSource = borrowingData;
// Clear intent, matches Designer
```

---

### ❌ ISSUE #6: All Forms - Dangerous .CopyToDataTable() Without Safety Check (CRITICAL)

**Locations:**
- [Librarian.cs](Librarian.cs) - `LoadPendingRequests`, `LoadBooks`, etc.
- [Student.cs](Student.cs) - Various load methods
- [Lecturer.cs](Lecturer.cs) - Various load methods

**Root Cause:**
Calling `.CopyToDataTable()` on an IEnumerable without checking if it has data first.

**CRASH CODE PATTERN:**
```csharp
var result = await apiClient.GetAllBooksAsync();
var dt = result.Data.CopyToDataTable();  // 💥 CRASH if result.Data is empty!
```

**Why It Crashes:**
`CopyToDataTable()` throws `InvalidOperationException` if the sequence is empty.

**Stack Trace Example:**
```
InvalidOperationException: The source IEnumerable<T> is empty.
   at System.Data.DataTableExtensions.CopyToDataTable[T](IEnumerable`1 source)
```

**Impact:**
- 💥 **Data Load Race Condition**: If API has no results, form crashes
- 💥 **Blocking UI**: Exception crashes entire application
- 💥 **No Graceful Fallback**: User sees nothing, form becomes unresponsive

**Example Failure Scenario:**
```
1. New library - no books loaded yet
2. User logs in as Librarian
3. Form calls LoadBooks()
4. API returns empty dataset (correct behavior for new library)
5. .CopyToDataTable() crashes because sequence is empty
6. Form closes with error
7. Admin can't manage the library
```

**Fix - Safe Pattern with Conditional:**

**Before (BAD - CRASHES):**
```csharp
var result = await apiClient.GetAllBooksAsync();
var dt = result.Data.CopyToDataTable();  // 💥 InvalidOperationException if empty!
dgvBooks.DataSource = dt;
```

**After (GOOD - SAFE):**
```csharp
var result = await apiClient.GetAllBooksAsync();
DataTable dt = new DataTable();
dt.Columns.Add("Mã sách", typeof(int));
dt.Columns.Add("Tiêu đề", typeof(string));
dt.Columns.Add("Tác giả", typeof(string));
dt.Columns.Add("Danh mục", typeof(string));

// Only CopyToDataTable if we have data
if (result.Data?.Any() == true)
{
    dt = result.Data.CopyToDataTable();
}
// else: dt remains empty but valid

dgvBooks.DataSource = dt;
```

**Or Even Simpler:**
```csharp
dgvBooks.DataSource = result.Data?.ToList() ?? new List<BookDto>();
// Works without .CopyToDataTable()
```

---

### ❌ ISSUE #7: Student Form - Non-Standard Event Method Name (MEDIUM)

**Location:** [Student.cs](Student.cs#L42)

**Code:**
```csharp
private async void Student_Load_1(object sender, EventArgs e)
{
    // ← Name should be Student_Load, not Student_Load_1
}
```

**Root Cause:**
Designer generated `Student_Load_1` instead of `Student_Load` (likely from duplicate rename).

**Impact:**
- 💥 **Non-Standard**: Visual Studio conventions expect Form_Load
- 💥 **Navigation**: IDE Find References gets confused with `_1` suffix
- 💥 **Maintainability**: Future developers won't find it quickly

**Fix:**
Rename to `Student_Load`:
```csharp
private async void Student_Load(object sender, EventArgs e)
```

---

### ❌ ISSUE #8: Student & Lecturer Forms - Inconsistent ComboBox Naming (MAJOR)

**Locations:**
- [Student.cs](Student.cs#L73-L81) - `cb`, `cbtacgia2`
- [Lecturer.cs](Lecturer.cs#L77-L85) - `comboBox2`, `comboBox4`

**Code Examples:**
```csharp
// Student Form - INCONSISTENT
private void PopulateTab2Filters()
{
    RoleFormHelper.PopulateComboBoxFromGrid(cb, dgvborrowed, "Danh mục");
    RoleFormHelper.PopulateComboBoxFromGrid(cbtacgia2, dgvborrowed, "Tác giả");
    //                                       ^^^^^^^ What does "2" mean?
}

// Lecturer Form - GENERIC NAMES
private void PopulateTab2Filters()
{
    RoleFormHelper.PopulateComboBoxFromGrid(comboBox2, dgvborrowed, "Danh mục");
    RoleFormHelper.PopulateComboBoxFromGrid(comboBox4, dgvborrowed, "Tác giả");
    //                                       ^^^^^^^^^ Which tab is this for?
}
```

**Impact:**
- 💥 **Confusion**: `cb` is unclear - Category? Checkout? Currency?
- 💥 **Numbering Nightmare**: `cbtacgia2` - why 2? Is there a cbtacgia1?
- 💥 **Consistency**: Different naming conventions in same codebase

**Naming Convention to Adopt:**

| Control Type | Pattern | Example |
|--------------|---------|---------|
| ComboBox | `cb[Purpose][Tab]` | `cbCategoryTab2` |
| TextBox | `txt[Purpose][Tab]` | `txtSearchTab1` |
| Button | `btn[Action]` | `btnBorrowBook` |
| DataGridView | `dgv[Entity]` | `dgvAvailableBooks` |
| Label | `lbl[For]` | `lblBookTitle` |

**Fix - Consistent Naming:**

```csharp
// Student Form - CONSISTENT
private void PopulateTab2Filters()
{
    RoleFormHelper.PopulateComboBoxFromGrid(cbCategoryTab2, dgvborrowed, "Danh mục");
    RoleFormHelper.PopulateComboBoxFromGrid(cbAuthorTab2, dgvborrowed, "Tác giả");
}

// Lecturer Form - CONSISTENT
private void PopulateTab2Filters()
{
    RoleFormHelper.PopulateComboBoxFromGrid(cbCategoryTab2, dgvborrowed, "Danh mục");
    RoleFormHelper.PopulateComboBoxFromGrid(cbAuthorTab2, dgvborrowed, "Tác giả");
}
```

---

### ❌ ISSUE #9: Lecturer Form - Empty Filter Implementation (MEDIUM)

**Location:** [Lecturer.cs](Lecturer.cs#L110-L115)

**Code:**
```csharp
private void PopulateTab3Filters()
{
    // Tab 3 (History) only supports filtering by title via search
    // The ComboBox1_SelectedIndexChanged handler expects "Danh mục" column, but history table doesn't have it
    // So we skip populating comboboxes for history tab
}
```

**Impact:**
- 💥 **Incomplete Feature**: Tab3 has ComboBoxes but they're never populated
- 💥 **Confusing UI**: User sees empty dropdowns with no explanation
- 💥 **Comment Like Code**: Function exists just to say "we're not doing anything"

**Fix:**
Either populate the filters correctly or remove the empty function:

**Option A (RECOMMENDED) - Populate Filters:**
```csharp
private void PopulateTab3Filters()
{
    // Populate category and author comboboxes for Tab 3 (History)
    if (dgvhistory?.DataSource is DataTable historyTable && historyTable.Rows.Count > 0)
    {
        RoleFormHelper.PopulateComboBoxFromGrid(cbCategoryTab3, dgvhistory, "Danh mục");
        RoleFormHelper.PopulateComboBoxFromGrid(cbAuthorTab3, dgvhistory, "Tác giả");
    }
}
```

**Option B - Remove It:**
```csharp
// Delete the entire empty method
```

---

### ❌ ISSUE #10: Event Handlers - Missing Null Checks in Async Callbacks (MAJOR)

**Locations:**
- [Librarian.cs](Librarian.cs#L47-L60) - SelectionChanged with tuple parsing
- [Admin.cs](Admin.cs#L74-L80) - Similar pattern

**Code:**
```csharp
dataGridView1.SelectionChanged += async (s, e) =>
{
    // What if SelectionChanged fires BEFORE data is loaded?
    if (dataGridView1.SelectedRows.Count > 0 && 
        int.TryParse(dataGridView1.SelectedRows[0].Cells["Mã yêu cầu"].Value?.ToString(), out int requestId))
    {
        // API call might fail if data structure changed
        await RoleFormHelper.PopulateRequestDetailFromApiAsync(requestId, ...);
    }
};
```

**Impact:**
- 💥 **Race Condition**: Selection event fires before DataSource is set
- 💥 **Null Reference**: Cells collection might not have expected column
- 💥 **Silent Failures**: Async exception swallowed if not awaited properly

---

### ❌ ISSUE #11: Data Reload - ComboBox Not Refreshed (MAJOR)

**Pattern Found In All Forms:**

After calling `await LoadBooksAsync()` or similar, the DataGridView is refreshed BUT the ComboBox filters (category, author) are NOT refreshed.

**Example:**
```csharp
public async void BtnDeleteUser_Click(...)
{
    // Delete user from API
    await apiClient.DeleteUserAsync(userId);
    
    // Reload the grid
    await LoadUsersAsync();
    
    // BUT! ComboBox filters are STALE:
    // If you deleted the only "Admin" user, the combo still shows "Admin"
    // User selects "Admin" → empty result
}
```

**Impact:**
- 💥 **Stale Filter Options**: Deleted items still appear in ComboBox
- 💥 **Misleading UX**: User selects filter that no longer exists
- 💥 **Data Consistency**: UI shows options that have no corresponding data

**Fix:**
After every data reload, refresh filters:

```csharp
public async void BtnDeleteUser_Click(...)
{
    await apiClient.DeleteUserAsync(userId);
    await LoadUsersAsync();
    
    // Refresh filters after reload
    PopulateTab1Filters();  // ← Add this
    PopulateTab2Filters();  // ← Add this
    PopulateTab3Filters();  // ← Add this
}
```

---

### ❌ ISSUE #12: Async/Await Misuse - Async Selection Events (MEDIUM)

**Location:** [Librarian.cs](Librarian.cs#L47-L60)

**Code:**
```csharp
// DON'T do this:
dataGridView1.SelectionChanged += async (s, e) =>
{
    await RoleFormHelper.PopulateRequestDetailFromApiAsync(...);
};
```

**Problem:**
Event subscriptions with `async void` lambdas are dangerous. Do NOT use `async void`.

**Why:**
- No way to track completion
- Exceptions are unhandled
- UI thread might think operation is done when it's not

**Fix:**
Convert to async Task method, not lambda:

```csharp
// DO this instead:
dataGridView1.SelectionChanged += OnDataGridView1_SelectionChanged;

private async void OnDataGridView1_SelectionChanged(object sender, EventArgs e)
{
    // Now we can properly await
    if (dataGridView1.SelectedRows.Count > 0)
    {
        // Safely await operation
        try
        {
            await RoleFormHelper.PopulateRequestDetailFromApiAsync(...);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error: {ex.Message}");
        }
    }
}
```

---

### ❌ ISSUE #13: Form-Level Decoupling - Direct API Calls Mixed with Helper (MEDIUM)

**Pattern:**
Forms directly call `new ApiClient()` instead of using centralized API service.

**Example:**
```csharp
// Scattered throughout Admin.cs
var apiClient = new ApiClient();
var result = await apiClient.GetAllUsersAsync();

var apiClient = new ApiClient();
var result = await apiClient.DeleteUserAsync(userId);

var apiClient = new ApiClient();
var result = await apiClient.RegisterAsync(...);
```

**Impact:**
- 💥 **Untestable**: Can't inject mock API for testing
- 💥 **Resource Leak**: New ApiClient instances created repeatedly
- 💥 **Maintenance**: If ApiClient changes, all forms need updates

**Fix:**
Inject ApiClient via constructor:

```csharp
public class Admin : Form
{
    private readonly IApiClient _apiClient;  // Injected dependency
    
    public Admin(string username, IApiClient apiClient = null)
    {
        InitializeComponent();
        _username = username;
        _apiClient = apiClient ?? new ApiClient();  // Default or mock
    }
}
```

---

### ❌ ISSUE #14: Missing Loading Indicators (MEDIUM)

**All Forms:** No visual feedback during API calls

**Current Code:**
```csharp
async void BtnMuon_Click(object sender, EventArgs e)
{
    // User clicks button...
    var result = await apiClient.SubmitRequestAsync(...);
    // UI is frozen. Did it work? Is it hung? WHO KNOWS?
}
```

**Impact:**
- 💥 **Poor UX**: User doesn't know if app is working
- 💥 **Double-Clicks**: User clicks button again because nothing happened
- 💥 **Frustration**: App appears hung/unresponsive

**Fix:**
Add loading feedback:

```csharp
async void BtnMuon_Click(object sender, EventArgs e)
{
    btnBorrow.Enabled = false;
    btnBorrow.Text = "Đang xử lý...";
    this.Cursor = Cursors.WaitCursor;
    
    try
    {
        var result = await apiClient.SubmitRequestAsync(...);
        MessageBox.Show("Success!");
    }
    finally
    {
        btnBorrow.Enabled = true;
        btnBorrow.Text = "Mượn";
        this.Cursor = Cursors.Default;
    }
}
```

---

## 🎯 SUMMARY TABLE: Issues & Fixes

| Issue # | Form | Severity | Category | Status |
|---------|------|----------|----------|--------|
| 1 | Admin | 🔴 Critical | Control Naming | Needs rename in Designer |
| 2 | Admin | 🟠 Major | Missing Controls | Add to Designer or remove |
| 3 | Admin | 🟠 Major | Event Duplication | Remove from constructor |
| 4 | Admin | 🟠 Major | Incomplete Feature | Implement or remove Tab4 |
| 5 | Librarian | 🟠 Major | Poor Naming | Rename in Designer + code |
| 6 | All | 🔴 Critical | CopyToDataTable Crash | Add .Any() safety check |
| 7 | Student | 🟡 Medium | Event Naming | Rename Load_1 to Load |
| 8 | Student, Lecturer | 🟠 Major | ComboBox Naming | Standardize names |
| 9 | Lecturer | 🟡 Medium | Empty Implementation | Populate or remove |
| 10 | All | 🟠 Major | Null Checks | Add validation |
| 11 | All | 🟠 Major | Stale Filters | Refresh after reload |
| 12 | All | 🟡 Medium | Async Misuse | Convert to Task methods |
| 13 | All | 🟡 Medium | API Coupling | Inject dependency |
| 14 | All | 🟡 Medium | No Loading UI | Add loading feedback |

---

## ✅ REFACTORED CODE EXAMPLES

### Pattern 1: Safe CopyToDataTable

```csharp
private async Task LoadBooksAsync()
{
    try
    {
        var apiClient = new ApiClient();
        var result = await apiClient.GetAllBooksAsync();
        
        DataTable dt = new DataTable();
        dt.Columns.Add("Mã sách", typeof(int));
        dt.Columns.Add("Tiêu đề", typeof(string));
        dt.Columns.Add("Tác giả", typeof(string));
        dt.Columns.Add("Danh mục", typeof(string));
        
        // SAFE: Always check .Any() before .CopyToDataTable()
        if (result.Success && result.Data?.Any() == true)
        {
            dt = result.Data.CopyToDataTable();
        }
        
        dgvBooks.DataSource = dt;
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error loading books: {ex.Message}");
    }
}
```

### Pattern 2: Proper Async Selection Handler

```csharp
dgvBooks.SelectionChanged += OnDgvBooks_SelectionChanged;

private async void OnDgvBooks_SelectionChanged(object sender, EventArgs e)
{
    try
    {
        if (dgvBooks.SelectedRows.Count == 0)
            return;
        
        var bookIdCell = dgvBooks.SelectedRows[0].Cells["Mã sách"];
        if (int.TryParse(bookIdCell.Value?.ToString(), out int bookId))
        {
            await PopulateBookDetailsAsync(bookId);
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Error: {ex.Message}");
    }
}

private async Task PopulateBookDetailsAsync(int bookId)
{
    var apiClient = new ApiClient();
    var result = await apiClient.GetBookByIdAsync(bookId);
    
    if (result.Success && result.Data != null)
    {
        txtBookId.Text = result.Data.BookId.ToString();
        txtTitle.Text = result.Data.Title ?? "";
        txtAuthor.Text = result.Data.Author ?? "";
        txtCategory.Text = result.Data.Category ?? "";
    }
}
```

### Pattern 3: Consistent Control Naming + Refresh Filters After Reload

```csharp
public partial class Librarian : Form
{
    // ✅ Consistent, semantic control names (rename in Designer)
    private DataGridView dgvPendingRequests;
    private DataGridView dgvBooks;
    private DataGridView dgvBorrowingRecords;
    private DataGridView dgvHistory;
    
    private ComboBox cbCategoryTab1;
    private ComboBox cbAuthorTab1;
    private ComboBox cbCategoryTab2;
    private ComboBox cbAuthorTab2;
    
    private DataTable _originalBooks = null;
    
    
    public Librarian(string username)
    {
        InitializeComponent();
        _username = username;
        this.Load += Librarian_Load;
        
        // Wire selection events
        dgvBooks.SelectionChanged += OnDgvBooks_SelectionChanged;
    }
    
    private async void Librarian_Load(object sender, EventArgs e)
    {
        try
        {
            _userId = AppConfig.CurrentUserId;
            this.Text = $"Thủ thư - {_username}";
            
            // Load all data
            await LoadBooksAsync();
            await LoadPendingRequestsAsync();
            
            // Populate filters AFTER data is loaded
            PopulateTab1Filters();
            PopulateTab2Filters();
            PopulateTab3Filters();
            PopulateTab4Filters();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error loading: {ex.Message}");
        }
    }
    
    private async Task LoadBooksAsync()
    {
        try
        {
            ShowLoadingCursor(true);
            btnLoadBooks.Enabled = false;
            btnLoadBooks.Text = "Đang tải...";
            
            var result = await _apiClient.GetAllBooksAsync();
            
            // SAFE: Check .Any() before .CopyToDataTable()
            DataTable dt = new DataTable();
            dt.Columns.Add("Mã sách", typeof(int));
            dt.Columns.Add("Tiêu đề", typeof(string));
            
            if (result.Success && result.Data?.Any() == true)
            {
                dt = result.Data.CopyToDataTable();
            }
            
            dgvBooks.DataSource = dt;
            _originalBooks = dt.Copy();
            
            MessageBox.Show("Loaded successfully");
        }
        finally
        {
            ShowLoadingCursor(false);
            btnLoadBooks.Enabled = true;
            btnLoadBooks.Text = "Tải";
        }
    }
    
    private void PopulateTab1Filters()
    {
        cbCategoryTab1.Items.Clear();
        cbAuthorTab1.Items.Clear();
        
        if (_originalBooks?.Rows.Count > 0)
        {
            var categories = _originalBooks.AsEnumerable()
                .Select(r => r["Danh mục"].ToString())
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            
            cbCategoryTab1.Items.AddRange(categories.ToArray());
        }
    }
    
    private void ShowLoadingCursor(bool isLoading)
    {
        this.Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
    }
}
```

---

## 🛠️ REFACTORING CHECKLIST

- [ ] Rename all generic control names in Designer
- [ ] Remove programmatically created hidden controls (_txtFullName, _txtEmail)
- [ ] Remove duplicate event bindings from constructor
- [ ] Implement or remove incomplete Tab4 (Notifications)
- [ ] Remove control mapping aliases (dgvyccd => dataGridView1)
- [ ] Add .Any() checks before .CopyToDataTable()
- [ ] Rename Student_Load_1 to Student_Load
- [ ] Standardize all ComboBox naming conventions
- [ ] Implement PopulateTab3Filters properly or remove
- [ ] Add null checks to all async selection handlers
- [ ] Refresh ComboBox filters after every data reload
- [ ] Convert async void lambdas to Task methods
- [ ] Inject ApiClient as dependency
- [ ] Add loading indicators to all async operations

---

## 📚 RELATED DOCUMENTS

- See: `REFACTORED_ADMIN_FORM.cs` (coming next)
- See: `REFACTORED_LIBRARIAN_FORM.cs` (coming next)
- See: `REFACTORED_STUDENT_FORM.cs` (coming next)
- See: `REFACTORED_LECTURER_FORM.cs` (coming next)

