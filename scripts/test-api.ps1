param([string]$BaseUrl='http://localhost:5050/api',[string]$AdminToken)
if (!$AdminToken) { throw 'Pass -AdminToken from an Admin login. Or run scripts/test-auth.ps1.' }
$headers=@{Authorization="Bearer $AdminToken"}
$ErrorActionPreference='Stop'
function Request($Method,$Path,$Body=$null) {
 if ($null -eq $Body) { Invoke-RestMethod -Headers $headers -Method $Method -Uri "$BaseUrl/$Path" }
 else { Invoke-RestMethod -Headers $headers -Method $Method -Uri "$BaseUrl/$Path" -ContentType 'application/json' -Body ($Body | ConvertTo-Json) }
}
function ExpectStatus($Expected,$Method,$Path,$Body=$null) {
 try { Request $Method $Path $Body | Out-Null } catch {
  if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Expected) { Write-Host "PASS: $Method $Path -> $Expected"; return }
  throw
 }
 throw "Expected HTTP $Expected for $Method $Path"
}
$c=$null; $p=$null
try {
 $health=Request GET 'health'; if ($health.database -ne 'Connected') { throw 'Database not connected' }
 $name='Day2-Test-'+[guid]::NewGuid().ToString('N')
 $category=@{name=$name;description='Smoke test';isActive=$true}
 $c=Request POST 'categories' $category
 ExpectStatus 409 POST 'categories' $category
 $category.description='Updated'; $updated=Request PUT "categories/$($c.id)" $category
 if ($updated.description -ne 'Updated') { throw 'Category update failed' }
 $product=@{name='Smoke product';description='Demo';price=25.50;stock=2;categoryId=$c.id;isActive=$true}
 $invalid=$product.Clone();$invalid.price=-1;ExpectStatus 400 POST 'products' $invalid
 $invalid=$product.Clone();$invalid.categoryId=2147483647;ExpectStatus 400 POST 'products' $invalid
 $p=Request POST 'products' $product
 $product.price=30; $updated=Request PUT "products/$($p.id)" $product
 if ($updated.category -ne $name -or $updated.price -ne 30) { throw 'Product update or relationship failed' }
 $details=Request GET "products/$($p.id)"; if ($details.id -ne $p.id) { throw 'Product detail failed' }
 $details=Request GET "categories/$($c.id)"; if ($details.id -ne $c.id) { throw 'Category detail failed' }
 if (-not (@(Request GET 'products') | Where-Object {$_.id -eq $p.id})) { throw 'Product list failed' }
 if (-not (@(Request GET 'categories') | Where-Object {$_.id -eq $c.id})) { throw 'Category list failed' }
 ExpectStatus 409 DELETE "categories/$($c.id)"
 Request DELETE "products/$($p.id)" | Out-Null
 ExpectStatus 404 GET "products/$($p.id)"; $p=$null
 Request DELETE "categories/$($c.id)" | Out-Null
 ExpectStatus 404 GET "categories/$($c.id)"; $c=$null
 Write-Host 'PASS: API CRUD, validation and relationship checks'
} finally {
 if ($p) { try { Request DELETE "products/$($p.id)" | Out-Null } catch { Write-Warning "Cleanup product $($p.id) failed" } }
 if ($c) { try { Request DELETE "categories/$($c.id)" | Out-Null } catch { Write-Warning "Cleanup category $($c.id) failed" } }
}
