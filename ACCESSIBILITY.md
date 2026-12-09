# Accessibility

Catalog Service is a backend service: it exposes a gRPC API, consumes and publishes messages, and has no user interface of its own. Even so, accessibility matters here in two ways. Applications built on top of this service need error and validation information that lets them show clear, understandable messages to every user. And the people who read, use and contribute to this project, including people who use screen readers, keyboards only, or other assistive technology, should be able to do so without barriers.

This document describes what we prioritize, what we expect from contributions, and how to report a barrier.

## Priorities

- **Readable documentation.** The README, contribution guide and other documents are written in plain language, use proper heading structure, and do not depend on color or images alone to convey meaning. Diagrams are accompanied by text that explains the same information.
- **Usable error information.** The API returns stable, machine-readable error codes with structured parameters (for example `Slug.TooLong` with `max: 100`) and the name of the affected field. This lets client applications show specific, translated, screen-reader-friendly messages instead of generic failures.
- **Language support.** Error messages are designed to be localized by clients using the error code, so users are not limited to the English text returned by the service.
- **Keyboard and screen reader access to project spaces.** Issues, pull requests and discussions are on GitHub; we keep them text-first so they work with assistive technology.

We have not run a formal accessibility evaluation of this project, and we make no claim of conformance with any standard.

## Contributor expectations

- Write documentation in plain language with a logical heading order, descriptive link text (not "click here") and text alternatives for images and diagrams.
- Do not use color alone to convey meaning in documentation or examples.
- When changing error codes, validation messages or error metadata, keep them stable and descriptive, and document what clients can expect. Describe the problem in terms of what the user needs to fix, not internal details.
- If a change affects what clients display to users (for example a new error that people can encounter), mention in the pull request how a client can present it clearly.

## Reporting accessibility issues

If you ran into a barrier using this project, its documentation or its repository, please tell us. You can:

- open an issue on GitHub and add the `accessibility` label; or
- if you prefer not to use GitHub issues, contact the maintainer at <!-- TODO: contact email -->.

Helpful details, all optional:

- what you were trying to do;
- the page, document or file where you ran into the problem;
- what happened, and what you expected instead;
- the browser, operating system and assistive technology you were using, if any.

Screenshots or recordings are welcome but not required. You do not need to share anything about yourself or your circumstances to report a barrier.

### Severity

Maintainers assign severity during triage. You do not need to choose one.

| Level | Meaning | Example |
|---|---|---|
| High | A person cannot complete a task at all | A required document cannot be read with a screen reader |
| Medium | A task can be completed, but only with significant difficulty or a workaround | An important diagram has no text explanation |
| Low | An inconvenience that does not block a task | An unclear link label |

### How we respond

This project is maintained by an individual, so these are targets rather than guarantees:

- we aim to acknowledge a report within 7 days;
- we will say whether it is accepted, needs more information, or cannot be addressed, and why;
- where possible we will suggest a workaround while a fix is in progress;
- we will let you know when a fix is available and welcome your confirmation that it works.

## Ownership and maintenance

The project maintainer is responsible for accessibility, including triaging reports and reviewing this document. The document is reviewed when the project's public surface changes in a meaningful way, for example when a user interface is added. If maintainership changes, the new maintainer takes over this responsibility.

## Supported environments

The project documentation is written in Markdown and is intended to be readable:

- on GitHub in current versions of common browsers;
- with screen readers and keyboard navigation;
- in plain text editors and as raw Markdown.

We have not formally tested specific combinations of browsers and assistive technologies, so we do not list supported versions. Reports of problems with a specific combination are welcome.

## Known limitations

- The project has no user interface, so there is nothing to test against interface accessibility criteria.
- The README includes a diagram written in Mermaid. GitHub renders it as an image-like element, and the same transitions are described in surrounding text, but this has not been verified with assistive technology.
- Error messages returned by the service are in English. Clients are expected to localize them using the error codes.
- No formal accessibility evaluation has been performed. This section will be updated as barriers are found and fixed.

## Feedback and improvements

If you have suggestions for improving this statement or the project's accessibility practices, open an issue or a pull request. If you are blocked right now by a barrier, please use the reporting process above so it can be tracked and prioritized.
