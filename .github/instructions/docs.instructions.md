---
applyTo: "**/*.md"
description: "Use when creating or editing Markdown documentation. Enforce English-only documentation with concise practical style."
---

# Documentation Standards

- All Markdown documentation is written in English.
- Use concise, practical, active-voice language.
- Include examples when useful for onboarding or usage clarity.
- UI-facing text may remain in Spanish where it reflects application behavior.

## Good and bad documentation examples

Good:

```markdown
# Authentication Service

This service handles user authentication using JWT tokens.

## Usage

Initialize the service with a secret key.
```

Bad:

```markdown
# Servicio de Autenticacion

Este servicio maneja la autenticacion de usuarios usando tokens JWT.

## Uso

Inicializa el servicio con una clave secreta.
```

## Reference style

- `docs/quick-start.md`

## Documentation review checklist

1. Is the content fully in English?
2. Is language concise and practical?
3. Are examples aligned with current project behavior?