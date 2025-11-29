Add-Type -AssemblyName System.Drawing

# Create a 256x256 bitmap
$bitmap = New-Object System.Drawing.Bitmap 256, 256
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias

# Fill background with gaming purple/blue gradient
$startColor = [System.Drawing.Color]::FromArgb(138, 43, 226)
$endColor = [System.Drawing.Color]::FromArgb(72, 61, 139)
$rect = New-Object System.Drawing.Rectangle 0, 0, 256, 256
$gradientBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, $startColor, $endColor, 45.0

$graphics.FillRectangle($gradientBrush, 0, 0, 256, 256)

# Draw a game controller shape (simplified)
$controllerPen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), 8
$graphics.DrawEllipse($controllerPen, 60, 100, 50, 50)
$graphics.DrawEllipse($controllerPen, 145, 100, 50, 50)
$graphics.DrawLine($controllerPen, 110, 125, 145, 125)

# Draw OMNIA text
$font = New-Object System.Drawing.Font 'Arial', 32, ([System.Drawing.FontStyle]::Bold)
$textBrush = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
$graphics.DrawString('OMNIA', $font, $textBrush, 50, 180)

# Save as PNG
$pngPath = 'C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Assets\omnia_icon.png'
$bitmap.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png)

# Convert to ICO
$icon = [System.Drawing.Icon]::FromHandle($bitmap.GetHicon())
$icoPath = 'C:\Users\thebr\OneDrive\Desktop\OMNIA\OMNIA\Assets\omnia.ico'
$stream = [System.IO.File]::Create($icoPath)
$icon.Save($stream)
$stream.Close()

$graphics.Dispose()
$bitmap.Dispose()

Write-Host "Icon created successfully:"
Write-Host "PNG: $pngPath"
Write-Host "ICO: $icoPath"
