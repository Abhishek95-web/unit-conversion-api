# Unit Conversion API

This project is a RESTful ASP.NET Core Web API that converts values between different units of measurement such as length, weight, and temperature.

The main goal of the project was to build a clean and scalable backend application while following a structured architecture similar to real-world backend systems.

The API automatically detects the conversion category based on the units provided by the user.

A minimal frontend interface was also added for easier testing and interaction with the API.

---

# Features

* Convert between multiple unit types
* Automatic category detection
* REST API endpoints
* Error handling and validation
* Swagger integration for API testing
* Simple frontend for quick usage
* Structured and maintainable project architecture

---

# Supported Units

## Length

* meter
* kilometer
* centimeter
* feet
* inch
* yard
* mile

## Weight

* kilogram
* gram
* milligram
* pound

## Temperature

* celsius
* fahrenheit
* kelvin

---

# API Endpoints

## Convert Units

POST `/api/conversion/convert`

### Example Request

```json id="n2hb64"
{
  "fromUnit": "meter",
  "toUnit": "feet",
  "value": 10
}
```

### Example Response

```json id="r1wx95"
{
  "originalValue": 10,
  "fromUnit": "meter",
  "toUnit": "feet",
  "convertedValue": 32.81,
  "conversionCategory": "length"
}
```

---

## Get Supported Units

GET `/api/conversion/supported-units`

Returns all supported units grouped by category.

---

# Project Structure

```plaintext id="zivv79"
Controllers/
Converters/
Models/
Services/
wwwroot/
```

The project follows a layered structure to keep responsibilities separated and make the code easier to maintain and extend.

---

# Technologies Used

* ASP.NET Core
* C#
* Swagger/OpenAPI
* HTML
* CSS
* JavaScript

---

# Running the Project

## Prerequisites

* .NET 8 SDK

## Steps

1. Clone the repository

2. Open the project folder

3. Run the following command

```bash id="h9yd7f"
dotnet run
```

4. Open in browser

Frontend:

```plaintext id="z80lru"
https://localhost:xxxx
```

Swagger:

```plaintext id="zjlwm1"
https://localhost:xxxx/swagger
```

---

# Design Approach

The application was designed with scalability and maintainability in mind.

Separate converters were used for different unit categories, and the conversion category is detected automatically based on the units provided by the user.

A converter-based structure was used so that additional units and categories can be added easily in the future without major changes to the application structure.

---

# Possible Future Improvements

* Add unit tests
* Add logging support
* Add Docker support
* Store unit definitions dynamically
* Improve frontend UI
