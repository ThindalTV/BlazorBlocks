# Security policy

## Reporting a vulnerability

Please don't open a public issue for a security problem.

Use GitHub's private vulnerability reporting instead: go to the [Security tab](https://github.com/ThindalTV/BlazorBlocks/security) of this repository and choose **Report a vulnerability**. Only the maintainer can see the report.

Include what you found, how to reproduce it (a small JSON document or a few lines of code is ideal) and which version or commit you tested.

You can expect a first answer within a week. If the report is valid, we will agree on how to fix and announce it before anything is made public.

## What counts

BlazorBlocks turns JSON into HTML, so the interesting problems are about that output:

- Script or markup getting through a block that is meant to encode or sanitise its output (every block except Raw Text).
- Crafted JSON that changes the rendered markup outside the block it belongs to, for example through class names.
- Crashes or runaway work caused by hostile JSON.

Raw Text is not a vulnerability. It writes the HTML it is given, and is meant for content you trust.

## Supported versions

BlazorBlocks has not had a stable release yet. Until 1.0, fixes go into `main` and the latest preview. After 1.0, the latest minor version is supported.
