---
name: docs-in-english
description: Enforces English-only documentation policy. Use when creating, editing, or reviewing documentation files (*.md, README, docs/) to ensure all documentation is written in English.
---

# Documentation in English Policy

## Core Principle

**All documentation must be written in English.**

This includes:
- README files
- Documentation in `/docs` folder
- Inline code documentation
- Architecture documents
- API documentation
- User guides
- Technical specifications

## When to Apply

Apply this policy when:
- Creating new markdown files
- Editing existing documentation
- Writing README content
- Creating technical specifications
- Writing user guides or tutorials

## Language Requirements

✅ **English only for:**
- All `.md` files
- All documentation folders
- README files
- CHANGELOG files
- Architecture documents
- API documentation

✅ **User interface text can be in other languages** (Spanish for this project)
- UI labels, buttons, messages in the application
- User-facing error messages

## Quality Standards

When writing documentation in English:
- Use clear, simple English
- Prefer active voice over passive voice
- Use technical terms correctly
- Include code examples when relevant
- Keep paragraphs concise

## Examples

**Good:**
```markdown
# Authentication Service

This service handles user authentication using JWT tokens.

## Usage

Initialize the service with a secret key:
...
```

**Bad:**
```markdown
# Servicio de Autenticación

Este servicio maneja la autenticación de usuarios usando tokens JWT.

## Uso

Inicializa el servicio con una clave secreta:
...
```

## Rationale

English documentation ensures:
- Global accessibility for collaboration
- Consistency with code (which uses English)
- Better integration with international tools and libraries
- Professional standards alignment
