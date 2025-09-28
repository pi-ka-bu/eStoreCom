# Test API endpoints for the Catalog service
$baseUrl = "https://localhost:7001"

Write-Host "=== Testing Catalog API ===" -ForegroundColor Green
Write-Host

# Test 1: Get all products
Write-Host "Test 1: Getting all products..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/v1/Products" -Method Get -ContentType "application/json" -SkipCertificateCheck
    Write-Host "Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Content: $($response.Content)" -ForegroundColor Gray
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host

# Test 2: Create a test product
Write-Host "Test 2: Creating a test product..." -ForegroundColor Yellow
$product = @{
    name = "Test Product"
    description = "Test Description"
    price = 19.99
    sku = "TEST-001"
    initialQuantity = 5
    reorderLevel = 2
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/v1/Products" -Method Post -ContentType "application/json" -Body $product -SkipCertificateCheck
    Write-Host "Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Content: $($response.Content)" -ForegroundColor Gray
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host

# Test 3: Add stock to the product
Write-Host "Test 3: Adding stock to product..." -ForegroundColor Yellow
$stockRequest = @{
    quantity = 10
    reason = "Test adding stock"
} | ConvertTo-Json

try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/v1/Products/1/stock/add" -Method Post -ContentType "application/json" -Body $stockRequest -SkipCertificateCheck
    Write-Host "Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Content: $($response.Content)" -ForegroundColor Gray
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}
Write-Host

# Test 4: Get the product again to verify stock update
Write-Host "Test 4: Verifying stock update..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "$baseUrl/api/v1/Products/1" -Method Get -ContentType "application/json" -SkipCertificateCheck
    Write-Host "Status: $($response.StatusCode)" -ForegroundColor Green
    Write-Host "Content: $($response.Content)" -ForegroundColor Gray
} catch {
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
}

Write-Host
Write-Host "=== All tests completed ===" -ForegroundColor Green
