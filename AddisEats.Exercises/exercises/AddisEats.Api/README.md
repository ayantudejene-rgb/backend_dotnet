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


## Route Table

| Method | Path                               | Purpose                                  | Success | Failure codes |
| GET    | /api/v1/restaurants                | List restaurants with filters and paging | 200     | 400           |
| GET    | /api/v1/restaurants/{id:int}       | Get one restaurant by id                 | 200     | 404           |
| GET    | /api/v1/restaurants/{id:int}/menu  | Get the menu for a restaurant            | 200     | 404           |
| GET    | /api/v1/restaurants/by-slug/{slug} | Get one restaurant by slug               | 200     | 404           |
| GET    | /api/v1/orders/{id:int}            | Get one order by id                      | 200     | 404           |
| POST   | /api/v1/orders                     | Create a new order                       | 201     | 404, 422      |
| PATCH  | /api/v1/orders/{id:int}/status     | Update an order's status                 | 200     | 404, 409, 422 |
| DELETE | /api/v1/orders/{id:int}            | Cancel/delete an order                   | 204     | 404, 409      |