dotnet publish
Copy-Item .\bin\Release\net10.0-windows\win-x64\publish\taskbar_shot.exe .
Remove-Item .\bin -Recurse -Force
Remove-Item .\obj -Recurse -Force
