# Addis Eats API — Endpoint Design (v1)

Base URL: `/api/v1` · All collections plural · Identifiers in the path, filters in the query string.

| Method | Path                            | Purpose                                        | Success | Failure |
| GET    | `/api/v1/restaurants`           | List restaurants, filterable by area and paged | 200     | 400 |
| GET    | `/api/v1/restaurants/{id}`      | Fetch one restaurant                           | 200     | 404 |
| POST   | `/api/v1/restaurants`           | Register a new restaurant                      | 201     | 422 |
| PATCH  | `/api/v1/restaurants/{id}`      | Update part of a restaurant                    | 200     | 403 |
| DELETE | `/api/v1/restaurants/{id}`      | Remove a restaurant                            | 204     | 404 |
| GET    | `/api/v1/restaurants/{id}/menu` | List a restaurant's menu                       | 200     | 404 |
| POST   | `/api/v1/restaurants/{id}/menu` | Add an item to a restaurant's menu             | 201     | 400 |
| PATCH  | `/api/v1/menu-items/{id}`       | Update a menu item                             | 200     | 403 |
| DELETE | `/api/v1/menu-items/{id}`       | Remove a menu item                             | 204     | 404 |
| GET    | `/api/v1/orders`                | List the caller's orders, filtered by status   | 200     | 401 |
| POST   | `/api/v1/orders`                | Place an order                                 | 201     | 400 |
| GET    | `/api/v1/orders/{id}`           | Fetch one order                                | 200     | 404 |
| PATCH  | `/api/v1/orders/{id}/status`    | Update an order's status                       | 200     | 409 |
| DELETE | `/api/v1/orders/{id}`           | Cancel an order                                | 204     | 409 |
| POST   | `/api/v1/payments/telebirr`     | Start a TeleBirr payment                       | 201     | 503 |
| GET    | `/api/v1/payments/{id}`         | Check a payment's status                       | 200     | 404 |
| POST   | `/api/v1/auth/login`            | Obtain an auth token                           | 200     | 401 |
| POST   | `/api/v1/auth/register`         | Create an account                              | 201     | 422 |