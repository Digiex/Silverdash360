# Problems and ideas

Problems and feature requests go to [GitHub Issues](https://github.com/Digiex/Silverdash360/issues), where they're kept track of until they're fixed or done. You need a GitHub account, which is free. For questions and talk about Silverdash360, there's the [Silverdash360 thread on Digiex](https://digiex.net/threads/silverdash360-homebrew-xbox-360-dashboard.20103/).

Before you open one, look through the [open issues](https://github.com/Digiex/Silverdash360/issues) in case it's there already. A 👍 on an issue says you'd like it too, and a comment can add what's different for you.

## Reporting a problem

See [Troubleshooting](troubleshooting.md) first. If it's not there, [report the problem](https://github.com/Digiex/Silverdash360/issues/new?template=bug_report.yml). The form asks for:

- **What happened**, and what you expected instead.
- **How to make it happen**: the section, page or title, and the buttons you pressed.
- **The version**: **Version** in settings, such as `1.0.0, build 700 (commit 3c4fe74)`, and whether it started after an update from 0.5.0 or older. Updating to the [latest version](updating.md) first is worth it, in case it's fixed already.
- **The console**: **System version** in settings, and whether it's a retail console (RGH, JTAG), a development kit or the xenia emulator.
- **The dashboard style and the plugins** you have, if any: both are in settings. Whether it still happens without them helps a lot: see [Troubleshooting](troubleshooting.md#it-stopped-starting-after-a-plugin-or-a-dashboard-style).
- **The log**, if you can: `Data\Logs\silverdash.log.last` in Silverdash360's folder, from the run that went wrong, or `silverdash.log` while it's still running. If Silverdash360 closed by itself or doesn't start, add `default.log` (or `default.log.last`, from the run before) beside `default.xex`, and a photo of the message the console showed, if it did. Copy them off with the [FTP server](settings.md#ftp-server) and drag them into the form. They have your gamertag and the names of your games and apps in it.

A screenshot or a photo of the screen helps too.

## Asking for a feature

[Request a feature](https://github.com/Digiex/Silverdash360/issues/new?template=feature_request.yml): what you'd like Silverdash360 to do, and what it would help you with. How the Xbox Dashboard or another dashboard does it is useful to know.

To fix or make it yourself, see [Contributing](contributing.md): pull requests are welcome.
