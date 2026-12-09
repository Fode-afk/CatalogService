# Security Policy

## Supported versions

This project does not publish versioned releases yet. Security fixes are applied to the latest code on the default branch (`main`) only.

| Version | Supported |
| ------- | --------- |
| `main` (latest) | :white_check_mark: |
| Older commits and forks | :x: |

If the project starts publishing tagged releases, this table will be updated to list the supported versions.

## Reporting a vulnerability

**Please do not report security vulnerabilities through public issues, discussions or pull requests.**

Use one of the private channels:

1. **GitHub private vulnerability reporting** (preferred): open the **Security** tab of the repository, choose **Report a vulnerability** and fill in the form.
2. **Email:** <!-- TODO: security contact email -->

Please include as much of the following as you can:

- a description of the issue and its potential impact;
- the affected component (for example a gRPC endpoint, a consumer or a background job) and the commit or version you tested;
- steps to reproduce, a proof of concept or relevant logs;
- any suggested fix or mitigation.

Do not include real credentials, personal data or production data in your report.

## What to expect

This is maintained by an individual, so the timelines below are targets, not guarantees.

| Step | Target |
| ---- | ------ |
| Acknowledgement of your report | within 7 days |
| Initial assessment (accepted, needs more information or declined) | within 14 days |
| Status updates while the issue is being worked on | at least every 14 days |

- **If the report is accepted**, I will work on a fix, keep you informed, and credit you in the release notes or commit message unless you prefer to stay anonymous. Please allow time for a fix before any public disclosure.
- **If the report is declined**, I will explain the reasoning, for example when the behavior is intended, is out of scope, or cannot be reproduced.

## Scope

In scope:

- authorization and access-control flaws in the service's endpoints and message consumers;
- injection, deserialization and data-exposure issues in the code of this repository;
- secrets or credentials accidentally committed to the repository.

Out of scope:

- vulnerabilities in third-party dependencies that have no impact on this project (please report those upstream);
- issues that require physical access or a compromised host;
- denial-of-service through sheer traffic volume;
- findings from automated scanners without a demonstrated impact.

## Good-faith research

Research performed in good faith and in line with this policy will not be pursued legally. Please avoid accessing data that is not yours, degrading the service for others, or testing against systems you do not own.
