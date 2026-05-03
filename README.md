# 🚀 .NET 10 Elastic Logging Demo

This project demonstrates **centralized logging in .NET 10 Web API** using **Serilog**, with support for:

* ✅ Elasticsearch (Cloud / Local)
* ✅ File-based structured logging (JSON)
* ✅ Custom Middleware for Request/Response & Exception Logging
* ✅ Clean structured logs for observability

---

## 🔧 Features

* 🔥 Switch between **Elasticsearch** and **File logging** using config
* 🧩 Custom middleware to log:

  * Incoming requests
  * Responses
  * Exceptions (NotFound, Validation, Business, Generic)
* 📊 Structured logging with JSON format
* 🛠️ Ready for production-level logging

---

## ⚙️ Configuration

Update `appsettings.json`:

```json
"LoggingConfig": {
  "UseElastic": true,
  "ElasticUrl": "https://your-elastic-url",
  "ApiKey": "your-api-key",
  "IndexFormat": "dotnet-logs-{0:yyyy.MM.dd}"
}
```

---

## ▶️ How to Run

```bash
dotnet run
```

Open Swagger:

```
https://localhost:<port>/swagger
```

---

## 📸 Elasticsearch Logs (Kibana)

Below is a sample screenshot showing logs stored in Elasticsearch:

<img width="1915" height="972" alt="image" src="https://github.com/user-attachments/assets/13025c05-3f02-4c01-8866-4088fd26f8c1" />


---

## 🧾 Sample Log (Elasticsearch JSON)

```json
{
  "_index": "dotnet-logs-demo",
  "_id": "dEZE7J0B2CiCyuOxjNt4",
  "_version": 1,
  "_score": null,
  "_ignored": [
    "exceptions.StackTraceString.keyword"
  ],
  "fields": {
    "exceptions.Source.keyword": [
      "Dotnet10-ElasticLogging-Demo"
    ],    
    "fields.ExceptionDetail.Source": [
      "Dotnet10-ElasticLogging-Demo"
    ],
    "exceptions.ClassName.keyword": [
      "Dotnet10_ElasticLogging_Demo.Exceptions.NotFoundException"
    ],
    "messageTemplate.keyword": [
      "NotFoundException occurred in the request "
    ],
    "fields.Application": [
      "ElasticLoggingDemo"
    ],
    "fields.ConnectionId": [
      "0HNL8QABR1B5E"
    ],
    "exceptions.Message.keyword": [
      "Invalid Input"
    ],
    "level": [
      "Warning"
    ],
    "fields.MachineName": [
      "NIKHIL"
    ],
    "message": [
      "NotFoundException occurred in the request "
    ],
    "@timestamp": [
      "2026-05-03T05:16:47.541Z"
    ],
    "fields.ExceptionDetail.Message.keyword": [
      "Invalid Input"
    ],
    "fields.RequestPath": [
      "/api/Logging/notfound"
    ],
    "message.keyword": [
      "NotFoundException occurred in the request "
    ],
    "fields.MachineName.keyword": [
      "NIKHIL"
    ],
    "messageTemplate": [
      "NotFoundException occurred in the request "
    ]
}

---

## 📂 File Logging Output (logs.json)

When `UseElastic = false`, logs are stored in:

```
/Logs/log.json
```

Structured JSON format is used for easy parsing.

---

## 🧪 Test APIs

| Endpoint                | Description              |
| ----------------------- | ------------------------ |
| `/api/logging/success`  | Normal API               |
| `/api/logging/notfound` | Throws NotFoundException |
| `/api/logging/business` | Throws BusinessException |

---

## 🧠 Key Concepts Covered

* Structured Logging in .NET
* Serilog Configuration
* Elasticsearch Integration
* Middleware-based Logging
* Exception Handling Strategy

---

## 📌 Tech Stack

* .NET 10 Web API
* Serilog
* Elasticsearch
* Kibana

---

## ⭐ If you found this helpful

Give a ⭐ to support the project!
