param([string]$BaseUrl='http://localhost:5050/api')
$ErrorActionPreference='Stop'
function Invoke-CartApi($Method,$Path,$Body=$null,$Token=''){$p=@{Method=$Method;Uri="$BaseUrl/$Path"};if($Token){$p.Headers=@{Authorization="Bearer $Token"}};if($null -ne $Body){$p.ContentType='application/json';$p.Body=$Body|ConvertTo-Json};Invoke-RestMethod @p}
function Expect($Status,$Method,$Path,$Body=$null,$Token=''){try{Invoke-CartApi $Method $Path $Body $Token|Out-Null}catch{if($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Status){Write-Host "PASS $Method $Path -> $Status";return};throw};throw "Expected $Status for $Path"}
function Check($Condition,$Message){if(!$Condition){throw $Message};Write-Host "PASS: $Message"}
$s=Read-Host 'Enter sample Admin password' -AsSecureString;$ptr=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($s);try{$pass=[Runtime.InteropServices.Marshal]::PtrToStringBSTR($ptr)}finally{[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($ptr)}
$a=Invoke-CartApi POST 'auth/login' @{email='admin@example.test';password=$pass};Remove-Variable pass
function NewCustomer{$email='day4-'+[guid]::NewGuid().ToString('N')+'@example.test';$password=[guid]::NewGuid().ToString('N')+'Aa!9';Invoke-CartApi POST 'auth/register' @{name='Day4 Test Customer';email=$email;password=$password}|Out-Null;Invoke-CartApi POST 'auth/login' @{email=$email;password=$password}}
$u=NewCustomer;$v=NewCustomer;$c=$null;$p=$null
try {
 $tag='Day4-'+[guid]::NewGuid().ToString('N');$c=Invoke-CartApi POST 'categories' @{name=$tag;description='Smoke';isActive=$true} $a.token
 $p=Invoke-CartApi POST 'products' @{name=$tag;description='Smoke';price=25.5;stock=5;categoryId=$c.id;isActive=$true} $a.token
 $page=Invoke-CartApi GET "products/search?keyword=$tag&categoryId=$($c.id)&minPrice=25&maxPrice=26&sort=priceDesc&page=1&pageSize=1";Check ($page.total -eq 1 -and $page.items[0].id -eq $p.id) 'Search filters and page'
 $page=Invoke-CartApi GET "products/search?keyword=$tag&page=2&pageSize=1";Check ($page.total -eq 1 -and @($page.items).Count -eq 0) 'Pagination second page'
 Expect 400 GET 'products/search?page=0';Expect 401 GET 'cart';Expect 403 GET 'cart' $null $a.token
 $body=@{productId=$p.id;quantity=0};Expect 400 POST 'cart/items' $body $u.token;$body.quantity=-1;Expect 400 POST 'cart/items' $body $u.token;$body.quantity=6;Expect 409 POST 'cart/items' $body $u.token
 $body.quantity=2;$cart=Invoke-CartApi POST 'cart/items' $body $u.token;Check ($cart.itemCount -eq 2 -and $cart.total -eq 51) 'Add and subtotal'
 $body.quantity=1;$cart=Invoke-CartApi POST 'cart/items' $body $u.token;Check ($cart.itemCount -eq 3 -and @($cart.items).Count -eq 1 -and $cart.total -eq 76.5) 'Duplicate merge'
 $other=Invoke-CartApi GET 'cart' $null $v.token;Check ($other.itemCount -eq 0) 'Customer isolation';Expect 404 PUT "cart/items/$($p.id)" @{quantity=1} $v.token
 Expect 409 PUT "cart/items/$($p.id)" @{quantity=6} $u.token
 $cart=Invoke-CartApi PUT "cart/items/$($p.id)" @{quantity=4} $u.token;Check ($cart.total -eq 102 -and $cart.itemCount -eq 4) 'Update and total'
 $cart=Invoke-CartApi GET 'cart' $null $u.token;Check ($cart.itemCount -eq 4) 'Persistent cart read'
 $cart=Invoke-CartApi DELETE "cart/items/$($p.id)" $null $u.token;Check ($cart.itemCount -eq 0 -and $cart.total -eq 0) 'Remove item'
 Write-Host 'PASS: Day 4 catalogue, cart CRUD, stock, totals and customer isolation'
}finally{if($p){try{Invoke-CartApi DELETE "cart/items/$($p.id)" $null $u.token|Out-Null}catch{};try{Invoke-CartApi DELETE "products/$($p.id)" $null $a.token|Out-Null}catch{Write-Warning 'Product cleanup failed'}};if($c){try{Invoke-CartApi DELETE "categories/$($c.id)" $null $a.token|Out-Null}catch{Write-Warning 'Category cleanup failed'}}}

