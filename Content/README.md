# Content Migration Guide

## New Approach: Markdown Files

Each topic is now a standalone `.md` file in the `Content/` folder, organized by category:

```
Content/
├── architecture/
│   ├── _category.yml          ← Category metadata (order, title, icon)
│   ├── monolith.md            ← One file per topic
│   ├── event-driven.md
│   └── microservices.md
├── programming-languages/
│   ├── _category.yml
│   ├── csharp.md
│   └── sql.md
└── dotnet-ecosystem/
    ├── _category.yml
    ├── clr.md
    └── gc.md
```

## File Format

Each `.md` file has **YAML frontmatter** (metadata) and an **HTML body** (content):

```markdown
---
slug: topic-slug
title: Topic Title
category: category-slug
level: Master | Working Knowledge | Familiarity | Essential
why: >
  Why this topic matters (multi-line text).
when: >
  When you'd use this (multi-line text).
keyPoints:
  - Point 1
  - Point 2
interviewQuestions:
  - Question 1?
  - Question 2?
architectPerspective: |
  <strong>HTML content for architect perspective.</strong>
  <ul><li>Insight 1</li></ul>
---

<h5>Main Content Heading</h5>
<p>Your detailed HTML content goes here...</p>
```

## Category Metadata (`_category.yml`)

```yaml
order: 1
title: Programming Languages
icon: "💻"
description: "Category description shown on the home page."
groups:
  - Master
  - Working Knowledge
  - Familiarity
```

## How Migration Works

The system currently supports **both approaches simultaneously**:

1. **Hardcoded data** (in `TopicRepository.cs` + `TopicContent*.cs`) loads first
2. **Markdown files** override matching topics by `category/slug`

This means you can migrate one topic at a time without breaking anything.

## Steps to Migrate a Topic

1. Create `Content/{category-slug}/{topic-slug}.md`
2. Copy the metadata from `TopicRepository.cs` into YAML frontmatter
3. Copy the HTML content from `TopicContent*.cs` into the markdown body
4. Test that the topic still renders correctly
5. Once all topics in a category are migrated, remove the hardcoded entries

## Benefits of This Approach

| Before (Hardcoded C#) | After (Markdown Files) |
|---|---|
| Content changes require recompilation | Edit a `.md` file and refresh |
| Large C# files (1000+ lines) | One small file per topic |
| HTML embedded in C# strings | Clean separation of content |
| Hard to review in PRs | Git diffs show only content changes |
| Must know C# to edit content | Anyone can edit markdown/YAML |
| Merge conflicts on shared files | Independent files = no conflicts |
