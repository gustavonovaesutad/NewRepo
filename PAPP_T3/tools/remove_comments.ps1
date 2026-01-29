$patterns = @('*.cs','*.cshtml','*.js','*.css')
$files = Get-ChildItem -Recurse -Include $patterns -File
foreach ($f in $files) {
    try {
        $text = Get-Content $f.FullName -Raw -ErrorAction Stop
    } catch {
        Write-Output "Failed to read $($f.FullName): $_"
        continue
    }
    $orig = $text
    $text = [regex]::Replace($text, '@\*.*?\*@', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    $text = [regex]::Replace($text, '/\*.*?\*/', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    $text = [regex]::Replace($text, '<!--.*?-->', '', [System.Text.RegularExpressions.RegexOptions]::Singleline)
    # remove lines that are only // comments
    $text = [regex]::Replace($text, '^\s*//.*$', '', [System.Text.RegularExpressions.RegexOptions]::Multiline)
    # remove inline // comments but avoid URLs like http:// by ensuring not preceded by ':'
    $text = [regex]::Replace($text, '(?<!:)//.*$', '', [System.Text.RegularExpressions.RegexOptions]::Multiline)
    if ($text -ne $orig) {
        try {
            Set-Content -NoNewline -Encoding UTF8 $f.FullName $text -ErrorAction Stop
            Write-Output "Processed $($f.FullName)"
        } catch {
            Write-Output "Failed to write $($f.FullName): $_"
        }
    }
}
Write-Output 'Done.'
