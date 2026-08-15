# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [1.1.2] - 2026-08-15

### Changed

- Raised the `GuiDispatcher.Sharp` dependency floor to `[1.1.2,2.0.0)` for
  coordinated family releases.

## [1.1.1] - 2026-07-24

### Added

- `WpfGuiDispatcher`, backed by a specific WPF UI dispatcher.
- Correctly unwrapped asynchronous dispatch through `InvokeAsync(Func<Task>)`.
- `WpfGuiTimer` and one-shot scheduling backed by WPF's `DispatcherTimer`.
- Integration tests running on a real WPF STA thread and dispatcher loop.

### Changed

- Requires `GuiDispatcher.Sharp` 1.1.1 or later, below 2.0.
