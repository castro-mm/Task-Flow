# TaskFlow frontend

Angular workspace for the TaskFlow web client. The application is intentionally an empty shell; feature pages and UI components will be added in later development steps.

The app uses Angular Material and Tailwind CSS as the documented UI stack.

## Test organization

Keep all Angular `*.spec.ts` files under the dedicated `tests/` directory, mirroring the related source paths. For example, tests for `src/app/features/tasks/pages/...` belong under `tests/app/features/tasks/pages/...`. Do not place test files beside production source files.
