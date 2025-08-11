Microservices Solution - Product & Order Services


Overview

This solution consists of two microservices:

Product Service: Manages product catalog and inventory

Order Service: Handles order processing and communicates with Product Service

Prerequisites
.NET 6.0 SDK or later

SQL Server (or LocalDB)

Postman (or similar API testing tool)

Getting Started

1. Clone the Repository

git clone https://github.com/your-repo/microservices-solution.git
cd microservices-solution


2. Configure Databases

Product Service
Update connection string in ProductService/appsettings.json:


"ConnectionStrings": {
  "ProductDb": "Server=(localdb)\\mssqllocaldb;Database=ProductServiceDb;Trusted_Connection=True;"
}

Order Service
Update connection string in OrderService/appsettings.json:


"ConnectionStrings": {
  "OrderDb": "Server=(localdb)\\mssqllocaldb;Database=OrderServiceDb;Trusted_Connection=True;"
},
"ProductService": {
  "BaseUrl": "https://localhost:5001"
}


3. Apply Database Migrations


Product Service

cd ProductService
dotnet ef database update


Order Service
cd ../OrderService
dotnet ef database update


4. Run the Services
Open two terminal windows:

Terminal 1 - Product Service:


cd ProductService
dotnet run

Terminal 2 - Order Service:

cd ../OrderService
dotnet run

API Endpoints

Product Service (https://localhost:5001)

Method	Endpoint	Description
GET	/api/products	Get all products
GET	/api/products/{id}	Get product by ID
POST	/api/products	Create new product
PUT	/api/products/{id}	Update product
DELETE	/api/products/{id}	Delete product
GET	/api/products/{id}/stock	Check product stock
POST	/api/products/validate	Validate product ID


Order Service (https://localhost:6001)

Method	Endpoint	Description
POST	/api/orders	Create new order
GET	/api/orders	Get all orders
GET	/api/orders/{reference}	Get order by reference
PUT	/api/orders/{reference}	Update order
DELETE	/api/orders/{reference}	Delete order
Testing with Postman
Import the provided Postman collection (Microservices.postman_collection.json)

Run requests in this order:

First create products using Product Service

Then create orders using Order Service