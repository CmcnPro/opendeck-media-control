Add-Type -AssemblyName System.Drawing
$names = 'play','pause','stop','forward','rewind','previous','next'
foreach ($name in $names) {
  $bmp = New-Object Drawing.Bitmap 144,144
  $g = [Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
  $g.Clear([Drawing.Color]::FromArgb(30,48,72))
  $b = [Drawing.Brushes]::White
  function Triangle($a,$b2,$c,$d,$e,$f) {
    $pts = [Drawing.Point[]]@([Drawing.Point]::new($a,$b2),[Drawing.Point]::new($c,$d),[Drawing.Point]::new($e,$f))
    $g.FillPolygon($b,$pts)
  }
  switch ($name) {
    'play' { Triangle 46 28 46 116 110 72 }
    'pause' { $g.FillRectangle($b,42,32,21,80); $g.FillRectangle($b,81,32,21,80) }
    'stop' { $g.FillRectangle($b,40,40,64,64) }
    'forward' { Triangle 22 35 22 109 72 72; Triangle 72 35 72 109 122 72 }
    'rewind' { Triangle 122 35 122 109 72 72; Triangle 72 35 72 109 22 72 }
    'next' { Triangle 31 32 31 112 97 72; $g.FillRectangle($b,99,32,14,80) }
    'previous' { Triangle 113 32 113 112 47 72; $g.FillRectangle($b,31,32,14,80) }
  }
  $g.Dispose()
  $bmp.Save((Join-Path $PSScriptRoot "plugin\com.local.mediacontrol.sdPlugin\icons\$name.png"),[Drawing.Imaging.ImageFormat]::Png)
  $bmp.Dispose()
}
