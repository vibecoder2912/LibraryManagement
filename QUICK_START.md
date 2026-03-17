# Quick Start Guide: Testing API + WinForms Integration

## Prerequisites
- .NET 10 SDK installed
- SQL Server with LibraryManagement database (existing)
- Visual Studio Code or Visual Studio

---

## Step 1: Start the API Server (5 minutes)

### Terminal 1: Run API
```bash
cd "e:\Windows Apps\LibraryManagement\LibraryManagement.API"
dotnet run --urls "https://localhost:5001"
```

**Expected Output:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: https://localhost:5001
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to stop.
```

### Verify API is Running
Open browser: `https://localhost:5001/swagger`

Should see **Swagger UI** with all endpoints documented.

---

## Step 2: Test API Endpoints (Using Postman or REST Client)

### Test Login Endpoint

**Request:**
```http
POST https://localhost:5001/api/auth/login
Content-Type: application/json

{
  "username": "your-existing-username",
  "password": "REMOVED"
}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Đăng nhập thành công",
  "token": "eyJhbGc...",
  "user": {
    "userID": 1,
    "username": "your-username",
    "fullName": "Your Name",
    "email": "your@email.com",
    "userType": "Student",
    "roleName": "Student"
  }
}
```

**Save the token** - you'll need it for other requests.

### Test Get Books Endpoint

**Request:**
```http
GET https://localhost:5001/api/books

Authorization: Bearer {your-token-from-login}
```

**Expected Response (200 OK):**
```json
{
  "success": true,
  "message": "Lấy danh sách sách thành công",
  "data": [
    {
      "bookID": 1,
      "title": "Book Title",
      "author": "Author Name",
      "category": "Category",
      "totalQuantity": 5,
      "availableQuantity": 3
    }
  ]
}
```

### Test Submit Request Endpoint

**Request:**
```http
POST https://localhost:5001/api/requests

Authorization: Bearer {your-token}
Content-Type: application/json

{
  "bookId": 1,
  "requestType": "Muon",
  "description": null,
  "requestedTitle": null,
  "requestedAuthor": null,
  "requestedCategory": null,
  "requestedQuantity": 1
}
```

**Expected Response (201 Created):**
```json
{
  "success": true,
  "message": "Yêu cầu đã được gửi thành công",
  "data": 1
}
```

---

## Step 3: Run WinForms App (5 minutes)

### Terminal 2: Start WinForms
```bash
cd "e:\Windows Apps\LibraryManagement\LibraryManagement"
dotnet run
```

**Or open in Visual Studio:**
```
File > Open > LibraryManagement.slnx
Run (F5)
```

---

## Step 4: Test Login Screen

### Expected Flow:
1. **Login Screen appears**
2. **Enter username & password** (use existing account from SQL Server)
3. **Click "Đăng nhập"**
4. **Loading state** shows "Đang xác thực..."
5. **Success message** "Đăng nhập thành công!"
6. **Main form opens** (Student/Lecturer/Librarian/Admin based on role)

### If Login Fails:
Check:
- [ ] API server is running (`https://localhost:5001` accessible)
- [ ] Username and password are correct
- [ ] SQL Server database can be accessed
- [ ] Check browser console for error messages

---

## Step 5: Test Core Features

### In the Main Form:

1. **Book List**
   - [ ] Books load from API
   - [ ] Display shows Title (Author) [Còn: X]
   - [ ] Can search/filter

2. **Submit Request**
   - [ ] Can select book and submit borrow request
   - [ ] "Đang gửi..." loading state appears
   - [ ] Success message after completion

3. **View Requests** (Student)
   - [ ] Click "Yêu cầu của tôi" tab
   - [ ] See list of your requests
   - [ ] Status shows "Chờ duyệt" / "Đã duyệt" / "Từ chối"
   - [ ] Due dates and overdue info display

4. **Admin/Librarian Features**
   - [ ] Can approve/reject requests
   - [ ] Can add new books
   - [ ] Can update stock

5. **Logout**
   - [ ] Click "Đăng xuất"
   - [ ] Returns to login screen
   - [ ] Token is cleared from AppConfig

---

## Debugging Tips

### Enable API Logging
Edit [LibraryManagement.API/appsettings.json]:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Debug"
    }
  }
}
```

### Check Network Requests in WinForms
The ApiClient logs to console automatically. Check terminal output for:
- `[ERROR]` - Failed requests
- `[INFO]` - Successful operations

### Database Verification
Connect to SQL Server and check:
```sql
SELECT * FROM Accounts WHERE Username = 'your-username';
SELECT * FROM Users WHERE Username = 'your-username';
SELECT * FROM Books;
SELECT * FROM Requests ORDER BY RequestDate DESC;
```

### Clear Local Cache
If token issues occur, delete:
- `bin/Debug/` folder
- `obj/` folder
Rebuild the project

---

## Common Issues & Solutions

### Issue 1: "Cannot connect to https://localhost:5001"
**Solution:**
```bash
# Reinstall dev certificate
dotnet dev-certs https --clean
dotnet dev-certs https --trust

# Restart API server
```

### Issue 2: "Token expired" after waiting
**Solution:** Tokens expire after 1 hour. Re-login to get a fresh token.

### Issue 3: "Database connection error"
**Solution:**
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure LibraryManagement database exists
- Run migrations: `dotnet ef database update`

### Issue 4: "401 Unauthorized"
**Solution:**
- Token may have expired
- Token not sent in header (check ApiClient)
- User role doesn't have permission for endpoint

### Issue 5: "CORS or SSL Certificate Error"
**Solution:**
- WinForms app accepts self-signed certs (configured in ApiClient)
- If using public API, ensure HTTPS is enabled

---

## Performance Testing

### Test Multiple Concurrent Users
Run multiple WinForms instances:
```bash
# Terminal 1
dotnet run

# Terminal 2 (different user)
dotnet run
```

Both should work independently with separate tokens.

### Monitor API Performance
Check Swagger metrics or use browser DevTools:
1. Open `https://localhost:5001/swagger`
2. Execute a request
3. Check response time (should be < 1 second)

---

## Verification Checklist

Before deploying to Azure:

- [ ] API starts without errors
- [ ] Swagger UI loads at `/swagger`
- [ ] Login endpoint returns valid JWT
- [ ] GetBooks endpoint returns data
- [ ] BuildRequest endpoint creates records
- [ ] WinForms app starts successfully
- [ ] Can login from WinForms
- [ ] Main form displays data from API
- [ ] Can submit requests
- [ ] Logout clears authentication
- [ ] Multiple users can login/logout
- [ ] Database records are created via API
- [ ] No SSL/TLS errors in console

---

## Ready for Azure?

Once all checks pass:

1. Follow [AZURE_DEPLOYMENT.md](AZURE_DEPLOYMENT.md)
2. Deploy API to Azure App Service
3. Update WinForms appsettings.json with cloud URL
4. Run end-to-end test with cloud database
5. Distribute updated WinForms executable to users

---

## Next Commands

```bash
# Terminal 1 - Start API
cd "e:\Windows Apps\LibraryManagement\LibraryManagement.API"
dotnet run --urls "https://localhost:5001"

# Terminal 2 - Start WinForms
cd "e:\Windows Apps\LibraryManagement\LibraryManagement"
dotnet run

# Ready? Open browser
https://localhost:5001/swagger
```

---

**Estimated Time:** 15-20 minutes  
**Difficulty:** Easy  
**Success Rate:** 95% (if SQL Server is configured)

Good luck! 🚀
