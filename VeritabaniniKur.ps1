param(
    [string]$Server = "ENSAR\SQLENSAR"
)

[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$sqlDir = Join-Path $PSScriptRoot "sql"
$scripts = @(
    "01_VeritabaniVeTablolar.sql",
    "02_VeriAktarimiVeSeed.sql",
    "03_IndexlerVeTriggerlar.sql",
    "04_StoredProcedures.sql",
    "05_OzelSorgular.sql",
    "06_DogrulamaTestleri.sql"
)

$conn = New-Object System.Data.SqlClient.SqlConnection("Data Source=$Server;Initial Catalog=master;Integrated Security=True;TrustServerCertificate=True;")
$conn.Open()

foreach ($file in $scripts) {
    $fullPath = Join-Path $sqlDir $file
    Write-Host ">>> Calistiriliyor: $file" -ForegroundColor Cyan
    $content = [System.IO.File]::ReadAllText($fullPath, [System.Text.Encoding]::UTF8)
    $batches = [System.Text.RegularExpressions.Regex]::Split($content, "^\s*GO\s*$", [System.Text.RegularExpressions.RegexOptions]::Multiline -bor [System.Text.RegularExpressions.RegexOptions]::IgnoreCase)
    foreach ($batch in $batches) {
        $trimmed = $batch.Trim()
        if ($trimmed.Length -eq 0) { continue }
        $cmd = $conn.CreateCommand()
        $cmd.CommandText = $trimmed
        [void]$cmd.ExecuteNonQuery()
    }
}

$conn.Close()
Write-Host ""
Write-Host "[BASARILI] eticaretsql_vtys veritabani kuruldu." -ForegroundColor Green
