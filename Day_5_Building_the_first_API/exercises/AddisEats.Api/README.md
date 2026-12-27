# AddisEats.Api

## Endpoints

| Method | Path                          | Query Parameters       | Success | Failure |
| GET    | /api/v1/restaurants           | area, page, limit      | 200     | 400 |
| GET    | /api/v1/restaurants/{id}      | —                      | 200     | 404 |
| GET    | /api/v1/restaurants/{id}/menu | category               | 200     | 404 |

Swagger: http://localhost:5278/swagger