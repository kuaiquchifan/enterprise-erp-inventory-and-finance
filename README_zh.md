[![English](https://img.shields.io/badge/README-English-2ea44f?style=for-the-badge)](README.md)
[![中文](https://img.shields.io/badge/README-中文-ffb703?style=for-the-badge)](README_zh.md)

# Enterprise ERP Inventory & Finance

这是一个面向企业的桌面ERP项目，旨在为管理核心业务运营提供一个统一的平台。该系统涵盖库存、采购、销售、财务、主数据、报表和系统管理，有助于组织集中管理业务数据，并协调各部门之间的业务流程。

项目采用前后端分离架构：

- 客户端：C#、.NET 9、Windows Forms、Krypton Toolkit
- 服务端：Python 3.11、FastAPI
- 数据访问：SQLAlchemy
- 身份认证：JWT、bcrypt
- 数据模型：组织、用户、权限、商品、往来单位、采购销售单据、库存流水及财务凭证

## 功能概览

### 界面模块

客户端提供以下模块入口：

- 基础资料
- 采购管理
- 销售管理
- 库存管理
- 财务管理
- 报表管理
- 系统管理

这些页面目前包含汇总信息、业务分类、图表和示例数据。实际增删改查、审批、权限控制、报表查询等业务 API 后续仍需接入。

## 技术栈

### 桌面客户端

- Windows 10/11
- .NET 9 SDK
- Windows Forms (MVP architecture)
- Krypton.Toolkit
- Microsoft.Extensions.DependencyInjection
- MVP 风格的 Presenter / View / Service 分层

客户端固定连接：
http://127.0.0.1:8000/

### 后端

- Python 3.11
- FastAPI
- Uvicorn
- SQLAlchemy
- Pydantic / Pydantic Settings
- PyJWT
- bcrypt
- anaconda

## 项目结构

```text
enterprise-erp-inventory-and-finance/
├── enterprise-erp-inventory-and-finance.sln   # Visual Studio 解决方案
├── myclient/                                  # WinForms 桌面客户端
│   ├── Dtos/                                  # 请求、响应及认证结果
│   ├── Navigation/                            # 页面路由
│   ├── Presenters/                            # MVP Presenter
│   ├── Services/                              # HTTP、认证、会话及首页服务
│   ├── ViewModels/                            # 页面数据模型
│   ├── Views/                                 # 主窗体和页面
│   │   └── Modules/                           # ERP 业务模块页面
│   ├── Program.cs                             # 客户端启动与依赖注入
│   └── myclient.csproj
├── myserver/                                  # FastAPI 后端
│   ├── api/
│   │   ├── routes/                            # API 路由
│   │   └── schemas/                           # Pydantic 请求响应模型
│   ├── core/                                  # 配置、数据库和安全工具
│   ├── models/                                # SQLAlchemy 数据模型
│   ├── script/
│   │   └── init_db.py                         # 建表及模拟数据
│   ├── .env                                   # 本地环境变量
│   └── main.py                                # FastAPI 应用入口
├── LICENSE
└── README.md
```

## 环境要求

运行完整项目需要：
Windows 10/11
.NET 9 SDK
Visual Studio 2022 或支持 .NET 9 的 IDE
Python 3.11
可由 SQLAlchemy 访问的关系型数据库
该数据库对应的 Python 驱动程序

### 初始化数据库

从项目根目录运行：

```shell
python -m myserver.script.init_db
```

### 后端配置

在 myserver/.env 中配置以下环境变量：

```shell
DATABASE_URL=你的数据库连接地址
SECRET_KEY=请替换为足够复杂的随机密钥
ALGORITHM=HS256
ACCESS_TOKEN_EXPIRE_MINUTES=60
```

### 启动后端

建议在项目根目录创建 Python 虚拟环境：

```shell
python -m venv .venv
.\.venv\Scripts\Activate.ps1

pip install fastapi uvicorn sqlalchemy pydantic pydantic-settings PyJWT bcrypt
```

启动服务

```shell
uvicorn myserver.main:app --reload --host 127.0.0.1 --port 8000
```

### 启动桌面客户端

先确认 FastAPI 后端已经运行在 http://127.0.0.1:8000。

```shell
dotnet restore
dotnet build enterprise-erp-inventory-and-finance.sln
dotnet run --project .\myclient\myclient.csproj
```

## 许可协议

本项目为开源项目，遵循 **Apache 2.0** 许可协议。

## 作者与致谢

Author: Junliang Li   
Email: 940747544@qq.com
