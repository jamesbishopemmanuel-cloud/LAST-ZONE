# LAST-ZONE Test Report

Repository: jamesbishopemmanuel-cloud/LAST-ZONE  
Branch: unity-migration  
Engine target: Unity 6.0.23f1  
Platform: Android ARM64

| Check | Status | Evidence |
|---|---|---|
| GitHub source commits | Passed | GitHub API returned commit SHAs |
| Unity source/project checks | Passed on baseline commit only | GitHub Actions run 53122640441 checked required files and the package manifest at commit bce1067; later touch-control commits have not been rerun through CI |\n| Unity import and C# compilation | Not run | Unity Editor build step was skipped because UNITY_LICENSE is not configured |
| C# compilation | Not run | Requires Unity Editor |
| Scene generation | Not run | Requires Unity Editor |
| Android APK build | Blocked | GitHub Actions detected no UNITY_LICENSE secret and skipped the Unity build step |
| Android device launch/gameplay | Not run | No APK/device evidence; touch controls need device validation |
| Performance profiling | Not run | No target-device profiler capture |\n| Mobile touch input source implementation | Committed; not runtime-tested | Joystick, touch camera drag and jump button wired to player/camera controllers |

A source commit or workflow definition is not proof of a successful Unity build.
