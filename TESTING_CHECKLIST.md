# Medical App - Pre-Deployment Testing Checklist

## Test Date: _____________
## Tester: _____________

---

## 🔧 Build & Configuration

- [ ] **Build Status**: Build successful (0 errors, 0 warnings)
- [ ] **Configuration**: Web.config connection string is correct
- [ ] **NuGet Packages**: All packages restored successfully
- [ ] **Database**: LocalDB is available

---

## 🏠 General Application Tests

### Home Page
- [ ] Navigate to `http://localhost:[port]/`
- [ ] Home page loads without errors
- [ ] Welcome message displays correctly
- [ ] "Login to Continue" button is visible
- [ ] Navigation menu renders properly
- [ ] Bootstrap styles are applied
- [ ] FontAwesome icons display

### Error Handling
- [ ] Navigate to `/Error/Index` - Error page displays
- [ ] Navigate to `/Error/NotFound` - 404 page displays
- [ ] Try invalid URL - Redirects to appropriate error page
- [ ] Error pages have "Go to Home" button

---

## 🔐 Authentication Tests

### Login Page (`/Account/Login`)
- [ ] Login page loads successfully
- [ ] Username and password fields are present
- [ ] Form validation works (empty fields show error)

### Admin Login
- [ ] **Username**: `admin`
- [ ] **Password**: `Admin@123`
- [ ] Login succeeds and redirects to Admin dashboard
- [ ] Session/JWT token is created

### Patient Login
- [ ] Patient login functionality exists
- [ ] Patient can access their dashboard after login

### Logout
- [ ] Logout button/link is available
- [ ] Clicking logout clears session
- [ ] After logout, accessing protected pages redirects to login

---

## 👨‍💼 Admin Dashboard Tests

### Dashboard Home (`/Admin/Dashboard/Index`)
- [ ] Admin dashboard loads successfully
- [ ] Dashboard stats display:
  - [ ] Total Patients count
  - [ ] Today's Appointments count
  - [ ] Pending Appointments count
  - [ ] Total Doctors count
- [ ] Recent activity section loads
- [ ] Charts/graphs display correctly (if any)

### Patient Management (`/Admin/Dashboard/Patients`)
- [ ] Patient list page loads
- [ ] Patients are displayed in table format
- [ ] **Search Functionality**:
  - [ ] Search by patient name works
  - [ ] Search by phone number works
  - [ ] Search by blood group works
  - [ ] Search by city works
  - [ ] Clear search returns all patients
- [ ] **Sorting Functionality**:
  - [ ] Sort by Name (A-Z)
  - [ ] Sort by Date (newest first)
  - [ ] Sort by City (A-Z)
  - [ ] Sort by default (ID)
- [ ] **Pagination**:
  - [ ] Page size: 20 patients per page
  - [ ] Next/Previous buttons work
  - [ ] Page numbers display correctly
  - [ ] Direct page navigation works
- [ ] **Patient Operations** (if implemented):
  - [ ] View patient details
  - [ ] Edit patient information
  - [ ] Delete patient (soft delete)
  - [ ] Add new patient

### Appointment Management (if implemented)
- [ ] View all appointments
- [ ] Filter by status (Pending, Confirmed, Completed)
- [ ] Update appointment status
- [ ] View appointment details

### Doctor Management (if implemented)
- [ ] View all doctors
- [ ] Doctor list displays:
  - [ ] Full name
  - [ ] Specialization
  - [ ] Contact information
  - [ ] Consultation fee
  - [ ] Availability status
- [ ] Filter by specialization
- [ ] Toggle doctor availability

---

## 👨‍⚕️ Patient Dashboard Tests

### Dashboard Home (`/Patient/Dashboard/Index`)
- [ ] Patient dashboard loads successfully
- [ ] Patient name displays correctly
- [ ] Patient stats display:
  - [ ] Total appointments
  - [ ] Upcoming appointments
  - [ ] Completed appointments
- [ ] Recent medical history shows

### Book Appointment (`/Patient/Dashboard/BookAppointment`)
- [ ] Appointment booking page loads
- [ ] Available doctors list displays
- [ ] Doctor selection works
- [ ] Date picker functions
- [ ] Symptoms field accepts input
- [ ] Submit appointment request works
- [ ] Success message displays after booking

### Appointments Tab
- [ ] View all appointments
- [ ] See appointment status
- [ ] Cancel appointment (if allowed)
- [ ] Appointments sorted by date

### Medical History Tab
- [ ] View past medical records
- [ ] See prescriptions (if any)
- [ ] Download medical reports (if implemented)

---

## 💾 Database Tests

### Database Creation
- [ ] Database `MedicalAppDb` is created on first run
- [ ] All tables are created:
  - [ ] Users
  - [ ] Patients
  - [ ] Doctors
  - [ ] Appointments
  - [ ] MedicalRecords
  - [ ] AuditLogs
  - [ ] AppLogs

