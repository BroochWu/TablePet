set LUBAN_DLL=Tools\Luban\Luban.dll
set CONF_ROOT=_Excels

dotnet %LUBAN_DLL% ^
    -t client ^
    -c cs-simple-json ^
    -d json  ^
    --conf luban.conf ^
    -x outputCodeDir=..\Client\TablePet\Assets\Scripts\Luban\Output\CSharp ^
    -x outputDataDir=..\Client\TablePet\Assets\StreamingAssets\Luban\Output\Json

pause