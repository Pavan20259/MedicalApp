# Run this in Package Manager Console after opening solution

Write-Host "Installing NuGet Packages..." -ForegroundColor Green

Update-Package -reinstall

Write-Host "`n========================================" -ForegroundColor Cyan
Write-Host "Packages installed successfully!" -ForegroundColor Green
Write-Host "========================================`n" -ForegroundColor Cyan

Write-Host "Now run these commands:`n" -ForegroundColor Yellow
Write-Host "  Enable-Migrations" -ForegroundColor White
Write-Host "  Update-Database`n" -ForegroundColor White

Write-Host "Then press F5 to run the application!" -ForegroundColor Green
