param([string]$BaseUrl='http://localhost:5050/api')
$ErrorActionPreference='Stop'
function Request($Method,$Path,$Body=$null,$Token='') {
 $params=@{Method=$Method;Uri="$BaseUrl/$Path"}; if($Token){$params.Headers=@{Authorization="Bearer $Token"}}; if($null -ne $Body){$params.ContentType='application/json';$params.Body=$Body|ConvertTo-Json}; Invoke-RestMethod @params
}
function Expect($Status,$Method,$Path,$Body=$null,$Token='') {
 try { Request $Method $Path $Body $Token | Out-Null } catch { if($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq $Status){Write-Host "PASS $Method $Path -> $Status";return};throw }; throw "Expected $Status for $Path"
}
function Secret($prompt){$s=Read-Host $prompt -AsSecureString; $b=[Runtime.InteropServices.Marshal]::SecureStringToBSTR($s);try{[Runtime.InteropServices.Marshal]::PtrToStringBSTR($b)}finally{[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($b)}}
$adminPass=Secret 'Enter sample Admin password';$customerPass=Secret 'Enter sample Customer password'
$admin=Request POST 'auth/login' @{email='admin@example.test';password=$adminPass};$customer=Request POST 'auth/login' @{email='customer@example.test';password=$customerPass}
if($admin.user.role -ne 'Admin' -or $customer.user.role -ne 'Customer'){throw 'Role mismatch'}
$email='day3-'+[guid]::NewGuid().ToString('N')+'@example.test';$pass=[guid]::NewGuid().ToString('N')+'Aa!9'
$registration=@{name='Day3 Smoke Customer';email=$email;password=$pass;role='Admin'}
$new=Request POST 'auth/register' $registration;if($new.role -ne 'Customer'){throw 'Registration role escalation'}
Expect 409 POST 'auth/register' $registration
Expect 400 POST 'auth/register' @{name='X';email='bad';password='short'}
Expect 401 POST 'auth/login' @{email=$email;password='wrong'}
$login=Request POST 'auth/login' @{email=$email;password=$pass};if((Request GET 'auth/me' $null $login.token).email -ne $email){throw 'Profile mismatch'}
Expect 401 GET 'auth/me';Expect 401 GET 'auth/me' $null 'invalid.jwt.token'
Expect 403 GET 'auth/admin' $null $customer.token;Expect 403 GET 'auth/customer' $null $admin.token
Request GET 'auth/admin' $null $admin.token|Out-Null;Request GET 'auth/customer' $null $customer.token|Out-Null
$body=@{name='Forbidden test';description='';isActive=$true}
Expect 401 POST 'categories' $body;Expect 403 POST 'categories' $body $customer.token
Expect 403 POST 'products' @{name='Forbidden';price=10;stock=1;categoryId=1;description='';isActive=$true} $customer.token
& "$PSScriptRoot/test-api.ps1" -BaseUrl $BaseUrl -AdminToken $admin.token
Write-Host "PASS: Authentication, role restrictions and Admin catalogue CRUD. Test customer retained for SQL verification: $email"
