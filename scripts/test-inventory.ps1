param([string]$BaseUrl='http://localhost:5050/api')
$ErrorActionPreference='Stop'
function Invoke-InventoryApi($Method,$Path,$Body=$null,$Token=''){$p=@{Method=$Method;Uri="$BaseUrl/$Path"};if($Token){$p.Headers=@{Authorization="Bearer $Token"}};if($null -ne $Body){$p.ContentType='application/json';$p.Body=$Body|ConvertTo-Json -Depth 8};Invoke-RestMethod @p}
function Expect($Status,$Method,$Path,$Body=$null,$Token=''){try{Invoke-InventoryApi $Method $Path $Body $Token|Out-Null}catch{if($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Status){Write-Host "PASS $Method $Path -> $Status";return};throw};throw "Expected $Status for $Path"}
function Check($Condition,$Message){if(!$Condition){throw $Message};Write-Host "PASS: $Message"}
$s=Read-Host 'Enter sample Admin password' -AsSecureString;$ptr=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($s);try{$pass=[Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)}finally{[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)}
$a=Invoke-InventoryApi POST 'auth/login' @{email='admin@example.test';password=$pass};Remove-Variable pass
$tag='Day6-Test-'+[guid]::NewGuid().ToString('N');$email=$tag+'@example.test';$pw=[guid]::NewGuid().ToString('N')+'Aa!9';Invoke-InventoryApi POST 'auth/register' @{name='Day6 Test Customer';email=$email;password=$pw}|Out-Null;$u=Invoke-InventoryApi POST 'auth/login' @{email=$email;password=$pw};Remove-Variable pw
$c=$null;$p=$null
try {
 Expect 401 GET 'admin/inventory';Expect 401 GET 'admin/dashboard/summary';Expect 403 GET 'admin/inventory' $null $u.token;Expect 403 GET 'admin/dashboard/summary' $null $u.token
 $c=Invoke-InventoryApi POST 'categories' @{name=$tag;description='Day6 test';isActive=$true} $a.token
 $p=Invoke-InventoryApi POST 'products' @{name=$tag;description='Day6 test';price=25;stock=5;categoryId=$c.id;isActive=$true} $a.token
 function GetStock {
    $row = @(foreach ($item in (Invoke-InventoryApi GET 'admin/inventory' $null $a.token)) {
        if ($item.productId -eq $p.id) { $item }
    })
    if ($row.Count -ne 1) { throw 'Expected one inventory row' }
    $product = Invoke-InventoryApi GET "products/$($p.id)"
    $stock = [int]($row[0].availableStock)
    Write-Host "DEBUG: Inventory=$stock, Product=$($product.stock)"
    Check ($stock -eq $product.stock) 'Products and Inventory match'
    return $stock
 }
 # Check writes use Write-Host, not pipeline output.
 Check ((GetStock) -eq 5) 'New product inventory created'
 Expect 403 POST "admin/inventory/$($p.id)/adjust" @{quantity=1} $u.token;Expect 400 POST "admin/inventory/$($p.id)/adjust" @{quantity=0} $a.token;Expect 409 POST "admin/inventory/$($p.id)/adjust" @{quantity=-6} $a.token
 Invoke-InventoryApi POST "admin/inventory/$($p.id)/adjust" @{quantity=-5} $a.token|Out-Null;Check ((GetStock) -eq 0) 'Out of stock';Check (@((Invoke-InventoryApi GET 'admin/inventory/out-of-stock' $null $a.token)|Where-Object {$_.productId -eq $p.id}).Count -eq 1) 'Out of stock report'
 Invoke-InventoryApi POST "admin/inventory/$($p.id)/adjust" @{quantity=5} $a.token|Out-Null;Check (@((Invoke-InventoryApi GET 'admin/inventory/low-stock' $null $a.token)|Where-Object {$_.productId -eq $p.id}).Count -eq 1) 'Low stock report'
 $before=Invoke-InventoryApi GET 'admin/dashboard/summary' $null $a.token
 Invoke-InventoryApi POST 'cart/items' @{productId=$p.id;quantity=2} $u.token|Out-Null
 $body=@{deliveryAddress='123 Test Street, Chennai, 600001';paymentMethod='DemoCard';simulateFailure=$true};Expect 409 POST 'orders/checkout' $body $u.token;Check ((GetStock) -eq 5) 'Rollback keeps stock synchronized'
 $body.simulateFailure=$false;$o=Invoke-InventoryApi POST 'orders/checkout' $body $u.token;Check ((GetStock) -eq 3) 'Checkout reduces both stocks'
 $after=Invoke-InventoryApi GET 'admin/dashboard/summary' $null $a.token;Check ($after.totalSales -eq ($before.totalSales+50) -and $after.totalOrders -eq ($before.totalOrders+1)) 'Dashboard sales and order count';Check (@($after.productSales|Where-Object {$_.productId -eq $p.id -and $_.sales -eq 50}).Count -eq 1) 'Product-wise sales'
 Invoke-InventoryApi POST "orders/$($o.orderId)/cancel" @{} $u.token|Out-Null;Check ((GetStock) -eq 5) 'Cancellation restores both stocks';$after=Invoke-InventoryApi GET 'admin/dashboard/summary' $null $a.token;Check ($after.totalSales -eq $before.totalSales) 'Refund excluded from sales'
 Write-Host 'PASS: Day 6 inventory, dashboard, authorization and order consistency.'
}finally{if($p){try{$last=Invoke-InventoryApi GET "products/$($p.id)";Invoke-InventoryApi PUT "products/$($p.id)" @{name=$tag;description='Day6 test fixture';price=$last.price;stock=$last.stock;categoryId=$c.id;isActive=$false} $a.token|Out-Null}catch{Write-Warning 'Fixture deactivation failed.'}};if($c){try{Invoke-InventoryApi PUT "categories/$($c.id)" @{name=$tag;description='Day6 test fixture';isActive=$false} $a.token|Out-Null}catch{Write-Warning 'Category deactivation failed.'}};Write-Host 'Synthetic test records retained for verification.'}