### Seed Data
- [ ] Admin user created (`admin` / `Admin@123`)
- [ ] Sample doctors created (5 doctors with different specializations)
- [ ] All seed data is valid and accessible

### Data Operations
- [ ] **Create**: New records save successfully
- [ ] **Read**: Data retrieves correctly
- [ ] **Update**: Editing records works
- [ ] **Delete**: Soft delete sets `IsDeleted` flag
- [ ] Relationships maintain integrity (Foreign keys)

---

## 🔒 Security Tests

### Authorization
- [ ] Admin routes protected with `[JwtAuthorize("Admin")]`
- [ ] Patient routes protected with `[JwtAuthorize("Patient")]`
- [ ] Unauthenticated users redirected to login
- [ ] Users can't access other roles' pages

### Data Validation
- [ ] Form validation prevents empty fields
- [ ] Email validation works
- [ ] Phone number validation (if implemented)
- [ ] Date validation (no future birth dates, etc.)

### Password Security
- [ ] Passwords are hashed (not stored in plain text)
- [ ] Password hashing uses SHA256 with salt
- [ ] Login fails with wrong password

---

## 📊 AJAX/API Tests

### Dashboard Stats API (`/Admin/Dashboard/GetDashboardStats`)
- [ ] AJAX call succeeds
- [ ] Returns valid JSON
- [ ] Stats update dynamically

### Patient Stats API (`/Patient/Dashboard/GetMyStats`)
- [ ] Returns patient-specific data
- [ ] JSON format is correct

---

## 🎨 UI/UX Tests

### Responsive Design
- [ ] Desktop view (1920x1080) looks good
- [ ] Tablet view (768px) is responsive
- [ ] Mobile view (375px) is usable

### Navigation
- [ ] Main navigation menu works
- [ ] Breadcrumbs display (if implemented)
- [ ] Links navigate correctly
- [ ] Back buttons function

### Forms
- [ ] All input fields are styled
- [ ] Validation messages display in red
- [ ] Submit buttons are clearly labeled
- [ ] Loading indicators show during AJAX calls

### Tables
- [ ] Headers are clear
- [ ] Data aligns properly
- [ ] Row hover effects work
- [ ] Action buttons are visible

---

## 📝 Logging Tests

### NLog
- [ ] Check logs folder exists: `/logs/`
- [ ] Log files are created: `medical-app-{date}.log`
- [ ] Errors are logged with stack traces
- [ ] Info level logs for normal operations

### Audit Logging
- [ ] User actions are logged in `AuditLogs` table
- [ ] Timestamps are correct
- [ ] User information captured

---

## ⚡ Performance Tests

### Page Load Times
- [ ] Home page loads < 2 seconds
- [ ] Dashboard loads < 3 seconds
- [ ] Patient list loads < 3 seconds (with 100+ records)

### Database Queries
- [ ] No N+1 query issues
- [ ] Pagination limits records retrieved
- [ ] Search doesn't time out

---

## 🐛 Known Issues / Bugs Found

| Issue # | Page/Feature | Description | Severity | Status |
|---------|--------------|-------------|----------|--------|
| 1       |              |             |          |        |
| 2       |              |             |          |        |
| 3       |              |             |          |        |

---

## ✅ Final Checks Before Git Push

- [ ] All tests above passed
- [ ] No critical bugs found
- [ ] Build is successful
- [ ] No compilation errors
- [ ] No runtime errors in basic flows
- [ ] Database seeds correctly
- [ ] Admin can login and view dashboard
- [ ] Patient can login and view dashboard
- [ ] `.gitignore` file is present
- [ ] Sensitive data not in source code
- [ ] Connection string uses LocalDB (not production)
- [ ] README.md is up to date

---

## 🚀 Deployment Readiness

### Pre-Push Checklist
- [ ] All changes committed locally
- [ ] Commit messages are clear
- [ ] No debug code left in
- [ ] Console.log or Debug statements removed
- [ ] Comments are meaningful
- [ ] Code follows project conventions

### Git Commands
```bash
# Check status
git status

# Add all files
git add .

# Commit changes
git commit -m "Initial commit: Medical Hospital Management System - Ready for deployment"

# Push to remote
git push origin main
```

---

## 📸 Screenshots for Documentation

- [ ] Home page
- [ ] Login page
- [ ] Admin dashboard
- [ ] Patient list with search/sort
- [ ] Patient dashboard
- [ ] Appointment booking
- [ ] Error pages

---

## 👤 Test Sign-off

**Tester Name**: _______________________  
**Date**: _______________________  
**Signature**: _______________________  

**Overall Status**: ✅ PASS / ❌ FAIL

**Ready for Git Push**: ✅ YES / ❌ NO

**Notes**:
________________________________________________________________
________________________________________________________________
________________________________________________________________

