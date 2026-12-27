# AddisEats.Api

## Endpoints

| Method | Path                          | Query Parameters       | Success | Failure |
| GET    | /api/v1/restaurants           | area, page, limit      | 200     | 400 |
| GET    | /api/v1/restaurants/{id}      | —                      | 200     | 404 |
| GET    | /api/v1/restaurants/{id}/menu | category               | 200     | 404 |

Swagger: http://localhost:5278/swagger

## Exercise 6 — Swagger schema before and after

Before (`IActionResult` — no response body schema):

![Before](before schema.png)

After (`ActionResult<RestaurantDto>` — response schema shown):

![After](After.png)