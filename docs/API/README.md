# API Documentation

## Overview
API design standards, endpoint catalog, and integration guidelines.

## Contents

| Document | Description |
|----------|-------------|
| [API-Standards.md](API-Standards.md) | REST conventions and naming rules |
| [Authentication-API.md](Authentication-API.md) | Auth endpoints (register, login, refresh) |
| [Topics-API.md](Topics-API.md) | Content and topics endpoints |
| [Exams-API.md](Exams-API.md) | Exam attempt and results endpoints |
| [Progress-API.md](Progress-API.md) | Learning progress endpoints |
| [Error-Codes.md](Error-Codes.md) | Standard error responses |

---

## API Design Standards

### URL Conventions
```
GET    /api/v1/categories              → List categories
GET    /api/v1/categories/{slug}       → Get single category
POST   /api/v1/exams/{id}/attempts     → Start exam attempt
PUT    /api/v1/progress/{topicSlug}    → Update progress
DELETE /api/v1/bookmarks/{id}          → Remove bookmark
```

### Response Format
```json
{
  "success": true,
  "data": { ... },
  "errors": [],
  "pagination": { "page": 1, "pageSize": 20, "totalCount": 100 }
}
```

### Error Response (RFC 7807)
```json
{
  "type": "https://learningdocs.com/errors/not-found",
  "title": "Resource not found",
  "status": 404,
  "detail": "Topic with slug 'xyz' does not exist",
  "traceId": "00-abc123..."
}
```

### HTTP Status Codes Used

| Code | Meaning | When |
|------|---------|------|
| 200 | OK | Successful GET/PUT |
| 201 | Created | Successful POST |
| 204 | No Content | Successful DELETE |
| 400 | Bad Request | Validation failure |
| 401 | Unauthorized | Missing/invalid token |
| 403 | Forbidden | Insufficient permissions |
| 404 | Not Found | Resource doesn't exist |
| 409 | Conflict | Duplicate/state conflict |
| 429 | Too Many Requests | Rate limit exceeded |
| 500 | Server Error | Unexpected failure |
