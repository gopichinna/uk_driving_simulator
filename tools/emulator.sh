#!/bin/bash
# Android emulator on this Mac (no window): for testing when the real phone is not connected.
#   tools/emulator.sh start            boot the virtual phone (landscape 1600x720, software graphics: slow but stable)
#   tools/emulator.sh install          install unity/Builds/Android/LToLocal.apk
#   tools/emulator.sh run [extras...]  start the game, e.g.  run --es screen freedrive --es view cockpit
#   tools/emulator.sh shot FILE.png    screenshot
#   tools/emulator.sh stop
# Installed with Unity's bundled sdkmanager into ~/Library/Android/sdk (system image android-34 google_apis arm64-v8a, AVD "ltl_phone").
# The hardware GPU mode hangs on Vulkan with this Unity build, so the emulator uses swiftshader (CPU).
R=$HOME/Library/Android/sdk; A=$R/platform-tools/adb; E=emulator-5554
export ANDROID_SDK_ROOT=$R ANDROID_HOME=$R
cd "$(dirname "$0")/.."
case "$1" in
  start)
    mkdir -p /private/tmp/claude-501/emu
    nohup $R/emulator/emulator -avd ltl_phone -no-window -no-audio -no-boot-anim -gpu swiftshader_indirect -no-snapshot -netdelay none -netspeed full > /private/tmp/claude-501/emu/emu.log 2>&1 &
    for i in $(seq 1 80); do $A -s $E shell getprop sys.boot_completed 2>/dev/null | grep -q 1 && break; sleep 5; done
    $A -s $E shell wm size 720x1600; $A -s $E shell wm density 280; $A -s $E shell settings put system accelerometer_rotation 0; echo ready ;;
  install) $A -s $E install -r unity/Builds/Android/LToLocal.apk ;;
  run) shift; $A -s $E shell am force-stop com.ltolocal.app; $A -s $E shell am start -n com.ltolocal.app/com.unity3d.player.UnityPlayerGameActivity "$@" ;;
  shot) $A -s $E exec-out screencap -p > "$2" ;;
  tap) $A -s $E shell input tap "$2" "$3" ;;
  stop) $A -s $E emu kill ;;
  *) sed -n 2,9p "$0" ;;
esac
