# Local server for the game: only this computer can open it
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'game'))
$port = 5190; $l = $null
while ($port -lt 5210) {
  $l = New-Object Net.HttpListener; $l.Prefixes.Add("http://localhost:$port/")
  try { $l.Start(); break } catch { $l = $null; $port++ }
}
if (-not $l) { Write-Host 'No free port'; exit 1 }
$types = @{ '.html' = 'text/html; charset=utf-8'; '.js' = 'text/javascript' }
Write-Host "Pharos: http://localhost:$port/  (close this window to stop the game)"
if (-not $env:PHAROS_NOOPEN) { Start-Process "http://localhost:$port/" }
while ($l.IsListening) {
  $c = $l.GetContext()
  try {
    $rel = [Uri]::UnescapeDataString($c.Request.Url.AbsolutePath).TrimStart('/'); if (-not $rel) { $rel = 'index.html' }
    $f = [IO.Path]::GetFullPath((Join-Path $root $rel))
    if ($f.StartsWith($root + '\') -and [IO.File]::Exists($f)) {
      $b = [IO.File]::ReadAllBytes($f); $t = $types[[IO.Path]::GetExtension($f)]; if (-not $t) { $t = 'application/octet-stream' }
      $c.Response.ContentType = $t; $c.Response.ContentLength64 = $b.Length; $c.Response.OutputStream.Write($b, 0, $b.Length)
    } else { $c.Response.StatusCode = 404 }
  } catch { } finally { try { $c.Response.Close() } catch { } }
}
