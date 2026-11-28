param(
	[string] $Source,
	[string] $Destination
)

Add-Type -AssemblyName System.Drawing

$bitmap = [System.Drawing.Bitmap]::new($Source)
$icon = [System.Drawing.Icon]::FromHandle($bitmap.GetHicon())
$stream = [System.IO.File]::Create($Destination)

try {
	$icon.Save($stream)
}
finally {
	$stream.Dispose()
	$icon.Dispose()
	$bitmap.Dispose()
}
