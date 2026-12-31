# Code signing policy

**Status: unsigned.** EMMA DiskHealth has not yet been accepted by SignPath Foundation. Existing executables are unsigned. This project is preparing an application. The intended attribution, effective only after acceptance and verified signing, is:

> Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

## Responsibilities

[alex211JENACHE](https://github.com/alex211JENACHE) is the repository owner, author, reviewer of external changes and designated release approver. External contributions require maintainer review before merge. All team members must use MFA on GitHub and SignPath. Signing is restricted to this project's own reviewed source and build scripts. No keys belong in the repository.

## Release controls

Use the Windows workflow on main. Check the source revision, dependency pins, test results and product metadata before approving each request manually in SignPath. Approve the application first, then the installer containing the signed application. Verify both signatures, embedded payload and checksums before publishing a new release. Never silently replace older unsigned assets. Report unexpected binaries via [GitHub](https://github.com/alex211JENACHE/EMMA-DISKHEALTH/issues) without including personal data.

## Privacy policy

The application and installer do not transmit data to network services. They read local Windows storage information. Settings and recent disk history are stored under HKCU\Software\EMMA DiskHealth. Reports are written only to a location selected by the user. Reports may contain device models, drive letters and diagnostic information. No analytics, cloud sync or automatic update checks are included. Windows may independently check downloaded files or signatures. GitHub hosts the source and downloads under its own [privacy statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement).

## Removal

Exit EMMA from the tray, then uninstall EMMA DiskHealth in Windows Settings → Apps. Portable users should disable Start with Windows before deleting the executable. The installed setup copy and local settings/history may remain after removal. Exported reports remain wherever you saved them.
