param([string]$BaseUrl='http://localhost:5050/api')
$ErrorActionPreference='Stop'
function Invoke-OrderApi($Method,$Path,$Body=$null,$Token=''){$p=@{Method=$Method;Uri="$BaseUrl/$Path"};if($Token){$p.Headers=@{Authorization="Bearer $Token"}};if($null -ne $Body){$p.ContentType='application/json';$p.Body=$Body|ConvertTo-Json -Depth 8};Invoke-RestMethod @p}
function Expect($Status,$Method,$Path,$Body=$null,$Token=''){try{Invoke-OrderApi $Method $Path $Body $Token|Out-Null}catch{if($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Status){Write-Host "PASS $Method $Path -> $Status";return};throw};throw "Expected $Status for $Path"}
function Check($Condition,$Message){if(!$Condition){throw $Message};Write-Host "PASS: $Message"}
$s=Read-Host 'Enter sample Admin password' -AsSecureString;$ptr=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($s);try{$pass=[Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)}finally{[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)}
$a=Invoke-OrderApi POST 'auth/login' @{email='admin@example.test';password=$pass};Remove-Variable pass
function NewCustomer{$email='day5-'+[guid]::NewGuid().ToString('N')+'@example.test';$password=[guid]::NewGuid().ToString('N')+'Aa!9';Invoke-OrderApi POST 'auth/register' @{name='Day5 Test Customer';email=$email;password=$password}|Out-Null;Invoke-OrderApi POST 'auth/login' @{email=$email;password=$password}}
$u=NewCustomer;$v=NewCustomer;$c=$null;$p=$null
try {
 $tag='Day5-Test-'+[guid]::NewGuid().ToString('N');$c=Invoke-OrderApi POST 'categories' @{name=$tag;description='Smoke test';isActive=$true} $a.token
 $p=Invoke-OrderApi POST 'products' @{name=$tag;description='Smoke test';price=25.5;stock=5;categoryId=$c.id;isActive=$true} $a.token
 $body=@{deliveryAddress='123 Test Street, Chennai, 600001';paymentMethod='DemoCard';simulateFailure=$false}
 Expect 401 GET 'orders';Expect 403 GET 'orders' $null $a.token;Expect 403 GET 'admin/orders' $null $u.token
 Expect 400 POST 'orders/checkout' $body $u.token
 Invoke-OrderApi POST 'cart/items' @{productId=$p.id;quantity=2} $u.token|Out-Null
 $body.simulateFailure=$true;Expect 409 POST 'orders/checkout' $body $u.token
 $cart=Invoke-OrderApi GET 'cart' $null $u.token;$product=Invoke-OrderApi GET "products/$($p.id)"; $history=@((Invoke-OrderApi GET 'orders' $null $u.token) | Where-Object { $null -ne $_ })
 Check ($cart.itemCount -eq 2 -and $product.stock -eq 5 -and $history.Count -eq 0) 'Payment failure rolls back cart, stock and order'
 $body.simulateFailure=$false;$order=Invoke-OrderApi POST 'orders/checkout' $body $u.token
 Check ($order.totalAmount -eq 51 -and $order.items[0].unitPrice -eq 25.5 -and $order.paymentStatus -eq 'Paid') 'Order, captured price and simulated payment'
 $cart=Invoke-OrderApi GET 'cart' $null $u.token;$product=Invoke-OrderApi GET "products/$($p.id)";Check ($cart.itemCount -eq 0 -and $product.stock -eq 3) 'Cart emptied and inventory reduced'
 $history=@((Invoke-OrderApi GET 'orders' $null $u.token) | Where-Object { $null -ne $_ });Check ($history.Count -eq 1 -and $history[0].orderId -eq $order.orderId) 'Order history'
 $other=@((Invoke-OrderApi GET 'orders' $null $v.token) | Where-Object { $null -ne $_ });Check ($other.Count -eq 0) 'Order isolation';Expect 404 GET "orders/$($order.orderId)" $null $v.token;Expect 404 POST "orders/$($order.orderId)/cancel" @{} $v.token
 # Change the product price, verify historical price stays the same.
 Invoke-OrderApi PUT "products/$($p.id)" @{name=$tag;description='Smoke test';price=30;stock=3;categoryId=$c.id;isActive=$true} $a.token|Out-Null
 $details=Invoke-OrderApi GET "orders/$($order.orderId)" $null $u.token;Check ($details.items[0].unitPrice -eq 25.5 -and $details.totalAmount -eq 51) 'Historical prices preserved'
 $cancelled=Invoke-OrderApi POST "orders/$($order.orderId)/cancel" @{} $u.token; $product=Invoke-OrderApi GET "products/$($p.id)";Check ($cancelled.orderStatus -eq 'Cancelled' -and $cancelled.paymentStatus -eq 'Refunded' -and $product.stock -eq 5) 'Cancellation restores inventory and simulates refund';Expect 409 POST "orders/$($order.orderId)/cancel" @{} $u.token
 Invoke-OrderApi POST 'cart/items' @{productId=$p.id;quantity=1} $u.token|Out-Null
 # Lower stock after cart addition, verify checkout rejection.
 Invoke-OrderApi PUT "products/$($p.id)" @{name=$tag;description='Smoke test';price=30;stock=0;categoryId=$c.id;isActive=$true} $a.token|Out-Null
 Expect 409 POST 'orders/checkout' $body $u.token
 Invoke-OrderApi PUT "products/$($p.id)" @{name=$tag;description='Smoke test';price=30;stock=5;categoryId=$c.id;isActive=$true} $a.token|Out-Null
 $order2=Invoke-OrderApi POST 'orders/checkout' $body $u.token;Expect 403 PUT "admin/orders/$($order2.orderId)/status" @{status='Shipped'} $u.token
 $shipped=Invoke-OrderApi PUT "admin/orders/$($order2.orderId)/status" @{status='Shipped'} $a.token;Check ($shipped.orderStatus -eq 'Shipped') 'Admin status update';Expect 409 POST "orders/$($order2.orderId)/cancel" @{} $u.token
 $delivered=Invoke-OrderApi PUT "admin/orders/$($order2.orderId)/status" @{status='Delivered'} $a.token;Check ($delivered.orderStatus -eq 'Delivered') 'Delivered status'
 Write-Host 'PASS: Day 5 checkout, rollback, payment, order ownership, inventory and cancellation.'
}finally{if($p){try{Invoke-OrderApi DELETE "cart/items/$($p.id)" $null $u.token|Out-Null}catch{};try{$last=Invoke-OrderApi GET "products/$($p.id)";Invoke-OrderApi PUT "products/$($p.id)" @{name=$tag;description='Day5 test fixture';price=$last.price;stock=$last.stock;categoryId=$c.id;isActive=$false} $a.token|Out-Null}catch{Write-Warning 'Test product deactivation failed.'}};if($c){try{Invoke-OrderApi PUT "categories/$($c.id)" @{name=$tag;description='Day5 test fixture';isActive=$false} $a.token|Out-Null}catch{Write-Warning 'Test category deactivation failed.'}};Write-Host 'Synthetic test accounts and order records retained for SQL verification.'}
