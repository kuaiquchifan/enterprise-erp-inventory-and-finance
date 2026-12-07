[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# Enterprise ERP Inventory & Finance

An enterprise-oriented desktop ERP project designed to provide a unified platform for managing core business operations. The system covers inventory, purchasing, sales, finance, master data, reporting, and system administration, helping organizations centralize business data and coordinate workflows across different departments.

The project adopts a frontend–backend separation architecture:

- Client: C#, .NET 9, Windows Forms, and Krypton Toolkit
- Server: Python 3.11 and FastAPI
- Data access: SQLAlchemy
- Authentication: JWT and bcrypt
- Data models: organizations, users, permissions, products, business partners, purchasing and sales documents, inventory ledgers, and financial vouchers

## Feature Overview

### Interface Modules

The client provides access to the following modules:

- Master Data
- Purchasing Management
- Sales Management
- Inventory Management
- Finance Management
- Report Management
- System Management

These pages currently contain summary information, business categories, charts, and sample data. Business APIs for CRUD operations, approval workflows, permission control, report queries, and related features still need to be integrated.

## Technology Stack

### Desktop Client

- Windows 10/11
- .NET 9 SDK
- Windows Forms (MVP architecture)
- Krypton.Toolkit
- Microsoft.Extensions.DependencyInjection
- Presenter / View / Service layering based on the MVP pattern

The client connects to:

```text
http://127.0.0.1:8000/
```

### Backend

Python 3.11
FastAPI
Uvicorn
SQLAlchemy
Pydantic / Pydantic Settings
PyJWT
bcrypt
Anaconda

## Project Structure
```text
enterprise-erp-inventory-and-finance/
├── enterprise-erp-inventory-and-finance.sln   # Visual Studio solution
├── myclient/                                  # WinForms desktop client
│   ├── Dtos/                                  # Requests, responses, and authentication results
│   ├── Navigation/                            # Page routing
│   ├── Presenters/                            # MVP presenters
│   ├── Services/                              # HTTP, authentication, session, and home services
│   ├── ViewModels/                            # Page data models
│   ├── Views/                                 # Main form and pages
│   │   └── Modules/                           # ERP business module pages
│   ├── Program.cs                             # Client startup and dependency injection
│   └── myclient.csproj
├── myserver/                                  # FastAPI backend
│   ├── api/
│   │   ├── routes/                            # API routes
│   │   └── schemas/                           # Pydantic request and response models
│   ├── core/                                  # Configuration, database, and security utilities
│   ├── models/                                # SQLAlchemy data models
│   ├── script/
│   │   └── init_db.py                         # Database creation and sample data
│   ├── .env                                   # Local environment variables
│   └── main.py                                # FastAPI application entry point
├── LICENSE
└── README.md
```

## Requirements
Running the complete project requires:
Windows 10/11
.NET 9 SDK
Visual Studio 2022 or another IDE that supports .NET 9
Python 3.11
A relational database accessible through SQLAlchemy
The corresponding Python driver for the selected database

### Initialize the Database
Run the following command from the project root:
```shell
python -m myserver.script.init_db
```

### Backend Configuration
Configure the following environment variables in myserver/.env:

```shell
DATABASE_URL=你的数据库连接地址
SECRET_KEY=请替换为足够复杂的随机密钥
ALGORITHM=HS256
ACCESS_TOKEN_EXPIRE_MINUTES=60
```

### Start the Backend
It is recommended to create a Python virtual environment in the project root:
```shell
python -m venv .venv
.\.venv\Scripts\Activate.ps1

pip install fastapi uvicorn sqlalchemy pydantic pydantic-settings PyJWT bcrypt
```

Start the service:
```shell  
uvicorn myserver.main:app --reload --host 127.0.0.1 --port 8000
```

### Start the Desktop Client
First, ensure that the FastAPI backend is running at http://127.0.0.1:8000.

```shell
dotnet restore
dotnet build enterprise-erp-inventory-and-finance.sln
dotnet run --project .\myclient\myclient.csproj
```

## License

This project is open source and is distributed under the **Apache 2.0** license.

## Author and Acknowledgements

Author: Junliang Li   
Email: 940747544@qq.com

