# Rebuild the multi-resolution Windows icon from a mirrored 32-unit earbud path.
Add-Type -AssemblyName System.Drawing
$sizes = 16,20,24,32,40,48,64,96,128,256
$images = foreach ($size in $sizes) {
    $bitmap = [Drawing.Bitmap]::new($size*4,$size*4)
    $g = [Drawing.Graphics]::FromImage($bitmap)
    $g.SmoothingMode = 'AntiAlias'
    $g.ScaleTransform($size/8.0,$size/8.0)
    $bud = [Drawing.Drawing2D.GraphicsPath]::new()
    $bud.AddBezier(3,11,0,5,6,1,12,4)
    $bud.AddBezier(12,4,15,5,15,11,12,12)
    $bud.AddLine(12,12,9,13)
    $bud.AddLine(9,13,9,26)
    $bud.AddBezier(9,26,9,29.5,4,29.5,4,26)
    $bud.AddLine(4,26,4,13)
    $bud.CloseFigure()
    $ink = [Drawing.ColorTranslator]::FromHtml('#092443')
    $fill = [Drawing.SolidBrush]::new($ink)
    $edge = [Drawing.Pen]::new($ink,4)
    $line = [Drawing.Pen]::new([Drawing.Color]::White,2.25)
    $edge.LineJoin = $line.LineJoin = 'Round'
    $accent = [Drawing.SolidBrush]::new([Drawing.ColorTranslator]::FromHtml('#38E5FF'))
    foreach ($side in 0,1) {
        if ($side) { $g.TranslateTransform(32,0); $g.ScaleTransform(-1,1) }
        $g.DrawPath($edge,$bud)
        $g.FillPath($fill,$bud)
        $g.DrawPath($line,$bud)
        $g.FillEllipse($accent,8.4,5.5,3.3,4.6)
    }
    $small = [Drawing.Bitmap]::new($size,$size)
    $canvas = [Drawing.Graphics]::FromImage($small)
    $canvas.InterpolationMode = 'HighQualityBicubic'
    $canvas.PixelOffsetMode = 'Half'
    $canvas.DrawImage($bitmap,0,0,$size,$size)
    $stream = [IO.MemoryStream]::new()
    $small.Save($stream,[Drawing.Imaging.ImageFormat]::Png)
    if ($size -eq 128) { [IO.File]::WriteAllBytes("$PSScriptRoot\AirSwitch.png",$stream.ToArray()) }
    ,$stream.ToArray()
    foreach ($resource in $stream,$canvas,$small,$bud,$edge,$line,$fill,$accent,$g,$bitmap) { $resource.Dispose() }
}
$writer = [IO.BinaryWriter]::new([IO.File]::Create("$PSScriptRoot\..\AirSwitch\AirSwitch.ico"))
try {
    $writer.Write([uint16]0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]$sizes.Count)
    $offset = 6+16*$sizes.Count
    for ($i=0;$i -lt $sizes.Count;$i++) {
        $writer.Write([byte]($sizes[$i]%256))
        $writer.Write([byte]($sizes[$i]%256))
        $writer.Write([uint16]0)
        $writer.Write([uint16]1)
        $writer.Write([uint16]32)
        $writer.Write([int]$images[$i].Length)
        $writer.Write([int]$offset)
        $offset += $images[$i].Length
    }
    foreach ($bytes in $images) { $writer.Write([byte[]]$bytes) }
} finally { $writer.Dispose() }
