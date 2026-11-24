$adb = 'M:\qz_unity_exe\build\WindowsEditor\x64\Release\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
$d = 'emulator-5554'
function p($k) {
    $v = & $adb -s $d shell getprop $k
    Write-Host ("{0}`t{1}" -f $k, $v.Trim())
}
p 'ro.product.cpu.abi'
p 'ro.product.cpu.abilist'
p 'ro.build.version.sdk'
p 'ro.build.version.release'
p 'ro.product.model'
p 'ro.hardware'
p 'ro.enable.native.bridge'
p 'ro.dalvik.vm.native.bridge'
Write-Host '--- houdini ---'
& $adb -s $d shell "ls /system/lib64/libhoudini.so /system/lib/libhoudini.so /system/bin/houdini 2>/dev/null; echo ---arm-dir---; ls /system/lib/arm 2>/dev/null | head; echo ---packages---; pm list packages | grep -i unity"
Write-Host '--- netease ---'
Get-ChildItem 'C:\Program Files\Netease','D:\Program Files\Netease','C:\Program Files\MuMuNxVbox' -ErrorAction SilentlyContinue | Select-Object FullName
