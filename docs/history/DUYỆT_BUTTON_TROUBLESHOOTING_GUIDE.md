# Duyệt Button Approval Error - Troubleshooting Guide

## Problem
User is getting "lỗi duyệt yêu cầu" (error approving request) when clicking the Duyệt button in the Librarian form's "Yêu cầu chờ duyệt" (Pending Requests) tab.

## Root Cause Analysis

### Fixes Applied
1. ✅ **Fixed DTO Property Naming** - Changed `ApproveRequestAsync` and `RejectRequestAsync` to use proper DTO objects instead of anonymous objects
2. ✅ **Added JSON Property Names** - Added `[JsonPropertyName]` attributes to ensure proper camelCase serialization
3. ✅ **Added Authentication Check** - Added validation to ensure JWT token is available before attempting approval
4. ✅ **Improved Error Messages** - Enhanced error handling to provide better diagnostics

### Common Error Scenarios

#### Scenario 1: "Người dùng không được xác định" (User not identified)
**Cause**: Backend's `GetUserId()` method is returning 0
**Solution**:
1. Check that `AppConfig.JwtToken` is properly set after login
2. Verify the JWT token contains the `sub` (subject/user ID) claim
3. Check that the token is not expired

**Debug Steps**:
- Add breakpoint in `BtnDuyet_Click` and verify `AppConfig.JwtToken` is not null
- Check diagnostic logs in `AppData\Roaming\LibraryManagement\LibraryManagement.log`

#### Scenario 2: "Phiên làm việc hết hạn" (Session expired)
**Cause**: JWT token is expired or invalid
**Solution**:
1. The application should automatically refresh the token
2. If that fails, user needs to re-login
3. Check token expiry time in diagnostic logs

#### Scenario 3: Authorization Failed (401 Unauthorized)
**Cause**: User doesn't have "Librarian" or "Admin" role
**Solution**:
1. Verify user's role is set correctly in the database
2. Check `account.aspx` to see assigned roles
3. Ensure user logged in with correct librarian credentials

#### Scenario 4: JSON Serialization Mismatch
**Cause**: Backend expects camelCase but client sends PascalCase (or vice versa)
**Solution**: Already fixed with:
- `JsonPropertyName` attributes for explicit naming
- `PropertyNamingPolicy.CamelCase` in API calls

## API Request/Response Format

### Approve Request
**Endpoint**: `PUT /api/requests/{id}/approve`
**Headers Required**:
```
Authorization: Bearer {jwt_token}
Content-Type: application/json
```

**Request Body** (JSON):
```json
{
  "requestID": 123
}
```

**Success Response** (HTTP 200):
```json
{
  "success": true,
  "message": "Duyệt yêu cầu thành công",
  "data": null
}
```

**Error Response** (HTTP 400/401):
```json
{
  "success": false,
  "message": "Người dùng không được xác định",
  "data": null
}
```

## Diagnostic Logging

### Check Logs
1. **File Location**: `C:\Users\{username}\AppData\Roaming\LibraryManagement\LibraryManagement.log`
2. **Key Log Entries**:
   - `[API_CLIENT]` - Client-side API operations
   - `[RESPONSE_HANDLER]` - Server response handling
   - `[TOKEN_*]` - Token-related operations
   - `Status: 401` - Authentication failed
   - `Status: 403` - Authorization failed (wrong role)

### Enable Console Output
The diagnostic logger also writes to console. Run application from command line to see real-time logs.

## Implementation Details

### Files Modified
1. **LibraryManagement\Services\ApiClient.cs**
   - Fixed `ApproveRequestAsync()` to use proper DTO
   - Fixed `RejectRequestAsync()` to use proper DTO
   - Added `JsonSerializerOptions` with camelCase naming

2. **LibraryManagement\Models\Models.cs**
   - Added `ApproveRequestDto` class with JSON property names
   - Added `RejectRequestDto` class with JSON property names

3. **LibraryManagement\Main Forms\Librarian.cs**
   - Added authentication check in `BtnDuyet_Click()`
   - Improved error messages

### Code Changes

#### ApiClient - ApproveRequestAsync
```csharp
public async Task<ApiResponse<object>> ApproveRequestAsync(int requestId)
{
    try
    {
        var request = new ApproveRequestDto { RequestID = requestId };
        var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
        var response = await _httpClient.PutAsJsonAsync($"/api/requests/{requestId}/approve", request, options);
        return await HandleResponse<object>(response);
    }
    catch (Exception ex)
    {
        _logger.LogError($"ApproveRequest failed", ex);
        return new ApiResponse<object> { Success = false, Message = $"Error: {ex.Message}" };
    }
}
```

#### Models - ApproveRequestDto
```csharp
public class ApproveRequestDto
{
    [System.Text.Json.Serialization.JsonPropertyName("requestID")]
    public int RequestID { get; set; }
}

public class RejectRequestDto
{
    [System.Text.Json.Serialization.JsonPropertyName("requestID")]
    public int RequestID { get; set; }
    
    [System.Text.Json.Serialization.JsonPropertyName("rejectReason")]
    public string? RejectReason { get; set; }
}
```

## Testing Steps

### Manual Test
1. Login as librarian
2. Navigate to "Duyệt yêu cầu" tab
3. Select a pending request
4. Click "Duyệt" button
5. Verify:
   - Success message appears
   - Request disappears from pending list
   - Request appears in borrowed books (if borrow request)
   - Diagnostic log shows no errors

### Debugging
1. Set breakpoint in `BtnDuyet_Click()` before `await apiClient.ApproveRequestAsync(requestId);`
2. Verify:
   - `requestId` is valid (> 0)
   - `AppConfig.JwtToken` is not null
   - `AppConfig.JwtToken` starts with "ey" (typical JWT header)
3. Step through API call and check response

## Backend Verification

### Check Backend Controller
File: `LibraryManagement.API\Controllers\RequestsController.cs`

```csharp
[HttpPut("{id}/approve")]
[Authorize(Roles = "Librarian,Admin")]
public async Task<ActionResult<ApiResponse<object>>> ApproveRequest(int id, [FromBody] ApproveRequestDto request)
{
    var userId = GetUserId();
    if (userId == 0)
    {
        return Unauthorized(new ApiResponse<object>
        {
            Success = false,
            Message = "Người dùng không được xác định"
        });
    }
    // ... implementation
}
```

### Verify GetUserId() Method
Check that the controller properly extracts user ID from JWT token claims:
```csharp
private int GetUserId()
{
    var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier) ?? User.FindFirst("sub");
    if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
        return userId;
    return 0;
}
```

## Next Steps if Issue Persists

1. **Check Server Logs**:
   - Azure App Service logs
   - Application logs in database
   - Event Viewer on server machine

2. **Network Diagnostics**:
   - Verify API endpoint is reachable: `https://{api-url}/api/requests/pending`
   - Check firewall rules
   - Verify HTTPS certificate is valid

3. **Token Validation**:
   - Decode JWT at https://jwt.io to verify claims
   - Check token expiry time
   - Verify role claim is present and set to "Librarian"

4. **Database Check**:
   - Verify request exists in database
   - Check request status is 0 (pending)
   - Verify librarian user record exists

5. **Restart Application**:
   - Force clear AppConfig
   - Re-login
   - Test approval again

## Contact Support
If issue persists after following these steps:
1. Collect diagnostic log file
2. Note exact error message
3. Provide user role and ID
4. Provide request ID that failed
